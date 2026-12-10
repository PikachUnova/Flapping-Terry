using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Tracks score and game state, and updates the UI Canvas.
// Assign the UI references in the Inspector (they are pre-assigned in the sample scene).
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI references")]
    public Text scoreText;
    public Text bestText;
    public GameObject gameOverPanel;
    public Text gameOverText;

    [Header("Text formats ({0} = score, {1} = best)")]
    public string scoreFormat = "{0}";
    public string bestFormat = "Best: {0}";
    [TextArea] public string gameOverFormat = "GAME OVER\nScore: {0}\nBest: {1}\n\nPress R to restart";

    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }

    int best;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        best = PlayerPrefs.GetInt("BestScore", 0);
    }

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        RefreshUI();
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;
        Score += amount;
        RefreshUI();
    }

    public void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;

        if (Score > best)
        {
            best = Score;
            PlayerPrefs.SetInt("BestScore", best);
            PlayerPrefs.Save();
        }

        RefreshUI();
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    void Update()
    {
        if (IsGameOver && GameInput.RestartPressed)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void RefreshUI()
    {
        if (scoreText != null) scoreText.text = string.Format(scoreFormat, Score, best);
        if (bestText != null) bestText.text = string.Format(bestFormat, best, Score);
        if (gameOverText != null) gameOverText.text = string.Format(gameOverFormat, Score, best);
    }
}
