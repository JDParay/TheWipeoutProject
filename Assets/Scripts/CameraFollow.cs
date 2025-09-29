using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;          // Player object
    public Vector3 offset = new Vector3(0, 2, -5);
    public float smoothTime = 0.1f;   // Lower = snappier, higher = smoother

    Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        // Target position relative to player
        Vector3 targetPosition = player.position + offset;

        // SmoothDamp = smooth camera movement without jitter
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}
