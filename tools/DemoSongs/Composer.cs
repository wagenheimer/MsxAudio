using System.Globalization;
using Wagenheimer.MsxAudio.Vgm;

namespace Wagenheimer.MsxAudio.DemoSongs;

/// <summary>Which chip a part is written for.</summary>
internal enum Chip
{
    Psg,
    Scc,
}

/// <summary>One instrument: a chip channel plus the notes played on it.</summary>
/// <remarks>
/// A PSG part either plays tones (<see cref="Noise"/> false, notes are MIDI pitches) or the noise
/// generator (<see cref="Noise"/> true, notes carry the noise period 0..31 instead of a pitch).
/// An SCC part carries its own 32-byte wave table.
/// </remarks>
internal sealed class Part
{
    public required Chip Chip { get; init; }

    /// <summary>PSG channel 0..2 or SCC channel 0..4.</summary>
    public required int Channel { get; init; }

    /// <summary>PSG only: this channel drives the noise generator (drums, hats, snares).</summary>
    public bool Noise { get; init; }

    /// <summary>SCC only: the 32-sample waveform, signed 8-bit values (-128..127).</summary>
    public sbyte[]? Wave { get; init; }

    /// <summary>Default volume for notes (PSG and SCC: 0..15).</summary>
    public int Volume { get; init; } = 13;

    /// <summary>
    /// How much the note decays while it sounds: 0 keeps the level flat (an organ), 1 fades almost
    /// to silence (a plucked string, a music box).
    /// </summary>
    public double Pluck { get; init; }

    /// <summary>Short attack and release ramps, so square waves do not click at every note.</summary>
    public bool Soft { get; init; } = true;

    public List<Note> Notes { get; } = new();

    /// <summary>Adds one note starting at <paramref name="beat"/>.</summary>
    public Part Add(double beat, double beats, int midi, int? volume = null)
    {
        Notes.Add(new Note(beat, beats, midi, volume ?? Volume));
        return this;
    }

    /// <summary>
    /// Adds a whole line of notes, one after the other, from <paramref name="startBeat"/>.
    /// </summary>
    /// <remarks>
    /// Each token is <c>PITCH:LENGTH[:VOLUME]</c> where <c>LENGTH</c> is in sixteenths
    /// (<c>:4</c> is a quarter, <c>:8</c> a half) and <c>R</c> is a rest: <c>"E5:4 G5:4 A5:8"</c>.
    /// For a noise part the pitch field is the noise period instead (<c>26:2</c> = a kick).
    /// </remarks>
    public Part Line(double startBeat, string spec)
    {
        double beat = startBeat;
        foreach (string token in spec.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] fields = token.Split(':');
            if (fields.Length == 0 || fields[0].Length == 0)
                continue;

            double beats = fields.Length > 1
                ? double.Parse(fields[1], CultureInfo.InvariantCulture) / 4.0
                : 0.25;
            int? volume = fields.Length > 2
                ? int.Parse(fields[2], CultureInfo.InvariantCulture)
                : null;

            if (!fields[0].Equals("R", StringComparison.OrdinalIgnoreCase))
            {
                int midi = Noise || char.IsDigit(fields[0][0])
                    ? int.Parse(fields[0], CultureInfo.InvariantCulture)
                    : Pitch.Parse(fields[0]);
                Add(beat, beats, midi, volume);
            }

            beat += beats;
        }

        return this;
    }
}

/// <summary>A note: when it starts, how long it sounds, its pitch (or noise period) and volume.</summary>
internal readonly record struct Note(double Beat, double Beats, int Midi, int Volume);

/// <summary>One composition: a tempo and the parts that play on it.</summary>
internal sealed class Score
{
    public required string Name { get; init; }

    public double Bpm { get; init; } = 128;

    /// <summary>Silence after the last note, in beats, so the loop has room to breathe.</summary>
    public double TailBeats { get; init; } = 4;

    public List<Part> Parts { get; } = new();

    public Part New(Chip chip, int channel, int volume = 13, sbyte[]? wave = null, bool noise = false,
        double pluck = 0)
    {
        var part = new Part
        {
            Chip = chip,
            Channel = channel,
            Volume = volume,
            Wave = wave,
            Noise = noise,
            Pluck = pluck,
        };

        Parts.Add(part);
        return part;
    }

    /// <summary>Length of the song in beats (the furthest note end plus the tail).</summary>
    public double LengthBeats => Parts.Count == 0
        ? 0
        : Parts.SelectMany(p => p.Notes).Max(n => n.Beat + n.Beats) + TailBeats;
}

/// <summary>Turns a <see cref="Score"/> into VGM register writes, exactly what openMSX would log.</summary>
internal static class VgmRenderer
{
    /// <summary>The MSX chip clock used by VGM packs (3579545 / 2).</summary>
    public const double Clock = 1789772.5;

    private const int SampleRate = 44100;

