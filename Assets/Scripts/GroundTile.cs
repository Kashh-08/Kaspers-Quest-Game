using UnityEngine;

public class GroundTile : MonoBehaviour
{
    public Transform player;
    public float despawnDistance = 20f;

    void Update()
    {
        if (player == null) return;

        if (player.position.x - transform.position.x > despawnDistance)
        {
            Destroy(gameObject);
        }
    }
}
