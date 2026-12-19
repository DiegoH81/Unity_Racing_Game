using UnityEngine;

 public enum DrivingState
{
    Normal,
    Drifting
}

[RequireComponent(typeof(Rigidbody))]
public class CarMovement : MonoBehaviour
{
    public float acceleration = 35.0f;
    public float max_speed = 25.0f;
    public float brake_deceleration = 20.0f;
    public float normal_grip = 5.0f;
    public float drift_grip = 0.8f;
    public float grip_transition_speed = 5.0f;
    public DrivingState current_state = DrivingState.Normal;

    private Rigidbody rb;
    private float current_grip;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        current_grip = normal_grip;
    }

    public void Move(float move, bool nitro, bool hand_brake)
    {
        float new_acceleration = acceleration;
        if (nitro && move > 0.0f)
            new_acceleration *= 1.2f;

        // Drift
        if (hand_brake && rb.linearVelocity.magnitude > 0.1f)
            current_state = DrivingState.Drifting;
        else
            current_state = DrivingState.Normal;

        float obj_grip = (current_state == DrivingState.Drifting)? drift_grip : normal_grip;

        current_grip = Mathf.Lerp(current_grip, 
                                  obj_grip, 
                                  grip_transition_speed * Time.fixedDeltaTime);

        float lateral_speed = Vector3.Dot(rb.linearVelocity, transform.right);
        Vector3 lateral_force = transform.right * (-lateral_speed * current_grip);

        rb.AddForce(transform.forward * move * new_acceleration, ForceMode.Acceleration );
        rb.AddForce(lateral_force, ForceMode.Acceleration );

        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, max_speed);

    }
}
