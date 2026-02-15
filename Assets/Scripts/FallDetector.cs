using UnityEngine;
using UnityEngine.SceneManagement;

public class FallDetector : MonoBehaviour
{
     public float fallYThreshold = -10f;

    void Update()
    {
        if (transform.position.y < fallYThreshold)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
