using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    [SerializeField] private CharacterMovement player;

    [SerializeField] private float smoothSpeed = 8f;

    void LateUpdate()
    {
        Vector3 target = player.transform.position;
        Vector3 desired = new Vector3(target.x, target.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
    }
}