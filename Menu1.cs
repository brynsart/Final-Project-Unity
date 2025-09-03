using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public class Menu1 : MonoBehaviour
{

    public Button[] levelButtons;
    public GameObject[] gameObjects;

    private void Start()
    {
        // Ensure the file exists
        LevelProgress.EnsureFileExists();

        // Enable or disable buttons based on the completion status
        UpdateLevelButtons();
    }

    private void UpdateLevelButtons()
    {
        // Read the level statuses
        string[] levelStatuses = LevelProgress.GetLevelStatuses();
        // Enable or disable buttons based on the completion status
        for (int i = 0; i < levelButtons.Length; i++)
        {
            // Enable the first button or if the previous level is completed
            if (i == 0 || levelStatuses[i - 1] == "1")
            {
                levelButtons[i].interactable = true;  // Enable button
                gameObjects[i].SetActive(false);
            }
            else
            {
                levelButtons[i].interactable = false; // Disable button
                gameObjects[i].SetActive(true);
            }
        }
    }

    public void Button1()
    {
        SceneManager.LoadScene("Lvl1");
    }
    public void Button2()
    {
        SceneManager.LoadScene("Lvl2");
    }
    public void Button3()
    {
        SceneManager.LoadScene("Lvl3");
    }
    public void Button4()
    {
        SceneManager.LoadScene("Lvl4");
    }
    public void Button5()
    {
        SceneManager.LoadScene("Lvl5");
    }

    public void BackToStartMenu()
    {
        SceneManager.LoadScene("StartMenu");
    }
}