    /// <summary>Renders the score and returns the serialized VGM bytes.</summary>
    public static byte[] Render(Score score)
    {
        double secondsPerBeat = 60.0 / score.Bpm;
        int totalSamples = (int)Math.Round(score.LengthBeats * secondsPerBeat * SampleRate);

        var actions = new List<ActionAt>();
        int order = 0;
        var events = new List<VgmEvent>();

        void At(long sample, Action emit) => actions.Add(new ActionAt(sample, order++, emit));

        // ---- PSG state (register 7 is global: one write per change, in time order) -------------
        bool[] tone = { true, true, true };
        bool[] noise = { false, false, false };

        void Mixer(long at)
        {
            int value = (tone[0] ? 0 : 1) | (tone[1] ? 0 : 2) | (tone[2] ? 0 : 4) |
                        (noise[0] ? 0 : 8) | (noise[1] ? 0 : 16) | (noise[2] ? 0 : 32);
            events.Add(new VgmEvent(at, VgmEventKind.Psg, 7, (byte)value, 0));
        }

        void Psg(long at, int register, int value) =>
            events.Add(new VgmEvent(at, VgmEventKind.Psg, (byte)register, (byte)value, 0));

        // ---- SCC state (key on/off is a 5-bit mask) --------------------------------------------
        int[] sccFrequency = new int[5];
        bool[] sccKey = new bool[5];
        int sccMask = 0;

        void Scc(long at, int port, int register, int value) =>
            events.Add(new VgmEvent(at, VgmEventKind.Scc, (byte)port, (byte)register, (byte)value));

        void SccKeyChange(long at, int channel, bool on)
        {
            sccKey[channel] = on;
            int mask = 0;
            for (int i = 0; i < 5; i++)
                if (sccKey[i]) mask |= 1 << i;

            if (mask == sccMask)
                return;

            sccMask = mask;
            Scc(at, 3, 0, mask);
        }

        // A soft attack, an optional decay across the note (plucked/bell timbres) and a short release:
        // square waves switch hard, and without this every note change clicks.
        void Envelope(Part part, Note note, long start, long end)
        {
            void Level(long at, int value)
            {
                value = Math.Clamp(value, 0, 15);
                if (part.Chip == Chip.Psg)
                    Psg(at, 8 + part.Channel, value);
                else
                    Scc(at, 2, part.Channel, value);
            }

            long length = Math.Max(1, end - start);
            int volume = note.Volume;

            if (!part.Soft)
            {
                Level(start, volume);
                Level(end, 0);
                return;
            }

            long attack = Math.Min((long)(0.004 * SampleRate), length / 10);
            Level(start, Math.Max(1, volume * 6 / 10));
            if (attack > 0)
                Level(start + attack, volume);

            if (part.Pluck > 0)
            {
                for (int i = 1; i <= 3; i++)
                {
                    long at = start + length * i / 4;
                    if (at >= end)
                        break;

                    double scale = 1 - part.Pluck * i / 4.0;
                    Level(at, Math.Max(1, (int)Math.Round(volume * scale)));
                }
            }

            long release = Math.Min((long)(0.015 * SampleRate), length / 4);
            if (release > 1)
            {
                Level(end - release, Math.Max(1, volume / 3));
                Level(end - release / 2, Math.Max(1, volume / 6));
            }

            Level(end, 0);
        }

        // Wave tables go in once, at the very top: every channel can then be retuned freely.
        long waveTime = 0;
        foreach (Part part in score.Parts.Where(p => p.Chip == Chip.Scc && p.Wave is not null))
        {
            // Channel 5 (index 4) shares the wave RAM of channel 4 (index 3): write the pair once,
            // through the 0x60 page, so both play the same waveform as on the real chip.
            int page = part.Channel >= 3 ? 0x60 : part.Channel * 0x20;
            for (int i = 0; i < 32; i++)
                Scc(waveTime++, 0, page + i, part.Wave![i]);
        }

        // The PSG powers up with register 7 = 0, which means "tone AND noise on every channel": the
        // noise generator would hiss under the whole song. Write the mixer explicitly before the
        // first note (bits 0-2 mute the tone, bits 3-5 mute the noise, so 0x38 = tones only).
        Mixer(0);

        foreach (Part part in score.Parts)
        {
            foreach (Note note in part.Notes)
            {
                long start = (long)Math.Round(note.Beat * secondsPerBeat * SampleRate);

                // A note sounds slightly shorter than its slot, so repeated pitches are re-articulated.
                double gate = note.Beats * 0.9;
                long end = start + (long)Math.Round(gate * secondsPerBeat * SampleRate);

                if (part.Chip == Chip.Psg && part.Noise)
                {
                    int channel = part.Channel;
                    At(start, () =>
                    {
                        if (tone[channel] || !noise[channel])
                        {
                            tone[channel] = false;
                            noise[channel] = true;
                            Mixer(start);
                        }

                        Psg(start, 6, note.Midi & 31);
                        Psg(start, 8 + channel, note.Volume);
                    });

                    At(end, () => Psg(end, 8 + channel, 0));
                    continue;
                }

                // Attack / pluck / release curve, written straight into the event list (volume writes
                // depend on nothing, so they do not need to go through the ordered actions).
                Envelope(part, note, start, end);

                if (part.Chip == Chip.Psg)
                {
                    int channel = part.Channel;
                    int period = PeriodPsg(note.Midi);

                    At(start, () =>
                    {
                        if (!tone[channel] || noise[channel])
                        {
                            tone[channel] = true;
                            noise[channel] = false;
                            Mixer(start);
                        }

                        Psg(start, channel * 2, period & 0xFF);
                        Psg(start, channel * 2 + 1, (period >> 8) & 0x0F);
                    });

                    continue;
                }

                int sccChannel = part.Channel;
                int sccPeriod = PeriodScc(note.Midi);

                At(start, () =>
                {
                    if (sccPeriod != sccFrequency[sccChannel])
                    {
                        sccFrequency[sccChannel] = sccPeriod;
                        Scc(start, 1, sccChannel * 2, sccPeriod & 0xFF);
                        Scc(start, 1, sccChannel * 2 + 1, (sccPeriod >> 8) & 0x0F);
                    }

                    SccKeyChange(start, sccChannel, true);
                });

                At(end, () => SccKeyChange(end, sccChannel, false));
            }
        }

        // Execute in time order; each action appends its writes with the right timestamps.
        foreach (ActionAt action in actions.OrderBy(a => a.Sample).ThenBy(a => a.Order))
            action.Emit();

        // Close with silence so the file lasts the whole song (the player loops at the end).
        events.Add(new VgmEvent(totalSamples, VgmEventKind.Psg, 13, 0, 0));

        var sorted = events.OrderBy(e => e.Sample).ToList();
        VgmFile vgm = VgmFile.FromEvents(sorted, totalSamples, Clock, score.Name);
        return VgmWriter.Write(vgm);
    }

