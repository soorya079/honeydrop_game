using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class NameSceneManager : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_Text feedbackText;

    public void ConfirmName()
    {
        string playerName = nameInput.text.Trim();

        if (string.IsNullOrEmpty(playerName))
        {
            feedbackText.text = "⚠️ Please enter a valid name.";
            return;
        }

        // Save name locally using PlayerPrefs
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.Save();
        
        feedbackText.text = "Name saved!";
        SceneManager.LoadScene("MainMenu");
    }
}
