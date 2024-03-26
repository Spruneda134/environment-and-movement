using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 currPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        currPosition = transform.position;
    }

    void Update()
    {
        currPosition = transform.position;

    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

                Vector3 newPosition = currPosition + Vector3.right * 10f;

                // Move the cube to the new position
                rb.MovePosition(newPosition);
                currPosition = newPosition;

        }
    }
}
