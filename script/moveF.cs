using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class moveF : MonoBehaviour
{
    [SerializeField] float mainThrust = 100f;
    [SerializeField] float rotationThrust = 100f;
    [SerializeField] AudioClip mainEngine;
    [SerializeField] ParticleSystem mainFire;
    [SerializeField] Animator animator; 

    Rigidbody rb;
    AudioSource audioSource;
    bool isAlive = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();  
    }

    void Update()
    {
        if (isAlive)
        {
            ProcessThrust();
            ProcessRotation();
        }
    }

    void ProcessThrust()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            rb.AddRelativeForce(Vector3.up * mainThrust * Time.deltaTime);
          
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(mainEngine);
            }
            if (!mainFire.isPlaying)
            {
                mainFire.Play();
            }
            animator.SetBool("isFlying", true);
        }
        else
        {
            audioSource.Stop();
            mainFire.Stop();
            animator.SetBool("isFlying", false);
        }
    }

    void ProcessRotation()
    {
        if (Input.GetKey(KeyCode.A))
        {
            ApplyRotation(rotationThrust);
            
        }
        else if (Input.GetKey(KeyCode.D))
        {
            ApplyRotation(-rotationThrust);
        }
       }

    private void ApplyRotation(float rotationThisFrame)
    {
        rb.freezeRotation = true;  
        transform.Rotate(-Vector3.right * rotationThisFrame * Time.deltaTime);
        rb.freezeRotation = false;  
    }
}
