using UnityEngine;

// Single-script buggy controller: drives four WheelColliders and syncs four
// visual wheel transforms. The visuals must live on DIFFERENT GameObjects than
// the WheelColliders: writing a pose back onto the collider's own hub every
// frame feeds the suspension loop (pose -> hub write -> pose) and the car
// spins. One script on the root also keeps the drive/steer wiring in one place.
public class SimpleBuggyController : MonoBehaviour
{
    [Tooltip("Wheel colliders, order: FL, FR, RL, RR")]
    public WheelCollider[] wheels = new WheelCollider[4];

    [Tooltip("Visual wheel transforms, same order. Must NOT be the colliders' own GameObjects.")]
    public Transform[] wheelVisuals = new Transform[4];

    [Tooltip("Steerable per wheel, same order as wheels")]
    public bool[] steerable = new bool[] { true, true, false, false };

    [Tooltip("Motorized per wheel, same order as wheels")]
    public bool[] motorized = new bool[] { true, true, false, false };

    public float motorTorque = 2000f;
    public float maxSpeed = 20f;
    public float steeringRange = 30f;
    public float steeringRangeAtMaxSpeed = 10f;

    [Tooltip("Vertical offset added to the Rigidbody centre of mass")]
    public float centreOfGravityOffset = -1f;

    [Tooltip("Wheel damping rate applied to all wheels")]
    [Min(0f)]
    public float wheelDampingRate = 1f;

    Rigidbody rigidBody;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        rigidBody.centerOfMass += Vector3.up * centreOfGravityOffset;

        if (wheels == null) return;

        foreach (WheelCollider wheel in wheels)
        {
            if (wheel != null)
                wheel.wheelDampingRate = wheelDampingRate;
        }
    }

    void Update()
    {
        float vInput = Input.GetAxis("Vertical");
        float hInput = Input.GetAxis("Horizontal");

        float forwardSpeed = Vector3.Dot(transform.forward, rigidBody.velocity);
        float speedFactor = Mathf.InverseLerp(0f, maxSpeed, forwardSpeed);
        float currentMotorTorque = Mathf.Lerp(motorTorque, 0f, speedFactor);
        float currentSteerRange = Mathf.Lerp(steeringRange, steeringRangeAtMaxSpeed, speedFactor);

        for (int i = 0; i < wheels.Length; i++)
        {
            WheelCollider wheel = wheels[i];
            if (wheel == null) continue;

            if (steerable[i])
                wheel.steerAngle = hInput * currentSteerRange;


            wheel.motorTorque = motorized[i] ? vInput * currentMotorTorque : 0f;

            Transform visual = wheelVisuals[i];
            if (visual != null)
            {

                wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
                visual.SetPositionAndRotation(position, rotation);
            }
        }
    }
}