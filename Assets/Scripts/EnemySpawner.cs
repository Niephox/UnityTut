using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    public Transform player;
    public GameObject enemyPrefab;

    [Header("Spawn")]
    public float spawnInterval = 1.0f;
    public float spawnRadius = 18f;  
    public float spawnHeight = 0.5f;

    [Header("Difficulty (optional)")]
    public float intervalMultiplier = 0.98f;
    public float rampEverySeconds = 10f;     
    public float minInterval = 0.2f;

    float spawnTimer;
    float rampTimer;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;        
    }

    void Update()
    {
        if (player == null || enemyPrefab == null) return;

        // ramp difficulty
        rampTimer += Time.deltaTime;
        if (rampTimer >= rampEverySeconds)
        {
            rampTimer = 0f;
            spawnInterval = Mathf.Max(minInterval, spawnInterval * intervalMultiplier);
        }

     
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnOne();
        }
    }

    void SpawnOne()
    {
        Vector2 dir2 = Random.insideUnitCircle.normalized;
        Vector3 pos = player.position + new Vector3(dir2.x, 0f, dir2.y) * spawnRadius;
        pos.y = spawnHeight;

        Instantiate(enemyPrefab, pos, Quaternion.identity);
     
    }
}