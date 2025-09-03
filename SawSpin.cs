using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SawSpin : MonoBehaviour
{
    public float rotationSpeed = 360f;
    public float currentRotation = 0;
    private Vector2 position;

    public Animator rockmanAnimator;
    private Animator animator;

    public GameObject DeathMenu;
    public TextMeshProUGUI bestTimeText;

    private TimerManager timerManager;

    public bool isDead = false;


    // Start is called before the first frame update
    void Start()
    {
        timerManager = FindObjectOfType<TimerManager>();
        animator = rockmanAnimator.GetComponent<Animator>();
        // Initialising the pos with the current saw pos
        position = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        // Rotation
        currentRotation += rotationSpeed * Time.deltaTime;
        if (currentRotation >= 360f)
        {
            currentRotation -= 360f;
        }
        transform.rotation = Quaternion.Euler(0f, 0f, currentRotation);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Rockman"))
        {
            GetComponent<AudioSource>().Play();
            isDead = true;
            animator.SetTrigger("JustDied");
            StartCoroutine(WaitForEndOfDeathAnim());
        }
    }

    IEnumerator WaitForEndOfDeathAnim()
    {
        // Initially used stateInfo.length but added extra time
        yield return new WaitForSeconds(0.24f);

        DeathMenu.SetActive(true);

        Time.timeScale = 0f;

        // Getting best times for all levels
        string[] bestTimes = timerManager.GetBestTimes();

        // Figure out which level we're in
        int levelIndex = -1;

        if (SceneManager.GetActiveScene().name == "Lvl1")
            levelIndex = 0;
        else if (SceneManager.GetActiveScene().name == "Lvl2")
            levelIndex = 1;
        else if (SceneManager.GetActiveScene().name == "Lvl3")
            levelIndex = 2;
        else if (SceneManager.GetActiveScene().name == "Lvl4")
            levelIndex = 3;
        else if (SceneManager.GetActiveScene().name == "Lvl5")
            levelIndex = 4;

        // Show that level’s best time only
        if (levelIndex >= 0)
            bestTimeText.text = bestTimes[levelIndex];
    }
}