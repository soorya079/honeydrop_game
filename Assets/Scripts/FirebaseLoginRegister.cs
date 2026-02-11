using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Firebase;
using Firebase.Auth;
using System.Collections;

public class FirebaseLoginRegister : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField emailInputField;
    [SerializeField] private TMP_InputField passwordInputField;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button registerButton;

    private FirebaseAuth auth;
    private FirebaseUser user;

    void Start()
    {
        // Initially disable buttons until Firebase is ready
        loginButton.interactable = false;
        registerButton.interactable = false;
        
        // Wait for FirebaseManager to be ready
        StartCoroutine(WaitForFirebaseManager());
    }
    
    private IEnumerator WaitForFirebaseManager()
    {
        statusText.text = "Initializing Firebase...";
        
        // Wait for FirebaseManager to be ready
        while (FirebaseManager.Instance == null || !FirebaseManager.Instance.isFirebaseReady)
        {
            yield return new WaitForSeconds(0.1f);
        }
        
        // Firebase is ready, get auth instance
        auth = FirebaseManager.Instance.auth;
        
        if (auth != null)
        {
            statusText.text = "Firebase Ready! Enter your credentials.";
            loginButton.interactable = true;
            registerButton.interactable = true;
        }
        else
        {
            statusText.text = "Firebase Auth not available!";
        }
    }

    public void Register()
    {
        string email = emailInputField.text;
        string password = passwordInputField.text;

        // Validate input
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            statusText.text = "❌ Email or password is empty!";
            return;
        }

        if (password.Length < 6)
        {
            statusText.text = "❌ Password must be at least 6 characters!";
            return;
        }

        StartCoroutine(RegisterCoroutine(email, password));
    }
    
    private IEnumerator RegisterCoroutine(string email, string password)
    {
        statusText.text = "📝 Registering...";
        
        // Disable buttons to prevent multiple clicks
        loginButton.interactable = false;
        registerButton.interactable = false;

        var registerTask = auth.CreateUserWithEmailAndPasswordAsync(email, password);
        
        yield return new WaitUntil(() => registerTask.IsCompleted);
        
        if (registerTask.IsFaulted || registerTask.IsCanceled)
        {
            statusText.text = "❌ Registration Failed: " + registerTask.Exception?.Flatten().InnerExceptions[0].Message;
        }
        else
        {
            user = registerTask.Result.User;
            FirebaseManager.Instance.SetCurrentUser(user);
            statusText.text = "✅ Registration successful! You can now login.";
            
            // Clear password field for security
            passwordInputField.text = "";
        }
        
        // Re-enable buttons
        loginButton.interactable = true;
        registerButton.interactable = true;
    }

    public void Login()
    {
        string email = emailInputField.text;
        string password = passwordInputField.text;

        // Validate input
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            statusText.text = "❌ Email or password is empty!";
            return;
        }

        StartCoroutine(LoginCoroutine(email, password));
    }
    
    private IEnumerator LoginCoroutine(string email, string password)
    {
        statusText.text = "🔑 Logging in...";
        
        // Disable buttons to prevent multiple clicks
        loginButton.interactable = false;
        registerButton.interactable = false;

        var loginTask = auth.SignInWithEmailAndPasswordAsync(email, password);
        
        yield return new WaitUntil(() => loginTask.IsCompleted);
        
        if (loginTask.IsFaulted || loginTask.IsCanceled)
        {
            statusText.text = "❌ Login Failed: " + loginTask.Exception?.Flatten().InnerExceptions[0].Message;
            
            // Re-enable buttons
            loginButton.interactable = true;
            registerButton.interactable = true;
        }
        else
        {
            user = loginTask.Result.User;
            FirebaseManager.Instance.SetCurrentUser(user);
            statusText.text = "✅ Login successful! Loading game...";

            // Small delay to show success message
            yield return new WaitForSeconds(1f);

            // Load NameScene after successful login
            SceneManager.LoadScene("NameScene");
        }
    }

    public void LogOut()
    {
        if (auth != null)
        {
            auth.SignOut();
            PlayerPrefs.DeleteKey("UserID");
            statusText.text = "Logged out successfully!";
        }
    }
}
