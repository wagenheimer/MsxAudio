using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace Wagenheimer.MsxAudio.Scope;

/// <summary>
/// The demo songs that ship inside the executable. On the first run (and after an update that adds
/// new songs) they are copied into <c>&lt;MSXMusic&gt;/MSXScope Demo</c> so the player opens with
/// something to listen to instead of an empty list.
/// </summary>
/// <remarks>
/// The files are only replaced when the bundled set changes (<see cref="SetVersion"/>): a folder that
/// already has the current set is left exactly as it is, so renaming or deleting a song sticks. Your
/// own files are never touched.
/// </remarks>
internal static class DemoLibrary
{
    /// <summary>Folder inside the shared music root.</summary>
    public const string FolderName = "MSXScope Demo";

    /// <summary>Marker (inside the folder) naming the set that is already unpacked.</summary>
    private const string Marker = ".installed";

    /// <summary>Bumped whenever the songs themselves change, so existing installs are refreshed.</summary>
    private const int SetVersion = 2;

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
        * 04 - Ode to Joy        Ludwig van Beethoven, 1824 - public domain, music-box arrangement
        * 05 - Greensleeves      traditional English (16th century) - public domain, harp arrangement

        They are plain VGM files (the register writes the chips receive), so you can open them in any
        VGM player or drop your own .vgm files in this folder. MSXScope only replaces these files when a
        new version brings a different set of songs; the rest of the folder is yours.

        https://github.com/wagenheimer/MsxAudio
        """;

    /// <summary>Unpacks the bundled songs into <paramref name="root"/> (the shared music folder).</summary>
    /// <returns>The folder that holds the songs.</returns>
    public static string EnsureInstalled(string root)
    {
        string folder = Path.Combine(root, FolderName);

        try
        {
            Directory.CreateDirectory(folder);

            string markerPath = Path.Combine(folder, Marker);
            string marker = SetVersion.ToString(CultureInfo.InvariantCulture);
            if (File.Exists(markerPath) &&
                File.ReadAllText(markerPath).Trim().Equals(marker, StringComparison.Ordinal))
                return folder;

            Assembly assembly = typeof(DemoLibrary).Assembly;
            foreach (string resource in Resources(assembly))
            {
                string name = resource[ResourcePrefix.Length..];
                string path = Path.Combine(folder, name);

                using Stream source = assembly.GetManifestResourceStream(resource)!;
                using FileStream target = File.Create(path);
                source.CopyTo(target);
            }

            string readmePath = Path.Combine(folder, "README.txt");
            File.WriteAllText(readmePath, Readme);

            File.WriteAllText(markerPath, marker);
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
