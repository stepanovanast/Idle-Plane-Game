using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 10, -30);
    public float smoothSpeed = 5f;
    
    void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("CameraFollow: No target set!");
            return;
        }
        
        // Calculate position behind and above plane
        Vector3 desiredPosition = target.position + target.TransformDirection(offset);
        
        // Smoothly move camera
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        
        // Look at plane
        transform.LookAt(target);
    }
}
