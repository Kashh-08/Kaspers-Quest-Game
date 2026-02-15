using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public Transform player;
    public Transform LevelEndFlag;
    public float spawnDistance = 30f;
    public float distanceBetween = 5f;
    public float minY = -2f, maxY = 2f;

    private float nextSpawnX = 15f;

    void Update()
    {
        if (player != null && LevelEndFlag != null)
        {
            //stop spawning of player has passed the flag
            if (player.position.x < LevelEndFlag.position.x)
            {
               if (player.position.x + spawnDistance > nextSpawnX)
               {
                  Vector3 spawnPos = new Vector3(nextSpawnX, Random.Range(minY, maxY), 0f);
                   Instantiate(coinPrefab, spawnPos, Quaternion.identity);
                   nextSpawnX += distanceBetween;
               }
            }
        }
        
    }
}
