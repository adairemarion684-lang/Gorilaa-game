using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GorillaLocomotion : MonoBehaviour
{
    public Transform leftHand;
    public Transform rightHand;
    public float handRadius = 0.12f;
    public float pushMultiplier = 1.15f;
    public float maxSpeed = 7f;
    public LayerMask climbableLayers = ~0;

    Rigidbody body;
    Vector3 previousLeft, previousRight;
    bool initialized;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.constraints = RigidbodyConstraints.FreezeRotation;
    }

    void FixedUpdate()
    {
        if (!leftHand || !rightHand) return;
        if (!initialized)
        {
            previousLeft = leftHand.position;
            previousRight = rightHand.position;
            initialized = true;
            return;
        }

        Vector3 push = -(
            ContactDelta(leftHand.position, previousLeft) +
            ContactDelta(rightHand.position, previousRight)) * pushMultiplier;

        if (push.sqrMagnitude > 0.000001f)
        {
            body.velocity += push / Time.fixedDeltaTime;
            body.velocity = Vector3.ClampMagnitude(body.velocity, maxSpeed);
        }

        previousLeft = leftHand.position;
        previousRight = rightHand.position;
    }

    Vector3 ContactDelta(Vector3 current, Vector3 previous)
    {
        return Physics.CheckSphere(current, handRadius, climbableLayers,
            QueryTriggerInteraction.Ignore) ? current - previous : Vector3.zero;
    }
}
