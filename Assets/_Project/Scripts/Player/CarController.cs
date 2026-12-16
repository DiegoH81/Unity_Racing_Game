
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    public float acceleration = 35f;
    public float maxSpeed = 25f;
    public float steering = 100f;
    public float lateralGrip = 5.0f;
    public float steeringScale = 0.4f;

    private Rigidbody rb;
    private bool hand_brake = false;
    private bool nitro = false;
    private bool resetRequested = false;
    private float brakeDeceleration = 20.0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = 1.2f;
    }

    void Update()
    {
        hand_brake = Input.GetKey(KeyCode.Space);
        nitro = Input.GetKey(KeyCode.LeftShift);
        
        if (Input.GetKeyDown(KeyCode.R))
            resetRequested = true;
    }

    void FixedUpdate()
    {
        if (resetRequested)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = Vector3.zero;
            rb.rotation = Quaternion.identity;
            resetRequested = false;
        }


        float move = Input.GetAxis("Vertical");
        float turn = Input.GetAxis("Horizontal");


        float new_acceleration = acceleration;
        if (nitro && move > 0.0f)
            new_acceleration *= 1.2f;

        float lateral_speed = Vector3.Dot(rb.linearVelocity, transform.right);
        lateral_speed = -lateral_speed * lateralGrip;
        Vector3 force = transform.right * lateral_speed;

        rb.AddForce(transform.forward * move * new_acceleration, ForceMode.Acceleration );
        rb.AddForce(force, ForceMode.Acceleration );

        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);

        // Drift
        if (hand_brake && rb.linearVelocity.magnitude > 0.1f)
        {
            Vector3 brakeForce = -rb.linearVelocity.normalized * brakeDeceleration;
            rb.AddForce( brakeForce,
                         ForceMode.Acceleration );
        }

        float normalized_velocity = Mathf.Clamp01(rb.linearVelocity.magnitude / maxSpeed);
        float steering_factor = Mathf.Lerp(1.0f, steeringScale, normalized_velocity);

        if (rb.linearVelocity.magnitude > 0.01f)
        {
            float rotation = turn * steering * steering_factor * Time.fixedDeltaTime;
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0, rotation, 0));
        }
    }
}
