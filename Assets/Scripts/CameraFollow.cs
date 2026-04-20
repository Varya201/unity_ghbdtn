using UnityEngine;

public class CameraFollow: MonoBehaviour

{
    public Transform target;
    public float smoothSpeed = 0.125f;
    public Vector3 offset;
    private void LateUpdate()
    {
        Vector3 disiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, disiredPosition, smoothSpeed);
        transform.LookAt(target);
    }
}
