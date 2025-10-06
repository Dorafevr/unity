using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class colF : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 2f;
    [SerializeField] AudioClip success;
    [SerializeField] AudioClip crash;

    [SerializeField] ParticleSystem successP;
    [SerializeField] ParticleSystem crashP;
    [SerializeField] Animator animator;  
   

    AudioSource audioSource;
    Rigidbody rb;  
    bool isTransitioning = false;
    bool collisionDisable = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();  
        rb = GetComponent<Rigidbody>();  
    }

    void Update()
    {
        RespondToDebug();
    }

    void RespondToDebug()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            LoadNextLevel();
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            collisionDisable = !collisionDisable;  
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (isTransitioning || collisionDisable) return;

        switch (other.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Friendly object collider.");
                break;

            case "finish":
                StartSuccess();
                break;

            default:
                StartCrashSequence();
                break;
        }
    }

    void StartSuccess()
    {
        isTransitioning = true;
        audioSource.Stop();
        audioSource.PlayOneShot(success);
        successP.Play();
        animator.SetTrigger("Finish");  
       // rb.isKinematic = true;
        GetComponent<Collider>().enabled = false;
        GetComponent<moveF>().enabled = false;

        Invoke("LoadNextLevel", levelLoadDelay);
    }

    void StartCrashSequence()
    {
        isTransitioning = true;
        audioSource.Stop();
        audioSource.PlayOneShot(crash);
        crashP.Play();

        animator.SetTrigger("Crash"); 

        // Disable the Rigidbody physics after crash
        //rb.isKinematic = true;
        GetComponent<moveF>().enabled = false;
        Invoke("ReloadLevel", levelLoadDelay);
    }

    private void ReloadLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    private void LoadNextLevel()
    {
        int nextSceneLevel = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneLevel >= SceneManager.sceneCountInBuildSettings)
        {
            nextSceneLevel = 0;
        }

        SceneManager.LoadScene(nextSceneLevel);
    }

    public void RestartLevel()
    {
        ReloadLevel();
    }

    public void PlayGame()
    {
        isTransitioning = false;
       // rb.isKinematic = false;
        GetComponent<Collider>().enabled = true;
        GetComponent<moveF>().enabled = true;
    }

    public void NextLevel()
    {
        LoadNextLevel();
    }
}
