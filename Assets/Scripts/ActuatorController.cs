using System.Collections;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ActuatorController : MonoBehaviour
{
    //private references
    private Rigidbody rb;
    private FixedJoint[] joints;

    [Header("Configuration")]
    [SerializeField] private float thrust = 5f;
    [SerializeField] private float linearDragForce = 1;
    public float thrustTime = 0.1f;

    [Header("Debug")]
    public Vector3 heading { get; private set; } = Vector3.zero;
    public bool canThrust = true;
    [SerializeField] private bool actuatorEnabled = false;
    public Vector3 target = Vector3.zero;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        FixedJoint[] globalJoints = FindObjectsByType<FixedJoint>(FindObjectsSortMode.InstanceID);
        joints = globalJoints.Where(x => x.connectedBody == rb || x.transform.GetComponent<Rigidbody>() == rb).ToArray();
    }

    public void Setup(float thrustSetting, float dragSetting)
    {
        thrust = thrustSetting;
        linearDragForce = dragSetting;
    }

    public void SetEnabled(bool setting)
    {
        if (actuatorEnabled != setting)
        {
            actuatorEnabled = setting;
        }
    }

    private void FixedUpdate()
    {
        ApplyDrag();
        if (actuatorEnabled && canThrust)
        {
            (Vector3 decision, float force) = ActuatorMethods.GetDecisionForActuator(
                                                                GetDesiredDirection(), 
                                                                PollSensors()
                                                                );
            ApplyMovement(decision, force);
        }
    }

    private void ApplyDrag()
    {
        Vector3 v = rb.linearVelocity;
        Vector3 dragForce = -v * linearDragForce;

        rb.AddForce(dragForce, ForceMode.Acceleration);
    }

    public void ApplyMovement(Vector3 dir, float force)
    {
        if (dir != Vector3.zero && force != 0)
        {
            heading = dir * force;
            StopAllCoroutines();
            StartCoroutine(QueueThrust());
        }
    }

    public void SetTarget(Vector3 inputTarget)
    {
        target = inputTarget;
    }

    public SensorPacket PollSensors()
    {
        return new SensorPacket()
        {
            averageTorque = AverageJointTorques(),
            localUp = transform.up,
            canThrust = canThrust
        };
    }

    private Vector3 AverageJointTorques()
    {
        Vector3 sum = Vector3.zero;

        foreach (var j in joints)
        {
            sum += j.currentTorque;
        }

        return sum / joints.Length;
    }

    private Vector3 GetDesiredDirection()
    {
        return (target - transform.position).normalized;
    }

    Vector3 RandomDirectionWithinAngle(Vector3 centerDir, float maxAngleDeg)
    {
        // Normalize the center direction
        centerDir = centerDir.normalized;

        // Convert angle to radians
        float maxAngleRad = maxAngleDeg * Mathf.Deg2Rad;

        // Pick a random angle inside the cone
        float theta = Random.Range(0f, maxAngleRad);          // angle from center
        float phi = Random.Range(0f, 2f * Mathf.PI);        // rotation around centerDir

        // Spherical → Cartesian
        float x = Mathf.Sin(theta) * Mathf.Cos(phi);
        float y = Mathf.Sin(theta) * Mathf.Sin(phi);
        float z = Mathf.Cos(theta);

        // Build a rotation so (0,0,1) maps to centerDir
        Quaternion rot = Quaternion.FromToRotation(Vector3.forward, centerDir);

        return rot * new Vector3(x, y, z);
    }

    private IEnumerator QueueThrust()
    {
        canThrust = false;
        float time = 0;
        while (time < thrustTime)
        {
            time += Time.deltaTime;
            yield return null;
        }
        canThrust = true;
        rb.AddForce(heading, ForceMode.Impulse);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, heading * 5f);
    }
}
