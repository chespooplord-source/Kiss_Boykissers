
using UnityEngine;
using System.Collections.Generic;

public class BoykisserSpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject boykisserPrefab;
    public Transform player;
    public Transform[] spawnPoints;

    [Header("Spawn Settings")]
    public int maxEnemies = 5;
    public float spawnInterval = 5f;
    public bool spawnOnStart = true;

    private float spawnTimer;
    private List<GameObject> enemies = new List<GameObject>();

    void Start()
    {
        void Start()
        {
            Debug.Log("SPAWNER ЗАПУСТИЛСЯ!");

            spawnTimer = spawnInterval;

            if (spawnOnStart)
            {
                SpawnBoykisser();
            }
        }
        spawnTimer = spawnInterval;

        if (spawnOnStart)
        {
            SpawnBoykisser();
        }
    }

    void Update()
    {
        enemies.RemoveAll(enemy => enemy == null);

        if (boykisserPrefab == null ||
            spawnPoints == null ||
            spawnPoints.Length == 0)
            return;

        if (enemies.Count >= maxEnemies)
            return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnBoykisser();
            spawnTimer = spawnInterval;
        }
    }


    void SpawnBoykisser()
    {
        Debug.Log("Пытаюсь создать бойкиссера...");

        if (boykisserPrefab == null)
        {
            Debug.LogError("ОШИБКА: Boykisser Prefab НЕ назначен!");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("ОШИБКА: Spawn Points пустые!");
            return;
        }

        Transform spawnPoint = spawnPoints[
            Random.Range(0, spawnPoints.Length)
        ];

        if (spawnPoint == null)
        {
            Debug.LogError("ОШИБКА: выбранная точка спавна пустая!");
            return;
        }

        Debug.Log("Создаю бойкиссера в позиции: " + spawnPoint.position);

        GameObject enemy = Instantiate(
            boykisserPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        Debug.Log("РЕЗУЛЬТАТ INSTANTIATE: " + enemy.name);

        BoykisserAI ai = enemy.GetComponent<BoykisserAI>();

        if (ai != null)
        {
            ai.player = player;
        }

        enemies.Add(enemy);
    }

}
