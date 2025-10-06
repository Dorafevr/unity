using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
   [SerializeField] float levelLoadDelay = 2f;
   [SerializeField] AudioClip success;
   [SerializeField] AudioClip crash;

    [SerializeField] ParticleSystem successP;
    [SerializeField] ParticleSystem crashP;
    AudioSource audioSource;
    bool isTransitioning=false;
    bool collisionDisable= false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        respondToDebug();

    }

    void respondToDebug()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            LoadNextLevel();
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
                collisionDisable = !collisionDisable;//toggle collision //dissable collision

        }
    }
    private void OnCollisionEnter(Collision other)
    {
        if (isTransitioning || collisionDisable) { return; }
        switch (other.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Friendly object collided.");
                break;

            case "finish":
                StartSuccess();
                break;

            /*case "Fuel":
                Debug.Log("Fuel collected.");
                break;*/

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
        GetComponent<Collider>().enabled = false;
        Invoke("LoadNextLevel", levelLoadDelay);

    }
    void StartCrashSequence()
    {
        isTransitioning = true;
        audioSource.Stop();
        audioSource.PlayOneShot(crash);
        crashP.Play();

        GetComponent<movement>().enabled = false;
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

        // Wrap around to the first level if we exceed the available levels
        if (nextSceneLevel >= SceneManager.sceneCountInBuildSettings)
        {
            nextSceneLevel = 0;
        }

        SceneManager.LoadScene(nextSceneLevel);
    }
}
