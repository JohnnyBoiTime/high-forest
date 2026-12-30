using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ObjectiveText : MonoBehaviour
{

    public Text uiText;

    public ObjectiveManager currentObjectiveText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiText = GetComponent<Text>();
        uiText.text = currentObjectiveText.GetObjectiveText;
    }

    // Update the objective text.
    void Update()
    {
         uiText.text = currentObjectiveText.GetObjectiveText;
    }
}
