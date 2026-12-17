using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0.0f, 5.0f, -10.0f);
    public float follow_speed = 5.0f;
    public float y_offset = 2.0f;

    void LateUpdate()
    {
        Vector3 target_position = target.position + target.TransformDirection(offset);

        transform.position = Vector3.Lerp(
            transform.position,
            target_position,
            follow_speed * Time.deltaTime
        );

        Vector3 target_pos = target.position + new Vector3(0.0f, y_offset, 0.0f);
        transform.LookAt(target_pos);
    }
}
