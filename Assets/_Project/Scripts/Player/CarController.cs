
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    public float steeringScale = 0.4f;
    public float brakeDeceleration = 20.0f;

    private Rigidbody rb;
    private CarInput input;
    private CarMovement movement;
    private CarSteering steering;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = 1.2f;

        input = GetComponent<CarInput>();
        movement = GetComponent<CarMovement>();
        steering = GetComponent<CarSteering>();
    }

    
    void FixedUpdate()
    {
        if (input.Reset)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = Vector3.zero;
            rb.rotation = Quaternion.identity;

            input.consume_reset();
        }

        movement.Move(input.Move, input.Nitro, input.HandBrake);
        steering.steer(input.Turn, movement.max_speed);
    }
}
