using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Follow Settings")]
    public Vector3 offset = new Vector3(0f, 5f, -10f);   // Camera position relative to player
    public float followSpeed = 3f;                         // How fast camera catches up
    public float returnSpeed = 1.5f;                       // How fast it returns to default position

    [Header("Launch Nudge Settings")]
    public float nudgeStrength = 2f;                       // How far camera shifts on launch
    public float maxNudge = 4f;                            // Cap on how far it can shift

    private Vector3 currentNudge = Vector3.zero;
    private Vector3 nudgeVelocity = Vector3.zero;
    private Rigidbody playerRb;

    void Start()
    {
        if (player != null)
            playerRb = player.GetComponent<Rigidbody>();
    }

    void LateUpdate()
{
    if (player == null) return;

    Vector3 velocity = Vector3.zero;
    if (playerRb != null)
        velocity = new Vector3(playerRb.linearVelocity.x, 0f, playerRb.linearVelocity.z);

    Vector3 targetNudge = velocity.normalized * Mathf.Clamp(velocity.magnitude * nudgeStrength, 0f, maxNudge);
    currentNudge = Vector3.SmoothDamp(currentNudge, targetNudge, ref nudgeVelocity, 1f / returnSpeed);

    // Rotate offset with the player's Y rotation
    Vector3 rotatedOffset = player.rotation * offset;

    Vector3 targetPosition = player.position + rotatedOffset + currentNudge;
    transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * followSpeed);

    transform.LookAt(player.position + Vector3.up * 1.5f);
}
}