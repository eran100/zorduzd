using System;
using System.Collections.Generic;
using System.IO;

namespace ZorDuzd;

// Chooses which identifier to send to DCS.exe as the aircraft name. aircraftName is not unique (the FS-85C
// Bullshark mod reports "FS-12 Revoker"), jsonKey is: the game looks aircraft up by it. DCS.exe only knows the
// left-hand sides in zorduzd.cfg, so the key is sent only if the config has a line for it.
// No Unity types here, so it can be tested without the game.
public static class AircraftKeyMap
{
    // Lowercased left-hand sides of [aircraft_mapping]. Reads the simple `"name" = "id"` lines the file uses.
    public static HashSet<string> ParseKeys(IEnumerable<string> lines)
    {
        var keys = new HashSet<string>();
        bool inMapping = false;
        foreach (string raw in lines)
        {
            string line = raw.Trim();
            if (line.StartsWith("["))
            {
                inMapping = line.StartsWith("[aircraft_mapping]");
                continue;
            }
            if (!inMapping || line.Length == 0 || line[0] == '#')
            {
                continue;
            }
            string key;
            if (line[0] == '"' || line[0] == '\'')
            {
                int end = line.IndexOf(line[0], 1);
                if (end < 0 || !line.Substring(end + 1).TrimStart().StartsWith("="))
                {
                    continue;
                }
                key = line.Substring(1, end - 1);
            }
            else
            {
                int eq = line.IndexOf('=');
                if (eq < 0)
                {
                    continue;
                }
                key = line.Substring(0, eq);
            }
            keys.Add(key.Trim().ToLowerInvariant());
        }
        return keys;
    }

    public static string Choose(string jsonKey, string aircraftName, HashSet<string> keys)
    {
        bool mapped = !string.IsNullOrWhiteSpace(jsonKey) && keys.Contains(jsonKey.Trim().ToLowerInvariant());
        return mapped ? jsonKey : aircraftName;
    }

    // DCS.exe reads the zorduzd.cfg next to itself, in "DCS World/bin" below the plugin folder.
    public static string FindConfig(string pluginDir)
    {
        foreach (string file in Directory.GetFiles(pluginDir, "zorduzd.cfg", SearchOption.AllDirectories))
        {
            if (File.Exists(Path.Combine(Path.GetDirectoryName(file), "DCS.exe")))
            {
                return file;
            }
        }
        return null;
    }
}
