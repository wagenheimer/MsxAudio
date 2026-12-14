using System;
using System.IO;
using Wagenheimer.MsxAudio.Mixing;
using Wagenheimer.MsxAudio.Vgm;

namespace Wagenheimer.MsxAudio.Scope;

/// <summary>
/// MSXScope — MSX audio player &amp; chip analyser. Entry point.
/// <code>
/// MSXScope [file.vgm | folder] [options]
///
///   --record  out.gif|out.mp4   record the session (GIF uses the embedded encoder; MP4 muxes the
///                               audio WAV through ffmpeg when available)
///   --seconds N                 recording length (default 10)
///   --fps N                     recording frame rate (default 30)
///   --width / --height          initial window size
///   --profile name              mixing profile (original | stereo | remaster)
///   --view name                 start view: spectrum | roll | piano (--roll is kept as an alias)
///   --recursive                 scan subfolders when a folder is given
///   --audio-only out.wav        render the audio only, without opening a window
///   --update-check              check for a newer release and download it (exit 0 = update ready)
///   --update-apply              same, and install it on exit
///   --version                   print the version and exit
/// </code>
/// With no positional argument it opens the shared <c>MSXMusic</c> folder (see
/// <see cref="MsxAudioPaths"/>), created on demand.
/// </summary>
public static class Program
{
    public static int Main(string[] args)
    {
        // Velopack runs the app with special arguments during install, update and uninstall. This
        // call handles them and exits; it must be the first statement so no startup work runs twice.
        Velopack.VelopackApp.Build().Run();

        string? file = null;
        string dir = MsxAudioPaths.EnsureHome();
        string? explicitFolder = null;
        string? record = null;
        string? audioOnly = null;
        string? profileName = null;
        int seconds = 10;
        int fps = 30;
        int width = 0;
        int height = 0;
        string? view = null;
        bool? recursive = null;
        bool checkUpdate = false;
        bool applyUpdate = false;

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            switch (arg.ToLowerInvariant())
            {
                case "--record":
                    if (i + 1 < args.Length) record = args[++i];
                    break;
                case "--audio-only":
                    if (i + 1 < args.Length) audioOnly = args[++i];
                    break;
                case "--seconds":
                    if (i + 1 < args.Length && int.TryParse(args[++i], out int s)) seconds = s;
                    break;
                case "--fps":
                    if (i + 1 < args.Length && int.TryParse(args[++i], out int f)) fps = f;
                    break;
                case "--width":
                    if (i + 1 < args.Length && int.TryParse(args[++i], out int iw)) width = iw;
                    break;
                case "--height":
                    if (i + 1 < args.Length && int.TryParse(args[++i], out int ih)) height = ih;
                    break;
                case "--roll":
                    view = "roll";
                    break;
                case "--view":
                    if (i + 1 < args.Length) view = args[++i];
                    break;
                case "--profile":
                    if (i + 1 < args.Length) profileName = args[++i];
                    break;
                case "--recursive":
                    recursive = true;
                    break;
                case "--no-recursive":
                    recursive = false;
                    break;
                case "--version":
                    Console.WriteLine($"MSXScope {AppVersion.Value}");
                    return 0;
                case "--update-check":
                    checkUpdate = true;
                    break;
                case "--update-apply":
                    checkUpdate = true;
                    applyUpdate = true;
                    break;
                default:
                    if (File.Exists(arg))
                    {
                        // Absolute from here on: the working directory moves to the song folder before
                        // the window opens, and a relative path would resolve against it.
                        file = Path.GetFullPath(arg);
                        dir = Path.GetDirectoryName(file) ?? dir;
                    }
                    else if (Directory.Exists(arg))
                    {
                        dir = Path.GetFullPath(arg);
                        explicitFolder = dir;
                    }

                    break;
            }
        }

        Console.WriteLine($"[MSXScope] file={file ?? "(none)"} dir={dir} record={record ?? (audioOnly is null ? "(live)" : "(audio only)")}");

