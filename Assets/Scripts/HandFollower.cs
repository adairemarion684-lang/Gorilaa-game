using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class HandFollower : MonoBehaviour
{
    public Transform trackedTarget;
    public float followSpeed = 18f;
    public float rotationSpeed = 18f;
    Rigidbody body;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void FixedUpdate()
    {
        if (!trackedTarget) return;
        Vector3 velocity = (trackedTarget.position - body.position) * followSpeed;
        body.velocity = Vector3.ClampMagnitude(velocity, 12f);
        body.MoveRotation(Quaternion.Slerp(body.rotation, trackedTarget.rotation,
            rotationSpeed * Time.fixedDeltaTime));
    }
}
