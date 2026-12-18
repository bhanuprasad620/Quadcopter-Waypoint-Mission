
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

public class WaypointManager : MonoBehaviour
{
    // Configuration
    [Header("Waypoint Configuration")]
    [SerializeField] private GameObject waypointPrefab;
    [SerializeField] private LayerMask groundLayer;

    [Header("Camera Configuration")]
    [SerializeField] private Camera sceneCamera;

    [Header("Raycast Configuration")]
    [SerializeField] private float rayDistance = 500f;

    [Header("Selection Configuration")]
    [SerializeField] private float selectionRadiusPixels = 45f;

    // Mission requirement
    private const int RequiredWaypointCount = 4;

    // Waypoint storage
    private readonly List<GameObject> waypoints = new();

    // Editing state
    private bool placementEnabled = true;
    private GameObject selectedWaypoint;


    // Public information for other systems
    public bool HasFourWaypoints => waypoints.Count == RequiredWaypointCount;

    public int WaypointCount => waypoints.Count;

    public IReadOnlyList<GameObject> Waypoints => waypoints;


    private void Awake()
    {
        if (sceneCamera == null)
        {
            sceneCamera = Camera.main;
        }
    }


    private void Update()
    {
        if (!placementEnabled || Mouse.current == null)
            return;

        // Start interaction
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Ignore clicks over UI.
            if (EventSystem.current != null &&EventSystem.current.IsPointerOverGameObject())
                return;

            Vector2 mousePosition = Mouse.current.position.ReadValue();

            // First check whether an existing waypoint was clicked.
            if (TrySelectWaypoint(mousePosition))
                return;

            // Otherwise, create a new waypoint.
            TryPlaceWaypoint();
        }

        // Drag selected waypoint across the ground.
        if (selectedWaypoint != null && Mouse.current.leftButton.isPressed)
        {
            if (TryGetGroundPosition(out Vector3 groundPosition))
            {
                selectedWaypoint.transform.position = groundPosition;
            }
        }

        // Finish dragging.
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (selectedWaypoint != null)
            {
                WaypointVisualController visual = selectedWaypoint.GetComponent<WaypointVisualController>();

                if (visual != null)
                {
                    visual.RestorePreviousState();
                }
            }

            selectedWaypoint = null;
        }
    }


    // ========================================================
    // WAYPOINT SELECTION
    // ========================================================

    private bool TrySelectWaypoint(Vector2 mousePosition)
    {
        if (sceneCamera == null)
            return false;

        GameObject closestWaypoint = null;

        float closestDistance = selectionRadiusPixels *selectionRadiusPixels;

        foreach (GameObject waypoint in waypoints)
        {
            if (waypoint == null)
                continue;

            Vector3 screenPosition =sceneCamera.WorldToScreenPoint(waypoint.transform.position);

            // Ignore waypoints behind the camera.
            if (screenPosition.z < 0f)
                continue;

            Vector2 waypointScreenPosition = new Vector2( screenPosition.x,screenPosition.y);

            float distanceSquared =(mousePosition - waypointScreenPosition).sqrMagnitude;

            if (distanceSquared < closestDistance)
            {
                closestDistance = distanceSquared;
                closestWaypoint = waypoint;
            }
        }

        if (closestWaypoint == null)
            return false;

        selectedWaypoint = closestWaypoint;

        WaypointVisualController visual = selectedWaypoint.GetComponent<WaypointVisualController>();

        if (visual != null)
        {
            visual.SetSelected();
        }

        Debug.Log(   $"Selected {selectedWaypoint.name}");

        return true;
    }


    // ========================================================
    // WAYPOINT PLACEMENT
    // ========================================================

    private void TryPlaceWaypoint()
    {
        if (sceneCamera == null)
        {
            Debug.LogError("WaypointManager: Camera is missing.");
            return;
        }

        if (waypointPrefab == null)
        {
            Debug.LogError("WaypointManager: Prefab is missing.");
            return;
        }

        if (waypoints.Count >= RequiredWaypointCount)
        {
            Debug.Log("Maximum of four waypoints reached.");
            return;
        }

        if (TryGetGroundPosition(out Vector3 position))
        {
            CreateWaypoint(position);
        }
    }


    // ========================================================
    // GROUND DETECTION
    // ========================================================

    private bool TryGetGroundPosition(out Vector3 position)
    {
        position = Vector3.zero;

        if (sceneCamera == null || Mouse.current == null)
            return false;

        Ray ray = sceneCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        if (Physics.Raycast(ray,out RaycastHit hit,rayDistance,groundLayer,QueryTriggerInteraction.Ignore))
        {
            position = hit.point;
            return true;
        }

        return false;
    }


    // ========================================================
    // WAYPOINT CREATION
    // ========================================================


    private void CreateWaypoint(Vector3 position)
    {
        GameObject newWaypoint = Instantiate( waypointPrefab,position, Quaternion.identity, transform);

        int waypointNumber = waypoints.Count + 1;

        newWaypoint.name = $"Waypoint_{waypointNumber}";

        // Find the TextMeshPro label inside the waypoint prefab.
        TMP_Text numberLabel = newWaypoint.GetComponentInChildren<TMP_Text>(true);

        if (numberLabel != null)
        {
            numberLabel.text = waypointNumber.ToString();
        }
        else
        {
            Debug.LogWarning(
                $"Waypoint {waypointNumber} has no number label."
            );
        }

        waypoints.Add(newWaypoint);

        Debug.Log( $"Waypoint {waypointNumber} placed at {position}. " +
            $"Total: {waypoints.Count}/{RequiredWaypointCount}" );
    }



    // ========================================================
    // RESET SYSTEM
    // ========================================================

    public void ResetWaypoints()
    {
        foreach (GameObject waypoint in waypoints)
        {
            if (waypoint != null)
            {
                Destroy(waypoint);
            }
        }

        waypoints.Clear();

        selectedWaypoint = null;

        placementEnabled = true;

        Debug.Log("All waypoints cleared. Editing enabled.");
    }


    // ========================================================
    // MISSION EDITING CONTROL
    // ========================================================

    public void SetPlacementEnabled(bool enabled)
    {
        placementEnabled = enabled;

        // Cancel any active selection.
        if (!enabled)
        {
            selectedWaypoint = null;
        }
    }
}
