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
| `04 - Ode to Joy.vgm` | PSG | Beethoven (1824, public domain), melody + diatonic third + bass |
| `05 - Greensleeves.vgm` | PSG | traditional English (public domain), 6/8, harp arpeggios under the melody |

At runtime the files are copied to `<MSXMusic>/MSXScope Demo` on first launch (and when a new release
adds tracks). Existing files are never overwritten, so renaming or deleting one is safe.

License: **CC0 1.0** — see [LICENSE.txt](LICENSE.txt).
