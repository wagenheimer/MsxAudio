namespace Wagenheimer.MsxAudio.DemoSongs;

/// <summary>
/// The songs that ship with MSXScope. The originals are written for this player; the traditional
/// pieces are in the public domain and are arranged here note by note (see <c>samples/demo/LICENSE</c>).
/// </summary>
internal static class Songs
{
    // Scales as semitone offsets from the tonic, plus the tonic pitch class (C = 0).
    private static readonly int[] DMajor = { 0, 2, 4, 5, 7, 9, 11 };
    private const int DTonic = 2;
    private static readonly int[] EBlues = { 0, 3, 5, 6, 7, 10 };
    private const int ETonic = 4;

    public static IEnumerable<Score> All()
    {
        yield return ScopeDreams();
        yield return SccSunrise();
        yield return CartridgeBoogie();
        yield return OdeToJoy();
        yield return Greensleeves();
    }

    // ------------------------------------------------------------------------------------------
    // 01 - Scope Dreams: the PSG at its best. Three tone channels: lead, walking bass and a
    // sixteenth-note arpeggio that carries the harmony (the classic Amiga-era MSX sound).
    // ------------------------------------------------------------------------------------------
    private static Score ScopeDreams()
    {
        var score = new Score { Name = "01 - Scope Dreams", Bpm = 122, TailBeats = 6 };

        Part lead = score.New(Chip.Psg, 0, volume: 13, pluck: 0.3);
        Part bass = score.New(Chip.Psg, 1, volume: 14, pluck: 0.25);
        Part arp = score.New(Chip.Psg, 2, volume: 6, pluck: 0.55);

        // Am | F | C | G, twice.
        int[][] roots = { new[] { 45 }, new[] { 41 }, new[] { 48 }, new[] { 43 } };
        int[][] chords =
        {
            new[] { 57, 60, 64 },   // Am
            new[] { 53, 57, 60 },   // F
            new[] { 48, 52, 55 },   // C
            new[] { 55, 59, 62 },   // G
        };

        for (int bar = 0; bar < 16; bar++)
        {
            int chord = bar % 4;
            BassBar(bass, bar * 4, roots[chord][0]);
            Arpeggio(arp, bar * 4, chords[chord], stepSixteenths: 1);
        }

        lead.Line(0, "E5:2 A5:2 G5:2 E5:2 C5:4 D5:4");
        lead.Line(4, "E5:6 C5:2 A4:8");
        lead.Line(8, "F5:2 A5:2 C6:2 A5:2 F5:4 E5:4");
        lead.Line(12, "D5:8 R:4 C5:4");
        lead.Line(16, "E5:2 G5:2 C6:2 G5:2 E5:4 D5:4");
        lead.Line(20, "C5:6 E5:2 G5:8");
        lead.Line(24, "D5:2 G5:2 B5:2 G5:2 D5:4 E5:4");
        lead.Line(28, "D5:8 R:8");

        lead.Line(32, "A5:2 B5:2 C6:2 B5:2 A5:4 E5:4");
        lead.Line(36, "A5:6 G5:2 E5:8");
        lead.Line(40, "F5:2 E5:2 D5:2 C5:2 A4:4 C5:4");
        lead.Line(44, "D5:6 E5:2 F5:8");
        lead.Line(48, "G5:2 F5:2 E5:2 D5:2 B4:4 D5:4");
        lead.Line(52, "E5:4 D5:4 B4:8");
        lead.Line(56, "A4:2 C5:2 E5:2 A5:2 G5:4 E5:4");
        lead.Line(60, "A5:12 R:4");

        return score;
    }