    /// <summary>PSG tone period for a MIDI note (f = clock / (16 * period)).</summary>
    public static int PeriodPsg(int midi) =>
        Math.Max(1, (int)Math.Round(Clock / (16.0 * Frequency(midi))));

    /// <summary>SCC period for a MIDI note (f = clock / (16 * (period + 1))).</summary>
    public static int PeriodScc(int midi) =>
        Math.Clamp((int)Math.Round(Clock / (16.0 * Frequency(midi))) - 1, 9, 0xFFF);

    private static double Frequency(int midi) => 440.0 * Math.Pow(2, (midi - 69) / 12.0);

    private readonly record struct ActionAt(long Sample, int Order, Action Emit);
}

/// <summary>Note names ("C4", "F#5", "Bb3") to MIDI numbers, C4 = 60.</summary>
internal static class Pitch
{
    private static readonly int[] Semitone = { 0, 2, 4, 5, 7, 9, 11 };

    public static int Parse(string name)
    {
        if (name.Length < 2)
            throw new FormatException($"not a note: {name}");

        int letter = char.ToUpperInvariant(name[0]) switch
        {
            'C' => 0,
            'D' => 1,
            'E' => 2,
            'F' => 3,
            'G' => 4,
            'A' => 5,
            'B' => 6,
            _ => throw new FormatException($"not a note: {name}"),
        };

        int index = 1;
        int accidental = 0;
        if (index < name.Length && name[index] is '#' or 'b')
        {
            accidental = name[index] == '#' ? 1 : -1;
            index++;
        }

        int octave = int.Parse(name[index..], CultureInfo.InvariantCulture);
        return (octave + 1) * 12 + Semitone[letter] + accidental;
    }
}

/// <summary>The waveform tables used by the SCC parts (32 signed samples each).</summary>
internal static class Waves
{
    public static sbyte[] Sine(double harmonics = 0) => Build(i =>
    {
        double value = Math.Sin(2 * Math.PI * i / 32);
        if (harmonics > 0)
            value += harmonics * Math.Sin(4 * Math.PI * i / 32);
        return value / (1 + harmonics);
    });

    public static sbyte[] Saw() => Build(i => 2.0 * i / 31.0 - 1.0);

    public static sbyte[] Square(double duty = 0.5) => Build(i => i / 32.0 < duty ? 1.0 : -1.0);

    public static sbyte[] Triangle() => Build(i => i < 16 ? -1.0 + 2.0 * i / 16.0 : 3.0 - 2.0 * i / 16.0);

    public static sbyte[] Organ() => Build(i =>
        Math.Sin(2 * Math.PI * i / 32) + 0.5 * Math.Sin(4 * Math.PI * i / 32) +
        0.25 * Math.Sin(6 * Math.PI * i / 32));

    /// <summary>Noise-ish table: useful for percussion or "metallic" stabs on the SCC.</summary>
    public static sbyte[] Metallic()
    {
        var random = new Random(1975);
        double[] values = Enumerable.Range(0, 32).Select(_ => random.NextDouble() * 2 - 1).ToArray();
        return Build(i => values[i]);
    }

    private static sbyte[] Build(Func<int, double> shape)
    {
        var wave = new sbyte[32];
        double peak = Enumerable.Range(0, 32).Select(shape).Max(Math.Abs);
        if (peak < 1e-9)
            peak = 1;

        for (int i = 0; i < 32; i++)
            wave[i] = (sbyte)Math.Round(shape(i) / peak * 120);

        return wave;
    }
}
