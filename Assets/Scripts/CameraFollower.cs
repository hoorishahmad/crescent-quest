using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    public Transform Player;        // drag the Player here
    public Vector3 offset = new Vector3(0, 3, -5);
    public float smoothSpeed = 8f;

    void LateUpdate()
    {
        Vector3 desiredPos = Player.position + Player.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);

        transform.LookAt(Player);
    }
}
