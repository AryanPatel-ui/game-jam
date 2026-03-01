using UnityEngine;
using UnityEngine.UI;

public class PowerBarUI : MonoBehaviour
{
    [Header("References")]
    public Player_Mechnics playerMechanics;  // Drag your Player object here
    public RectTransform redBar;              // Drag the Red Power Image here

    [Header("Bar Settings")]
    public float maxBarWidth = 100f;          // Max width of the red bar

    private Vector3 dragStartWorldPos;
    private float currentPower = 0f;

    void Update()
    {
        if (playerMechanics == null || redBar == null) return;

        if (playerMechanics.IsLifted)
        {
            // Calculate how far the mouse has been dragged
            Vector3 dragEndWorldPos = playerMechanics.GetCurrentMouseWorldPosition();
            Vector3 dragVector = playerMechanics.DragStartWorldPos - dragEndWorldPos;
            dragVector.y = 0f;

            // Map drag distance to bar width (0 to maxBarWidth)
            float dragRatio = Mathf.Clamp01(dragVector.magnitude / playerMechanics.maxDragDistance);
            currentPower = dragRatio * maxBarWidth;
        }
        else
        {
            // Reset bar when not dragging
            currentPower = 0f;
        }

        // Apply width to red bar
        redBar.sizeDelta = new Vector2(currentPower, redBar.sizeDelta.y);
    }
}