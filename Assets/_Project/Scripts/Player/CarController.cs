using UnityEngine;

public class CarController : MonoBehaviour
{
    public float speed = 10.0f;
    public float rotationSpeed = 100.0f;

    void Start()
    {
        
    }

    void Update()
    {
        float acceleration = Input.GetAxis("Vertical");
        float steering = Input.GetAxis("Horizontal");

        transform.Translate( Vector3.forward * acceleration * speed * Time.deltaTime );
        transform.Rotate( Vector3.up * steering * rotationSpeed * Time.deltaTime );
    }
}
