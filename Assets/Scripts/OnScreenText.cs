using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class OnScreenText : MonoBehaviour
{

    public Material skybox;

    public Text uiText;
    public bool fWasPressed;
    public InputActionReference lookAround;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skybox = RenderSettings.skybox;
        uiText = GetComponent<Text>();
        uiText.text = string.Empty;
    }

    // Update is called once per frame
    void Update()
    {
        if (fWasPressed)
        {
        }
          // It is nighttime so let player know they can
          // toggle the flashlight
        if (!fWasPressed && skybox.GetFloat("_Exposure") == 0f)
        {
           uiText.text = "Press F to toggle flashlight";

           if (Keyboard.current.fKey.isPressed)
            {
                uiText.text = string.Empty;
                fWasPressed = true;
            }
        }

         if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Player input while game is paused.
            if (Time.timeScale == 0f)
            {

                if (Keyboard.current.qKey.wasPressedThisFrame)
                {
                    Application.Quit();
                }

                Time.timeScale = 1f;
                lookAround.action.Enable();
                Cursor.lockState = CursorLockMode.Locked;
                uiText.text = string.Empty;
            }

            // Player paused the game, showing the paused text.
            else
            {
                Time.timeScale = 0f;
                uiText.text = "Game Paused! Press Esc again to unpause or press Q to quit.";
                lookAround.action.Disable();
                Cursor.lockState = CursorLockMode.None;
            }
        }
    }
}
