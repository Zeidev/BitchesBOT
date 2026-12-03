using System;
using System.IO;

// Where the program keeps its per-user data (settings, learned paths, phBot route exports).
static class AppPaths
{
    internal const string AppName = "BitchesBOT";

    static readonly string localData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    static readonly string root = Path.Combine(localData, "BitchesBOT");
    // Folders used by earlier names, newest first. The first one that exists is copied once on first start, so the settings,
    // the learned paths and the saved NPC positions survive every rename.
    static readonly string[] legacyRoots =
    {
        Path.Combine(localData, "SilkroadRStudio"),
        Path.Combine(localData, "Rikimaru", "MemorySelectV3")
    };
    static bool migrationChecked;

    internal static string DataRoot
    {
        get
        {
            MigrateLegacyData();
            return root;
        }
    }

    static void MigrateLegacyData()
    {
        if (migrationChecked)
            return;
        migrationChecked = true;
        try
        {
            if (Directory.Exists(root))
                return;
            foreach (string legacy in legacyRoots)
            {
                if (!Directory.Exists(legacy))
                    continue;
                CopyDirectory(legacy, root);
                return;
            }
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    static void CopyDirectory(string source, string target)
    {
        Directory.CreateDirectory(target);
        foreach (string file in Directory.GetFiles(source))
            File.Copy(file, Path.Combine(target, Path.GetFileName(file)), false);
        foreach (string directory in Directory.GetDirectories(source))
            CopyDirectory(directory, Path.Combine(target, Path.GetFileName(directory)));
    }
}
