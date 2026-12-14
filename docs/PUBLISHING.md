# Publishing MSXScope

Everything is driven by [`release.yml`](../.github/workflows/release.yml). Pushing a tag is the whole
release process:

```bash
git tag v1.4.0
git push origin v1.4.0
```

## What the workflow builds

| Job | Runs on | Produces |
| :--- | :--- | :--- |
| `publish` | every push | the six portable archives (`MSXScope-<rid>.zip`/`.tar.gz`), also used by games that embed the player through `MsxScopeInstaller` |
| `installer` | `v*` tags, Windows x64 + Linux x64 | the Velopack feed: `MSXScope-win-Setup.exe`, `MSXScope-<version>-full.nupkg`, `-delta.nupkg`, `releases.win.json`, `releases.linux.json`, the AppImage and the portable zip |
| `release` | `v*` tags | the GitHub Release: archives + the update feed. **This release is the update server.** |
| `winget` | `v*` tags, when enabled | a pull request to `microsoft/winget-pkgs` with the new version |
| `itch` | `v*` tags, when enabled | the installer pushed to the itch.io page |
| `nuget` | `v*` tags | `Wagenheimer.MsxAudio` and `Wagenheimer.MsxAudio.MonoGame` on nuget.org |

Versions come from the tag through MinVer, and Velopack requires two or three components
(`1.4`, `1.4.0`, `1.4.0-beta.1` — not `1.4.0.0`).

The update feed is built only for tags on purpose: a feed mixing tagged and untagged builds would push
half-finished versions to users.

## How updates reach the player

`tools/MSXScope/Updater.cs` asks GitHub for the latest release (`Velopack.Sources.GithubSource`), compares
versions, downloads the delta and restarts. The GitHub Release is therefore the update server; no extra
hosting is needed.

You can try the whole cycle without publishing anything:

```bash
# two versions of the same build in one feed folder
vpk pack --packId MSXScope --packVersion 1.4.0 --packDir publish --mainExe MSXScope.exe --channel win --runtime win-x64 --outputDir Releases
vpk pack --packId MSXScope --packVersion 1.5.0 --packDir publish --mainExe MSXScope.exe --channel win --runtime win-x64 --outputDir Releases

# serve Releases over HTTP (any static server works), then
MSXAUDIO_UPDATE_URL=http://localhost:8099/ "%LOCALAPPDATA%\MSXScope\current\MSXScope.exe" --update-check
MSXAUDIO_UPDATE_URL=http://localhost:8099/ "%LOCALAPPDATA%\MSXScope\current\MSXScope.exe" --update-apply
```

`MSXAUDIO_UPDATE_URL` also makes a self-hosted or mirrored feed possible in production.

## winget

**First submission (once).** The manifest has to exist in `microsoft/winget-pkgs` before the automation
can update it. From any machine with Windows:

```powershell
winget install Microsoft.WingetCreate
wingetcreate.exe new https://github.com/wagenheimer/MsxAudio/releases/download/v1.4.0/MSXScope-win-Setup.exe
# answers: identifier Wagenheimer.MSXScope, name MSXScope, publisher Wagenheimer, license MIT,
#          installer type exe, silent switch --silent, scope user
wingetcreate.exe submit
```

Then enable the automation so every release updates the manifest:

1. Fork `microsoft/winget-pkgs` and create a **classic** personal access token with the `public_repo`
   scope (fine-grained tokens are not supported by the action).
2. Store it as the repository secret `WINGET_TOKEN`.
3. Add the repository variable `WINGET_ENABLED=true`.

The `winget` job then opens (or refreshes) the version PR for every tag. After the first PR is merged,
`winget install Wagenheimer.MSXScope` and `winget upgrade Wagenheimer.MSXScope` work.

Notes:
- The installer must stay named `MSXScope-win-Setup.exe` — that is the `installers-regex` in the workflow.
- The Velopack installer writes a per-user Add/Remove Programs entry and supports `--silent`, which is
  what winget needs for unattended installs and for its validation pipeline.

## itch.io

1. Create the project at [itch.io](https://itch.io/game/new) — *Kind of project:* **Downloadable**,
   *Pricing:* **No payments** (or "pay what you want"), platforms: Windows.
2. Generate an API key at <https://itch.io/user/settings/api-keys> and store it as the repository secret
   `BUTLER_API_KEY`.
3. Add the repository variable `ITCH_TARGET` as `user/game` (for example `wagenheimer/msxscope`, the slug
   from the project URL).
4. Tag a release. The `itch` job pushes `MSXScope-win-Setup.exe` to the channel `windows`.

Pushing by hand is the same command:

```bash
butler push dist/MSXScope-win-Setup.exe wagenheimer/msxscope:windows --userversion 1.4.0
```

The page text can be copied from the README; the screenshot and GIF in `docs/media/` are ready to use.
Users who install from itch.io still get automatic updates (the feed is the GitHub release), which is why
the installer — not the zip — is the channel to publish.

## Later: Microsoft Store, Flathub, arm64

- **Microsoft Store** needs an MSIX package signed through Partner Center (individual account, one-time
  fee) and a submission/review. The installer above stays the direct channel; the Store build would be a
  separate `--appx` artifact.
- **Flathub** needs a Flatpak manifest that builds the app from source with the .NET SDK extension, plus
  their review. A Velopack AppImage is not accepted there.
- **Windows/macOS/Linux arm64 in the feed**: add matrix entries to the `installer` job
  (`win-arm64`, `linux-arm64`) — Velopack keeps one feed file per channel and picks the right package per
  architecture.