    // ------------------------------------------------------------------------------------------
    // 02 - Sunrise Over SCC: five wavetable channels. A delayed octave echo, a saw bass, a
    // broken-chord pad and the lead, all on the Konami SCC.
    // ------------------------------------------------------------------------------------------
    private static Score SccSunrise()
    {
        var score = new Score { Name = "02 - Sunrise Over SCC", Bpm = 108, TailBeats = 6 };

        Part lead = score.New(Chip.Scc, 0, volume: 14, wave: Waves.Organ());
        Part echo = score.New(Chip.Scc, 1, volume: 6, wave: Waves.Sine(0.35));
        Part bass = score.New(Chip.Scc, 2, volume: 13, wave: Waves.Saw());
        Part pad = score.New(Chip.Scc, 3, volume: 7, wave: Waves.Square(0.25));

        int[] roots = { 41, 50, 46, 48 };                       // F  Dm Bb C
        int[][] chords =
        {
            new[] { 53, 57, 60 },   // F
            new[] { 50, 53, 57 },   // Dm
            new[] { 50, 53, 58 },   // Bb
            new[] { 48, 52, 55 },   // C
        };

        for (int bar = 0; bar < 16; bar++)
        {
            int chord = bar % 4;
            SccBassBar(bass, bar * 4, roots[chord]);
            Arpeggio(pad, bar * 4, chords[chord], stepSixteenths: 2, octaves: 2);
        }

        lead.Line(0, "A4:2 C5:2 F5:4 E5:2 D5:2 C5:4");
        lead.Line(4, "C5:6 A4:2 F4:8");
        lead.Line(8, "D5:2 F5:2 A5:4 G5:2 F5:2 E5:4");
        lead.Line(12, "F5:6 D5:2 A4:8");
        lead.Line(16, "Bb4:2 D5:2 F5:4 E5:2 D5:2 C5:4");
        lead.Line(20, "D5:8 C5:4 Bb4:4");
        lead.Line(24, "C5:2 E5:2 G5:4 F5:2 E5:2 D5:4");
        lead.Line(28, "E5:8 R:8");

        lead.Line(32, "F5:2 G5:2 A5:4 G5:2 F5:2 E5:4");
        lead.Line(36, "F5:6 C5:2 A4:8");
        lead.Line(40, "A5:2 G5:2 F5:2 E5:2 D5:4 F5:4");
        lead.Line(44, "A5:8 G5:4 F5:4");
        lead.Line(48, "Bb5:4 A5:4 G5:4 F5:4");
        lead.Line(52, "G5:4 E5:4 C5:8");
        lead.Line(56, "F5:2 A5:2 C6:4 A5:2 F5:2 C5:4");
        lead.Line(60, "F5:12 R:4");

        // The echo trails the lead by a sixteenth, an octave up and much quieter: instant "sunrise".
        foreach (Note note in lead.Notes)
            echo.Add(note.Beat + 0.25, note.Beats * 0.6, note.Midi + 12,
                Math.Max(2, note.Volume - 8));

        return score;
    }

