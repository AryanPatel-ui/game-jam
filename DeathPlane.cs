using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class DeathPlane : MonoBehaviour
{
    [Header("References")]
    public GameObject gameOverCanvas;
    public TextMeshProUGUI resultText;

    private bool gameEnded = false;

    void Start()
    {
        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (gameEnded) return;

        if (collision.gameObject.GetComponent<Player_Mechnics>() != null)
        {
            TriggerGameOver("YOU FELL OFF!\nENEMY WINS!");
        }
        else if (collision.gameObject.GetComponent<EnemyBlock>() != null)
        {
            TriggerGameOver("ENEMY FELL OFF!\nYOU WIN!");
        }
    }

    void TriggerGameOver(string message)
    {
        gameEnded = true;

        // Stop GameManager
        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null) gm.enabled = false;

        // Freeze everything
        foreach (Rigidbody rb in FindObjectsByType<Rigidbody>(FindObjectsSortMode.None))
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        // Show result
        if (gameOverCanvas != null) gameOverCanvas.SetActive(true);
        if (resultText    != null) resultText.text = message;

        Debug.Log("Game Over: " + message);

        Invoke(nameof(RestartGame), 3f);
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}