using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Wagenheimer.MsxAudio.Scope;

public sealed partial class VisualizerGame
{
    // Extra folders scanned together with the main library. Games keep their own extraction caches
    // (KingsValley1 writes under %LOCALAPPDATA%\KingsValley1, others elsewhere), so pointing the
    // player at one folder once makes their songs show up on every start, generations included.
    private readonly List<string> _libraryRoots = new();
    private Rectangle _rootsButtonHit;
    private Rectangle _rootsAddHit;
    private Rectangle _rootsCloseHit;
    private readonly List<(Rectangle Rect, string Path)> _rootsRemoveHit = new();

    private void LoadLibraryRoots()
    {
        _libraryRoots.Clear();
        foreach (string root in _settings.LibraryRoots)
        {
            if (!string.IsNullOrWhiteSpace(root) &&
                !_libraryRoots.Contains(root, StringComparer.OrdinalIgnoreCase))
                _libraryRoots.Add(root);
        }
    }

    private void SaveLibraryRoots()
    {
        _settings.LibraryRoots = _libraryRoots.ToList();
        _settings.Save();
    }

    /// <summary>Adds a folder to the library and rescans (ignores the main root and duplicates).</summary>
    private void AddLibraryRoot(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;

        path = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar);
        if (path.Length == 0 || !Directory.Exists(path))
            return;

        if (string.Equals(path, _scanRoot.TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
            return;

        if (_libraryRoots.Contains(path, StringComparer.OrdinalIgnoreCase))
            return;

        _libraryRoots.Add(path);
        SaveLibraryRoots();
        RescanLibrary();
        _status = "ADDED " + path.ToUpperInvariant();
        _statusTimer = 4f;
    }

    private void RemoveLibraryRoot(string path)
    {
        int removed = _libraryRoots.RemoveAll(r => string.Equals(r, path, StringComparison.OrdinalIgnoreCase));
        if (removed == 0)
            return;

        SaveLibraryRoots();
        RescanLibrary();
        _status = "FOLDER REMOVED";
        _statusTimer = 3f;
    }

    private void RescanLibrary()
    {
        if (_scanRoot.Length > 0)
            ScanTracks(_scanRoot, _settings.Recursive);
    }

    // ── Dialog ─────────────────────────────────────────────────────────────────────

    private void OpenRootsDialog()
    {
        _dialog = DialogKind.Roots;
        _browserPick = BrowserPick.None;
    }

    private void HandleRootsInput()
    {
        if (Pressed(Keys.Escape) || Pressed(Keys.F6))
        {
            _dialog = DialogKind.None;
            return;
        }

        if (_mouse.LeftButton != ButtonState.Pressed || _prevMouse.LeftButton == ButtonState.Pressed)
            return;

        Point p = MouseDesign();

        if (_rootsCloseHit.Contains(p))
        {
            _dialog = DialogKind.None;
            return;
        }

        if (_rootsAddHit.Contains(p))
        {
            OpenRootPicker();
            return;
        }

        foreach ((Rectangle rect, string path) in _rootsRemoveHit)
        {
            if (rect.Contains(p))
            {
                RemoveLibraryRoot(path);
                return;
            }
        }
    }

    /// <summary>Folder browser in "add a library folder" mode.</summary>
    private void OpenRootPicker()
    {
        string dir = _libraryRoots.LastOrDefault(Directory.Exists)
                     ?? (_scanRoot.Length > 0 && Directory.Exists(_scanRoot) ? _scanRoot : DefaultFolder());

        _dialog = DialogKind.Folder;
        _browserPattern = "*.";
        _browserPick = BrowserPick.LibraryRoot;
        _browserRecursive = true;
        _browserFocusFiles = false;
        _browserWheel = _mouse.ScrollWheelValue;
        LoadBrowserFolder(dir);
    }

    private void PickLibraryRoot(string path)
    {
        AddLibraryRoot(path);
        _browserPick = BrowserPick.None;
        _dialog = DialogKind.Roots;
    }

    private void DrawRootsDialog()
    {
        const int dx = 250, dy = 110, dw = 780, dh = 460;
        Panel(dx, dy, dw, dh);
        Rect(dx, dy, dw, 24, PanelColor);
        Text("LIBRARY FOLDERS", dx + 12, dy + 8, Accent);

        _rootsCloseHit = new Rectangle(dx + dw - 24, dy + 4, 16, 16);
        DrawButton(_rootsCloseHit, "X", false, Warn);

        int y = dy + 34;

        Text("ALWAYS SCANNED", dx + 14, y, Dim);
        string main = _scanRoot.Length > 0 ? _scanRoot : DefaultFolder();
        Text(Shorten(main, dw - 40), dx + 14, y + 14, TextColor);
        Rect(dx + 14, y + 30, dw - 28, 1, Grid);

        y += 42;
        Text("EXTRA FOLDERS", dx + 14, y, Dim);
        Text("(SCANNED RECURSIVELY - USE THIS FOR A GAME'S OWN CACHE)", dx + 14 + PixelFont.Measure("EXTRA FOLDERS") + 10, y, Dim);

        y += 20;
        _rootsRemoveHit.Clear();

        if (_libraryRoots.Count == 0)
        {
            Text("NONE YET. 'ADD FOLDER' AND POINT IT AT, FOR EXAMPLE,", dx + 14, y + 8, Dim);
            Text(@"%LOCALAPPDATA%\KINGSVALLEY1 OR A GAME'S ARTIFACTS CACHE.", dx + 14, y + 22, Dim);
        }
        else
        {
            for (int i = 0; i < Math.Min(_libraryRoots.Count, 8); i++)
            {
                string path = _libraryRoots[i];
                var row = new Rectangle(dx + 14, y + i * 30, dw - 28, 26);
                Panel(row.X, row.Y, row.Width, row.Height, PanelHi);

                bool exists = Directory.Exists(path);
                Text(Shorten(path, row.Width - 110), row.X + 8, row.Y + 9, exists ? TextColor : Warn);
                if (!exists)
                    Text("(MISSING)", row.Right - 110 - PixelFont.Measure("(MISSING)"), row.Y + 9, Warn);

                var remove = new Rectangle(row.Right - 86, row.Y + 3, 78, 20);
                _rootsRemoveHit.Add((remove, path));
                DrawButton(remove, "REMOVE", false, Warn);
            }
        }

        int footer = dy + dh - 34;
        _rootsAddHit = new Rectangle(dx + 14, footer, 120, 24);
        DrawButton(_rootsAddHit, "ADD FOLDER", false, Accent);
        Text("ENTER INSIDE A FOLDER TO ADD IT · ESC CLOSES", dx + 148, footer + 8, Dim);
    }

    /// <summary>Truncates from the left, so the deepest (most informative) part of a path survives.</summary>
    private static string Shorten(string text, int pixels)
    {
        const int charWidth = 6;
        int max = Math.Max(8, pixels / charWidth);
        return text.Length <= max ? text : "..." + text[^Math.Max(1, max - 3)..];
    }
}
