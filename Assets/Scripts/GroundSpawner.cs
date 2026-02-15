using UnityEngine;

public class GroundSpawner : MonoBehaviour
{
    public GameObject groundPrefab;
    public Transform player;
    public float groundWidth = 10f;
    private float nextSpawnX = 0f;

    void Start()
    {
        // Get the actual width of the ground prefab
        groundWidth = groundPrefab.GetComponent<SpriteRenderer>().bounds.size.x;

        // Spawn initial tiles
        for (int i = 0; i < 5; i++)
        {
            SpawnGround();
        }
    }

    void Update()
    {
        // Spawn new tile when player is within 2 ground lengths of last tile
        if (player.position.x + (2 * groundWidth) > nextSpawnX)
        {
            SpawnGround();
        }
    }

     void SpawnGround()
    {
        Vector3 spawnPos = new Vector3(nextSpawnX, -4.772f, 0f); 
        Instantiate(groundPrefab, spawnPos, Quaternion.identity);
        nextSpawnX += groundWidth;
    }
}
