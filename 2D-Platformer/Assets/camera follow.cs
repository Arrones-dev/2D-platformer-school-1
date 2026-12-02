using UnityEngine;

public class camerafollow : MonoBehaviour
{
    [SerializeField] Transform playerPosition;
    [SerializeField] Vector3 offset;
    [SerializeField] float cameraMoveSpeed;

    private void Start()
    {
        offset = transform.position - playerPosition.position;
    }
    private void FixedUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, playerPosition.position + offset, cameraMoveSpeed * Time.deltaTime);
    }
}
