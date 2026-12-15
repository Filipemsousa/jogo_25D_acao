using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class WaveSpawner : MonoBehaviour
{
    [Header("Configuração de Ondas")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public int totalWaves = 3;
    public int startingEnemies = 2;
    public float timeBetweenSpawns = 1.8f;
    public float timeBetweenWaves = 3.0f;

    [Header("Eventos")]
    public UnityEvent onAllWavesCompleted;

    private List<GameObject> activeEnemies = new List<GameObject>();
    private int currentWave = 0;

    void Start()
    {
        if (enemyPrefab != null && spawnPoints != null && spawnPoints.Length > 0)
            StartCoroutine(RunWaves());
    }

    private IEnumerator RunWaves()
    {
        yield return null; // Espera 1 frame para o GameFlowManager travar o spawner no Start
        while (!enabled) yield return null; // Aguarda o fim do menu e da cutscene
        yield return new WaitForSeconds(1.0f);

        while (currentWave < totalWaves)

        {
            currentWave++;
            int enemiesToSpawn = startingEnemies + (currentWave - 1);
            float currentSpawnDelay = Mathf.Max(0.7f, timeBetweenSpawns - (currentWave - 1) * 0.3f);

            for (int i = 0; i < enemiesToSpawn; i++)
            {
                Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
                Vector3 spawnPos = new Vector3(point.position.x, point.position.y, 0f);
                GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
                activeEnemies.Add(enemy);

                yield return new WaitForSeconds(currentSpawnDelay);
            }

            // Aguarda o jogador derrotar todos os fantasmas da onda atual
            while (HasLivingEnemies())
            {
                yield return new WaitForSeconds(0.5f);
            }

            if (currentWave < totalWaves)
                yield return new WaitForSeconds(timeBetweenWaves);
        }

        onAllWavesCompleted?.Invoke();
    }

    private bool HasLivingEnemies()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
        return activeEnemies.Count > 0;
    }
}