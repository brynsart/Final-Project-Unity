using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrenadeThrow : MonoBehaviour
{
    // The grenade prefab to instantiate
    public GameObject grenadePrefab;

    // The spawn pos transform for the positioning of the grenade
    public Transform grenadespawnpos;

    private bool GrenadeThrown;

    private Animator anim;

    public Animator rockmanAnimator;

    public GameObject explosionPrefab; // has the explosion animation attatched

    public float grenadeThrowForce;
    public float timeBetweenThrows;
    private float nextThrowTime;

    public float explosionDelay = 4f;
    public float explosionRadius = 5f;
    public float explosionForce = 100f;

    public SawSpin sawSpinScript;

    // Start is called before the first frame update
    void Start()
    {
        sawSpinScript = GameObject.FindObjectOfType<SawSpin>();
        anim = rockmanAnimator.GetComponent<Animator>();
        nextThrowTime = Time.deltaTime;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(1) && sawSpinScript.isDead == false)
        {
            GrenadeThrown = true;
        }
        else
        {
            GrenadeThrown = false;
        }
        if (GrenadeThrown && Input.GetAxis("Vertical") == 0)
        {
            if (nextThrowTime < Time.time)
            {
                anim.SetTrigger("GrenadeTrigger");
                Vector2 throwDirection = grenadespawnpos.right;
                ThrowGrenade(throwDirection);
                nextThrowTime = Time.time + timeBetweenThrows;
            }
            
        }
        if (GrenadeThrown && Input.GetAxis("Vertical") < 0)
        {
            if (nextThrowTime < Time.time)
            {
                anim.SetTrigger("GrenadeTriggerDown");
                Vector2 throwDirection = -grenadespawnpos.up; // Negative up for downward direction
                ThrowGrenade(throwDirection);
                nextThrowTime = Time.time + timeBetweenThrows;
            }

        }
        if (GrenadeThrown && Input.GetAxis("Vertical") > 0)
        {
            if (nextThrowTime < Time.time)
            {
                anim.SetTrigger("GrenadeTriggerUp");
                Vector2 throwDirection = grenadespawnpos.up;
                ThrowGrenade(throwDirection);
                nextThrowTime = Time.time + timeBetweenThrows;
            }
        }
    }

    void ThrowGrenade(Vector2 direction)
    {
        GameObject grenade = Instantiate(grenadePrefab, grenadespawnpos.position, grenadespawnpos.rotation);

        Rigidbody2D rb = grenade.GetComponent<Rigidbody2D>();
        rb.AddForce(direction * grenadeThrowForce, ForceMode2D.Impulse); // Impulse good for forces applied in 2D instantaneous force so works well for the throw rather than a continuous force
        StartCoroutine(ExplodeDelay(grenade));
    }

    IEnumerator ExplodeDelay(GameObject grenade)
    {
        yield return new WaitForSeconds(explosionDelay);

        GameObject explosion = Instantiate(explosionPrefab, grenade.transform.position, Quaternion.identity);

        // Triggering the actual explosion anim
        Animator explosionAnim = explosion.GetComponent<Animator>();
        explosionAnim.SetTrigger("explosiontrigger");

        GetComponents<AudioSource>()[0].Play();
        // Function that will create the explosion at the position of the grenade
        Explode(grenade.transform.position);
        
        // Destroying the grenade object after explosion
        Destroy(grenade);

        // Destroying the explosion object after animation completes
        Destroy(explosion, explosionAnim.GetCurrentAnimatorStateInfo(0).length);
    }

    void Explode(Vector2 explosionEpicentre)
    {
        // Getting all the colliders within the explosion radius and storing it in an array
        Collider2D[] colliders = Physics2D.OverlapCircleAll(explosionEpicentre, explosionRadius);

        foreach (Collider2D collider in colliders)
        {
            // Checking if the collider has a rb2D so only affects those gameobjects
            Rigidbody2D rb = collider.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                if(collider.CompareTag("Rockman"))
                {
                    // Calculating the direction from explosion to obj
                    Vector2 direction = rb.position - explosionEpicentre;

                    // Calculating the distance from the explosion
                    float distance = direction.magnitude;

                    // Normalise the direction vector
                    direction.Normalize(); // Allows application of a force that is independent of the distance but maintains the direction

                    // Calculate the force to apply, inversely proportional to the disatnce i.e if distance smaller force greater
                    float force = explosionForce / Mathf.Max(distance, 0.4f); // To prevent div by 0 and too high a force

                    // Call ApplyExternalForce on the PlayerController to apply the force
                    PlayerController player = rb.GetComponent<PlayerController>();
                    if (player != null) // jic
                    {
                        player.ApplyExternalForce(direction * force, ForceMode2D.Impulse);
                    }
                } else if (collider.CompareTag("explosion"))
                {
                    break;
                }
                else if(collider.CompareTag("Grenade"))
                {
                    // needs to be less so grenade doesnt go too fast

                    // Calculating the direction from the explosion to the obj
                    Vector2 direction = rb.position - explosionEpicentre;

                    // Calculating the distance from the explosion
                    float distance = direction.magnitude;

                    // Normalize the direction vector
                    direction.Normalize();

                    // Calculate the force to apply, inversely proportional to the distance 2.0 cap so it doesnt scale too high dividing by larger cap
                    float force = explosionForce / Mathf.Max(distance, 2f);

                    // Apply the force to rb2D
                    rb.AddForce(direction * force/2, ForceMode2D.Impulse);
                }
                else
                {
                    // Calculating the direction from the explosion to the obj
                    Vector2 direction = rb.position - explosionEpicentre;

                    // Calculat the distance from the explosion
                    float distance = direction.magnitude;

                    // Normalize the direction vector
                    direction.Normalize();

                    // Calculate the force to apply, inversely proportional to the distance
                    float force = explosionForce / Mathf.Max(distance, 0.1f);

                    // Apply the force to rb2D
                    rb.AddForce(direction * force, ForceMode2D.Impulse);
                }
            }
        }
    }
} // Issue with character only being sent up by explosion rather than in the correct direction up right left
  // was due to how horizontal movement was being calculated only using movement input so had to make it so if there was an external force that is applied to the rigid body's velocity and if the player is still using input that is compounded onto the external force to increase the velocity