using UnityEngine;

public class HoneySpawner : MonoBehaviour
{
    public GameObject honeyPrefab;
    public float spawnInterval = 1.5f;
    public float spawnRange = 8f;

    void Start()
    {
        InvokeRepeating("SpawnHoney", 1f, spawnInterval);
    }

    void SpawnHoney()
    {
        Vector2 spawnPos = new Vector2(Random.Range(-spawnRange, spawnRange), transform.position.y);
        Instantiate(honeyPrefab, spawnPos, Quaternion.identity);
    }
}
