using UnityEngine;

/// <summary>
/// Simple camera controller for demo scenes.
/// WASD to move, Mouse to look around, Q/E to move up/down.
/// </summary>
public class CameraController : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Movement speed")]
    [Range(1f, 20f)]
    public float moveSpeed = 5f;

    [Tooltip("Sprint speed multiplier (hold Shift)")]
    [Range(1f, 5f)]
    public float sprintMultiplier = 2f;

    [Header("Look")]
    [Tooltip("Mouse sensitivity")]
    [Range(0.1f, 10f)]
    public float lookSensitivity = 2f;

    [Tooltip("Smooth camera rotation")]
    public bool smoothLook = true;

    [Tooltip("Smooth rotation speed")]
    [Range(1f, 20f)]
    public float smoothSpeed = 10f;

    [Header("Controls")]
    [Tooltip("Enable mouse look (right-click to toggle)")]
    public bool enableMouseLook = true;

    private Vector2 currentRotation;
    private Vector2 targetRotation;
    private bool isMouseLookActive = false;

    private void Start()
    {
        currentRotation = new Vector2(transform.eulerAngles.y, transform.eulerAngles.x);
        targetRotation = currentRotation;
    }

    private void Update()
    {
        HandleMovement();
        HandleMouseLook();
    }

    private void HandleMovement()
    {
        float speedMultiplier = Input.GetKey(KeyCode.LeftShift) ? sprintMultiplier : 1f;
        float speed = moveSpeed * speedMultiplier * Time.deltaTime;

        // WASD movement
        Vector3 movement = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
            movement += transform.forward;
        if (Input.GetKey(KeyCode.S))
            movement -= transform.forward;
        if (Input.GetKey(KeyCode.A))
            movement -= transform.right;
        if (Input.GetKey(KeyCode.D))
            movement += transform.right;

        // Q/E for up/down
        if (Input.GetKey(KeyCode.E))
            movement += Vector3.up;
        if (Input.GetKey(KeyCode.Q))
            movement -= Vector3.up;

        transform.position += movement.normalized * speed;
    }

    private void HandleMouseLook()
    {
        if (!enableMouseLook)
            return;

        // Toggle mouse look with right click
        if (Input.GetMouseButtonDown(1))
        {
            isMouseLookActive = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Input.GetMouseButtonUp(1))
        {
            isMouseLookActive = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (isMouseLookActive)
        {
            float mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;

            targetRotation.x += mouseX;
            targetRotation.y -= mouseY;
            targetRotation.y = Mathf.Clamp(targetRotation.y, -90f, 90f);

            if (smoothLook)
            {
                currentRotation = Vector2.Lerp(currentRotation, targetRotation, smoothSpeed * Time.deltaTime);
            }
            else
            {
                currentRotation = targetRotation;
            }

            transform.eulerAngles = new Vector3(currentRotation.y, currentRotation.x, 0f);
        }
    }

    private void OnDisable()
    {
        // Reset cursor when script is disabled
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
