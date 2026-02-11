using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class LeaderboardManager : MonoBehaviour
{
    public TMP_Text leaderboardText; // Drag your TextMeshProUGUI to this in Inspector
    void Start()
    {
        LoadLocalHighScore();
    }

    public void LoadLocalHighScore()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        string playerName = PlayerPrefs.GetString("PlayerName", "Player");
        
        if (highScore > 0)
        {
            leaderboardText.text = $"Local High Score:\n1. {playerName} - {highScore}";
        }
        else
        {
            leaderboardText.text = "No local high score yet!\nPlay the game to set a record.";
        }
    }
}

