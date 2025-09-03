using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamFollow : MonoBehaviour
{
    public Transform rockmanpos;
    public Vector3 offset;

    // Update is called once per frame
    void Update()
    {
        transform.position = rockmanpos.position + offset;
    }
}