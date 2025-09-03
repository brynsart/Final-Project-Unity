using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerButton : MonoBehaviour
{
    public bool isButtonOn = false;
    public GameObject button;
    private Animator buttonanim;

    public GameObject door;
    private Animator dooranim;
    private bool hasOpened;

    private void Start()
    {
        buttonanim = GetComponent<Animator>();
        dooranim = door.GetComponent<Animator>();
    }
    private void Update()
    {
        if (isButtonOn)
        {
            if (!hasOpened)
            {
                dooranim.SetTrigger("Open");
                hasOpened = true;
            }   
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.attachedRigidbody != null)
        {
            if (other.CompareTag("Rockman") || other.CompareTag("Sword") || other.CompareTag("Grenade") || other.CompareTag("explosion"))
            {
                isButtonOn = true;
                buttonanim.SetTrigger("ButtonTrigger");
            }
        }
    }
}