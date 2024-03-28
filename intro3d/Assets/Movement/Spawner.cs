using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 currPosition;
    private Vector3 newPosition;
    private float points = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currPosition = transform.position;

    }

    void Update()
    {
        currPosition = transform.position;

        if(currPosition.x < 0 || currPosition.x > 1000 || currPosition.z < 0 || currPosition.z > 1000 ){
            Debug.Log("You Lose");
            // call disableComps to untrigger cube
            disableComps();
            
    }

    }

    void disableComps(){
        gameObject.SetActive(false);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            System.Random rnd = new System.Random();
            int num = rnd.Next(1, 41);

            // Determine the direction based on the random number
            if (num <= 10)
                newPosition = currPosition + Vector3.left * 10f; // 1-10, move left
            else if (num <= 20)
                newPosition = currPosition + Vector3.right * 10f; // 11-20, move right
            else if (num <= 30)
                newPosition = currPosition + Vector3.forward * 10f; // 21-30, move forward
            else
                newPosition = currPosition + Vector3.back * 10f; // 31-40, move backward

            // Move the cube to the new position
            rb.MovePosition(newPosition);
            currPosition = newPosition;


            points +=10;
            Debug.Log("Points: " + points);
        }
    }
}
