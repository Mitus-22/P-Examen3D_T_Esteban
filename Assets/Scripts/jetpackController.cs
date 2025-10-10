using UnityEngine;

public class Jetpack : MonoBehaviour
{
    public Transform playerTransform;
    public Transform jetpackTransform;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jetpackTransform.parent = playerTransform;
            jetpackTransform.position = new Vector3(
                playerTransform.position.x,
                playerTransform.position.y + 0.5f,
                playerTransform.position.z
            );
            jetpackTransform.localRotation = Quaternion.Euler(0, 180, 0);
        }
    }
}