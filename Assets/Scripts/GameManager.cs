using UnityEngine;

/// <summary>
/// Central game state manager. Tracks score, game-over state, and will later
/// handle screen boundaries and level progression.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("State")]
    [SerializeField] private int score;
    [SerializeField] private bool isGameOver;

    /// <summary>Current player score (height-based progression).</summary>
    public int Score => score;

    /// <summary>True when the run has ended (crash or fall).</summary>
    public bool IsGameOver => isGameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    /// <summary>Add points to the current run score.</summary>
    public void AddScore(int amount)
    {
        if (isGameOver || amount <= 0)
        {
            return;
        }

        score += amount;
    }

    /// <summary>End the current run.</summary>
    public void TriggerGameOver()
    {
        isGameOver = true;
    }

    /// <summary>Reset state for a new run.</summary>
    public void ResetGame()
    {
        score = 0;
        isGameOver = false;
    }
}
