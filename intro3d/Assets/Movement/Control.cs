using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Control : MonoBehaviour
{
    CharacterController m_cc;
    Camera mainCamera;

    private float SPEED = 20.0f;
    private float VERTICAL_SPEED = 15.0f;

    private float sensitivity = 10.0f; // Mouse sensitivity 

    private float lastWPressTime; //Double Tap
    private bool speeding = false;

    void Start()
    {
        m_cc = GetComponent<CharacterController>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        // Camera rotation based on mouse input
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        transform.Rotate(Vector3.up * mouseX);

        // Movement based on input
        Vector3 horizontalMovement = new Vector3(Input.GetAxis("Horizontal"), 0.0f, Input.GetAxis("Vertical")) * SPEED;
        horizontalMovement = transform.TransformDirection(horizontalMovement);

        //holding down shift
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if(!speeding){
            SPEED = 25.0f;
            VERTICAL_SPEED = 15.0f;
            }

            // double speed
            if (Input.GetKeyDown(KeyCode.W))
            {
                if (Time.time - lastWPressTime < 0.5f)  // Check if time between key presses is less than 0.5 seconds
                {
                    // Debug.Log("Double tap W");
                    speeding = true;

                }
                lastWPressTime = Time.time;  // Update the last W key press time
            }
            else if(Input.GetKeyUp(KeyCode.LeftShift)){
                speeding = false;
                Debug.Log("should slow");
            }

            if(speeding){
                    SPEED = 100.0f;
                    VERTICAL_SPEED = 80.0f;
            }

        }
        else if (!(Input.GetKey(KeyCode.LeftShift)))
        {
            SPEED = 5.0f;
            VERTICAL_SPEED = 1.0f;
            speeding = false;
        }

        // Vertical movement
        Vector3 verticalMovement = Vector3.zero;

        if (Input.GetKey(KeyCode.Space))
        {
            verticalMovement = Vector3.up * VERTICAL_SPEED;
        }
        else if (Input.GetKey(KeyCode.LeftControl))
        {
            verticalMovement = Vector3.down * VERTICAL_SPEED;
        }

        // movement
        Vector3 Movement = horizontalMovement + verticalMovement;

        // Apply movement to the character controller
        m_cc.Move(Movement * Time.deltaTime);

        // Debug.Log("SPEED: " + SPEED);
    }
}
