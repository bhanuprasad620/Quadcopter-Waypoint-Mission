
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(LineRenderer))]
public class FlightPathVisualizer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaypointManager waypointManager;
    [SerializeField] private DroneController droneController;

    [Header("Planned Route Appearance")]
    [SerializeField]
    private Color pathColor =new Color32(0, 217, 255, 255);

    [SerializeField] private float lineWidth = 0.08f;
    [SerializeField] private float heightOffset = 0.12f;
    private Material trailMaterial;

    [Header("Actual Flight Trail")]
    [SerializeField]
    private Color trailColor = new Color32(54, 214, 160, 255);

    [SerializeField] private float trailWidth = 0.06f;

    [SerializeField] private float sampleDistance = 0.05f;

    private LineRenderer lineRenderer;
    private LineRenderer actualTrailRenderer;

    private Material pathMaterial;

    private readonly List<Vector3> trailPoints = new List<Vector3>();

    private bool recordingStarted;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();

        SetupLineRenderer();
        CreateActualFlightTrail();
    }

    private void Update()
    {
        UpdateFlightPath();
        RecordActualFlightPath();
    }

    // Configure the planned route.
    private void SetupLineRenderer()
    {
        lineRenderer.useWorldSpace = true;
        lineRenderer.loop = false;

        lineRenderer.widthMultiplier = lineWidth;

        lineRenderer.startColor = pathColor;
        lineRenderer.endColor = pathColor;

        lineRenderer.alignment = LineAlignment.View;

        lineRenderer.numCornerVertices = 2;
        lineRenderer.numCapVertices = 2;

        lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
        lineRenderer.receiveShadows = false;

        pathMaterial = CreatePathMaterial(pathColor);

        if (pathMaterial == null)
        {
            enabled = false;
            return;
        }

        lineRenderer.sharedMaterial = pathMaterial;
        lineRenderer.enabled = false;
    }

    // Create a second LineRenderer for actual drone movement.
    private void CreateActualFlightTrail()
    {
        GameObject trailObject = new GameObject("ActualFlightTrail");

        trailObject.transform.SetParent(transform, false);

        actualTrailRenderer = trailObject.AddComponent<LineRenderer>();

        actualTrailRenderer.useWorldSpace = true;
        actualTrailRenderer.loop = false;

        actualTrailRenderer.widthMultiplier = trailWidth;

        actualTrailRenderer.startColor = trailColor;
        actualTrailRenderer.endColor = trailColor;

        actualTrailRenderer.alignment = LineAlignment.View;

        actualTrailRenderer.numCornerVertices = 2;
        actualTrailRenderer.numCapVertices = 2;

        actualTrailRenderer.shadowCastingMode = ShadowCastingMode.Off;

        actualTrailRenderer.receiveShadows = false;

        trailMaterial = CreatePathMaterial(trailColor);
actualTrailRenderer.sharedMaterial = trailMaterial;

        actualTrailRenderer.positionCount = 0;
        actualTrailRenderer.enabled = true;
    }

    // Create an Unlit material for both lines.
    private Material CreatePathMaterial(Color color)
    {
        Shader shader = Shader.Find(
            "Universal Render Pipeline/Unlit"
        );

        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        if (shader == null)
        {
            Debug.LogError("Flight path shader not found.");
            return null;
        }

        Material material = new Material(shader);
        material.color = color;

        return material;
    }

    // Draw the planned waypoint route.
    private void UpdateFlightPath()
    {
        if (waypointManager == null)
            return;

        var waypoints = waypointManager.Waypoints;

        List<Vector3> routePoints = new List<Vector3>();

        foreach (GameObject waypoint in waypoints)
        {
            if (waypoint == null)
                continue;

            Vector3 position = waypoint.transform.position;

            position += Vector3.up * heightOffset;

            routePoints.Add(position);
        }

        lineRenderer.positionCount = routePoints.Count;

        lineRenderer.enabled = routePoints.Count >= 2;

        if (routePoints.Count < 2)
            return;

        lineRenderer.SetPositions(routePoints.ToArray());
    }

    // Record the actual drone movement.
    private void RecordActualFlightPath()
    {
        if (droneController == null)
            return;

        if (!droneController.IsMoving)
            return;

        Vector3 currentPosition = droneController.transform.position;

        // Record the starting position once.
        if (!recordingStarted)
        {
            recordingStarted = true;

            AddTrailPoint(currentPosition);

            Debug.Log("Actual flight path recording started.");
        }

        AddTrailPoint(currentPosition);
    }

    // Add a new point only when the drone has moved enough.
    private void AddTrailPoint(Vector3 position)
    {
        if (trailPoints.Count > 0)
        {
            Vector3 lastPosition = trailPoints[trailPoints.Count - 1];

            float distance = Vector3.Distance(lastPosition, position);

            if (distance < sampleDistance)
                return;
        }

        trailPoints.Add(position);

        actualTrailRenderer.positionCount = trailPoints.Count;

        actualTrailRenderer.SetPosition(trailPoints.Count - 1, position );
    }

    private void OnDestroy()
    {
        if (pathMaterial != null)
            Destroy(pathMaterial);

        if (trailMaterial != null)
            Destroy(trailMaterial);
    }
    public void ResetFlightPath()
    {
        trailPoints.Clear();

        recordingStarted = false;

        if (actualTrailRenderer != null)
            actualTrailRenderer.positionCount = 0;

        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 0;
            lineRenderer.enabled = false;
        }

        Debug.Log("Flight path reset.");
    }
}
