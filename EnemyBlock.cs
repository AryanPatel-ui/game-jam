using UnityEngine;

public class EnemyBlock : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float wanderRadius = 4f;
    public float wanderInterval = 1.5f;

    [Header("Launch Settings")]
    public float launchForceMin = 60f;
    public float launchForceMax = 120f;

    [Header("Push Settings")]
    public float pushForce = 50f;

    private Rigidbody rb;
    private Rigidbody playerRb;

    private enum State { Idle, Wandering, Launching }
    private State currentState = State.Idle;

    private Vector3 storedLaunchDirection = Vector3.zero;
    private float storedLaunchForce = 0f;

    private Vector3 wanderTarget;
    private float wanderTimer = 0f;
    private Vector3 startPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        startPosition = transform.position;

        if (player == null)
        {
            Player_Mechnics p = FindFirstObjectByType<Player_Mechnics>();
            if (p != null) player = p.transform;
            else Debug.LogError("EnemyBlock: Player not found!");
        }

        if (player != null)
            playerRb = player.GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (rb == null || player == null) return;

        wanderTimer -= Time.deltaTime;

        switch (currentState)
        {
            case State.Wandering:  HandleWander();   break;
            case State.Launching:  HandleLaunching(); break;
        }
    }

    // ─── STATES ────────────────────────────────────────────────

    void HandleWander()
    {
        // Move toward wander target
        MoveTowards(wanderTarget, moveSpeed);

        // Pick new target when reached or timer runs out
        if (wanderTimer <= 0f || Vector3.Distance(transform.position, wanderTarget) < 0.8f)
        {
            PickNewWanderTarget();
            wanderTimer = wanderInterval;
        }
    }

    void HandleLaunching()
    {
        // Slow down after launching
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(-horizontalVelocity * 2f, ForceMode.Force);
    }

    // ─── CALLED BY GAMEMANAGER ─────────────────────────────────

    public void StartAiming()
    {
        // Wander freely during aim phase — player can see enemy moving around
        currentState = State.Wandering;
        storedLaunchDirection = Vector3.zero;
        storedLaunchForce = 0f;

        PickNewWanderTarget();

        // Secretly calculate aim at a random point during the aim window
        Invoke(nameof(CalculateAim), Random.Range(1f, 4f));

        Debug.Log("Enemy: Wandering and aiming...");
    }

    public void LockAim()
    {
        // Stop wandering — freeze in place for preview phase
        CancelInvoke(nameof(CalculateAim));

        if (storedLaunchDirection == Vector3.zero)
            CalculateAim();

        // Stop all movement
        rb.linearVelocity = Vector3.zero;
        currentState = State.Idle;

        // Face the player during preview
        Vector3 faceDir = (player.position - transform.position);
        faceDir.y = 0f;
        if (faceDir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(faceDir.normalized);

        Debug.Log("Enemy: Locked and facing player.");
    }

    public void LaunchFromGameManager()
{
    CancelInvoke(nameof(CalculateAim));

    if (storedLaunchDirection == Vector3.zero)
        CalculateAim();

    // Force stop all movement first
    rb.linearVelocity = Vector3.zero;
    rb.angularVelocity = Vector3.zero;
    rb.isKinematic = false;  // MAKE SURE physics is on

    // Massive force directly at player
    float distance = Vector3.Distance(transform.position, player.position);
    float force = Mathf.Clamp(distance * 15f, 80f, 150f);

    Debug.Log("Enemy LAUNCHING with force: " + force + " in direction: " + storedLaunchDirection);

    rb.AddForce(storedLaunchDirection * force, ForceMode.Impulse);
    currentState = State.Launching;
}

    // ─── AIM ───────────────────────────────────────────────────

    void CalculateAim()
{
    if (player == null) return;

    // Dead straight at player — no prediction, no spread
    Vector3 direction = (player.position - transform.position);
    direction.y = 0f;
    direction.Normalize();

    storedLaunchDirection = direction;

    float distance = Vector3.Distance(transform.position, player.position);
    storedLaunchForce = Mathf.Clamp(distance * 15f, 80f, 150f);

    Debug.Log("Enemy aimed DEAD at player. Force: " + storedLaunchForce);
}

    // ─── HELPERS ───────────────────────────────────────────────

    void MoveTowards(Vector3 target, float speed)
    {
        Vector3 direction = (target - transform.position);
        direction.y = 0f;

        if (direction.magnitude < 0.1f) return;

        direction.Normalize();
        rb.linearVelocity = new Vector3(direction.x * speed, rb.linearVelocity.y, direction.z * speed);

        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.LookRotation(direction), Time.deltaTime * 10f);
    }

    void PickNewWanderTarget()
    {
        // Wander around spawn so it doesnt fall off edge
        Vector3 randomDir = new Vector3(
            Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized;
        wanderTarget = startPosition + randomDir * wanderRadius;
    }

    // ─── COLLISION ─────────────────────────────────────────────

    void OnCollisionEnter(Collision collision)
    {
        if (collision.transform != player) return;

        if (playerRb != null)
        {
            Vector3 pushDir = (player.position - transform.position);
            pushDir.y = 0.2f;
            pushDir.Normalize();
            playerRb.AddForce(pushDir * pushForce, ForceMode.Impulse);
        }

        Vector3 impactDir = (transform.position - player.position);
        impactDir.y = 0.2f;
        impactDir.Normalize();

        float impactForce = collision.relativeVelocity.magnitude * 2.5f;
        rb.AddForce(impactDir * impactForce, ForceMode.Impulse);
    }

    void OnDrawGizmosSelected()
    {
        if (player != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, player.position);
        }
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(
            startPosition == Vector3.zero ? transform.position : startPosition, wanderRadius);
    }
}