# Installing and updating MSXScope

MSXScope is self-contained: the player brings its own .NET runtime, so none of the packages below
needs a .NET install.

| Channel | Package | Updates |
| :--- | :--- | :--- |
| **Windows (recommended)** | `MSXScope-win-Setup.exe` | in-app, in the background |
| **winget** | `winget install Wagenheimer.MSXScope` | `winget upgrade` or the in-app updater |
| **itch.io** | the same installer | in-app, in the background |
| **Linux** | `MSXScope-linux-x64.AppImage` | in-app, in the background |
| **Portable** | `MSXScope-win-x64.zip`, `MSXScope-linux-*.tar.gz`, `MSXScope-osx-*.tar.gz` | manual (replace the folder) |

Everything is published at
[github.com/wagenheimer/MsxAudio/releases](https://github.com/wagenheimer/MsxAudio/releases).

## Windows installer

`MSXScope-win-Setup.exe` installs **for the current user only** (no administrator prompt) in
`%LOCALAPPDATA%\MSXScope`, adds **MSXScope** to the Start menu and the desktop, and registers itself in
*Settings › Apps*.

**Auto-update.** The player checks the latest release in the background a few seconds after it starts
(the check never blocks playback and never opens a window). When a new version exists, the delta package
is downloaded automatically — usually a few hundred KB instead of ~45 MB — and the status bar shows
`UPDATE 1.5.0 READY - PRESS U TO RESTART`. Press **U** to install and restart, or keep listening: the
update is applied the next time the player closes and starts again.

The same key works the other way: pressing **U** when nothing was found starts a manual check.

### Doing it without the window

```bash
MSXScope.exe --update-check     # check and download; exit 0 = update ready
MSXScope.exe --update-apply     # check, download and install on exit
```

| Exit code | Meaning |
| :--- | :--- |
| `0` | an update is ready (`--update-check`) or was installed (`--update-apply`) |
| `1` | already up to date, or the check/download failed |
| `2` | this copy was not installed by the Setup package (portable), so it cannot update itself |

### Uninstalling

*Settings › Apps › MSXScope › Uninstall*, or from a shell without leaving the player open:

```bat
"%LOCALAPPDATA%\MSXScope\Update.exe" --uninstall --silent
```

Songs, settings and anything extracted into `MSXMusic` are **not** touched; the library belongs to you.

## Linux

Download `MSXScope-linux-x64.AppImage`, make it executable and run it:

```bash
chmod +x MSXScope-linux-x64.AppImage
./MSXScope-linux-x64.AppImage
```

The AppImage updates itself the same way (it replaces the file it was started from). If the desktop
does not offer to integrate it, use [AppImageLauncher](https://github.com/TheAssassin/AppImageLauncher)
or `appimaged`.

## macOS

The `.tar.gz` for Intel or Apple silicon is portable: unpack it, and if macOS refuses the first launch
right-click the app → **Open** (the binaries are not code-signed yet). It has no self-update; download a
newer archive to upgrade.

## Portable builds

The `.zip`/`.tar.gz` archives are exactly what they sound like: unpack anywhere and run. They do **not**
self-update (there is nothing to replace safely), and `--update-check` returns exit code `2`.

To keep settings with the folder, drop a `visualizer.json` next to the executable; otherwise settings
live in `%APPDATA%\MsxAudio\visualizer.json` (`~/.config/MsxAudio/` on Linux,
`~/Library/Application Support/MsxAudio/` on macOS).

## The demo songs

On the first launch — and after an update that adds tracks — MSXScope copies five songs into
`<MSXMusic>/MSXScope Demo`:

| Song | Chips |
| :--- | :--- |
| 01 - Scope Dreams | PSG |
| 02 - Sunrise Over SCC | SCC |
| 03 - Cartridge Boogie | PSG + SCC |
| 04 - Ode to Joy (Beethoven, public domain) | PSG |
| 05 - Greensleeves (traditional, public domain) | PSG |

They are CC0, so they can be copied, remixed and published freely
([`samples/demo/LICENSE.txt`](../samples/demo/LICENSE.txt)). The player only writes files that are
missing: renaming or deleting one is permanent until a new version brings new songs.

## Troubleshooting updates

- **“PORTABLE BUILD - DOWNLOAD THE INSTALLER TO UPDATE”** — this copy came from a `.zip`/`.tar.gz`, or
  from `dotnet run`. Install with `MSXScope-win-Setup.exe` (or the AppImage) to get updates.
- **“UPDATE CHECK FAILED”** — GitHub's API allows 60 anonymous requests per hour per IP; behind a shared
  proxy that can run out. The next start tries again.
- **Self-hosted feed** — point the player at any static folder that serves Velopack's
  `releases.<channel>.json`:

  ```bash
  MSXAUDIO_UPDATE_URL="https://downloads.example.com/msxscope/" MSXScope.exe --update-check
  ```

- **No network at all** — `MSXAUDIO_NO_UPDATE=1` disables the check (CI and the documentation
  screenshots use it).
