using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene"); // Change to your actual game scene
    }

    public void OpenSettings()
    {
        SceneManager.LoadScene("SettingsScene"); // Or open a panel
    }

    public void ExitGame()
    {
        Debug.Log("Exit Game"); // Shows in editor
        Application.Quit();     // Works in build
    }
}
