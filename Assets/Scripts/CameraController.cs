using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private Transform target;
    [SerializeField] private float cameraSpeed = 5;
    [SerializeField] private float minCameraDistance = 0;
    [SerializeField] private float cameraDistance = 0;

    //private variables
    private Transform cameraTransform;
    private PlayerInput input;
    private float scrollValue = 0;


    private void Awake()
    {
        input = GetComponent<PlayerInput>();
        cameraTransform = Camera.main.transform;
        cameraTransform.position = transform.position;
        cameraTransform.rotation = transform.rotation;
        cameraTransform.parent = transform;
    }

    private void Update()
    {
        HandleTracking();
    }

    private void HandleTracking()
    {
        transform.LookAt(target);
        cameraTransform.LookAt(target);
        Vector3 camPos = transform.position + (transform.forward.normalized * cameraDistance);
        cameraTransform.position = Vector3.Lerp(cameraTransform.position, camPos, Time.deltaTime * cameraSpeed);
    }

    public void OnScrollPerformed(InputAction.CallbackContext context)
    {
        scrollValue = context.ReadValue<Vector2>().y;
        cameraDistance += scrollValue;
        cameraDistance = Mathf.Max(minCameraDistance, cameraDistance);
    }
}
