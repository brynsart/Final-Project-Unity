using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootstepManager : MonoBehaviour
{
    public GameObject stepParticle;

    public Transform leftFootPos;
    public Transform rightFootPos;

    private float rockParticleLifetime = 1f;
    // Method to play the footstep sound

    public void LeftFootStep()
    {
        PlayFootstepSound();
        TriggerFootstepParticle(leftFootPos.position);
    }
    public void RightFootStep()
    {
        PlayFootstepSound();
        TriggerFootstepParticle(rightFootPos.position);
    }
    private void PlayFootstepSound()
    {
        GetComponents<AudioSource>()[3].Play();
    }

    // Method to trigger the particle effect at the foot's position
    private void TriggerFootstepParticle(Vector3 footPosition)
    {
        GameObject particleClone = Instantiate(stepParticle, footPosition, Quaternion.identity);
        Destroy(particleClone, rockParticleLifetime);
    }
}