        // Headless maintenance modes never touch the library.
        if (checkUpdate)
            return RunUpdateCheck(applyUpdate);

        // No explicit file or folder: unpack the demo songs into <MSXMusic>/MSXScope Demo so the
        // first run has something to play instead of an empty playlist.
        if (file is null && explicitFolder is null)
            dir = DemoLibrary.EnsureInstalled(dir);

        // Resolve output paths before the working directory is switched to the song folder, so a
        // relative --record/--audio-only path lands where the command was run.
        if (!string.IsNullOrWhiteSpace(record))
            record = Path.GetFullPath(record);
        if (!string.IsNullOrWhiteSpace(audioOnly))
            audioOnly = Path.GetFullPath(audioOnly);

        if (!string.IsNullOrWhiteSpace(audioOnly))
        {
            if (file is null)
            {
                Console.WriteLine("[MSXScope] --audio-only needs a .vgm file");
                return 1;
            }

            RenderAudioOnly(file, audioOnly, seconds,
                profileName is null ? AudioProfile.Stereo : AudioProfile.ByName(profileName));
            return 0;
        }

        Directory.SetCurrentDirectory(dir);

        using var game = new VisualizerGame(file, record, seconds, fps, width, height,
            profileName is null ? null : AudioProfile.ByName(profileName), view, explicitFolder, recursive);
        game.Run();
        return 0;
    }

    /// <summary>
    /// Headless update check (<c>--update-check</c>) and optional install (<c>--update-apply</c>), for
    /// scripts, package managers and CI. Exit codes: 0 = updated or update ready, 1 = up to date or
    /// failed, 2 = this copy was not installed by the Setup package.
    /// </summary>
    private static int RunUpdateCheck(bool apply)
    {
        var updater = new Updater();
        Console.WriteLine($"[MSXScope] version {AppVersion.Value} (installed={updater.IsInstalled}, " +
                          $"portable={updater.IsPortable})");

        if (!updater.IsInstalled)
        {
            Console.WriteLine("[MSXScope] portable copy: install MSXScope with the Setup package to receive updates");
            return 2;
        }

        updater.Start();
        DateTime deadline = DateTime.UtcNow.AddMinutes(5);

        while (DateTime.UtcNow < deadline)
        {
            if (updater.Poll() is { Length: > 0 } message)
                Console.WriteLine("[MSXScope] " + message);

            if (!updater.IsBusy)
                break;

            Thread.Sleep(250);
        }

        if (!updater.IsReady)
        {
            Console.WriteLine("[MSXScope] no update to install");
            return 1;
        }

        if (apply && !updater.Apply(restart: false))
        {
            Console.WriteLine("[MSXScope] update could not be applied");
            return 1;
        }

        return 0;
    }

    /// <summary>Renders the song to a WAV without creating a window (same chips and profile).</summary>
    private static void RenderAudioOnly(string vgmPath, string wavPath, int seconds, AudioProfile profile)
    {
        try
        {
            var vgm = VgmFile.Load(vgmPath);
            double total = seconds > 0 ? Math.Min(seconds, vgm.TotalSeconds) : vgm.TotalSeconds;

            using var player = new VgmPlayer(vgm, loop: true, sampleRate: 48000, oversample: 4, profile: profile);
            using var wav = new WavWriter(wavPath, 48000, 2);

            var buffer = new float[2048 * 2];
            int remaining = (int)(total * 48000);
            while (remaining > 0)
            {
                int chunk = Math.Min(2048, remaining);
                player.Render(buffer, chunk);
                wav.Write(buffer, chunk);
                remaining -= chunk;
            }

            Console.WriteLine($"[MSXScope] audio written: {wavPath} ({total:0.0}s, {profile.Name})");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[MSXScope] audio-only failed: {ex.Message}");
        }
    }
}
