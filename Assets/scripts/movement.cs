using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour

{
    [SerializeField] InputAction thrust;//parameters
    [SerializeField] InputAction rotation;
    [SerializeField] float thrustStrength = 100f;//default value
    [SerializeField] float rotationStrength = 100f;//default value we can change it into inspector 
    [SerializeField] AudioClip mainEngine;//in this we store a spewcific clip of sound
    [SerializeField] AudioSource audioSource;
    [SerializeField] ParticleSystem mainThrustParticles;
    [SerializeField] ParticleSystem LeftThrustParticles;
    [SerializeField] ParticleSystem rightThrustParticles;

    Rigidbody rb;//cached refrences

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }
    void FixedUpdate()
    {// we use fixedupdate function cause we use physics in this so this is good to use fixedupdate in physics
        thrustPress();
        rotationPress();
    }

    private void thrustPress()
    {
        if (thrust.IsPressed())
        {
            startThrusting();
        }
        else
            {
                audioSource.Stop();
                mainThrustParticles.Stop();
            }
    }

    private void startThrusting()
    {
        //rb.AddRelativeForce(0, 100, 0);//we use realative force because we want that move this into it local direction and it takes vector3 arguments.
        rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);//we use time.fixedeltatime cause we use it in fixedUpdate.
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(mainEngine);//by this we paly a specific sound which we want to play
        }
        if (!mainThrustParticles.isPlaying)
        {
            mainThrustParticles.Play();
        }
    }

    private void rotationPress()
    {
        
            float rotationInput = rotation.ReadValue<float>();
            if (rotationInput < 0)
            {
                applyRotation(rotationStrength);
                if (!LeftThrustParticles.isPlaying)//it is because if phle se hi particle on h toh uske upr se phir on na ho jaye
                {
                    rightThrustParticles.Stop();//to make sure if we press right then left automatically stop
                    LeftThrustParticles.Play();
                }
            }
                else if (rotationInput > 0)
                {
                    // transform.Rotate(Vector3.back);
                    //  transform.Rotate(-Vector3.forward * rotationStrength * Time.fixedDeltaTime);//also write like this
                    applyRotation(-rotationStrength);
                if (!rightThrustParticles.isPlaying)
                {
                    LeftThrustParticles.Stop();
                    rightThrustParticles.Play();
                }
                }
        
                else//we can do this like this also because if we press left then automatically right is paused
               {
                    LeftThrustParticles.Stop();
                    rightThrustParticles.Stop();
               }
    }

    private void applyRotation(float rotateThisSide)
    {
        rb.freezeRotation = true;//stop the physics rootation on our player before click the button
        transform.Rotate(Vector3.forward * rotateThisSide * Time.fixedDeltaTime);
        rb.freezeRotation = false;//it is after clicking we release button then it make sure that physics again work on it.
        
    }
}

 
    