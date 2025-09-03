using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using UnityEngine.SceneManagement;
using TMPro;

public class TimerManager : MonoBehaviour
{
    public TextMeshProUGUI timerText; // Text to display timer
    private float startTime;
    private bool timerRunning = false;
    public float currentTime;
    private string filePath;

    // Start is called before the first frame update
    void Start()
    {
        filePath = Path.Combine(Application.persistentDataPath, "BestTimes.txt"); // Saves the best times for each level in the same place as game inside a text file
        // Ensure file exists with defaults
        if (!File.Exists(filePath))
        {
            string[] defaults = { "9999.99", "9999.99", "9999.99", "9999.99", "9999.99" };
            File.WriteAllLines(filePath, defaults);
        }
        StartTimer();
    }

    // Update is called once per frame
    void Update()
    {
        if (timerRunning)
        {
            currentTime = Time.time - startTime;
            timerText.text = currentTime.ToString("F2"); // The timer to 2dp
        }
    }

    public void StartTimer()
    {
        startTime = Time.time;
        timerRunning = true;
    }

    public void StopTimer()
    {
        timerRunning = false;

        int levelIndex = -1;
        // Detect which level we’re in
        if (SceneManager.GetActiveScene().name == "Lvl1")
        {
            LevelProgress.SetLevelCompletion(1, true);
            levelIndex = 0;
        }
        else if (SceneManager.GetActiveScene().name == "Lvl2")
        {
            LevelProgress.SetLevelCompletion(2, true);
            levelIndex = 1;
        }
        else if (SceneManager.GetActiveScene().name == "Lvl3")
        {
            LevelProgress.SetLevelCompletion(3, true);
            levelIndex = 2;
        }
        else if (SceneManager.GetActiveScene().name == "Lvl4")
        {
            LevelProgress.SetLevelCompletion(4, true);
            levelIndex = 3;
        }
        else if (SceneManager.GetActiveScene().name == "Lvl5")
        {
            LevelProgress.SetLevelCompletion(5, true);
            levelIndex = 4;
        }
        if (levelIndex >= 0)
        {
            SaveBestTime(currentTime, levelIndex);
        }
    }

    private void SaveBestTime(float newTime, int levelIndex)
    {
        string[] bestTimes = File.ReadAllLines(filePath);
        float oldBest = float.TryParse(bestTimes[levelIndex], out float parsed) ? parsed : float.MaxValue;

        // Only overwrite if the new time is better
        if (newTime < oldBest)
        {
            bestTimes[levelIndex] = newTime.ToString("F2");
            File.WriteAllLines(filePath, bestTimes);
        }
    }

    public string[] GetBestTimes()
    {
        if (File.Exists(filePath))
        {
            return File.ReadAllLines(filePath);
        }
        return new string[] { "9999.99", "9999.99", "9999.99", "9999.99", "9999.99" };
    }

    public void ResetBestTimes()
    {
        string[] defaultTimes = new string[] { "9999.99", "9999.99", "9999.99", "9999.99", "9999.99" };

        // To reset times
        File.WriteAllLines(filePath, defaultTimes);
    }
}