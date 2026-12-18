
using UnityEngine;

public class DroneTiltController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DroneController droneController;
    [SerializeField] private Transform droneVisual;

    [Header("Movement Tilt")]
    [SerializeField] private float maxPitch = 15f;
    [SerializeField] private float maxRoll = 12f;

    [Header("Turning Bank")]
    [SerializeField] private float maxBankAngle = 18f;
    [SerializeField] private float bankSensitivity = 0.15f;

    [Header("Smoothing")]
    [SerializeField] private float tiltSmoothing = 5f;

    private Quaternion initialRotation;
    private float previousYaw;

    private void Start()
    {
        if (droneController == null || droneVisual == null)
        {
            Debug.LogError("DroneTiltController: Missing references!");
            enabled = false;
            return;
        }

        initialRotation = droneVisual.localRotation;

        previousYaw = transform.eulerAngles.y;
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        if (deltaTime <= 0f)
            return;

        // Convert movement direction into local space.
        Vector3 localDirection = transform.InverseTransformDirection(droneController.MovementDirection);

        localDirection.y = 0f;

        // Calculate forward and sideways tilt.
        float targetPitch = localDirection.z * maxPitch;

        float movementRoll = -localDirection.x * maxRoll;

        // Calculate turning speed using yaw rotation.
        float currentYaw = transform.eulerAngles.y;

        float yawChange = Mathf.DeltaAngle(previousYaw,currentYaw);

        float turningSpeed = yawChange / deltaTime;

        previousYaw = currentYaw;

        // Calculate banking angle.
        float targetBank = Mathf.Clamp(-turningSpeed * bankSensitivity,-maxBankAngle,maxBankAngle);

        // Combine sideways movement tilt and turning bank.
        float targetRoll = Mathf.Clamp(movementRoll + targetBank,-maxBankAngle,maxBankAngle);

        Quaternion targetRotation =initialRotation * Quaternion.Euler(targetPitch,0f,targetRoll);

        // Smoothly rotate the drone visual.
        droneVisual.localRotation = Quaternion.Slerp(droneVisual.localRotation,targetRotation,tiltSmoothing * deltaTime );
    }
}
