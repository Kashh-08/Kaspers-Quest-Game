using UnityEngine;

public class BackgroundFollow : MonoBehaviour
{
    public Transform cameraTransform;
    private Vector3 offset;

    void Start()
    {
        offset = transform.position - cameraTransform.position;
    }

    void LateUpdate()
    {
        Vector3 newPos = cameraTransform.position + offset;
        newPos.z = transform.position.z; // keep original background z
        transform.position = newPos;
    }
}
