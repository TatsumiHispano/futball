using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    public GameObject enemyPrefab;

    private float spawnRangeX = 10f;
    private float spawnZMin = 15f;
    private float spawnZMax = 25f;

    private int currentWave = 1;
    private int maxWaves = 3;

    public GameObject player;

    void Update()
    {
        // Contar enemigos vivos
        int enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;

        // Si no quedan enemigos y aún quedan waves → crear otra
        if (enemyCount == 0 && currentWave <= maxWaves)
        {
            SpawnEnemyWave(currentWave);
            currentWave++;
        }
    }

    Vector3 GenerateSpawnPosition()
    {
        float xPos = Random.Range(-spawnRangeX, spawnRangeX);
        float zPos = Random.Range(spawnZMin, spawnZMax);
        return new Vector3(xPos, 0, zPos);
    }

    void SpawnEnemyWave(int enemiesToSpawn)
    {
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
        }

        ResetPlayerPosition();
    }

    void ResetPlayerPosition()
    {
        player.transform.position = new Vector3(0, 1, -7);
        Rigidbody rb = player.GetComponent<Rigidbody>();

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

}
