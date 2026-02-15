using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    public GameObject platformPrefab;
    public Transform player;

    public float spawnDistance = 30f;
    public float minY = -2f;
    public float maxY = 2f;
    public float distanceBetween = 5f;

    private float nextSpawnX = 15f;

    void Update()
    {
        if (player.position.x + spawnDistance > nextSpawnX)
        {
            SpawnPlatform();
        }
    }

     void SpawnPlatform()
    {
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(nextSpawnX, randomY, 0f);
        Instantiate(platformPrefab, spawnPos, Quaternion.identity);

        nextSpawnX += distanceBetween;
    }
}
