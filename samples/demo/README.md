# Demo songs

The five VGMs in this folder ship inside MSXScope. They are generated, not recorded: each one is a
score transcribed by hand into `tools/DemoSongs`, which writes the PSG (AY-3-8910) and Konami SCC
register writes to a VGM file — the same format openMSX would log for a cartridge.

```bash
dotnet run --project tools/DemoSongs -- samples/demo
```

| File | Chips | Notes |
| :--- | :--- | :--- |
| `01 - Scope Dreams.vgm` | PSG | original, 122 BPM, A minor: lead, walking bass, sixteenth arpeggios |
| `02 - Sunrise Over SCC.vgm` | SCC | original, 108 BPM, F major: organ lead, octave echo, saw bass, broken-chord pad |
| `03 - Cartridge Boogie.vgm` | PSG + SCC | original, 148 BPM: shuffle bass and noise drums on the PSG, square lead and harmony on the SCC |
| `04 - Ode to Joy.vgm` | SCC | Beethoven (1824, public domain), music-box arrangement: plucked melody, third below, bass and arpeggio |
| `05 - Greensleeves.vgm` | SCC | traditional English (public domain), 6/8, plucked harp under the melody |

At runtime the files are copied to `<MSXMusic>/MSXScope Demo` on first launch (and when a new release
ships a different set). The rest of the folder is never touched.

Two details in the renderer are what keep these listenable: the PSG mixer is initialised explicitly
(register 7 = `0x38`; the chip's power-on value leaves the noise generator on, which hisses under
everything), and every note has a short attack/release plus an optional pluck decay instead of switching
the square wave on and off.

License: **CC0 1.0** — see [LICENSE.txt](LICENSE.txt).
