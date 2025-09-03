using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class MeleeManager : MonoBehaviour
{

    // Default force applied
    public float defaultForce = 300;
    // Upward force more to go against gravity
    public float upwardsForce = 600;
    // How long player should move while force is being applied
    public float movementTime = .1f;
    // Input detection to see if the button to perform a melee attack has been pressed
    private bool meleeAttack;
    // The animator on the sword
    private Animator swordTrail;

    private Animator anim;

    // Reference to the Rockman's animator
    public Animator rockmanAnimator;

    private PlayerController playerController;

    public GameObject playerControllerObject;

    public SawSpin sawSpinScript;

    public float timeBetweenSwipes;
    private float nextSwipeTime;

    private bool isFirstSwipe = true; // to track whether to do first or second swipe
    // Start is called before the first frame update
    void Start()
    {
        sawSpinScript = GameObject.FindObjectOfType<SawSpin>();
        anim = rockmanAnimator.GetComponent<Animator>();

        playerController = playerControllerObject.GetComponent<PlayerController>();
        //The animator on the sword
        swordTrail = GetComponentInChildren<MeleeWeapon>().gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // Matches what part of player controller did
        CheckInput();
    }

    private void CheckInput()
    {
        if (Input.GetMouseButtonDown(0) && sawSpinScript.isDead == false)
        {
            if (nextSwipeTime < Time.time)
            {
                int randomNumber = Random.Range(1, 3);
                if (isFirstSwipe || randomNumber == 1)
                {
                    meleeAttack = true;
                    GetComponents<AudioSource>()[1].Play();
                    nextSwipeTime = timeBetweenSwipes + Time.time;

                    HandleSwipe();
                } else
                {
                    meleeAttack = true;
                    GetComponents<AudioSource>()[2].Play();
                    nextSwipeTime = timeBetweenSwipes + Time.time;

                    HandleSwipe();
                }
            }
        } else
        {
            meleeAttack = false;
        }
    }
    private void HandleSwipe()
    {
        // If melee attack is true and up        
        if (meleeAttack && Input.GetAxis("Vertical") > 0)
        {
            TriggerSwipeAnimations("UpSwinging", "UpwardSwipe");
        }
        // If melee attack is true and down whilst in air
        if (meleeAttack && Input.GetAxis("Vertical") < 0 && !playerController.isGrounded)
        {
            TriggerSwipeAnimations("DownSwinging", "DownwardSwipe");
        }
        // If melee attack is true and no direction pressed or down and grounded
        if ((meleeAttack && Input.GetAxis("Vertical") == 0)
            //OR if melee attack is true and pressing down while grounded
            || meleeAttack && (Input.GetAxis("Vertical") < 0 && playerController.isGrounded))
        {
            TriggerSwipeAnimations("ForwardSwinging", "ForwardSwipe");
        }
    }

    private void TriggerSwipeAnimations(string triggerArmMove, string swordSwipeTrigger)
    {
        string animatorTrigger = triggerArmMove;
        string swordTrigger = isFirstSwipe ? swordSwipeTrigger : $"{swordSwipeTrigger}Alt";

        anim.SetTrigger(animatorTrigger);
        swordTrail.SetTrigger(swordTrigger);

        isFirstSwipe = !isFirstSwipe;
    }
}