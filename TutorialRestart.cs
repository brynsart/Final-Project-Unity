using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialRestart : MonoBehaviour
{
    public GameObject blocker;
    private static bool isBlockerDisabled = false;

    void Start()
    {
        // Checking if the blocker should be disabled in this session
        if (isBlockerDisabled)
        {
            blocker.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            // Disable the blocker
            blocker.SetActive(false);
            isBlockerDisabled = true;
        }
    }
}