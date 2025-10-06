using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class movement : MonoBehaviour
{
  
    [SerializeField] float mainThrust=100f;
    [SerializeField] float rotationThrust = 100f;//100
    [SerializeField] AudioClip mainEngine;
    [SerializeField] ParticleSystem mainFire;
    [SerializeField] ParticleSystem rightFire;
    [SerializeField] ParticleSystem leftFire;

    Rigidbody rb;
    AudioSource audioSource;
 bool isAlive;
     

   
    void Start()
    {
        rb = GetComponent<Rigidbody>();
     
        audioSource = GetComponent<AudioSource>();
    }
     
    void Update()
    {
        ProcessThrust();
        ProcessRotation();
    }
      void ProcessThrust()
    {
      if(Input.GetKey(KeyCode.Space))
        {
            rb.AddRelativeForce(Vector3.up *mainThrust*Time.deltaTime);
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(mainEngine);
            }
            if(!mainFire.isPlaying) { 
            mainFire.Play();
            }
        }
      else
            {
            audioSource.Stop();
            mainFire.Stop();
            }
    }
    void ProcessRotation()
    {
  if (Input.GetKey(KeyCode.A))
        {
            applyRotation(rotationThrust);
            if(!leftFire.isPlaying) { 
            leftFire.Play();}
           

        }
       else if (Input.GetKey(KeyCode.D))
        {
            applyRotation(-rotationThrust);
            if(!rightFire.isPlaying) { 
            rightFire.Play();}
            
        }
        else
        {
            rightFire.Stop();
            leftFire.Stop();
        }
    }
    private void applyRotation(float rotationThisFrame)
    {
        rb.freezeRotation = true;//freezing rotation so we can manually rotate
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.deltaTime);
        rb.freezeRotation = false;//take over
    }
}
