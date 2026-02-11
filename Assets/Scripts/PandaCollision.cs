using UnityEngine;

public class PandaCollision : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // ✅ Safely check if GameManager.instance is available
        if (GameManager.instance == null)
        {
            Debug.LogWarning("⚠️ GameManager.instance is null!");
            return;
        }

        if (other.CompareTag("Honey"))
        {
            GameManager.instance.AddScore(10);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bee"))
        {
            GameManager.instance.GameOver();
        }
    }
}
