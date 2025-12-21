using UnityEngine;
using UnityEngine.InputSystem;

public class quitGAme : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.escapeKey.isPressed)
        {
            Debug.Log("you Exit The game");
            Application.Quit();
        }
    }
}
