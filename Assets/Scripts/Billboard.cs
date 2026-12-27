using UnityEngine;

// Makes sure E prompt faces the player
public class Billboard : MonoBehaviour
{

    private Camera playerCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCamera = Camera.main;
    }

    // Render E prompt last
    void LateUpdate()
    {
        if (playerCamera != null)
        {
            transform.rotation = playerCamera.transform.rotation;
        }
    }
}
