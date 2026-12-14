using System;
using System.Threading;
using System.Threading.Tasks;
using Velopack;
using Velopack.Sources;

namespace Wagenheimer.MsxAudio.Scope;

/// <summary>
/// Checks GitHub Releases for a newer MSXScope and installs it in place (Velopack).
/// </summary>
/// <remarks>
/// The installer keeps the app under the user's profile and knows how to apply a downloaded update:
/// this class only asks where the newest release is, downloads the delta in the background and
/// restarts the player. Builds that were not installed (a plain zip, a <c>dotnet run</c>) report
/// themselves as portable and are left alone — they cannot be replaced safely.
/// </remarks>
internal sealed class Updater
{
    /// <summary>Repository whose releases carry the update feed.</summary>
    public const string RepositoryUrl = "https://github.com/wagenheimer/MsxAudio";

    private readonly UpdateManager? _manager;
    private UpdateInfo? _info;
    private Task<UpdateInfo?>? _check;
    private Task? _download;
    private CancellationTokenSource? _cancellation;
    private volatile int _percent;
    private volatile bool _downloaded;
    private string? _failure;
    private string? _notice;

    public Updater()
    {
        try
        {
            // A self-hosted feed (a folder on a web server) can replace GitHub: handy for mirrors and
            // for testing an update without publishing a release.
            string? customFeed = Environment.GetEnvironmentVariable("MSXAUDIO_UPDATE_URL");
            IUpdateSource source = string.IsNullOrWhiteSpace(customFeed)
                ? new GithubSource(RepositoryUrl, accessToken: null, prerelease: false)
                : new SimpleWebSource(customFeed);

            _manager = new UpdateManager(source);
            IsInstalled = _manager.IsInstalled;
            IsPortable = _manager.IsPortable;
            CurrentVersion = _manager.CurrentVersion?.ToString() ?? AppVersion.Value;
        }
        catch (Exception ex)
        {
            _failure = Short(ex);
            IsInstalled = false;
            IsPortable = true;
            CurrentVersion = AppVersion.Value;
        }
    }

    /// <summary>The update machinery knows where the app lives (an installed copy).</summary>
    public bool IsInstalled { get; }

    /// <summary>Running from a folder nobody installed: point the user at the download page instead.</summary>
    public bool IsPortable { get; }

    /// <summary>Version Velopack believes is running (falls back to the assembly version).</summary>
    public string CurrentVersion { get; }

    /// <summary>An update is downloaded and waiting for <see cref="Apply"/>.</summary>
    public bool IsReady => _downloaded && _info is not null;

    /// <summary>A newer version was found (download may still be running).</summary>
    public string? NewVersion => _info?.TargetFullRelease.Version.ToString();

    /// <summary>Something is happening now (checking or downloading).</summary>
    public bool IsBusy => (_check is { IsCompleted: false }) || (_download is { IsCompleted: false });

    /// <summary>0..100 while downloading, -1 when unknown.</summary>
    public int Percent => _percent;

    /// <summary>
    /// Starts the background check (no-op when already running, ready or impossible). Disabled with
    /// <c>MSXAUDIO_NO_UPDATE=1</c> so CI and screenshots never touch the network.
    /// </summary>
    public void Start()
    {
        if (_manager is null || !IsInstalled || _info is not null || _check is not null)
            return;

        if (Environment.GetEnvironmentVariable("MSXAUDIO_NO_UPDATE") == "1")
            return;

        _check = Task.Run(async () =>
        {
            try
            {
                return await _manager.CheckForUpdatesAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _failure = Short(ex);
                return null;
            }
        });
    }

    /// <summary>
    /// Advances the state machine. Returns a message the player should show once (or null), so the
    /// UI stays in charge of where and how it appears.
    /// </summary>
    public string? Poll()
    {
        if (_check is { IsCompleted: true })
        {
            UpdateInfo? info = _check.Status == TaskStatus.RanToCompletion ? _check.Result : null;
            _check = null;

            if (info is null)
            {
                string message = _failure is null
                    ? "MSXSCOPE IS UP TO DATE"
                    : "UPDATE CHECK FAILED: " + _failure.ToUpperInvariant();
                _failure = null;
                return message;
            }

            _info = info;
            _cancellation = new CancellationTokenSource();
            _percent = 0;

            _download = Task.Run(async () =>
            {
                try
                {
                    await _manager!.DownloadUpdatesAsync(info, p => _percent = p, _cancellation.Token)
                        .ConfigureAwait(false);
                    _downloaded = true;
                }
                catch (Exception ex)
                {
                    _failure = Short(ex);
                }
            });

            return $"UPDATE {info.TargetFullRelease.Version} FOUND - DOWNLOADING";
        }

        if (_download is { IsCompleted: true })
        {
            _download = null;

            if (_downloaded)
            {
                string message = $"UPDATE {NewVersion} READY - PRESS U TO RESTART";
                if (_notice == message)
                    return null;

                _notice = message;
                return message;
            }

            string failure = "UPDATE DOWNLOAD FAILED" + (_failure is null ? "" : ": " + _failure.ToUpperInvariant());
            _failure = null;
            _info = null;
            return failure;
        }

        return null;
    }

    /// <summary>Installs the downloaded update and restarts the player.</summary>
    public bool Apply(bool restart = true)
    {
        if (!IsReady || _manager is null || _info is null)
            return false;

        try
        {
            if (restart)
                _manager.ApplyUpdatesAndRestart(_info.TargetFullRelease);
            else
                _manager.ApplyUpdatesAndExit(_info.TargetFullRelease);

            return true;
        }
        catch (Exception ex)
        {
            _failure = Short(ex);
            return false;
        }
    }

    /// <summary>What to tell the user when U is pressed.</summary>
    public string PressedMessage()
    {
        if (IsReady)
            return $"RESTARTING INTO {NewVersion}";

        if (!IsInstalled || IsPortable)
            return "PORTABLE BUILD - DOWNLOAD THE INSTALLER TO UPDATE";

        if (IsBusy)
            return _download is null ? "CHECKING FOR UPDATES" : $"DOWNLOADING UPDATE {_percent}%";

        if (_info is not null)
            return $"UPDATE {NewVersion} - WAITING FOR THE DOWNLOAD";

        return "CHECKING FOR UPDATES";
    }

    private static string Short(Exception ex)
    {
        string message = ex.Message;
        int dot = message.IndexOf(" (", StringComparison.Ordinal);
        if (dot > 0)
            message = message[..dot];

        return message.Length > 80 ? message[..80] : message;
    }
}
