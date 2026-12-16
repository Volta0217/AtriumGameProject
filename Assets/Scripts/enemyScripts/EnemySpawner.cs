using UnityEngine;
using System.Collections;
public class EnemySpawner : MonoBehaviour
{
    
    
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject leftEnemyPrefab;
    [SerializeField] private GameObject rightEnemyPrefab;

    [Header("Spawning")]
    [SerializeField] private float spawnInterval;

    [SerializeField] private int enemiesPerSide;
    [SerializeField] private float horizontalSpacing;

    [Header("Spawn Positions")]
    [SerializeField] private float leftCentreX;
    [SerializeField] private float rightCentreX;
    [SerializeField] private float spawnY;
    [SerializeField] private float delayBetweenEnemies;
    private float spawnTimer;
    [SerializeField] private int maxSpawnWaves;
    private int wavesSpawned = 0;

    private void Update()
    {
        if (wavesSpawned >= maxSpawnWaves)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            SpawnEnemies();
            wavesSpawned++;
            spawnTimer = 0f;
        }
    }

    private void SpawnEnemies()
    {
        StartCoroutine(SpawnEnemiesWithDelay());
    }

    private IEnumerator SpawnEnemiesWithDelay()
    {
        for (int i = 0; i < enemiesPerSide; i++)
        {
            float offset = (i - (enemiesPerSide - 1) / 2f)
                           * horizontalSpacing;

            Vector3 leftPosition = new Vector3(
                leftCentreX + offset, spawnY, 0f);

            Instantiate(leftEnemyPrefab, leftPosition, Quaternion.identity);

            Vector3 rightPosition = new Vector3(
                rightCentreX + offset, spawnY, 0f);

            Instantiate(rightEnemyPrefab, rightPosition, Quaternion.identity);

            yield return new WaitForSeconds(delayBetweenEnemies);
        }
    }
}