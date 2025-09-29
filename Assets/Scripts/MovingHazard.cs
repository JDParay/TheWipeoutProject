using UnityEngine;

public class MovingHazard : MonoBehaviour
{
    public Transform pointA;   // starting point
    public Transform pointB;   // ending point
    public float speed = 3f;   // movement speed
    private Vector3 target;

    void Start()
    {
        target = pointB.position; // start moving toward pointB
    }

    void Update()
    {
        // Move hazard toward the target
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        // When it reaches one point, switch to the other
        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            target = (target == pointA.position) ? pointB.position : pointA.position;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // If the player touches the hazard, respawn them
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerRespawn respawn = collision.gameObject.GetComponent<PlayerRespawn>();
            if (respawn != null)
            {
                respawn.Respawn();
            }
        }
    }
}
