using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class collisionHandler : MonoBehaviour
{
    [SerializeField] float delay = 1f;
    [SerializeField] AudioClip congratsSFX;
    [SerializeField] AudioClip bumpSFX;
    [SerializeField] AudioSource audioSource;
    [SerializeField] ParticleSystem congratsParticles;
    [SerializeField] ParticleSystem bumpParticles;
    [SerializeField] GameObject fuel;
    bool isControlable = true;
    bool isColidable = true;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    void Update()
    {
        respondToDebugKeys();
    }
    void respondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            loadNextLevel();
        }
        else if (Keyboard.current.cKey.wasPressedThisFrame)//we use this because we want to press it only one time in any frame not want to press it again and again
        {
            isColidable = !isColidable; //makes it opposite if it is true then make it false and if it is false than make its true
        }
    }
    void OnCollisionEnter(Collision other)
    {
        if (isControlable == false || !isColidable) { return; }
        switch (other.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("All The Best");
                break;
            case "Finish":
                delayInChange();
                break;
            case "fuel":
                takeFuel();
                Destroy(fuel);
                break;
            default:
                delayInReload();
                break;
        }
    }
    void delayInReload()
    {
        isControlable = false;//means when we crash we don,t get any other features like audio and all
        audioSource.Stop();//stop every audio when we change or reload our game it stops the audiosource component
        audioSource.PlayOneShot(bumpSFX);
        bumpParticles.Play();
        GetComponent<movement>().enabled = false;
        Invoke("reloadScene", delay);//to make some delay when function is called
    }

    void delayInChange()
    {
        isControlable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(congratsSFX);
        congratsParticles.Play();
        GetComponent<movement>().enabled = false;
        Invoke("loadNextLevel", delay);
    }

    void loadNextLevel()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextScene == SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log("congrats you won! go back to starting");
            SceneManager.LoadScene(0);
        }
        else
        {
            SceneManager.LoadScene(nextScene);
        }

    }
    void reloadScene()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex; //this gives us active scene which we feed inside our unity's build scene,buildIndex gives us index of scene
        SceneManager.LoadScene(currentScene);
    }
    void takeFuel()
    {
        Debug.Log("you refuel your engine");
        
    }
    }
   

