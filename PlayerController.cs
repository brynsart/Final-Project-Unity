using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{

    private Rigidbody2D rb;
    public float speed;
    private float moveInput;

    public bool isGrounded;
    public Transform feetPos;
    public float Radius;
    public LayerMask GroundLayer;
    public float jumpForce;

    private float jumpTimeCount;
    public float jumpTime;
    private bool isJumping;

    private Animator anim;

    // Allows access to this Sword Swing Direction
    public Vector2 SwordSwingDirection { get; private set; }
    public bool SwordSwinging { get; private set; }

    public bool facingLeft;

    // External force applied by explosion
    private Vector2 externalForce;
    public float decayRate = 1f;
    public float groundedDecayRate = 4f; // Faster decay rate when grounded

    // Maximum velocity cap for the player
    public float maxVelocity = 75f;

    // Ref to sawspin so if player dies then no animations can play same for in grenade and melee manager
    public SawSpin sawSpinScript;

    private float speedMultiplier = 1f;
    private float speedBoostEndTime = 0f;

    public GameObject auraObj;

    public GameObject PauseMenu;

    // Start is called before the first frame update
    void Start()
    {
        sawSpinScript = GameObject.FindObjectOfType<SawSpin>();
        Time.timeScale = 1f;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        moveInput = Input.GetAxis("Horizontal");
        
        // Player input movement
        Vector2 playerMovement = new Vector2(moveInput * speed * speedMultiplier, rb.velocity.y);

        // Combination of player movement and external force
        rb.velocity = new Vector2(playerMovement.x + externalForce.x, rb.velocity.y);

        // Adjusting decay rate based on grounded state
        float currentDecayRate = isGrounded ? groundedDecayRate : decayRate;

        // Decay of the external force so it isnt applied perpetually
        externalForce = Vector2.Lerp(externalForce, Vector2.zero, Time.fixedDeltaTime * currentDecayRate);

        // Cap the characters velocity if it exceeds the maximum velocity
        rb.velocity = Vector2.ClampMagnitude(rb.velocity, maxVelocity);

        if (Time.time > speedBoostEndTime)
        {
            speedMultiplier = 1f;
            auraObj.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) // to reload scene if player wants to
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        // Left and right facing check
        if (transform.eulerAngles.y == 0)
        {
            facingLeft = false;
        }
        else
        {
            facingLeft = true;
        }

        // Reset SwordSwinging at the end of the frame
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1.0f)
        {
            SwordSwinging = false;
        }

        // Checking if rockman grounded
        isGrounded = Physics2D.OverlapCircle(feetPos.position, Radius, GroundLayer);

        // Checking if idle play idle if running play running anim
        if (moveInput == 0)
        {
            anim.SetBool("currRunning", false);
        } else
        {
            anim.SetBool("currRunning", true);
        }

        // Flips rockman if left or right movement
        if(moveInput > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        } else if (moveInput < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }

        // Jumps if grounded and space pressed
        if (isGrounded == true && Input.GetKeyDown(KeyCode.Space) && sawSpinScript.isDead == false)
        {
            anim.SetTrigger("Takeoff");
            isJumping = true;
            jumpTimeCount = jumpTime;
            rb.velocity = Vector2.up * jumpForce;
        }

        // Checks if rockman is grounded to see if takeoff or landing animation should be played
        if (!isGrounded)
        {
            anim.SetBool("currJumping", true);
        } else
        {
            anim.SetBool("currJumping", false);
        }

        // Keeps jumping if space is held down and rockman is jumping until the jump time is less than 0 so jump has ran out
        if(Input.GetKey(KeyCode.Space) && isJumping == true)
        {
            if(jumpTimeCount > 0)
            {
                rb.velocity = Vector2.up * jumpForce;
                jumpTimeCount -= Time.deltaTime;
            }
            else
            {
                isJumping = false;
            }
        }

        // Sets isJumping to false when space is released so rockman stops the jump
        if (Input.GetKeyUp(KeyCode.Space))
        {
            isJumping = false;
        }

        // Pausing functionality
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }

    }

    public void StartSpeedBoost(float multiplier, float duration)
    {
        auraObj.SetActive(true);
        speedMultiplier = multiplier;
        speedBoostEndTime = Time.time + duration;
    }

    // Method to be called when an external force is applied
    public void ApplyExternalForce(Vector2 force, ForceMode2D mode)
    {
        // Directly adding force to the Rigidbody
        rb.AddForce(force, mode);

        // Add the force to the external force vector for combined velocity calculation
        externalForce += force;

        // Cap the characters velocity after applying the force
        rb.velocity = Vector2.ClampMagnitude(rb.velocity, maxVelocity);
    }

    private void ToggleMenu()
    {
        bool isActive = PauseMenu.activeSelf;

        if (!isActive)
        {
            // Open the menu
            PauseMenu.SetActive(true);
            Time.timeScale = 0f;  // pause the game
        }
        else
        {
            // Close the menu
            PauseMenu.SetActive(false);
            Time.timeScale = 1f;  // resume the game
        }
    }
}