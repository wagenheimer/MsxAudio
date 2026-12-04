# Changelog

All notable changes to this package are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project uses
[Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.3.2] - 2026-12-04

### Fixed
- `Wagenheimer.MsxAudio.MonoGame` now ships the README, so its nuget.org page is no longer empty.

## [1.3.1] - 2026-12-04

### Added
- The two libraries are published to nuget.org as `Wagenheimer.MsxAudio` and `Wagenheimer.MsxAudio.MonoGame`,
  from each release tag through trusted publishing.
- The King's Valley I profile now carries `gameId`, `variant`, `profileId` and `profileVersion`, so its
  extractions land in the canonical `MSXMusic/kings-valley-1/...` folder like King's Valley II.

### Changed
- README in Portuguese, contributing guide and issue forms; the README links the MsxGraphics sister library.

## [1.3.0] - 2026-11-26

### Added
- More King's Valley II cartridge identities: original GoodMSX, JoySNES, Ulver, alternate MSX2 and the
  official Edit Contest, alongside the revisions already verified.
- Separate ASCII8 / external SCC slot-2 profiles that use each cartridge's own ROM-to-RAM sound helpers,
  without borrowing another cartridge's driver.
- `FindAllByGameVariant`, for tools that need every hardware recipe of an edition. Default lookup and
  exact-ROM lookup remain available and return fresh profile instances.

### Changed
- Package reuse can require an exact expected ROM SHA-1, so a cached package from an alias revision is not
  reused for a different input.
- Library package versions moved to 1.3.0; MSXScope builds take their version from the release tag.

## [1.2.0] - 2026-11-25

### Fixed
- Game streaming now plays song introductions from sample zero before repeating the declared loop.
  Restarting a stage theme also restarts its introduction; saved packages do not need re-extraction.

### Added
- Version-separated shared package paths (`MsxAudioPaths.PackagePath`) and manifest-only discovery
  (`AudioCatalog`) with diagnostics for unreadable packages.
- Optional game/variant, ROM hash and extraction-profile provenance in `.msxaudio` manifests.
- Recursive MSXScope startup discovery, debounced package monitoring and All/Music/SFX filtering (F5).
- Temporary-directory regression coverage for identity, legacy compatibility, variant isolation and
  stable playlist ordering.
- **MSXMusic, the shared folder** (`MsxAudioPaths`): every extraction and export goes to one folder that
  MSXScope and the games share — `~/Music/MSXMusic` on Windows, Linux and macOS — with one subfolder per
  game (`MsxAudioPaths.ForGame`). The root can be moved without recompiling: `MSXAUDIO_HOME`, or
  `musicRoot` in `msxaudio.json` (next to the executable or in the per-user settings folder).
- MSXScope **opens `MSXMusic` by default** when it is started without a file or folder (it used to open
  whatever folder the shortcut was launched from), creates it on demand, and the extraction/export
  dialogs default to it.

### Changed
- Wider MSXScope library with clickable counted ALL/MUSIC/SFX segments, separate folding controls,
  protected cartridge badges, aligned durations and empty-filter recovery. Analyzer bounds now share
  named layout constants; the smaller-window layout preserves the full transport and all three views.
- Package file saves now publish through a unique temporary file; readers never need to observe a
  partially written ZIP. Profile extractions can use canonical variant destinations and reject
  mismatched known ROM hashes.
- Player project moved to `tools/MSXScope/MSXScope.csproj`, namespace `Wagenheimer.MsxAudio.Scope`;
  executable and release archive names remain MSXScope. Game library package names are unchanged.
- Playing a track no longer narrows the library scan to that package's directory. New library
  discoveries preserve the playing selection and stream. Legacy packages display `[UNKNOWN]`.
- MSXScope window title is ASCII (`MSXScope v1.1.0 - ...`): the em dash rendered as a diamond glyph in
  some Windows title-bar themes.
- Extraction output moved from `<rom folder>/extracted_audio/<rom name>` to `<MSXMusic>/<rom name>`;
  the export dialog defaults to `<MSXMusic>/export`.

## [1.1.0] - 2026-11-12

