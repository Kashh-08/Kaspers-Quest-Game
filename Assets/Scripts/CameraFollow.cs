using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;  // The player transform
    public Vector3 offset;   // Camera's offset from the player

    public float smoothSpeed = 0.125f; // Camera smoothness factor

    void LateUpdate()
    {
        // Calculate desired position
        Vector3 desiredPosition = new Vector3(player.position.x + offset.x, transform.position.y, transform.position.z);
        
        // Smoothly move the camera towards the desired position
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        transform.position = smoothedPosition;
    }
}
