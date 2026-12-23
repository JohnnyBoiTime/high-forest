using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class OnScreenText : MonoBehaviour
{

    public Material skybox;

    public Text uiText;
    public bool fWasPressed;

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
    }
}
