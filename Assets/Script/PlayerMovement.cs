using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float forwardForce = 500f;
    public float lateralForce = 15f;
    public float targetSpeed = 100f;
    public float maxLateralPosition = 3f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        ForwardMovement();
        LateralMovement();
    }
    
    void ForwardMovement(){
        //Calculate the current forward speed 
        float currentSpeed = rb.linearVelocity.z;

        if (currentSpeed < targetSpeed) {
            rb.AddForce(Vector3.forward * forwardForce * Time.fixedDeltaTime, ForceMode.Force);
        }
        else if (currentSpeed > targetSpeed) {
            // Clamp forward speed to target speed
            Vector3 clampedVelocity = rb.linearVelocity;

            clampedVelocity.z = targetSpeed;
            rb.linearVelocity = clampedVelocity;
    }
    }

    void LateralMovement(){
        float direction = Input.GetAxis("Horizontal");

        Vector3 lateralVelocity = rb.linearVelocity;
        lateralVelocity.x = direction * lateralForce;      
        rb.linearVelocity = lateralVelocity;

        // Clamp the players x postion within the screen bounds
        Vector3 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x , -maxLateralPosition, maxLateralPosition);
        transform.position = clampedPosition;
    }
}
