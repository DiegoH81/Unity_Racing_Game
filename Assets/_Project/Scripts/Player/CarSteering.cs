using UnityEngine;

public class CarSteering : MonoBehaviour
{
    public float steering = 100.0f;
    public float steering_scale = 0.4f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void steer(float turn, float max_speed)
    {
        float normalized_velocity = Mathf.Clamp01(rb.linearVelocity.magnitude / max_speed);
        float steering_factor = Mathf.Lerp(1.0f, steering_scale, normalized_velocity);

        if (rb.linearVelocity.magnitude > 0.01f)
        {
            float rotation = turn * steering * steering_factor * Time.fixedDeltaTime;
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0, rotation, 0));
        }
    }
}
