using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    public Transform cameraTransform;
    public float parallaxMultiplier;
    private Vector3 previousCamPos;
    // Start is called before the first frame update
    void Start()
    {
        previousCamPos = cameraTransform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 deltaMovement = cameraTransform.position - previousCamPos;
        transform.position += deltaMovement * parallaxMultiplier;
        previousCamPos = cameraTransform.position;
    }
}