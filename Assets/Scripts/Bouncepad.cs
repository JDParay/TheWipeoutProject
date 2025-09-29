using UnityEngine;

public class BouncePad : MonoBehaviour
{
    public float bounceForce = 15f; // how high to bounce

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // Reset downward velocity so bounce feels strong
                rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

                // Apply upward force
                rb.AddForce(Vector3.up * bounceForce, ForceMode.VelocityChange);
            }
        }
    }
}
