using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Database;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance { get; private set; }
    
    [Header("Firebase Status")]
    public bool isFirebaseReady = false;
    public FirebaseAuth auth;
    public FirebaseUser currentUser;
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeFirebase();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void InitializeFirebase()
    {
        // Create AppOptions with database URL
        var appOptions = new AppOptions
        {
            ApiKey = "AIzaSyBDOSxgOdk_sjE49I-PfY-LJyQY-oop7Ww",
            AppId = "1:589208680305:android:b1b2fd9c3f3fbdbfaa28d0",
            DatabaseUrl = new System.Uri("https://honeydrop-fe2d6-default-rtdb.firebaseio.com/"),
            ProjectId = "honeydrop-fe2d6",
            StorageBucket = "honeydrop-fe2d6.firebasestorage.app"
        };
        
        // Create Firebase app with options BEFORE any other Firebase calls
        FirebaseApp firebaseApp = FirebaseApp.Create(appOptions);
        Debug.Log("Firebase app created with custom options including database URL");
        
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                auth = FirebaseAuth.DefaultInstance;
                isFirebaseReady = true;
                
                // Initialize database with explicit URL
                try
                {
                    FirebaseDatabase database = FirebaseDatabase.GetInstance(firebaseApp, "https://honeydrop-fe2d6-default-rtdb.firebaseio.com/");
                    Debug.Log("Firebase Database initialized with custom URL");
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"Failed to initialize Firebase Database: {ex.Message}");
                }
                
                // Check if user is already logged in
                if (auth.CurrentUser != null)
                {
                    currentUser = auth.CurrentUser;
                    Debug.Log($"User already logged in: {currentUser.Email}");
                }
                
                Debug.Log("Firebase initialized successfully!");
            }
            else
            {
                Debug.LogError($"Firebase initialization failed: {task.Result}");
            }
        });
    }
    
    public void SetCurrentUser(FirebaseUser user)
    {
        currentUser = user;
        if (user != null)
        {
            PlayerPrefs.SetString("UserID", user.UserId);
            PlayerPrefs.SetString("UserEmail", user.Email);
            PlayerPrefs.Save();
        }
    }
    
    public void ClearCurrentUser()
    {
        currentUser = null;
        PlayerPrefs.DeleteKey("UserID");
        PlayerPrefs.DeleteKey("UserEmail");
    }
    
    public bool IsUserLoggedIn()
    {
        return currentUser != null || !string.IsNullOrEmpty(PlayerPrefs.GetString("UserID", ""));
    }
}