### Added (auto mix, export, transport)
- **Auto mix profile** (`auto`): the register writes are analysed to find what each channel does (tune,
  bass, arpeggio, pad, drums); each role gets its own level, pan, low cut, tone, saturation, echo and
  reverb send, then a bus compressor and a soft limiter. Works in the live player and in
  `MsxSoundRenderer`; the player shows the role on every channel strip (`AutoMixAnalyzer`,
  `AutoMixProcessor`).
- **Export** (player: `E` or the EXPORT AUDIO chip): the current song or every song in the list as
  **WAV**, **MP3** (LAME, 128-320 kbps, ID3 title) and/or **MIDI** (the notes, one track per voice and a
  drum track, loop markers). WAV and MP3 repeat the loop N times and fade out
  (`AudioExporter`, `MidiExporter`, `VgmTranscriber`).
- **Better MIDI**: the tempo is detected (BPM from where the melody, bass and drums start) and the
  notes are snapped to a 16th-note grid; arpeggios become the held chord instead of hundreds of 20 ms
  notes; vibrato and slides are pitch bend (range 2 semitones, set by RPN); the chip volume is MIDI
  expression (CC11); retriggers within 40 ms are one note and glitches under 40 ms are dropped. A
  pitch written as two bytes at the same instant is read once, so no phantom notes. Options in the
  export dialog.
- **Remaster polish**: the auto mix now sets its echo from the song's own tempo (a dotted eighth on the
  left, a quarter on the right; fixed 190/255 ms when no steady tempo is found), widens the stereo
  image (mid/side) and the live player applies the profile's low cut, high cut and reverb (it used to
  apply only the panning). Exports can be normalised to **-14 LUFS** (BS.1770 K-weighting with
  gating; the peak stays under -1 dBFS) so a whole playlist plays at one level (`LoudnessMeter`,
  `LoudnessNormalizer`).
- **Transport**: drawn icons, a real stop, previous restarts the song after 3 s, and an AT END choice
  (LOOP / NEXT / STOP).

### Added (export assistant, track list, scan)
- **Export assistant** (F3): 1 ROM, 2 METHOD, 3 EXTRACT. A test run of the cartridge reports which
  chips it uses and recommends openMSX (FM / MSX-AUDIO / SCC+) or the built-in extractor.
- **openMSX support**: `OpenMsxLocator`, `OpenMsxInstaller` (portable build from the project's GitHub
  releases, size + SHA-256 checked, per-user folder, never bundled) and `OpenMsxCapture` (records
  every chip the machine has). Capture and profile modes run on openMSX.
- **Track list**: a keyboard cursor (arrows with repeat, page, home/end, Enter plays, `T` play-on-move),
  different drawing for the playing row, the cursor and the mouse row, and `.msxaudio` packs shown as
  a group (colour stripe, `PACK` tag, "N SONGS IN M PACKS").
- **Open Folder dialog**: OPEN FOLDER button, recent folders with their full path.
- **Scan**: the game's own calls to the sound routine are ignored while scanning (its title music no
  longer replaces or mixes with the id), one fresh machine per id in parallel, each sound cut where it
  ends, ids 1-255, a filter for sparse never-ending tones read past the id table.

### Fixed
- **ROMs between 32 and 64 KB were always taken for linear**: the SCC release of Knightmare (56 KB, seven
  8 KB banks) writes to the bank registers on startup and runs from the new bank, so as a linear ROM it
  looped forever on its header and recorded nothing. Those sizes are now voted on like the bigger ones
  (stay linear only if no bank register is ever written).
- **Scans that took minutes**: the main program now gets one frame of Z80 time (about 60,000 T-states)
  instead of 200,000 instructions, 13 times what the hardware can run, so a game that spins waiting for
  the next frame no longer burns the whole budget; a repeated empty VDP status poll also ends the
  slice like a HALT. A capture of 40 s of Knightmare went from minutes to 4 s. The scan also gives up
  after 48 ids without a single sound, instead of testing all 255.
