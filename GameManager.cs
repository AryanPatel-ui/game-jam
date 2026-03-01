using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public enum GamePhase { Aim, Preview, Launch }

    [Header("References")]
    public Player_Mechnics player;
    public EnemyBlock enemy;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI phaseText;
    public DirectionArrow directionArrow;

    [Header("Phase Durations")]
    public float aimDuration = 3f;
    public float previewDuration = 1f;

    private float phaseTimer;
    private GamePhase currentPhase;

    public static GameManager Instance { get; private set; }
    public GamePhase CurrentPhase => currentPhase;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Auto find everything if slots are empty
        if (player == null)
        {
            player = FindFirstObjectByType<Player_Mechnics>();
            if (player != null) Debug.Log("GameManager: Player found -> " + player.name);
            else Debug.LogError("GameManager: Could not find Player_Mechnics in scene!");
        }

        if (enemy == null)
        {
            enemy = FindFirstObjectByType<EnemyBlock>();
            if (enemy != null) Debug.Log("GameManager: Enemy found -> " + enemy.name);
            else Debug.LogError("GameManager: Could not find EnemyBlock in scene!");
        }

        if (directionArrow == null)
        {
            directionArrow = FindFirstObjectByType<DirectionArrow>();
            if (directionArrow != null) Debug.Log("GameManager: DirectionArrow found.");
        }

        if (timerText == null)
            Debug.LogError("GameManager: TimerText slot is empty!");

        if (phaseText == null)
            Debug.LogError("GameManager: PhaseText slot is empty!");

        EnterAimPhase();
    }

    void Update()
    {
        phaseTimer -= Time.deltaTime;
        UpdateTimerUI();

        if (phaseTimer <= 0f)
        {
            switch (currentPhase)
            {
                case GamePhase.Aim:     EnterPreviewPhase(); break;
                case GamePhase.Preview: EnterLaunchPhase();  break;
                case GamePhase.Launch:  EnterAimPhase();     break;
            }
        }
    }

    // ─── PHASES ────────────────────────────────────────────────

    void EnterAimPhase()
    {
        currentPhase = GamePhase.Aim;
        phaseTimer = aimDuration;

        if (phaseText != null) phaseText.text = "AIM!";

        // Reset arrow for new round
        if (directionArrow != null) directionArrow.ResetArrow();

        if (player != null)
            player.SetInputEnabled(true);
        else
            Debug.LogError("GameManager: Player slot is empty!");

        if (enemy != null)
            enemy.StartAiming();
        else
            Debug.LogError("GameManager: Enemy slot is empty!");

        Debug.Log("Phase: AIM");
    }

    void EnterPreviewPhase()
    {
        currentPhase = GamePhase.Preview;
        phaseTimer = previewDuration;

        if (phaseText != null) phaseText.text = "READY...";

        // Lock player input
        if (player != null) player.SetInputEnabled(false);

        // Lock enemy aim
        if (enemy != null) enemy.LockAim();

        Debug.Log("Phase: PREVIEW");
    }

    void EnterLaunchPhase()
    {
        currentPhase = GamePhase.Launch;
        phaseTimer = 1.5f;

        if (phaseText != null) phaseText.text = "LAUNCH!";

        // Fire both
        if (player != null) player.LaunchFromGameManager();
        if (enemy  != null) enemy.LaunchFromGameManager();

        Debug.Log("Phase: LAUNCH");
    }

    // ─── UI ────────────────────────────────────────────────────

    void UpdateTimerUI()
    {
        if (timerText == null) return;

        if (currentPhase == GamePhase.Aim)
            timerText.text = "Aim: " + Mathf.Ceil(phaseTimer).ToString();
        else if (currentPhase == GamePhase.Preview)
            timerText.text = "Ready: " + Mathf.Ceil(phaseTimer).ToString();
        else
            timerText.text = "";
    }
}