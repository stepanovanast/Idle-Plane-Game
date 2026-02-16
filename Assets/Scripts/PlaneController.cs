using UnityEngine;

public class PlaneController : MonoBehaviour
{
    public float baseSpeed = 100f;        
    public float boostSpeed = 200f;       
    public float pitchSpeed = 30f;        
    public float rollSpeed = 80f;         
    public float turnSpeed = 40f;         
    public float autoLevelSpeed = 20f;
    public float maxPitchAngle = 45f;
    public float yawSpeed = 30f;
    public float liftDuringTurn = 15f;    // NEW: Compensates for drooping during turns
    
    private float currentRoll = 0f;
    private float currentPitch = 0f;
    
    void Update()
    {
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) 
            ? boostSpeed 
            : baseSpeed;
        
        float pitchInput = Input.GetAxis("Horizontal");    // A/D
        float rollInput = Input.GetAxis("Vertical");       // W/S
        
        // Apply pitch (A/D controls X-axis rotation)
        float pitch = pitchInput * pitchSpeed * Time.deltaTime;
        transform.Rotate(pitch, 0, 0, Space.Self);
        
        // CLAMP X ROTATION to -45 to +45
        Vector3 currentRotation = transform.localEulerAngles;
        float xRotation = currentRotation.x;
        
        // Convert from 0-360 to -180 to 180
        if (xRotation > 180) xRotation -= 360;
        
        // Clamp to ±maxPitchAngle
        xRotation = Mathf.Clamp(xRotation, -maxPitchAngle, maxPitchAngle);
        
        // Apply clamped rotation back
        transform.localEulerAngles = new Vector3(xRotation, currentRotation.y, currentRotation.z);
        
        // Apply roll (W/S controls Z-axis rotation)
        float roll = -rollInput * rollSpeed * Time.deltaTime;
        transform.Rotate(0, 0, roll, Space.Self);
        
        // Get current pitch angle (X-axis)
        currentPitch = transform.localEulerAngles.x;
        if (currentPitch > 180) currentPitch -= 360;
        
        // AUTO-LEVELING PITCH: When no A/D input, gradually return pitch to level
        if (Mathf.Abs(pitchInput) < 0.1f)
        {
            float pitchLevelingAmount = -currentPitch * autoLevelSpeed * Time.deltaTime;
            transform.Rotate(pitchLevelingAmount, 0, 0, Space.Self);
        }
        
        // Get current roll angle (Z-axis)
        currentRoll = transform.localEulerAngles.z;
        if (currentRoll > 180) currentRoll -= 360;
        
        // Turn based on roll
        float turnAmount = (currentRoll / 90f) * turnSpeed * Time.deltaTime;
        transform.Rotate(0, -turnAmount, 0, Space.Self);
        
        // NEW: Apply lift during turns to prevent drooping
        // When banked, add upward rotation proportional to roll angle
        float liftCompensation = Mathf.Abs(currentRoll / 90f) * liftDuringTurn * Time.deltaTime;
        transform.Rotate(-liftCompensation, 0, 0, Space.Self);
        
        // Turn nose left/right when pressing A/D
        float yaw = pitchInput * yawSpeed * Time.deltaTime;
        transform.Rotate(0, yaw, 0, Space.Self);
        
        // Move forward
        transform.position += -transform.right * currentSpeed * Time.deltaTime;
    }
}