    // ------------------------------------------------------------------------------------------
    // 03 - Cartridge Boogie: a shuffle in E. The PSG keeps the rhythm (bass on channel A, drums on
    // the noise channel) while the SCC plays the lead and its harmony.
    // ------------------------------------------------------------------------------------------
    private static Score CartridgeBoogie()
    {
        var score = new Score { Name = "03 - Cartridge Boogie", Bpm = 148, TailBeats = 4 };

        Part bass = score.New(Chip.Psg, 0, volume: 13, pluck: 0.25);
        Part drums = score.New(Chip.Psg, 2, noise: true);
        Part lead = score.New(Chip.Scc, 0, volume: 14, wave: Waves.Square(0.35), pluck: 0.3);
        Part harmony = score.New(Chip.Scc, 1, volume: 8, wave: Waves.Saw(), pluck: 0.4);

        // Twelve-bar blues in E, played twice.
        int[] roots = { 40, 40, 40, 40, 45, 45, 40, 40, 47, 45, 40, 47 };
        for (int round = 0; round < 2; round++)
        {
            for (int bar = 0; bar < 12; bar++)
            {
                double start = (round * 12 + bar) * 4;
                ShuffleBass(bass, start, roots[bar]);
                ShuffleDrums(drums, start, fill: bar % 4 == 3);
            }
        }

        // Two twelve-bar choruses of lead: a call, an answer, then the same idea an octave apart.
        string[] chorus =
        {
            "R:2 E5:2 G5:2 A5:2 B5:4 A5:2 G5:2",     // E7
            "E5:4 R:2 D5:2 B4:8",
            "E5:2 G5:2 A5:2 B5:2 D6:4 B5:4",
            "A5:8 R:8",
            "C6:2 B5:2 A5:2 G5:2 E5:4 G5:4",          // A7
            "A5:4 G5:2 E5:2 D5:8",
            "E5:2 G5:2 A5:2 B5:2 D6:4 B5:4",          // E7
            "E5:8 R:8",
            "D6:2 B5:2 G5:2 E5:2 D5:4 E5:4",          // B7
            "C6:2 A5:2 G5:2 E5:2 A5:4 C6:4",          // A7
            "B5:2 A5:2 G5:2 E5:2 D5:4 B4:4",          // E7
            "E5:6 R:2 B4:2 D5:2 E5:4",                // B7 turnaround
        };

        for (int round = 0; round < 2; round++)
        {
            int octave = round == 1 ? 12 : 0;
            for (int bar = 0; bar < 12; bar++)
            {
                var line = new Part { Chip = Chip.Scc, Channel = 0, Volume = 14 };
                line.Line(0, chorus[bar]);
                foreach (Note note in line.Notes)
                    lead.Add((round * 12 + bar) * 4 + note.Beat, note.Beats, note.Midi + octave, note.Volume);
            }
        }

        // Harmony: a third below in the blues scale, which turns the pentatonic line into blues organ.
        Harmonize(lead, harmony, EBlues, ETonic, degreesDown: 2, volumeCap: 9);

        return score;
    }

    // ------------------------------------------------------------------------------------------
    // 04 - Ode to Joy (Beethoven, 1824 — public domain): a music-box reading on the SCC. The plucked
    // envelope plus a soft wavetable is as close to a piano as the MSX gets.
    // ------------------------------------------------------------------------------------------
    private static Score OdeToJoy()
    {
        var score = new Score { Name = "04 - Ode to Joy", Bpm = 96, TailBeats = 4 };

        Part melody = score.New(Chip.Scc, 0, volume: 14, wave: Waves.Sine(0.22), pluck: 0.45);
        Part harmony = score.New(Chip.Scc, 1, volume: 9, wave: Waves.Sine(0.38), pluck: 0.5);
        Part bass = score.New(Chip.Scc, 2, volume: 10, wave: Waves.Triangle(), pluck: 0.3);
        Part arp = score.New(Chip.Scc, 3, volume: 5, wave: Waves.Sine(0.12), pluck: 0.7);

        // The theme, in D major: two phrases, the contrasting one, then the first again.
        string[] phrases =
        {
            "F#4:4 F#4:4 G4:4 A4:4 A4:4 G4:4 F#4:4 E4:4",
            "D4:4 D4:4 E4:4 F#4:4 F#4:6 E4:2 E4:8",
            "F#4:4 F#4:4 G4:4 A4:4 A4:4 G4:4 F#4:4 E4:4",
            "D4:4 D4:4 E4:4 F#4:4 E4:6 D4:2 D4:8",
            "E4:4 E4:4 F#4:4 G4:4 G4:4 F#4:4 E4:4 D4:4",
            "D4:4 D4:4 E4:4 F#4:4 E4:6 D4:2 D4:8",
            "F#4:4 F#4:4 G4:4 A4:4 A4:4 G4:4 F#4:4 E4:4",
            "D4:4 D4:4 E4:4 F#4:4 E4:6 D4:2 D4:8",
        };

        double beat = 0;
        foreach (string phrase in phrases)
        {
            melody.Line(beat, phrase);
            beat += 8;      // each phrase is two 4/4 bars
        }

        Harmonize(melody, harmony, DMajor, DTonic, degreesDown: 2, volumeCap: 9);

        // Two bars per phrase, each on its own harmony: D, D, G, D / G, D, D, A.
        int[] bassRoots = { 38, 38, 43, 38, 43, 38, 38, 45 };
        int[][] chords =
        {
            new[] { 62, 66, 69 },   // D
            new[] { 62, 66, 69 },
            new[] { 59, 62, 67 },   // G
            new[] { 62, 66, 69 },
            new[] { 59, 62, 67 },   // G
            new[] { 62, 66, 69 },   // D
            new[] { 62, 66, 69 },   // D
            new[] { 61, 64, 69 },   // A
        };

        for (int i = 0; i < bassRoots.Length; i++)
        {
            for (int bar = 0; bar < 2; bar++)
            {
                double start = i * 8 + bar * 4;
                bass.Add(start, 1.9, bassRoots[i]);
                bass.Add(start + 2, 1.9, bassRoots[i] + 7);
                Arpeggio(arp, start, chords[i], stepSixteenths: 2, octaves: 2);
            }
        }

        return score;
    }

