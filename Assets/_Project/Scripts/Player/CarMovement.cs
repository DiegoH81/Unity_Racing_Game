using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarMovement : MonoBehaviour
{
    public float acceleration = 35.0f;
    public float max_speed = 25.0f;
    public float lateral_grip = 5.0f;
    public float brake_deceleration = 20.0f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Move(float move, bool nitro, bool hand_brake)
    {
        float new_acceleration = acceleration;
        if (nitro && move > 0.0f)
            new_acceleration *= 1.2f;

        float lateral_speed = Vector3.Dot(rb.linearVelocity, transform.right);
        lateral_speed = -lateral_speed * lateral_grip;
        Vector3 lateral_force = transform.right * lateral_speed;

        rb.AddForce(transform.forward * move * new_acceleration, ForceMode.Acceleration );
        rb.AddForce(lateral_force, ForceMode.Acceleration );

        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, max_speed);

        // Drift
        if (hand_brake && rb.linearVelocity.magnitude > 0.1f)
        {
            Vector3 brakeForce = -rb.linearVelocity.normalized * brake_deceleration;
            rb.AddForce(brakeForce, ForceMode.Acceleration);
        }
    }
}
