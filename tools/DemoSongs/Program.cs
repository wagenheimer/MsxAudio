using Wagenheimer.MsxAudio.DemoSongs;
using Wagenheimer.MsxAudio.Vgm;

// Writes the demo songs that ship with MSXScope (and the site) as plain VGM files.
//
//     dotnet run --project tools/DemoSongs -- samples/demo
//
// The output is checked in, so a normal build never needs this tool; it only runs when the
// arrangements change.

string output = args.Length > 0 ? args[0] : Path.Combine("samples", "demo");
if (Path.GetFullPath(output) == Path.GetFullPath(Path.Combine("samples", "demo")) && !Directory.Exists("samples"))
{
    // Running from a build output folder: anchor on the repository root instead.
    string? root = FindRepositoryRoot();
    if (root is not null)
        output = Path.Combine(root, "samples", "demo");
}

Directory.CreateDirectory(output);

Console.WriteLine($"[DemoSongs] writing to {Path.GetFullPath(output)}");

foreach (Score score in Songs.All())
{
    byte[] vgm = VgmRenderer.Render(score);
    string path = Path.Combine(output, score.Name + ".vgm");
    File.WriteAllBytes(path, vgm);

    VgmFile parsed = VgmFile.Parse(vgm, score.Name);
    Console.WriteLine($"  {score.Name,-24} {vgm.Length / 1024.0,6:0.0} KB  " +
                      $"{parsed.TotalSeconds,5:0.0}s  {parsed.Events.Count,5} writes  {score.Bpm:0} BPM");
}

Console.WriteLine("[DemoSongs] done");

static string? FindRepositoryRoot()
{
    string? directory = AppContext.BaseDirectory;
    while (directory is not null)
    {
        if (File.Exists(Path.Combine(directory, "MsxAudio.slnx")))
            return directory;

        directory = Path.GetDirectoryName(directory);
    }

    return null;
}
