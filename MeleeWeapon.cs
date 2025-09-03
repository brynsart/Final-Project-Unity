using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class MeleeWeapon : MonoBehaviour
{

    [SerializeField]
    private int damageAmount = 20;
    // Ref to player controller script
    private PlayerController playerController;
    // Rigid body on rockman
    private Rigidbody2D rb;

    private MeleeManager meleeManager;
    // Direction the player needs to go after collision between sword and obj
    private Vector2 direction;
    // If the player should move after weapon collision with obj
    private bool collided;
    // Determines if weapon swipe is down to go against gravity
    private bool downStrike;

    private new Renderer renderer;

    public float maxSpeed;

    public float speedMultiplier = 1.5f;
    public float speedBoostDuration = 0.5f;

    public AudioSource swordSound1;

    private int randomNumber;
    // Start is called before the first frame update
    void Start()
    {
        renderer = GetComponent<Renderer>();
        // Ref to this script on rockman parent to the swordtrail
        playerController = GetComponentInParent<PlayerController>();
        rb = GetComponentInParent<Rigidbody2D>();
        meleeManager = GetComponentInParent<MeleeManager>();
    }

    private void Update()
    {
        randomNumber = Random.Range(1, 3);
    }
    private void FixedUpdate()
    {
        // Fixed Update for physics calculations
        // Using the rb addforce method to move rockman after sword collision
        HandleMovement();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (randomNumber == 1)
        {
            GetComponents<AudioSource>()[0].Play();
        }
        else
        {
            GetComponents<AudioSource>()[1].Play();
        }
        // Checking if the weapon collides with object with enemy states script
        if (collision.GetComponent<EnemyStates>())
        {
            // Method that checks which direction to apply force post collision
            HandleCollision(collision.GetComponent<EnemyStates>());
            GetComponent<AudioSource>().Play();
        }
        if (collision.CompareTag("Grenade"))
        {
            Rigidbody2D grenadeRb = collision.GetComponent<Rigidbody2D>();

            Vector2 knockbackDirection = Vector2.zero;

            // Determine direction based on swipe direction
            if (Input.GetAxis("Vertical") > 0)
            {
                // Upward swipe (propel grenade upwards)
                knockbackDirection = Vector2.up;
            }
            else if (Input.GetAxis("Vertical") < 0 && !playerController.isGrounded)
            {
                // Downward swipe (propel grenade downward)
                knockbackDirection = Vector2.down;
            }
            else if (playerController.facingLeft)
            {
                // Forward swipe when facing left (propel grenade left)
                knockbackDirection = Vector2.left;
            }
            else
            {
                // Forward swipe when facing right (propel grenade right)
                knockbackDirection = Vector2.right;
            }

            // Add some upward force for forward strikes
            if (knockbackDirection == Vector2.left || knockbackDirection == Vector2.right)
            {
                knockbackDirection += Vector2.up * 0.2f;  // Slight upward force for forward strikes
            }

            // Applying the force to the grenade
            grenadeRb.AddForce(knockbackDirection * meleeManager.defaultForce/40, ForceMode2D.Impulse);
        }
    }

    private void HandleCollision(EnemyStates objHealth)
    {
        // If down attack
        if (objHealth.giveUpwardForce && Input.GetAxis("Vertical") < 0 && !playerController.isGrounded)
        {
            direction = Vector2.up;
            downStrike = true;
            collided = true;
        }
        // If up attack
        if (Input.GetAxis("Vertical") > 0 && !playerController.isGrounded)
        {
            direction = Vector2.down;
            collided = true;
        }
        // If standard melee attack
        if ((Input.GetAxis("Vertical") <= 0 && playerController.isGrounded) || Input.GetAxis("Vertical") == 0)
        {
            // Checks if player facing left
            if (playerController.facingLeft)
            {
                // Sets direction variable to right to send rockman to right
                direction = Vector2.right;
            }
            else
            {
                direction = Vector2.left;
            }
            collided = true;
        }
        // Deals damage in amount of damage amount
        objHealth.Damage(damageAmount);

        playerController.StartSpeedBoost(speedMultiplier, speedBoostDuration);
        // Reset for bools
        StartCoroutine(NotColliding());
    }

    // Method that makes sure there should be movement from a melee attack and applies the force in the right direction
    private void HandleMovement()
    {
        if (collided)
        {
            if(downStrike)
            {
                rb.AddForce(direction * meleeManager.upwardsForce);
                if (rb.velocity.y > maxSpeed)
                {
                    rb.velocity = new Vector2(rb.velocity.x, maxSpeed);
                }
            }
            else
            {
                rb.AddForce(direction * meleeManager.defaultForce);
            }
        }
    }

    // Reset bools coroutine
    private IEnumerator NotColliding()
    {
        // Waits time
        yield return new WaitForSeconds(meleeManager.movementTime);
        collided = false;
        downStrike = false;
    }
}