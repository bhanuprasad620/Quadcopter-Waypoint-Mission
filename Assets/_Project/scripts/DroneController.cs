
using System.Collections;
using UnityEngine;

public class DroneController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float movementSpeed = 4f;
    [SerializeField] private float acceleration = 3f;
    [SerializeField] private float deceleration = 5f;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 180f;

    [Header("Movement Precision")]
    [SerializeField] private float arrivalDistance = 0.05f;

    // Public movement information.
    public bool IsMoving { get; private set; }

    public Vector3 MovementDirection { get; private set; }

    // Move the drone towards a target position.
    public IEnumerator MoveTo(Vector3 targetPosition)
    {
        IsMoving = true;

        // Start each movement from zero speed.
        float currentSpeed = 0f;

        while (Vector3.Distance(transform.position, targetPosition) > arrivalDistance)
        {
            float deltaTime = Time.deltaTime;

            // Calculate direction towards target.
            Vector3 direction = targetPosition - transform.position;

            float remainingDistance = direction.magnitude;

            // Make movement direction available to the tilt controller.
            MovementDirection = direction.normalized;

            // Ignore vertical direction for rotation.
            Vector3 horizontalDirection = Vector3.ProjectOnPlane(direction, Vector3.up);

            // Rotate towards the target.
            if (horizontalDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(horizontalDirection);

                transform.rotation = Quaternion.RotateTowards( transform.rotation,targetRotation,rotationSpeed * deltaTime);
            }

            // Calculate remaining stopping distance.
            float stoppingDistance = Mathf.Max(0f, remainingDistance - arrivalDistance);

            // Calculate maximum safe speed for deceleration.
            float safeSpeed = Mathf.Sqrt(2f * deceleration * stoppingDistance);

            // Never exceed maximum movement speed.
            float targetSpeed = Mathf.Min(movementSpeed, safeSpeed);

            // Choose acceleration or deceleration.
            float speedChangeRate = targetSpeed > currentSpeed ? acceleration : deceleration;

            // Gradually adjust current speed.
            currentSpeed = Mathf.MoveTowards(currentSpeed,targetSpeed,speedChangeRate * deltaTime );

            // Move the drone using its current speed.
            transform.position = Vector3.MoveTowards(transform.position,targetPosition,currentSpeed * deltaTime );

            yield return null;
        }

        // Ensure exact arrival position.
        transform.position = targetPosition;

        // Reset movement information.
        MovementDirection = Vector3.zero;
        IsMoving = false;
    }

    // Take off to the specified altitude.
    public IEnumerator TakeOff(float flightAltitude)
    {
        Vector3 currentPosition = transform.position;

        Vector3 takeoffPosition = new Vector3( currentPosition.x, flightAltitude, currentPosition.z);

        Debug.Log("Drone takeoff started.");

        yield return MoveTo(takeoffPosition);

        Debug.Log("Drone reached flight altitude.");
    }

    // Land at the specified altitude.
    public IEnumerator Land(float landingAltitude)
    {
        Vector3 currentPosition = transform.position;

        Vector3 landingPosition = new Vector3( currentPosition.x,landingAltitude,currentPosition.z );

        Debug.Log("Drone landing started.");

        yield return MoveTo(landingPosition);

        Debug.Log("Drone landing completed.");
    }
}
