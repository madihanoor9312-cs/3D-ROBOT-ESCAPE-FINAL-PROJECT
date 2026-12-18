using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RobotMove : MonoBehaviour
{
    [Header("Camera")]
    public Transform Cam;
    public Vector3 camOffset = new Vector3(0f, 2.5f, -4f);
    public float camLookHeight = 1.5f;
    public float cameraSmooth = 5f;
    public float cameraRadius = 0.25f;
    public LayerMask wallLayer;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float turnSpeed = 8f;

    [Header("Jump and Dash")]
    public float jumpForce = 5f;
    public float dashForce = 7f;

    private Rigidbody rb;
    private float h;
    private float v;
    private bool isGrounded = true;
    private float camYaw;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        camYaw = transform.eulerAngles.y;
    }

    void Update()
    {
        h = Input.GetAxisRaw("Horizontal");
        v = Input.GetAxisRaw("Vertical");

        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }

        // Dash
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            Vector3 dashDirection = transform.forward * v + transform.right * h;
            if (dashDirection.sqrMagnitude > 0.01f)
            {
                rb.AddForce(dashDirection.normalized * dashForce, ForceMode.Impulse);
            }
        }
    }

    void FixedUpdate()
    {

        Vector3 camForward = Cam.forward;
        camForward.y = 0;
        camForward.Normalize();

        Vector3 camRight = Cam.right;
        camRight.y = 0;
        camRight.Normalize();

        Vector3 moveDirection = camForward * v + camRight * h;
        moveDirection = moveDirection.normalized;

        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));
        }

        Vector3 movement = moveDirection * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);
    }

    void LateUpdate()
    {
        if (Cam == null) return;

        
        camYaw = Mathf.LerpAngle(camYaw, transform.eulerAngles.y, 5f * Time.deltaTime);

        Vector3 origin = transform.position + Vector3.up * camLookHeight;

        Vector3 rotatedOffset = Quaternion.Euler(0, camYaw, 0) * camOffset;
        Vector3 target = transform.position + rotatedOffset;

        Vector3 direction = target - origin;
        float distance = direction.magnitude;

        RaycastHit hit;
        if (Physics.SphereCast(origin, cameraRadius, direction.normalized, out hit, distance, wallLayer, QueryTriggerInteraction.Ignore))
        {
            target = origin + direction.normalized * Mathf.Max(0.2f, hit.distance - 0.3f);
        }

        Cam.position = Vector3.Lerp(Cam.position, target, cameraSmooth * Time.deltaTime);
        Cam.LookAt(origin);
    }

    void OnCollisionStay(Collision col)
    {
        if (col.gameObject.CompareTag("Ground"))
        {
            foreach (ContactPoint contact in col.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    isGrounded = true;
                    break;
                }
            }
        }
    }
}