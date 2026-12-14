# itch.io listing (copy and paste)

The project page has to be created once at <https://itch.io/game/new> (the API cannot create pages).
These are the fields, ready to paste. All the media lives in `docs/media/`.

## Fields

| Field | Value |
| :--- | :--- |
| Title | `MSXScope` |
| Project URL | `msxscope` (so the page is `wagenheimer.itch.io/msxscope`) |
| Classification | **Game** → *Kind of project:* **Downloadable** |
| Pricing | **No payments** (or "pay what you want" with a $0 minimum) |
| Release status | Released |
| Platforms | **Windows** |
| Category | *Software* (or *Music*) |
| Tags | `msx`, `chiptune`, `retro`, `music`, `konami`, `vgm`, `tool`, `sound` |
| Cover image | `docs/media/icon.png` (scaled to 630×500) |
| Screenshots | `docs/media/visualizer.gif`, `docs/media/export-3-running.png`, `docs/media/export-1-rom.png` |

## Short description (tagline)

```
MSX music player and chip analyser: play VGM, extract the soundtrack straight from a cartridge, export WAV/MP3/MIDI. Free, open source, self-updating.
```

## Description (Markdown)

```markdown
**MSXScope** plays and dissects MSX music. It emulates the two chips of the MSX — the **AY-3-8910 PSG** and
the **Konami SCC** — and shows everything they do while the song plays: every channel live, the spectrum,
the piano roll and a piano you can play with the song's own instruments.

**Point it at a cartridge and it finds the music.** Drop a `.rom` (or the `.zip` you downloaded) on the
window: MSXScope recognises the game, runs its own sound driver and writes every song as a VGM, collected
into a single `.msxaudio` package. It can also drive openMSX when you want the reference path.

**Five songs are included**, so there is something to play the moment you open it: three originals written
for this player (PSG, SCC and both at once) and two public-domain arrangements (Ode to Joy and
Greensleeves).

### What you get

- **Auto mix** — the notes are analysed to find the tune, the bass, the arpeggios, the pads and the drums;
  each gets its own level, pan, tone, echo and reverb, then a compressor and a limiter.
- **Export** the current song or a whole list to **WAV**, **MP3** and **MIDI**, at a constant loudness.
- **Recording** of what you see to GIF or MP4.
- **Self-contained**: no .NET to install. The Windows installer is per-user (no administrator prompt) and
  **updates itself in the background**; the Linux build is a single AppImage that does the same.

### Windows install

1. Download `MSXScope-win-Setup.exe` and run it.
2. The player opens with the demo songs in `Music\MSXMusic\MSXScope Demo`.
3. New versions arrive on their own; press **U** to install one and restart.

Also on winget: `winget install Wagenheimer.MSXScope`.

MSXScope is open source (MIT): https://github.com/wagenheimer/MsxAudio
```

## Publishing the build with butler

The workflow does this on every tag once `BUTLER_API_KEY` and the `ITCH_TARGET` repository variable exist
(see [`PUBLISHING.md`](PUBLISHING.md)). By hand:

```bash
butler push MSXScope-win-Setup.exe wagenheimer/msxscope:windows --userversion 1.4.0
```
