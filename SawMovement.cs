using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SawMovement : MonoBehaviour
{
    public Vector2 moveSpeed;
    private Vector2 position;
    public bool xMover = false;
    public bool yMover = true;
    private bool isChangingDirection = false;

    // Start is called before the first frame update
    void Start()
    {
        position = transform.position;
        if (xMover)
        {
            moveSpeed = new Vector2(1, 0);
        }
        else if (yMover)
        {
            moveSpeed = new Vector2(0, 1);
        }
    }

    // Update is called once per frame
    void Update()
    {
        position += moveSpeed * Time.deltaTime;
        transform.position = position;
        if(!isChangingDirection)
        {
            StartCoroutine(SawChangeDirection());
        }
    }

    IEnumerator SawChangeDirection()
    {
        isChangingDirection = true;
        yield return new WaitForSeconds(5);
        moveSpeed = moveSpeed * -1;
        isChangingDirection = false;
    }
}