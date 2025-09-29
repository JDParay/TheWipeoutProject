using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Transform startPoint;    // Assign in Inspector
    private Vector3 respawnPoint;
    public float respawnHeightOffset = 1.5f; // how much higher to spawn

    void Start()
    {
        // Start at the initial spawn point
        respawnPoint = startPoint.position;
    }

    void OnTriggerEnter(Collider other)
    {
        // Update checkpoint when player touches it
        if (other.CompareTag("Checkpoint"))
        {
            respawnPoint = other.transform.position;
            Debug.Log("Checkpoint reached at: " + respawnPoint);
        }

        // If player hits a death zone, respawn
        if (other.CompareTag("Hazard"))
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        Vector3 safePosition = respawnPoint + Vector3.up * respawnHeightOffset;
        transform.position = safePosition;
        Debug.Log("Respawned at: " + safePosition);
    }
}
