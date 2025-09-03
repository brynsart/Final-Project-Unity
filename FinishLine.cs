using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    public GameObject levelComplete; // to enable levelComplete screen
    private TimerManager timerManager; // reference to script

    public TextMeshProUGUI bestTimeText; // best time text ref
    public TextMeshProUGUI currentTimeText; // time scored text ref

    public GameObject noMedal;
    public GameObject Medal;
    public Image noMedalImage;
    public Image medalImage;
    public Sprite goldMedal;
    public Sprite silverMedal;
    public Sprite bronzeMedal;
    public Sprite noMedalSprite;

    // Thresholds per level (index 0 = Lvl1, index 1 = Lvl2, etc.)
    public float[] goldThresholds = { 13f, 9f, 13.5f, 19f, 40f };
    public float[] silverThresholds = { 18f, 17f, 23f, 26f, 50f };
    public float[] bronzeThresholds = { 38f, 30f, 35f, 40f, 75f };

    private void Start()
    {
        noMedal.SetActive(false);
        Medal.SetActive(false);
        // Find the TimerManager script in the scene
        timerManager = FindObjectOfType<TimerManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Rockman"))
        {
            int levelIndex = -1;

            // Detect which level we’re in
            if (SceneManager.GetActiveScene().name == "Lvl1")
            {
                LevelProgress.SetLevelCompletion(1, true);
                levelIndex = 0;
            }
            if (SceneManager.GetActiveScene().name == "Lvl2")
            {
                LevelProgress.SetLevelCompletion(2, true);
                levelIndex = 1;
            }
            if (SceneManager.GetActiveScene().name == "Lvl3")
            {
                LevelProgress.SetLevelCompletion(3, true);
                levelIndex = 2;
            }
            if (SceneManager.GetActiveScene().name == "Lvl4")
            {
                LevelProgress.SetLevelCompletion(4, true);
                levelIndex = 3;
            }
            if (SceneManager.GetActiveScene().name == "Lvl5")
            {
                LevelProgress.SetLevelCompletion(5, true);
                levelIndex = 4;
            }

            levelComplete.SetActive(true);
            Time.timeScale = 0f; // Pause gameplay
            timerManager.StopTimer();

            // Show times
            string[] bestTimes = timerManager.GetBestTimes();
            currentTimeText.text = timerManager.currentTime.ToString("F2");
            bestTimeText.text = bestTimes[levelIndex];

            float bestTimeValue = float.Parse(bestTimes[levelIndex]);

            // Compare with level-specific thresholds
            if (bestTimeValue < goldThresholds[levelIndex])
            {
                Medal.SetActive(true);
                medalImage.sprite = goldMedal;
            }
            else if (bestTimeValue < silverThresholds[levelIndex])
            {
                Medal.SetActive(true);
                medalImage.sprite = silverMedal;
            }
            else if (bestTimeValue < bronzeThresholds[levelIndex])
            {
                Medal.SetActive(true);
                medalImage.sprite = bronzeMedal;
            }
            else
            {
                noMedal.SetActive(true);
                noMedalImage.sprite = noMedalSprite;
            }
        }
    }
}
