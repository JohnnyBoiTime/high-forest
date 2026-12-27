using UnityEngine;
using UnityEngine.InputSystem;

public class Trigger : MonoBehaviour
{

    private AudioSource audioSource;
    private bool PlayerInRange = false;

    // On script start find audio
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Every frame check if player presses E.
    private void Update()
    {
          if (PlayerInRange == true &&
        Keyboard.current != null &&
        Keyboard.current.eKey.wasPressedThisFrame)
    {
     //   Debug.Log("Playing audio");
        audioSource.Play();
    }
    
    }

    // Player is in range.
    private void OnTriggerEnter(Collider other)
    {
  Debug.Log("Touching: " + other.gameObject.name);

    if (other.CompareTag("Player"))
    {
      //  Debug.Log("Touching player");
        PlayerInRange = true;
    }
    }

    // Player is out of range.
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInRange = false;
        }
    }

}
