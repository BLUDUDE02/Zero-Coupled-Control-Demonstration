using UnityEngine;

public class SensorPacket
{
    public Vector3 averageTorque = Vector3.zero;
    public Vector3 localUp = Vector3.zero;
    public bool canThrust;
}

public static class ActuatorMethods
{
    public static (Vector3 direction, float force) GetDecisionForActuator(Vector3 intendedDir, SensorPacket packet, float maxThrust = 5, float uprightStrength = 0.4f)
    {
        Vector3 avgTorque = packet.averageTorque;
        Vector3 localUp = packet.localUp;

        // === Torque constraint correction ===
        Vector3 constraintDir = avgTorque.sqrMagnitude > 0.0001f
                                    ? avgTorque.normalized
                                    : Vector3.zero;

        Vector3 correctedDir = intendedDir;
        if (constraintDir != Vector3.zero)
            correctedDir = Vector3.ProjectOnPlane(intendedDir, constraintDir);

        correctedDir.Normalize();


        // === Compute upright error (torque required to stand up) ===
        Quaternion rotDelta = Quaternion.FromToRotation(localUp, Vector3.up);
        rotDelta.ToAngleAxis(out float angle, out Vector3 axis);

        // tilt: 0 → upright, 1 → 90deg or more
        float normalizedTilt = Mathf.Clamp01(angle / 90f);

        // Direction to correct upright
        Vector3 uprightCorrection = axis == Vector3.zero
            ? Vector3.zero
            : axis.normalized * (-1f); // rotate opposite the lean

        // Blend movement direction + upright vector
        correctedDir = (correctedDir + uprightCorrection * uprightStrength).normalized;


        // === "Amount of force needed" ===
        // Use tilt, but also scale by how far intendedDir differs from correctedDir
        float movementDeviation =
            1f - Vector3.Dot(intendedDir.normalized, correctedDir);

        // Combine into a final recommended force level
        float force = Mathf.Min(Mathf.Clamp01(normalizedTilt + movementDeviation), maxThrust);

        return (correctedDir, force);
    }
}