using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Mechnics : MonoBehaviour
{
    [Header("Slingshot Settings")]
    public float maxDragDistance = 20f;
    public float launchForceMultiplier = 60f;

    [Header("Movement Settings")]
    public float horizontalDrag = 1.5f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 0.3f;

    private Rigidbody rb;
    private Camera mainCamera;

    private bool inputEnabled = false;     // Controlled by GameManager
    private bool isReadyToLaunch = false;  // True when player has aimed

    // Stored launch data
    private Vector3 storedLaunchForce = Vector3.zero;

    // Exposed for PowerBarUI and DirectionArrow
    public bool IsLifted { get; private set; }
    public Vector3 DragStartWorldPos { get; private set; }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        mainCamera = Camera.main;

        if (rb == null)
            Debug.LogError("Player_Mechnics requires a Rigidbody component!");
    }

    void Update()
    {
        if (inputEnabled)
        {
            HandleInput();
            HandleRotation();
        }

        if (!IsLifted && rb != null && !rb.isKinematic)
        {
            Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(-horizontalVelocity * horizontalDrag, ForceMode.Force);
        }
    }

    // ─── CALLED BY GAMEMANAGER ─────────────────────────────────

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;

        // If aim phase starts fresh, reset
        if (enabled)
        {
            isReadyToLaunch = false;
            storedLaunchForce = Vector3.zero;
        }
    }

    public void LaunchFromGameManager()
    {
        if (isReadyToLaunch && storedLaunchForce != Vector3.zero)
        {
            rb.isKinematic = false;
            rb.AddForce(storedLaunchForce, ForceMode.Impulse);
            IsLifted = false;
        }
        else
        {
            Debug.Log("Player did not aim this round.");
            rb.isKinematic = false;
            IsLifted = false;
        }
    }

    // ─── INPUT ─────────────────────────────────────────────────

    void HandleInput()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.leftButton.wasPressedThisFrame)
        {
            Ray ray = mainCamera.ScreenPointToRay(mouse.position.ReadValue());
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit) && hit.transform == transform)
            {
                DragStartWorldPos = GetCurrentMouseWorldPosition();
                rb.isKinematic = true;
                IsLifted = true;
            }
        }

        // Instead of launching on release, STORE the launch force
        if (mouse.leftButton.wasReleasedThisFrame && IsLifted)
        {
            StorelaunchForce();
        }
    }

    void HandleRotation()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.rightButton.isPressed)
        {
            float mouseX = mouse.delta.ReadValue().x;
            transform.Rotate(0f, mouseX * rotationSpeed, 0f, Space.World);
        }
    }

    void StorelaunchForce()
    {
        Vector3 dragEndWorldPos = GetCurrentMouseWorldPosition();
        Vector3 dragVector = DragStartWorldPos - dragEndWorldPos;
        dragVector.y = 0f;

        if (dragVector.magnitude > maxDragDistance)
            dragVector = dragVector.normalized * maxDragDistance;

        storedLaunchForce = dragVector * launchForceMultiplier;
        isReadyToLaunch = true;
        IsLifted = false;

        Debug.Log("Player aim stored. Waiting for launch phase.");
    }

    public Vector3 GetCurrentMouseWorldPosition()
    {
        Vector3 screenPos = Mouse.current.position.ReadValue();
        screenPos.z = mainCamera.WorldToScreenPoint(transform.position).z;
        return mainCamera.ScreenToWorldPoint(screenPos);
    }
}