    // ------------------------------------------------------------------------------------------
    // 05 - Greensleeves (traditional English, 16th century — public domain): in 6/8, a plucked harp
    // under the melody, all on the SCC.
    // ------------------------------------------------------------------------------------------
    private static Score Greensleeves()
    {
        var score = new Score { Name = "05 - Greensleeves", Bpm = 126, TailBeats = 6 };

        Part melody = score.New(Chip.Scc, 0, volume: 14, wave: Waves.Sine(0.15), pluck: 0.4);
        Part harp = score.New(Chip.Scc, 1, volume: 7, wave: Waves.Sine(0.3), pluck: 0.75);
        Part bass = score.New(Chip.Scc, 2, volume: 9, wave: Waves.Triangle(), pluck: 0.25);

        // Eight bars of 6/8 (three quarter-note beats each) with a one-eighth pickup.
        string[] verse =
        {
            "C5:2 D5:2 E5:2 F5:2 E5:1 R:1",      // "Alas, my love, you do me wrong"
            "D5:4 B4:1 G4:1",
            "C5:1 A4:1 A4:2 G#4:1 A4:1",
            "G#4:6",
            "C5:2 D5:2 E5:2 F5:2 E5:1 R:1",      // "For I have loved you well and long"
            "D5:4 B4:1 G4:1",
            "A4:1 B4:1 C5:1 A4:1 A4:1 G#4:1",
            "A4:6",
        };

        for (int i = 0; i < verse.Length; i++)
            melody.Line(3 + i * 3, verse[i]);

        melody.Add(2.5, 0.5, Pitch.Parse("A4"), 13);   // pickup into the first verse

        // The verse again, an octave up (the pickup comes along with it).
        foreach (Note note in melody.Notes.ToList())
            melody.Add(note.Beat + 24, note.Beats, note.Midi + 12, note.Volume);

        // Two passes of the harmony: Am / E / Am / E, a broken chord in the right hand and a long
        // root in the bass.
        int[] chords = { 57, 52, 57, 52 };
        for (int bar = 0; bar < 16; bar++)
        {
            double start = bar * 3;
            int root = chords[bar % 4];
            HarpBar(harp, start, root);
            bass.Add(start, 2.7, root - 12, 9);
        }

        return score;
    }

    // ------------------------------------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------------------------------------

    /// <summary>E blues scale, used to harmonise the boogie lead.</summary>
    private static int[] EBluesScale() => new[] { 4, 7, 9, 10, 11, 2 };  // E G A Bb B D

    /// <summary>A walking PSG/SCC bass for one bar: root, octave, fifth, octave.</summary>
    private static void BassBar(Part part, double barStart, int root)
    {
        part.Add(barStart, 0.9, root);
        part.Add(barStart + 1, 0.4, root);
        part.Add(barStart + 1.5, 0.4, root + 12);
        part.Add(barStart + 2, 0.9, root + 7);
        part.Add(barStart + 3, 0.4, root + 12);
        part.Add(barStart + 3.5, 0.4, root + 7);
    }

