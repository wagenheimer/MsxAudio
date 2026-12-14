using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace Wagenheimer.MsxAudio.Scope;

/// <summary>
/// The demo songs that ship inside the executable. On the first run (and after an update that adds
/// new songs) they are copied into <c>&lt;MSXMusic&gt;/MSXScope Demo</c> so the player opens with
/// something to listen to instead of an empty list.
/// </summary>
/// <remarks>
/// The files are never overwritten: a renamed or deleted song stays that way, because the folder
/// belongs to the user. The marker file records which set has already been unpacked.
/// </remarks>
internal static class DemoLibrary
{
    /// <summary>Folder inside the shared music root.</summary>
    public const string FolderName = "MSXScope Demo";

    /// <summary>Marker (relative to the folder) with the version whose set was unpacked.</summary>
    private const string Marker = ".installed";

    private const string ResourcePrefix = "MsxAudio.Demo.";

    private const string Readme =
        """
        MSXScope demo songs
        ===================

        These tracks are part of MSXScope and are released under CC0 1.0 (public domain dedication):
        you may copy, remix, publish and sell them, no credit required.

        * 01 - Scope Dreams      original, PSG (AY-3-8910)
        * 02 - Sunrise Over SCC  original, Konami SCC (five wavetable channels)
        * 03 - Cartridge Boogie  original, PSG + SCC
        * 04 - Ode to Joy        Ludwig van Beethoven, 1824 - public domain, arranged for the PSG
        * 05 - Greensleeves      traditional English (16th century) - public domain, arranged for the PSG

        They are plain VGM files (the register writes the chips receive), so you can open them in any
        VGM player, drop your own .vgm files in this folder, or delete this folder entirely: MSXScope
        only recreates the files when a new version brings new songs, and never overwrites yours.

        https://github.com/wagenheimer/MsxAudio
        """;

    /// <summary>Copies any missing demo song into <paramref name="root"/> (the shared music folder).</summary>
    /// <returns>The folder that holds the songs.</returns>
    public static string EnsureInstalled(string root)
    {
        string folder = Path.Combine(root, FolderName);

        try
        {
            Directory.CreateDirectory(folder);

            string markerPath = Path.Combine(folder, Marker);
            string version = AppVersion.Value;
            if (File.Exists(markerPath) && File.ReadAllText(markerPath).Trim() == version)
                return folder;

            Assembly assembly = typeof(DemoLibrary).Assembly;
            foreach (string resource in Resources(assembly))
            {
                string name = resource[ResourcePrefix.Length..];
                string path = Path.Combine(folder, name);

                if (!File.Exists(path))
                {
                    using Stream source = assembly.GetManifestResourceStream(resource)!;
                    using FileStream target = File.Create(path);
                    source.CopyTo(target);
                }
            }

            string readmePath = Path.Combine(folder, "README.txt");
            if (!File.Exists(readmePath))
                File.WriteAllText(readmePath, Readme);

            File.WriteAllText(markerPath, version);
        }
        catch (Exception ex)
        {
            // A read-only or missing drive must never keep the player from opening.
            Console.WriteLine($"[MSXScope] demo songs not installed: {ex.Message}");
        }

        return folder;
    }

    private static IEnumerable<string> Resources(Assembly assembly)
    {
        foreach (string name in assembly.GetManifestResourceNames())
            if (name.StartsWith(ResourcePrefix, StringComparison.Ordinal) &&
                name.EndsWith(".vgm", StringComparison.OrdinalIgnoreCase))
                yield return name;
    }
}
