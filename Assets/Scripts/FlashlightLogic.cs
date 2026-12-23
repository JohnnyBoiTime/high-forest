using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.LookDev;

public class FlashlightLogic : MonoBehaviour
{

    public bool isOn;
    private Light playerFlashlight;

      public Material skybox;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        skybox = RenderSettings.skybox;

        isOn = false;   

        playerFlashlight = GetComponent<Light>();
    
        playerFlashlight.intensity = 0f;     
    }

    // Turn on and off flashlight
    void Update()
    {

        // It is nighttime so enable usage of flashlight
        if (skybox.GetFloat("_Exposure") == 0f)
        {
            if (!isOn)
            {
                playerFlashlight.intensity = 0f;         
            }

            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                isOn = !isOn;
                playerFlashlight.intensity = 15f;
            }
        }
    }
}
