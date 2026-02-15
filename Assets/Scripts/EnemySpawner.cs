using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;

    public float spawnDistance = 30f;
    public float minY = -3f;
    public float maxY = 2f;
    public float distanceBetween = 10f;

    private float nextSpawnX = 20f;

    void Update()
    {
        if (player.position.x + spawnDistance > nextSpawnX)
        {
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(nextSpawnX, randomY, 0f);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        nextSpawnX += Random.Range(distanceBetween, distanceBetween + 5f);
    }

}