- Opening the export assistant could stop the music: reading the ROM (unpacking the zip, hashing it,
  looking it up in the openMSX database) ran on the window thread, the audio device ran dry, and a
  source that ran dry stayed stopped. The ROM is now read on a worker thread and the player starts a
  dried-out source again by itself.
- Clicking a song of a `.msxaudio` pack highlighted the pack's first song.
- The scan searched Konami (4)'s fixed `0x4000` window in every bank and could pick a routine that
  cannot be called (Penguin Adventure found 6 "sounds"; it now finds 238 entries).
- **Konami (4) mapper** used the SCC cartridge's bank registers, so it never switched banks. It now
  uses `0x6000`/`0x8000`/`0xA000` with bank 0 fixed. This is what left Penguin Adventure silent.
- **SCC window** was always visible: reading `0x9800` returned `0xFF` even when that bank held ROM
  data. It now answers only while bank register `0x9000` holds `0x3F`.
- **Keyboard** was read through port `0xA8` (the slot register). The row is now selected on `0xAA`.
- The sound scan truncated its candidates by address (not by relevance), assumed a linear ROM and
  only tried `A` as the id register.

### Added
- **In-process MSX machine**: primary slots with 64 KB of RAM, `ENASLT`/`RSLREG`/`WSLREG`/`RDSLT`/
  `WRSLT`/`CALSLT`, the PPI, PSG read-back, joystick port select, `GICINI`, `GTSTCK`, `GTTRIG`,
  `RDVDP`, the BIOS key state (`NEWKEY`, `TRGFLG`), `HALT` waiting for vblank, page-2 cartridges and
  `R-Type`; **T-state timestamps** on every captured write; **50 Hz (PAL)** support.
- **Mapper detection** like openMSX: SHA-1 lookup in `softwaredb.xml` (when found) and the
  `LD (nn),A` vote heuristic; `RomInfo`, `rom-info` command and a **DETECTED** line in the player.
- **Diagnosis**: a silent capture or scan now says why (missing header, unsupported MSX-MUSIC /
  MSX-AUDIO / SCC+ writes, BIOS services that are stubs).
- **Smarter scan**: candidates ranked by callers and searched in every ROM bank, the id passed in
  `A`/`HL`/`DE`/`BC`, probing by *distinct* sounds against the game idling, an ambiguity warning.
  King's Valley 1's `setMusic` is now found without a profile.
- Capture: **auto-press** (`--auto 1`), `--refresh 50|60`; profiles gain `refreshRate`,
  `idRegister` and `soundCallBank`. The dialog gets the matching 50/60 Hz and AUTO-PRESS chips.
- `extract-direct`: runs the cartridge's sound driver **in process** (minimal MSX1 machine with a
  Z80 core, Konami SCC mapper, 16 KB RAM, PSG/SCC capture and BIOS stubs for `RST 30h`, `WRTPSG`
  and `RDPSG`).
- `probe` CLI command: boots a ROM in the built-in machine and dumps the interrupt hook state.
- Tests for the built-in machine (mappers, slots, PPI, timing, detection, scan), VGM writer
  round-trip, WAV decoding, loudness end detection and library lookups.

## [1.0.0] - 2026-11-11

### Added
- **Chips**: faithful AY-3-8910 (emu2149 port) and Konami SCC (K051649) emulation.
- **VGM**: parser, writer and sample-accurate loop detection.
- **Mixing**: `AudioProfile` (original / stereo / remaster), FIR decimation, biquad filters and a
  short stereo reverb.
- **`MsxAudioEngine`**: streaming playback straight from the VGM (continuous chip loop) plus a PCM
  sample player with polyphony.
- **`MsxAudioLibrary`**: `.msxaudio` container (ZIP with manifest + VGMs) to save and ship
  extractions.
- **`OpenMsxRomExtractor`**: drives openMSX with a per-game JSON profile to capture a ROM's music
  and effects.
- **`Wagenheimer.MsxAudio.MonoGame`**: `MsxAudioPlayer` bridge over `DynamicSoundEffectInstance`.
- **CLI**: `import`, `extract`, `info`, `render`, `verify`, `unpack`.
- **Example profile**: `profiles/kingsvalley2.json` (Konami King's Valley II, 1988).
