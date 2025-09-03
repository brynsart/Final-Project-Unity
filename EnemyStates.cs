using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStates : MonoBehaviour
{
    // If enemy damageable
    [SerializeField] // This keeps a variable private but still shows up in unity editor
    private bool damageable = true;
    [SerializeField]
    private int healthAmount = 100;
    // Invinc frames for enemies to make sure attack only hits once
    [SerializeField]
    private float invulnerabilityTime = .2f;
    // To see if char can go up
    public bool giveUpwardForce = true;
    // To see if enemy can still be hit (has hp)
    private bool cannotbehit;
    private int currentHealth;

    // Start is called before the first frame update
    void Start()
    {   // Setting currhealth to the health amount of object
        currentHealth = healthAmount;   
    }

    public void Damage(int damage)
    {
        if (damageable && !cannotbehit && currentHealth > 0)
        {
            // Sets hashp to true
            cannotbehit = true;

            // Deals the damage
            currentHealth -= damage;

            if (currentHealth <= 0)
            {
                currentHealth = 0;
                // Removes game object from scene maybe i will make a death anim
                gameObject.SetActive(false);
            } else
            {
                // Coroutine runs to allow enemy to receive damage
                StartCoroutine(TurnOffHasHP());
            }
        }
    }

    private IEnumerator TurnOffHasHP()
    {
        // Wait num of invinc frames
        yield return new WaitForSeconds(invulnerabilityTime);
        // Allow enemy to be able to be hit again
        cannotbehit = false;
    }
}