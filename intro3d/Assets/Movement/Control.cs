using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Control : MonoBehaviour
{
    Rigidbody m_rb;
    CharacterController m_cc;

    Vector3 m_vel = Vector3.zero;
    // float m_rot

    private float SPEED = 7.0f;
    private float GRAVITY = 20.0f;
    private float JUMP_SPEED = 20.0f;

    void Start()
    {
        m_rb = GetComponent<Rigidbody>();
        m_cc = GetComponent<CharacterController>();

    }

    void Update()
    {
        if(m_cc.isGrounded){

            Vector3 vel = transform.forward * Input.GetAxis("Vertical") + 
            transform.right * Input.GetAxis("Horizontal") * 
            SPEED;

            if(Input.GetAxis("Jump") > 0) {
                m_vel += Vector3.up * JUMP_SPEED;
            }
       }else{
            m_vel += Vector3.down * GRAVITY * Time.deltaTime;
       }
            m_cc.Move(m_vel * Time.deltaTime);


            // m_rot += Input.GetAxis("Mouse X");
            // transform.Rotate(new UnityEngine.Vector3(0.0f, m_rot, 0.0f));
    }
}
