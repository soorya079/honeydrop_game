using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDataManager : MonoBehaviour
{
    void Start()
    {
        CheckUserAuthentication();
    }

    void CheckUserAuthentication()
    {
        // Check if user is logged in with Firebase
        string userID = PlayerPrefs.GetString("UserID", "");
        
        if (string.IsNullOrEmpty(userID))
        {
            // User not logged in, go to login scene
            SceneManager.LoadScene("LoginScene");
        }
        else
        {
            // User is logged in, check if they have a name
            CheckPlayerName();
        }
    }

    void CheckPlayerName()
    {
        string playerName = PlayerPrefs.GetString("PlayerName", "");
        
        if (string.IsNullOrEmpty(playerName))
        {
            SceneManager.LoadScene("NameScene");
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
