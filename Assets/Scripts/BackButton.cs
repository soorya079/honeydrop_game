using UnityEngine;
using UnityEngine.SceneManagement;

public class BackButton : MonoBehaviour
{
    public void OnBackButtonPressed()
    {
        SceneManager.LoadScene("MainMenu"); // Change to your actual scene name
    }
}
