using UnityEngine;

public class CarInput : MonoBehaviour
{
    private bool hand_brake = false;
    private bool nitro = false;
    private bool reset_requested = false;
    private float move;
    private float turn;

    void Update()
    {
        hand_brake = Input.GetKey(KeyCode.Space);
        nitro = Input.GetKey(KeyCode.LeftShift);
        
        move = Input.GetAxis("Vertical");
        turn = Input.GetAxis("Horizontal");

        if (Input.GetKeyDown(KeyCode.R))
            reset_requested = true;
    }

    public void consume_reset()
    {
        reset_requested = false;
    }

    public bool Reset => reset_requested;
    public bool Nitro => nitro;
    public bool HandBrake => hand_brake;
    public float Move => move;
    public float Turn => turn;
}
