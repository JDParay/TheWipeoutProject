using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 6f;
    public float runSpeed = 12f;
    public float jumpForce = 6f;
    public Transform groundCheck;
    public LayerMask groundLayer;

    [Header("Camera")]
    public Transform cameraTransform; // drag Main Camera here
    public float mouseSensitivity = 150f;

    float yaw = 0f;
    float pitch = 0f;

    Rigidbody rb;
    bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 e = transform.eulerAngles;
        yaw = e.y;
        pitch = e.x;
    }

    void Update()
    {
        // --- Ground check ---
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);

        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);

        // --- Mouse look ---
        float mx = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        yaw += mx;
        pitch -= my; // invert mouse Y by default
        // No clamp → allows full free look

        cameraTransform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        // Player only rotates on yaw
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // Check if Shift is held → running
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0; right.y = 0;
        forward.Normalize(); right.Normalize();

        Vector3 moveDir = (forward * v + right * h).normalized;
        Vector3 velocity = moveDir * currentSpeed;
        velocity.y = rb.velocity.y;

        rb.velocity = velocity;
    }
}
