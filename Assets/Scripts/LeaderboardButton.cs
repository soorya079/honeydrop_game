using UnityEngine;
using UnityEngine.SceneManagement;

public class LeaderboardButton : MonoBehaviour
{
    public void OnButtonPressed()
    {
        SceneManager.LoadScene("LeaderboardScene"); // Change to your actual scene name
    }
}
