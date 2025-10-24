using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Personaje : MonoBehaviour
{

    private float speed = 15f;
    public float MinSpeed = 15f;
    public float MaxSpeed = 25f;

    public float JumpForce = 2f;

    //camara
    public float Sensibility = 2f;
    public float LimitX = 45;
    public Transform cam;

    private float rotationX;
    private float rotationY;

    public bool EstaSuelo;
    private bool winer;

    private Rigidbody rb;

    //Zona de muerte y Spawn PJ

    public Transform SpawnPoint;

    //Audio

    private AudioSource sourceAudio;
    public AudioClip JumpAudio;
    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        sourceAudio = GetComponent<AudioSource>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        //Mover Personaje

        if (!winer && !UiManager.inst.Pause)
        {
            float x = Input.GetAxis("Horizontal");
            float y = Input.GetAxis("Vertical");

            if (Input.GetKey(KeyCode.LeftShift))
            {
                speed = MaxSpeed;
            }
            else
            {
                speed = MinSpeed;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }

            transform.Translate(new Vector3(x, 0, y) * Time.deltaTime * speed);

            // CAMaRA

            rotationX += -Input.GetAxis("Mouse Y") * Sensibility;
            rotationX = Mathf.Clamp(rotationX, -LimitX, LimitX);
            cam.localRotation = Quaternion.Euler(rotationX, 0, 0);

            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * Sensibility, 0);

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                UiManager.inst.ShowPauseScreen();
            }


        }

    }

    public void Jump()
    {
        if (EstaSuelo)
        {
            rb.AddForce(new Vector3(0, JumpForce, 0), ForceMode.Impulse);
            sourceAudio.PlayOneShot(JumpAudio);
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            EstaSuelo = true;
        }
        if (collision.gameObject.tag == "DeathZone")
        {
            transform.position = SpawnPoint.position;
        }

        if (collision.gameObject.tag == "End" && !winer)
        {
            UiManager.inst.ShowWinScreen();
            winer = true;
        }

    }

    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            EstaSuelo = false;
        }
    }
}
