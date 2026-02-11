using UnityEngine; 

public class Exit : MonoBehaviour
{
    public void ExitToMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
