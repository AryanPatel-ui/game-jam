using UnityEngine;

public class DirectionArrow : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Player_Mechnics playerMechanics;

    [Header("Arrow Settings")]
    public float minArrowLength = 1f;
    public float maxArrowLength = 5f;
    public float arrowHeadLength = 0.6f;
    public float arrowHeadAngle = 30f;
    public float heightAbovePlayer = 0.6f;

    [Header("Visual Settings")]
    public float lineWidth = 0.08f;
    public Color noForceColor = Color.green;
    public Color fullForceColor = Color.red;

    private LineRenderer mainLine;
    private LineRenderer leftWing;
    private LineRenderer rightWing;

    // Frozen state
    private Vector3 frozenDirection = Vector3.zero;
    private float frozenDragRatio = 0f;
    private bool isAimLocked = false;

    void Start()
    {
        mainLine  = CreateLine("MainLine");
        leftWing  = CreateLine("LeftWing");
        rightWing = CreateLine("RightWing");
    }

    LineRenderer CreateLine(string lineName)
    {
        GameObject obj = new GameObject(lineName);
        obj.transform.SetParent(transform);

        LineRenderer lr = obj.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = noForceColor;
        lr.endColor   = noForceColor;
        lr.startWidth = lineWidth;
        lr.endWidth   = lineWidth;
        lr.positionCount = 2;
        lr.useWorldSpace = true;

        return lr;
    }

    void Update()
    {
        if (player == null || playerMechanics == null) return;

        float dragRatio = 0f;
        Vector3 arrowDirection = frozenDirection == Vector3.zero ? player.forward : frozenDirection;

        if (playerMechanics.IsLifted)
        {
            // Actively dragging — update arrow live
            isAimLocked = false;

            Vector3 dragEndWorldPos = playerMechanics.GetCurrentMouseWorldPosition();
            Vector3 dragVector = playerMechanics.DragStartWorldPos - dragEndWorldPos;
            dragVector.y = 0f;

            if (dragVector.magnitude > 0.1f)
            {
                arrowDirection = dragVector.normalized;
                dragRatio = Mathf.Clamp01(dragVector.magnitude / playerMechanics.maxDragDistance);

                // Keep updating frozen values while dragging
                frozenDirection = arrowDirection;
                frozenDragRatio = dragRatio;
            }
        }
        else if (!isAimLocked && frozenDirection != Vector3.zero)
        {
            // Mouse released — freeze arrow at last aimed direction
            isAimLocked = true;
            arrowDirection = frozenDirection;
            dragRatio = frozenDragRatio;
        }
        else if (isAimLocked)
        {
            // Aim is locked — hold frozen values
            arrowDirection = frozenDirection;
            dragRatio = frozenDragRatio;
        }

        // Reset arrow when new aim phase starts
        if (GameManager.Instance != null &&
            GameManager.Instance.CurrentPhase == GameManager.GamePhase.Aim &&
            !playerMechanics.IsLifted && frozenDragRatio == 0f)
        {
            arrowDirection = player.forward;
            dragRatio = 0f;
        }

        DrawArrow(arrowDirection, dragRatio);
    }

    void DrawArrow(Vector3 arrowDirection, float dragRatio)
    {
        float currentLength = Mathf.Lerp(minArrowLength, maxArrowLength, dragRatio);
        Color currentColor  = Color.Lerp(noForceColor, fullForceColor, dragRatio);
        float currentWidth  = Mathf.Lerp(lineWidth, lineWidth * 3f, dragRatio);

        SetColor(currentColor);
        SetWidth(currentWidth);

        Vector3 origin = player.position + Vector3.up * heightAbovePlayer;
        Vector3 tip    = origin + arrowDirection * currentLength;

        mainLine.SetPosition(0, origin);
        mainLine.SetPosition(1, tip);

        Vector3 leftDir  = Quaternion.Euler(0, 180 + arrowHeadAngle, 0) * arrowDirection;
        Vector3 rightDir = Quaternion.Euler(0, 180 - arrowHeadAngle, 0) * arrowDirection;

        leftWing.SetPosition(0, tip);
        leftWing.SetPosition(1, tip + leftDir  * arrowHeadLength);

        rightWing.SetPosition(0, tip);
        rightWing.SetPosition(1, tip + rightDir * arrowHeadLength);
    }

    void SetColor(Color color)
    {
        mainLine.startColor  = color; mainLine.endColor  = color;
        leftWing.startColor  = color; leftWing.endColor  = color;
        rightWing.startColor = color; rightWing.endColor = color;
    }

    void SetWidth(float width)
    {
        mainLine.startWidth  = width; mainLine.endWidth  = width;
        leftWing.startWidth  = width; leftWing.endWidth  = width;
        rightWing.startWidth = width; rightWing.endWidth = width;
    }

    // Call this from GameManager at the start of each aim phase to reset arrow
    public void ResetArrow()
    {
        frozenDirection = Vector3.zero;
        frozenDragRatio = 0f;
        isAimLocked = false;
    }
}