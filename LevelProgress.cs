using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class LevelProgress : MonoBehaviour
{

    private static string boolFilePath = Path.Combine(Application.persistentDataPath, "Completed.txt");

    public static void EnsureFileExists()
    {
        if (!File.Exists(boolFilePath))
        {
            CreateDefaultFile();
        }
    }

    private static void CreateDefaultFile()
    {
        string defaultData = "0,0,0,0,0";
        File.WriteAllText(boolFilePath, defaultData);
    }

    public static void SetLevelCompletion(int level, bool isCompleted)
    {
        EnsureFileExists();  // Make sure the file exists before updating
        string[] levelStatuses = File.ReadAllText(boolFilePath).Split(',');

        if (level > 0 && level <= levelStatuses.Length)
        {
            levelStatuses[level - 1] = isCompleted ? "1" : "0";
            File.WriteAllText(boolFilePath, string.Join(",", levelStatuses));
        }
    }

    public static string[] GetLevelStatuses()
    {
        EnsureFileExists();  // Make sure the file exists before reading
        return File.ReadAllText(boolFilePath).Split(',');
    }
}