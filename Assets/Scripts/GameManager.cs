using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;


public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;
    public GameObject gameOverPanel;

    private int localHighScore = 0;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject); // Prevent duplicate GameManager
    }

    void Start()
    {
        scoreText.text = "Score: " + score;
        LoadLocalHighScore();
    }

    void LoadLocalHighScore()
    {
        localHighScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + localHighScore;
    }

    void SaveLocalHighScore(int newScore)
    {
        if (newScore > localHighScore)
        {
            localHighScore = newScore;
            PlayerPrefs.SetInt("HighScore", localHighScore);
            PlayerPrefs.Save();
            Debug.Log("✅ Saved new high score: " + localHighScore);
            highScoreText.text = "High Score: " + localHighScore;
        }
    }

    public string GetPlayerName()
    {
        return PlayerPrefs.GetString("PlayerName", "Player");
    }

    public void AddScore(int value)
    {
        score += value;
        scoreText.text = "Score: " + score;
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        finalScoreText.text = "Score: " + score;
        SaveLocalHighScore(score);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
