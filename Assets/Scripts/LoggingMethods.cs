using UnityEngine;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.IO;

public static class LoggingMethods
{
    public static void ExportData(string filePath, List<(Vector3 pos, Vector3 rot)> items)
    {
        var sb = new StringBuilder();

        // Header row
        sb.AppendLine("pos_x,pos_y,pos_z,rot_x,rot_y,rot_z");

        foreach (var (pos, rot) in items)
        {
            sb.AppendLine($"{pos.x},{pos.y},{pos.z},{rot.x},{rot.y},{rot.z}");
        }

        string dir = Path.GetDirectoryName(filePath);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(filePath, sb.ToString());
    }
}