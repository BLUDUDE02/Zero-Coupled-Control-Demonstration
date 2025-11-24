using UnityEngine;

[RequireComponent(typeof(ActuatorController))]
public class ActuatorAnimation : MonoBehaviour
{
    [Header("Assignments")]
    [SerializeField] private Transform ringA;
    [SerializeField] private Transform ringB;
    [SerializeField] private Transform ringC;

    [Header("Configuration")]
    [SerializeField] private float rotationSpeed = 2.5f;

    private Transform aimHelper;
    private ActuatorController actuator;

    void Awake()
    {
        aimHelper = new GameObject("AimHelper").transform;
        actuator = GetComponent<ActuatorController>();
    }

    void Update()
    {
        PositionGimbal(actuator.heading);
    }

    private float NormalizeAngle(float a)
    {
        if (a > 180f) a -= 360f;
        return a;
    }

    private void PositionGimbal(Vector3 targetDir)
    {
        if (targetDir.sqrMagnitude < 1e-8f) return;
        Vector3 d = targetDir.normalized;
        aimHelper.rotation = Quaternion.LookRotation(d, Vector3.up);
        Vector3 rotTarget = aimHelper.eulerAngles;
        Vector3 rotBase = ringA.parent.eulerAngles;

        float x = rotTarget.x - rotBase.x;
        float y = NormalizeAngle(rotTarget.y);

        ringB.localRotation = Quaternion.Lerp(ringB.localRotation, Quaternion.Euler(new Vector3(x, 0, 0)), Time.deltaTime * rotationSpeed);
        ringC.localRotation = Quaternion.Lerp(ringC.localRotation, Quaternion.Euler(new Vector3(0, y, 0)), Time.deltaTime * rotationSpeed);
    }

}