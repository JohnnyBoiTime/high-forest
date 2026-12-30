using UnityEngine;
using UnityEngine.InputSystem;

// Applied to objects the player can pick up.
public class PlayerItemInteraction : MonoBehaviour
{

    public GameObject interactionPromptE;
    public float distancetoInteract = 3f;
    private Camera playerCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCamera = Camera.main;
        interactionPromptE.SetActive(false);
    }

    // See if a pickupable object is in range.
    void Update()
    {
        if (playerCamera == null)
        {
            return;
        }

        Ray lineOfSight = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        bool lookingAtObject = false;

        if (Physics.Raycast(lineOfSight, out RaycastHit hit,
            distancetoInteract))
        {

    lookingAtObject = hit.collider.GetComponentInParent<PlayerItemInteraction>() == this;

        }



        if (lookingAtObject)
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
            interactionPromptE.SetActive(lookingAtObject);

                Destroy(gameObject);
            }
        }
    }
}