    /// <summary>Bass for the SCC: longer, smoother notes (the saw wave needs the space).</summary>
    private static void SccBassBar(Part part, double barStart, int root)
    {
        part.Add(barStart, 1.8, root);
        part.Add(barStart + 2, 0.9, root + 7);
        part.Add(barStart + 3, 0.9, root + 12);
    }

    /// <summary>Shuffled eighth-note bass for the boogie (root, fifth, sixth, fifth).</summary>
    private static void ShuffleBass(Part part, double barStart, int root)
    {
        double[] offsets = { 0, 0.5, 1, 1.5, 2, 2.5, 3, 3.5 };
        int[] steps = { 0, 0, 7, 9, 0, 0, 7, 12 };
        for (int i = 0; i < offsets.Length; i++)
            part.Add(barStart + offsets[i], 0.4, root + steps[i], i % 2 == 0 ? 13 : 9);
    }

    /// <summary>Kick, snare and hats on the PSG noise channel.</summary>
    private static void ShuffleDrums(Part part, double barStart, bool fill)
    {
        const int Kick = 26, Snare = 9, Hat = 3;

        part.Add(barStart, 0.35, Kick, 15);
        part.Add(barStart + 0.5, 0.15, Hat, 6);
        part.Add(barStart + 1, 0.25, Snare, 13);
        part.Add(barStart + 1.5, 0.15, Hat, 6);
        part.Add(barStart + 2, 0.35, Kick, 15);
        part.Add(barStart + 2.5, 0.15, Hat, 6);
        part.Add(barStart + 3, 0.25, Snare, 13);

        if (fill)
        {
            part.Add(barStart + 3.25, 0.15, Snare, 10);
            part.Add(barStart + 3.5, 0.15, Snare, 12);
            part.Add(barStart + 3.75, 0.2, Snare, 14);
        }
        else
        {
            part.Add(barStart + 3.5, 0.15, Hat, 6);
        }
    }

    /// <summary>Sixteenth-note (or eighth-note) broken chord, two octaves.</summary>
    private static void Arpeggio(Part part, double barStart, int[] tones, double stepSixteenths, int octaves = 2)
    {
        double step = stepSixteenths / 4.0;
        int index = 0;
        for (double beat = barStart; beat < barStart + 4 - 1e-9; beat += step)
        {
            int tone = tones[index % tones.Length] + 12 * ((index / tones.Length) % octaves);
            part.Add(beat, step * 0.9, tone);
            index++;
        }
    }

    /// <summary>Broken-chord harp in 6/8 (two triads per bar, up and down).</summary>
    private static void HarpBar(Part part, double barStart, int root)
    {
        int[] shape = { 0, 12, 19, 24, 19, 12 };
        for (int i = 0; i < shape.Length; i++)
            part.Add(barStart + i, 0.9, root - 12 + shape[i], i == 0 ? 9 : 7);
    }

    /// <summary>
    /// Copies <paramref name="source"/> into <paramref name="target"/> as a diatonic interval below
    /// (<paramref name="degreesDown"/> scale steps), keeping the rhythm.
    /// </summary>
    private static void Harmonize(Part source, Part target, int[] scale, int tonic, int degreesDown, int volumeCap)
    {
        foreach (Note note in source.Notes)
        {
            int harmony = StepDown(note.Midi, scale, tonic, degreesDown);
            target.Add(note.Beat, note.Beats, harmony, Math.Min(volumeCap, note.Volume));
        }
    }

    /// <summary>
    /// Moves a note down by scale degrees inside the key. Notes outside the scale fall back to a
    /// minor third, which keeps the harmony consonant.
    /// </summary>
    private static int StepDown(int midi, int[] scale, int tonic, int degrees)
    {
        int relative = ((midi - tonic) % 12 + 12) % 12;
        int index = Array.IndexOf(scale, relative);
        if (index < 0)
            return midi - 3;

        int target = index - degrees;
        int shift = 0;
        while (target < 0)
        {
            target += scale.Length;
            shift -= 12;
        }

        return midi + (scale[target % scale.Length] - scale[index]) + shift;
    }
}
