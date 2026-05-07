using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemy : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;

    public float spawnDelay = 2f;
    public float spawnInterval = 3f;

    void Start()
    {
        // Memanggil Spawn berulang
        InvokeRepeating(nameof(Spawn),
                         spawnDelay,
                         spawnInterval);
    }

    void Spawn()
    {
        Instantiate(
            enemyPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        Debug.Log("Enemy Spawned");
    }
}