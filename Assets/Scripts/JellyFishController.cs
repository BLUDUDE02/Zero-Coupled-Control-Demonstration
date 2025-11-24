using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class JellyFishController : MonoBehaviour
{
    //private variables
    private Rigidbody rb;
    private ActuatorController[] actuators;
    private VectorField3D vectorField;

    [Header("Configuration")]
    [SerializeField] private Transform targetObject;
    [SerializeField] private bool autoGen = true;
    [SerializeField] private int actuatorCount = 8;
    [SerializeField] private float actuatorPlacementDistance = 1.5f;
    [SerializeField] private float actuatorThrust = 5f;
    [SerializeField] private GameObject actuatorPrefab;
    [SerializeField] private float linearDragForce = 1;

    [Header("Timing")]
    [SerializeField] private float recievePacketTime = 0.05f;
    [SerializeField] private float sendPacketTime = 0.075f;

    [Header("Debug")]
    public Vector3 target = Vector3.zero;
    public bool enableActuators = true;
    public bool centralMode = false;

    private bool canThrust = true;

    void Awake()
    {
        vectorField = FindFirstObjectByType<VectorField3D>();
        rb = GetComponent<Rigidbody>();
        if (autoGen)
        {
            actuators = GenerateActuators();
        }
    }

    void FixedUpdate()
    {
        target = targetObject.position;
        ApplyDrag();
        foreach (ActuatorController actuator in actuators)
        {
            actuator.SetEnabled(enableActuators);
            actuator.SetTarget(target);
        }

        if (!centralMode)
        {
            StopAllCoroutines();
        }
        else
        {
            if (canThrust)
            {
                StartCoroutine(RunProcessorLoop());
            }
        }
    }

    private void ApplyDrag()
    {
        // normal drag
        Vector3 v = rb.linearVelocity;
        Vector3 dragForce = -v * linearDragForce;
        rb.AddForce(dragForce, ForceMode.Acceleration);

        // sample flow
        Vector3 flow = vectorField.Sample(transform.position);
        Vector3 flowDir = flow.normalized;
        float flowStrength = flow.magnitude * vectorField.strength;

        Rigidbody[] outerBodies = actuators.Select(a => a.GetComponent<Rigidbody>()).ToArray();

        // compute exposures
        float[] exposures = new float[outerBodies.Length + 1];
        float exposureSum = 0;

        // central body gets uniform exposure
        exposures[0] = 0.2f; // tweak this
        exposureSum += exposures[0];

        for (int i = 0; i < outerBodies.Length; i++)
        {
            Vector3 offset = outerBodies[i].position - rb.position;
            float e = Mathf.Max(0f, Vector3.Dot(offset.normalized, flowDir)); // directional exposure
            exposures[i + 1] = e;
            exposureSum += e;
        }

        // normalize + apply forces
        // central
        rb.AddForce(flowDir * flowStrength * (exposures[0] / exposureSum), ForceMode.Acceleration);

        // outer bodies
        for (int i = 0; i < outerBodies.Length; i++)
        {
            float w = exposures[i + 1] / exposureSum;
            outerBodies[i].AddForce(flowDir * flowStrength * w, ForceMode.Acceleration);
        }
    }

    #region Generation Methods
    private ActuatorController[] GenerateActuators()
    {
        ActuatorController[] actuatorArray = new ActuatorController[actuatorCount];
        for (int i = 0; i < actuatorCount; i++)
        {
            float angleDeg = i * 360 / actuatorCount;
            Vector3 position = GenerateRadialCoordinate(angleDeg, actuatorPlacementDistance);
            ActuatorController actuator = Instantiate(
                                            actuatorPrefab,
                                            position,
                                            Quaternion.identity).GetComponent<ActuatorController>();
            actuatorArray[i] = actuator;
            actuator.Setup(actuatorThrust, linearDragForce);

            Rigidbody actuatorRb = actuator.GetComponent<Rigidbody>();

            FixedJoint selfJoint = gameObject.AddComponent<FixedJoint>();
            selfJoint.connectedBody = actuatorRb;
            if (i > 0)
            {
                Rigidbody lastActRb = actuatorArray[i - 1].GetComponent<Rigidbody>();
                FixedJoint pairJoint = actuatorRb.AddComponent<FixedJoint>();
                pairJoint.connectedBody = lastActRb;
            }
        }
        if (actuatorCount > 1)
        {
            Rigidbody actuatorRb = actuatorArray[actuatorCount - 1].GetComponent<Rigidbody>();
            Rigidbody lastActRb = actuatorArray[0].GetComponent<Rigidbody>();
            FixedJoint pairJoint = actuatorRb.AddComponent<FixedJoint>();
            pairJoint.connectedBody = lastActRb;
        }

        return actuatorArray;
    }

    private Vector3 GenerateRadialCoordinate(float angleDeg, float distance)
    {
        return transform.position + Quaternion.AngleAxis(angleDeg, transform.up) * transform.forward * distance;
    }
    #endregion

    private IEnumerator RunProcessorLoop()
    {
        canThrust = false;
        List<(ActuatorController, Vector3, float)> opList = new();
        yield return new WaitForSeconds(recievePacketTime); // assume can request all sensors at once

        foreach (ActuatorController a in actuators)
        {
            SensorPacket s = a.PollSensors();
            if (s.canThrust)
            {
                Vector3 targetDirection = (target - a.transform.position).normalized;
                (Vector3 decision, float force) = ActuatorMethods.GetDecisionForActuator(targetDirection, s);
                opList.Add((a, decision, force));
            }
        }

        yield return new WaitForSeconds(sendPacketTime); // assume can send all commands at once

        foreach (var element in opList)
        {
            element.Item1.ApplyMovement(element.Item2, element.Item3);
        }
        canThrust = true;
    }
}
