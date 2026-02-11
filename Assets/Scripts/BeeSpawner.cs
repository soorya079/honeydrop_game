using UnityEngine;

public class BeeSpawner : MonoBehaviour
{
    public GameObject beePrefab;
    public float spawnInterval = 3f;

    void Start()
    {
        InvokeRepeating("SpawnBee", 2f, spawnInterval);
    }

    void SpawnBee()
    {
        Vector2 spawnPos = new Vector2(Random.Range(-8f, 8f), transform.position.y);
        Instantiate(beePrefab, spawnPos, Quaternion.identity);
    }
}
