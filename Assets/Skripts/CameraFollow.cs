using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player; // Assign the player's Transform in the inspector
    [SerializeField] private Vector3 offset;   // You can change this to set how far back the camera should be from the player

    void Update()
    {
        // Check if the player exists to avoid errors if the player is not found
        if (player != null)
        {
            // Set the position of the camera each frame to be the position of the player plus the offset
            transform.position = player.position + offset;
        }
    }
}
