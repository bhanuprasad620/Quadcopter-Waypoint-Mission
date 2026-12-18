
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MissionManager : MonoBehaviour
{
    // ========================================================
    // SYSTEM REFERENCES
    // ========================================================

    [Header("System References")]
    [SerializeField] private DroneController droneController;
    [SerializeField] private WaypointManager waypointManager;
    [SerializeField] private MissionHUDController missionHUD;
    [SerializeField] private PropellerController propellerController;
    [SerializeField] private FlightPathVisualizer flightPathVisualizer;
    [SerializeField] private Button resetMissionButton;



    // ========================================================
    // MISSION SETTINGS
    // ========================================================

    [Header("Mission Settings")]
    [SerializeField] private float flightAltitude = 5f;
    [SerializeField] private float hoverDuration = 2f;

    private Vector3 startingPosition;
    private Quaternion startingRotation;

    // ========================================================
    // MISSION STATE
    // ========================================================

    private enum MissionState
    {
        WaitingForWaypoints,
        Running,
        Completed
    }

    private MissionState currentState = MissionState.WaitingForWaypoints;

    // ========================================================
    // INITIALIZATION
    // ========================================================

    private void Start()
    {
        if (droneController == null)
        {
            Debug.LogError("DroneController reference is missing!");
            return;
        }

        if (waypointManager == null)
        {
            Debug.LogError("WaypointManager reference is missing!");
            return;
        }

        if (propellerController == null)
        {
            propellerController =
                droneController.GetComponent<PropellerController>();
        }

        if (propellerController == null)
        {
            Debug.LogError("PropellerController reference is missing!");
            return;
        }

        startingPosition = droneController.transform.position;
        startingRotation = droneController.transform.rotation;

        // Initialize HUD.
        missionHUD?.SetWaypointProgress(0, 4);
        missionHUD?.SetMissionStatus("Awaiting Waypoints");
        missionHUD?.ClearCurrentTarget();
        missionHUD?.SetFlightStatus("Grounded");

        if (resetMissionButton != null)
        {
            resetMissionButton.interactable = false;
        }

        Debug.Log("MissionManager initialized.");

    }

    // ========================================================
    // AUTOMATIC MISSION START
    // ========================================================

    private void Update()
    {
        if (currentState == MissionState.WaitingForWaypoints &&
            waypointManager != null &&
            waypointManager.HasFourWaypoints)
        {
            StartMission();
        }
    }

    // ========================================================
    // START MISSION
    // ========================================================

    public void StartMission()
    {
        if (currentState != MissionState.WaitingForWaypoints)
            return;
        if (resetMissionButton != null)
        {
            resetMissionButton.interactable = false;
        }
        if (droneController == null || waypointManager == null)
        {
            Debug.LogError("Mission references are missing!");
            return;
        }

        if (!waypointManager.HasFourWaypoints)
        {
            Debug.LogWarning("Place all four waypoints first.");
            return;
        }

        currentState = MissionState.Running;

        // Disable waypoint editing during flight.
        waypointManager.SetPlacementEnabled(false);

        // Reset HUD.
        missionHUD?.SetWaypointProgress(
            0,
            waypointManager.Waypoints.Count
        );

        missionHUD?.SetMissionStatus("Preparing for Takeoff");
        missionHUD?.ClearCurrentTarget();
        missionHUD?.SetFlightStatus("Propellers Starting");

        StartCoroutine(ExecuteMission());
    }

    // ========================================================
    // MISSION EXECUTION
    // ========================================================

    private IEnumerator ExecuteMission()
    {
        Debug.Log("MISSION STARTED");

        // STEP 1: START PROPELLERS.

        propellerController.StartPropellers();

        // STEP 2: TAKEOFF.

        missionHUD?.SetMissionStatus("Taking Off");
        missionHUD?.SetFlightStatus("Taking Off");

        yield return droneController.TakeOff(flightAltitude);

        missionHUD?.SetFlightStatus("Airborne");

        // STEP 3: VISIT ALL FOUR WAYPOINTS.

        for (int i = 0; i < waypointManager.Waypoints.Count; i++)
        {
            GameObject waypoint = waypointManager.Waypoints[i];

            if (waypoint == null)
            {
                Debug.LogError( $"Waypoint {i + 1} is missing. Mission aborted.");

                propellerController.StopPropellers();

                missionHUD?.SetMissionStatus("Mission Aborted");
                missionHUD?.ClearCurrentTarget();
                missionHUD?.SetFlightStatus("Aborted");

                currentState = MissionState.Completed;

                yield break;
            }

            // Get waypoint visual controller.
            WaypointVisualController visual =
                waypoint.GetComponent<WaypointVisualController>();

            // Highlight current waypoint in blue.
            if (visual != null)
                visual.SetSelected();

            // Update HUD target and mission status.
            missionHUD?.SetCurrentTarget(i + 1);
            missionHUD?.SetMissionStatus("Flying to Waypoint " + (i + 1));
            missionHUD?.SetFlightStatus("Flying");

            Vector3 targetPosition = waypoint.transform.position;

            // Maintain constant flight altitude.
            targetPosition.y = flightAltitude;

            Debug.Log($"Moving to Waypoint {i + 1}");

            // Move drone to waypoint.
            yield return droneController.MoveTo(targetPosition);

            Debug.Log($"Reached Waypoint {i + 1}");

            // Mark waypoint as visited.
            if (visual != null)
                visual.SetVisited();

            // STEP 4: UPDATE PROGRESS.

            int visitedCount = i + 1;
            int totalWaypoints = waypointManager.Waypoints.Count;

            missionHUD?.SetWaypointProgress(
                visitedCount,
                totalWaypoints
            );

            // STEP 5: HOVER.

            missionHUD?.SetMissionStatus("Hovering");
            missionHUD?.SetFlightStatus("Hovering");

            Debug.Log(
                $"Waypoint Progress: {visitedCount}/{totalWaypoints}"
            );

            yield return new WaitForSeconds(hoverDuration);
        }

        // STEP 6: RETURN TO STARTING POSITION.

        missionHUD?.ClearCurrentTarget();
        missionHUD?.SetMissionStatus("Returning to Base");
        missionHUD?.SetFlightStatus("Returning");

        Vector3 returnPosition = new Vector3(
            startingPosition.x,
            flightAltitude,
            startingPosition.z
        );

        Debug.Log("Returning to starting position.");

        yield return droneController.MoveTo(returnPosition);

        // STEP 7: LAND.

        missionHUD?.SetMissionStatus("Landing");
        missionHUD?.SetFlightStatus("Landing");

        yield return droneController.Land(startingPosition.y);

        // STEP 8: STOP PROPELLERS.

        propellerController.StopPropellers();

        missionHUD?.SetFlightStatus("Landed");


        // STEP 9: COMPLETE MISSION.

        currentState = MissionState.Completed;
        if (resetMissionButton != null)
        {
            resetMissionButton.interactable = true;
        }

        missionHUD?.SetMissionStatus("Mission Completed");
        missionHUD?.ClearCurrentTarget();
        missionHUD?.SetFlightStatus("Landed");

        Debug.Log("MISSION COMPLETED SUCCESSFULLY!");
    }

    public void ResetMission()
    {
        if (resetMissionButton != null)
        {
            resetMissionButton.interactable = false;
        }
        Debug.Log("RESET BUTTON CLICKED!");

        // Prevent resetting during an active mission.
        if (currentState == MissionState.Running)
        {
            Debug.LogWarning("Reset blocked: Mission is still running.");
            return;
        }

        // Validate required references.
        if (droneController == null ||
            waypointManager == null ||
            propellerController == null)
        {
            Debug.LogError("Reset failed: Missing system references!");
            return;
        }

        // Stop propellers.
        propellerController.StopPropellers();

        // Restore drone transform.
        droneController.transform.SetPositionAndRotation(
            startingPosition,
            startingRotation
        );

        // Remove existing waypoints.
        waypointManager.ResetWaypoints();

        // Enable waypoint placement.
        waypointManager.SetPlacementEnabled(true);

        // Reset flight path.
        if (flightPathVisualizer != null)
        {
            flightPathVisualizer.ResetFlightPath();
        }
        else
        {
            Debug.LogWarning("FlightPathVisualizer reference is missing!");
        }

        // Reset HUD.
        missionHUD?.SetWaypointProgress(0, 4);
        missionHUD?.SetMissionStatus("Awaiting Waypoints");
        missionHUD?.ClearCurrentTarget();
        missionHUD?.SetFlightStatus("Grounded");

        // Reset mission state.
        currentState = MissionState.WaitingForWaypoints;

        Debug.Log("MISSION RESET SUCCESSFULLY!");
    }

}
