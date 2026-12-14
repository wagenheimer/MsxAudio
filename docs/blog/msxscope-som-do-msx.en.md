---
title: "The MSX sound: Konami's SCC chip, the composers, and the player behind my remakes"
date: "2026-12-14"
description: "The AY-3-8910 and the Konami SCC explained from the inside: how the chips make that sound, who wrote the themes, why King's Valley I and II stayed with me, and how MSXScope became the base for my remakes."
tags: "MSX, Konami SCC, AY-3-8910, Chiptune, King's Valley, .NET, MonoGame"
image: "https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/visualizer.gif"
views: 0
---

Anyone who grew up with an MSX recognises the sound before the song: five voices that breathe, play chords, imitate brass and drums. It appeared in a Konami cartridge in 1986, on a chip called **SCC**, and it is the reason I spent the last few months writing an emulator, a player and three remakes. The player now also ships with an **installer that updates itself**: you install once and new versions arrive on their own.

---

## What the MSX had to play music with

Every MSX ships with an **AY-3-8910** (in practice Yamaha's YM2149). It is the same kind of chip as in the ZX Spectrum, the Amstrad CPC and the Atari ST:

| Feature | What it does |
| :--- | :--- |
| 3 tone channels | **Square wave** only. Each channel has a 12-bit frequency divider |
| 1 noise generator | 17-bit LFSR, 32 periods. Used for kick, snare and breath |
| 1 envelope generator | 8 shapes, its own period, applicable to any channel |
| Volume | 4 bits per channel (16 levels) or envelope-controlled |
| Clock | 1.7897725 MHz (half the VDP colour clock) |

A channel's frequency is `f = clock / (16 × TP)`. At 1.7897725 MHz, a divider of 254 gives A4 = 440 Hz.

Three squares and a hiss, with no memory for samples. Decades before streaming, the trick was to fake it: fast arpeggios instead of chords, oscillating volume instead of vibrato, filtered noise instead of drums.

```csharp
// A "chord" on three squares: each note lasts a few milliseconds and the ear sums them.
channelA.SetTonePeriod(PeriodFor(Note.A4));   // 440 Hz
channelB.SetTonePeriod(PeriodFor(Note.C5));   // 523 Hz
channelC.SetTonePeriod(PeriodFor(Note.E5));   // 659 Hz
```

Three voices cannot carry melody, counter-melody, bass and chord at once. Konami solved it by putting another chip inside the cartridge.

<div class="blog-callout info"><h4>The YM2149 volume table</h4>
  <p>The YM2149 has a volume table measured on the real chip, with 16 non-linear levels. Volume "8" is not half of "15", and that is why emulators with a linear table sound wrong.</p></div>

---

## The SCC: a chip designed by a sound designer

The **K051649**, named **SCC (Sound Creative Chip)**, was conceived by Konami sound designer **Kazuhiko "Piston" Uehara** and developed with **Toshiba**. It does not replace the PSG, it adds to it: a cartridge with an SCC has eight voices, three squares from the PSG and five new ones.

Instead of a square wave, the SCC uses a **wavetable**: each channel reads 32 eight-bit samples from RAM inside the chip and repeats the cycle. Frequency is how fast that table is walked:

```
f = 3.579545 MHz / (32 × (period + 1))
```

Replacing the 32 samples replaces the timbre. That is the difference between an oscillator and a synthesizer: you can draw a saw, a narrow pulse, a sine, a metallic tone, and each of the five channels can use a different shape at the same time.

| | AY-3-8910 (PSG) | K051649 (SCC) |
| :--- | :--- | :--- |
| Channels | 3 + noise | 5 |
| Waveform | Fixed square | 32-sample wavetable per channel |
| Volume | 4 bits + envelope | 4 bits per channel |
| Clock | 1.7897725 MHz | 3.579545 MHz |
| Noise / envelope | Yes | **No** |
| Extra | — | Test register with a *deform* bit that wraps the wave address |
| Output | Mono | Mono |

Without noise and envelope, SCC percussion is always the PSG, or a fast arpeggio. The chip has no filter, delay or reverb either: every effect in those soundtracks was made with **notes**.

The **SCC+ (K052539)** is the same audio section plus a memory bank in the cartridge. It allowed large games such as *Snatcher* and *Metal Gear 2* to have RAM and five good voices at once.

![King's Valley I in MSXScope's spectrum](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/gif-kv1-spectrum.gif)

<div class="blog-callout info"><h4>Where the chip lives</h4>
  <p>The PSG sits on two I/O ports (<code>0xA0</code>/<code>0xA1</code>). The SCC sits in <strong>cartridge memory</strong>, typically <code>0x9800</code>–<code>0x98FF</code>, with banks on the SCC+. Each cartridge chooses how to expose it, which is why extracting music requires running the game rather than reading fixed registers.</p></div>

---

## Why the SCC sounds so good

A square wave only has odd harmonics, and they decay slowly, which sounds harsh. A wavetable can have any harmonic ratio you want, including a strong fundamental with weak harmonics, which is how acoustic instruments sound. The composer draws the spectrum, not just the amplitude.

Five independent voices allow melody, counter-melody, bass, chord and arpeggio at the same time. On the PSG you had to choose. And because the table can be rewritten at any moment, you can change the wave mid-note, sweep the volume, simulate *vibrato* and *portamento*, and run a 50 Hz arpeggio that the ear hears as a sustained chord.

```csharp
// On the SCC the timbre is data: 32 bytes per channel. Here, a soft saw.
for (int i = 0; i < 32; i++)
    scc.WriteWave(channel: 0, index: i, value: (sbyte)(2.0 * i / 31.0 - 1.0) * 120);
```

Echo is the most interesting trick. With no delay in hardware, Konami's composers repeated the note a few ticks later on a free channel at lower volume, varying the delay to match the tempo. The echo in *Space Manbow* was built note by note.

---

## King's Valley: the two soundtracks that made me write all of this

MSXScope exists because I wanted to hear **King's Valley II** without an emulator window open, with all five SCC voices in place and with the option to export it. Once I could, I wanted the first one too.

### King's Valley (1985)

The first is pure MSX1: PSG, three channels, no SCC. The music is short and functional, the way 1985 games were, but the **jingles** stayed with a generation: picking up an item, the door opening, the mummy appearing, the end of a stage. Two or three seconds each, and impossible to forget.

In my remake the rule is to play exactly those registers. The game extracts the PSG timeline from the user's own cartridge and plays it with the same core as the player, no samples and no recreation. When the mummy appears, the original sound plays because it is the original sound.

### King's Valley II (1988)

The second is another category. MSX2, a cartridge with the SCC, and a soundtrack that uses the five voices like a band: arpeggios, flute, walking bass and a theme that never leaves. To me it is the best example of what the chip did differently, because it is not "chip music": it is music written for a chip that had timbre.

What I like most is that the loop is short. The main track loops in about eight seconds and still sounds complete. That only works because the SCC allows timbre and volume variation inside the repetition, so the second pass is not identical to the first.

![King's Valley II playing in MSXScope](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/gif-kv2-spectrum.gif)

![Library with the King's Valley packs](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/tracks-packs.png)

### Why both remakes

Recreating the first on MSX1 and the second on MSX2 is a way to study the two extremes of MSX audio: the PSG forcing the composer to choose, and the SCC giving room for everything. The player was born to inspect that material; the remakes were born because, after extracting all of it, the music asked to be played again.

<div class="blog-callout info"><h4>Where the name comes from</h4>
  <p>The name "King's Valley" comes from the game's pyramid, not from a real place. Konami released the first in 1985 and the second in 1988, and the second was one of the company's last MSX2 titles with the SCC.</p></div>

---

## Who wrote those soundtracks

The team was the **Konami Kukeiha Club**, Konami's sound department, and the credits show how many people worked on a single MSX cartridge:

- **Nemesis 2 / Gradius 2** (1987): **Kinuyo Yamashita**, **Motoaki Furukawa** and **Masahiro Ikariko**. Yamashita is the same composer behind *Castlevania*.
- **Space Manbow** (1989): **Tsuyoshi Sekito** and **Yuji Takenouchi**. Sekito joined Konami in 1986, worked on *Gradius 2* and had compositions rejected there; three years later he wrote *Space Manbow* with Takenouchi.
- **Snatcher** (1988) and **SD Snatcher** (1990): **Masahiro Ikariko**. The cartridge carried extra RAM and the SCC, and the game had a larger than usual sound team. The MSX2 version cost more than the PC-8801 one.
- **Metal Gear 2: Solid Snake** (1990): seven names in the credits, **Masahiro Ikariko**, **Mutsuhiko Izumi**, **Yuko Kurahashi**, **Tomoya Tomita**, **Kazuhiko Uehara**, **Yuji Takenouchi** and **Tsuyoshi Sekito**.
- **King's Valley II**, **Salamander**, **Quarth**, **Parodius**, **Hai no Majutsushi**: Kukeiha Club arrangements of arcade themes, all with the SCC.

The SCC also left Konami: Compile used it in *Aleste 2*, among others.

<div class="blog-callout info"><h4>Nemesis 2 is not Gradius</h4>
  <p>Despite the name, <em>Nemesis 2</em> (1987) is an original MSX game, not an arcade port. The Kukeiha Club composed for the chip instead of adapting an existing theme.</p></div>

---

## Other details from that era

- The SCC was marketed as "Sound Creative Chip" in Konami catalogues, and cartridges carrying it printed the name on the label. It was marketing, but it was true: the chip was the selling point.
- Before the SCC there was **MSX-Music** (YM2413, FM), optional and expensive, sold as a module. The SCC came inside the cartridge and worked on any MSX.
- The SCC has no noise generator. All percussion in an SCC soundtrack comes from the PSG or from arpeggios; in *Space Manbow* that forces both chips to work together all the time.
- Konami released the **SCC Memorial** CD in 1992 with the chip's soundtracks. Its liner notes remain one of the best sources about that era, including for people writing emulators.
- PSG register 7 is the mixer: each bit disables a tone or a noise channel. The chip powers up with 0, meaning tone **and** noise on all three channels. The BIOS always writes `0x38` before playing. My first demo songs forgot it, and the result was a broadband hiss under everything. The fix is in the commit `fix(scope): no more hiss in the demo songs`.
- Both chips output mono, and mixing happens inside the cartridge. Every stereo MSX recording was invented by whoever recorded it, including me.

---

## How MSX audio works in practice

A VGM file, the format MSXScope uses, is the log of those writes with timestamps:

```
0xA0 0x00 0xFE      ; PSG: register 0 = 0xFE
0xA0 0x01 0x00      ; PSG: register 1 = 0x00  (channel A period)
0xA0 0x08 0x0F      ; PSG: channel A volume = maximum
0x61 0x82 0x03      ; wait 0x0382 samples (20 ms)
```

Playing MSX music means emulating the chips cycle-accurately and letting the writes happen.

---

## How MSXScope was built

### Emulation validated against openMSX

The PSG uses the **emu2149** core, the same as VGMPlay, with the volume table measured on the chip. The SCC uses the **MAME/libvgm** core (k051649), with a 16-bit phase accumulator and counter reset on frequency writes. Both run 4 to 8 times oversampled and are decimated by an FIR filter, which is what avoids the *aliasing* of a bad emulator. Compared against openMSX recordings, the spectral shape correlation reaches **0.998**.

### Automatic mixing

The raw signal is mono and dry. MSXScope analyses the notes to find out what each channel is doing (melody, bass, arpeggio, pad, percussion), assigns level and *pan* to each role, applies *echo* at the song's tempo and a short *reverb*, then runs a compressor and a limiter. The output sits at **-14 LUFS**, the streaming standard.

![Mixing profiles](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/profiles.png)

There are four profiles: `original` (as the chip sounds), `stereo`, `remaster` and `auto`. `auto` picks per song; the rest are fixed, for fair comparisons.

### Export

WAV, MP3 (LAME) and **MIDI**. The player detects the tempo, converts frequencies to notes and writes a file that opens in a DAW. A 1986 soundtrack becomes working material.

![Export wizard](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/export-audio.png)

### Extraction straight from the cartridge

The reference path runs the game in **openMSX** and captures what it writes to the chips. The built-in path is more interesting: a **minimal MSX in C#** (Z80, VDP, PSG, mapper) executes the game's own sound driver and records each song. No sampling and no guessing: these are the cartridge's exact registers.

![Extraction assistant](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/export-1-rom.png)

Each extraction becomes a **`.msxaudio`** package: a ZIP with a manifest (game, version, variant, cartridge SHA-1), the VGMs, the sound effects and loop points.

---

## MSXScope from the inside

### Shared library

The `MSXMusic` folder (inside `Music`, in the user profile) is read by all my games and by the player. Packages are grouped by game and variant, with song and effect counts. You filter by ALL / MUSIC / SFX, fold and expand packs, rename tracks, delete an effect from a package (the file is rewritten) and drop a folder onto the window to open it.

Games that keep music elsewhere, such as King's Valley 1 in `%LOCALAPPDATA%\KingsValley1`, come in through the FOLDERS button (**F6**): the folder is scanned on every start, and the player keeps only the newest generation of each game so the list does not multiply.

### Views

Spectrum to see what the chip is delivering in real time, piano roll to see each channel's notes, and a playable piano that uses the song's own instruments. Click and hold, and the sound comes out with that channel's timbre.

![Piano roll](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/gif-kv1-roll.gif)

<p><strong>Video:</strong> 69 seconds in the player: King's Valley I and II, the demos, spectrum, piano roll and piano. Also on <a href="https://www.youtube.com/watch?v=zmDq3JBtpCM">YouTube</a>.</p>

<div class="video-responsive"><iframe src="https://www.youtube.com/embed/zmDq3JBtpCM" title="MSXScope - the MSX sound, Konami's SCC chip and a self-updating player" frameborder="0" allowfullscreen></iframe></div>

### Per-channel control

Channel strips with S (solo) and M (mute), shortcuts `1` to `8`, and `P`/`S` to turn off the whole PSG or SCC. It is how you discover that the "guitar" in King's Valley II is SCC channel 5 with a 32-byte table.

![Boogie on MSXScope's piano](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/gif-boogie-piano.gif)

### Playback

Loop, next, stop, **A-B loop** to study a passage, seek by clicking the song map, automatic next track and volume. The player remembers profile, view, volume and window size.

### Recording

A GIF through the embedded encoder (no external dependency) or an MP4 with audio through the system `ffmpeg`.

```bash
# record 30 s of MP4 with the song's audio
MSXScope "theme.vgm" --record theme.mp4 --seconds 30

# audio only, no window
MSXScope "theme.vgm" --audio-only theme.wav --profile remaster
```

### Installer with automatic updates

On Windows, MSXScope now ships with a real installer: `MSXScope-win-Setup.exe`, per user, no administrator prompt, with a Start menu shortcut and an entry in Settings › Apps. It is not a renamed zip: it uses Velopack and downloads **only the difference** between the installed and the new version. The 1.4.0 to 1.4.1 update, for example, arrived as **120 KB** instead of the full 50 MB, in the background, while the music keeps playing. The **U** key installs and restarts.

| Channel | File | Updates |
| :--- | :--- | :--- |
| Windows | `MSXScope-win-Setup.exe` (~50 MB, self-contained) | automatic, delta |
| Linux | `MSXScope.AppImage` (~43 MB) | automatic, delta |
| macOS | portable `.tar.gz` | manual (binary not signed yet) |

It is also on winget (`winget install Wagenheimer.MSXScope`, then `winget upgrade`) and on itch.io. Anyone on an older version does not need to download anything: the player itself offers and installs the update.

<div class="blog-callout success"><h4>No .NET needed</h4>
  <p>The installer brings the runtime. It is ~50 MB, runs on Windows x64, and since 1.4.1 there are also Linux (AppImage) and macOS (Intel and Apple silicon) builds.</p></div>

<div class="blog-callout success"><h4>Five songs to start</h4>
  <p>On first launch the player installs into <code>MSXMusic/MSXScope Demo</code> three originals written for the PSG and SCC and two public-domain arrangements (<em>Ode to Joy</em> and <em>Greensleeves</em>), all CC0. You do not need a cartridge to hear the first sound.</p></div>

---

## The technology became the base for my remakes

![Extracting a cartridge soundtrack](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/export-3-running.png)

| Project | How it uses MsxAudio |
| :--- | :--- |
| **King's Valley I — Remake** | References the library as a pinned submodule; extracts the PSG timeline from the user's cartridge and plays it with the player's own core |
| **King's Valley II — Remake (open source)** | Uses `MsxAudioEngine`/`MsxAudioPlayer` for music and effects, with 32 ms buffers |
| **Antarctic Adventure — Remake** | A headless MSX1 machine captures PSG writes; the player's renderer produces the audio and publishes the package to the shared library |
| **Penguin Adventure — Remake** | Same family, same native audio pipeline |

In all of them the audio is the cartridge's, not a recreation. What changes is the presentation. And since the player and the games share the same folder, what the game extracts shows up in the player, and the other way round.

<div class="blog-callout info"><h4>Licensing</h4>
  <p>No ROM or extracted music is distributed. You use your own cartridge; the software only reads it.</p></div>

---

## Where to listen

- **Windows:** installer with automatic updates (`winget install Wagenheimer.MSXScope`)
- **Linux:** self-updating AppImage
- **macOS:** portable, not code-signed yet
- **itch.io:** [wagenheimer.itch.io/msxscope](https://wagenheimer.itch.io/msxscope)
- **Source:** [github.com/wagenheimer/MsxAudio](https://github.com/wagenheimer/MsxAudio) (MIT)

If you still have an MSX around, the cartridge still plays that music. Now you can also hear it as WAV, as MIDI, in the piano roll, and in the remakes.
