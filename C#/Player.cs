using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Movement Bounds")]
    [SerializeField] private bool clampX = true;
    [SerializeField] private float minX = -6f;
    [SerializeField] private float maxX = 6f;

    [SerializeField] private bool clampZ = false;
    [SerializeField] private float minZ = -4f;
    [SerializeField] private float maxZ = 4f;

    private Rigidbody rb;
    private Vector3 moveInput;
    private bool canMove = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // Prevents falling coins or physics from tipping the character
    }

    private void Update()
    {
        if (!canMove)
        {
            moveInput = Vector3.zero;
            return;
        }

        // Works with WASD, Arrow keys, and left analog stick on controllers
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = clampZ ? Input.GetAxisRaw("Vertical") : 0f;

        moveInput = new Vector3(horizontal, 0f, vertical);
        if (moveInput.sqrMagnitude > 1f)
        {
            moveInput.Normalize();
        }

        // Smoothly rotate character toward movement direction
        if (moveInput.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveInput, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    private void FixedUpdate()
    {
        if (!canMove || moveInput.sqrMagnitude <= 0.001f) return;

        Vector3 nextPosition = rb.position + moveInput * (moveSpeed * Time.fixedDeltaTime);

        if (clampX)
        {
            nextPosition.x = Mathf.Clamp(nextPosition.x, minX, maxX);
        }

        if (clampZ)
        {
            nextPosition.z = Mathf.Clamp(nextPosition.z, minZ, maxZ);
        }

        rb.MovePosition(nextPosition);
    }

    public void SetCanMove(bool allowed)
    {
        canMove = allowed;
        if (!allowed)
        {
            moveInput = Vector3.zero;
        }
    }
}