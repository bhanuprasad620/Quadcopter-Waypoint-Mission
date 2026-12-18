
using UnityEngine;

public class WaypointVisualController : MonoBehaviour
{
    public enum WaypointState
    {
        Normal,
        Selected,
        Visited
    }

    [Header("Visual References")]
    [SerializeField] private Renderer ringRenderer;

    [Header("Waypoint Colors")]
    [SerializeField] private Color normalColor = new Color(1f, 0.45f, 0f);

    [SerializeField] private Color selectedColor = Color.blue;

    [SerializeField] private Color visitedColor = Color.green;

    private Material ringMaterial;

    private WaypointState currentState = WaypointState.Normal;
    private WaypointState previousState = WaypointState.Normal;

    public WaypointState CurrentState => currentState;

    private void Awake()
    {
        if (ringRenderer != null)
        {
            ringMaterial = ringRenderer.material;
        }
        else
        {
            Debug.LogWarning( "WaypointVisualController: Ring Renderer is missing!", this);
        }

        SetNormal();
    }

    // Default appearance: Orange.
    public void SetNormal()
    {
        currentState = WaypointState.Normal;
        previousState = WaypointState.Normal;

        ApplyColor(normalColor);
    }

    // Selected appearance: Yellow.
    public void SetSelected()
    {
        if (currentState != WaypointState.Selected)
        {
            previousState = currentState;
        }

        currentState = WaypointState.Selected;

        ApplyColor(selectedColor);
    }

    // Visited appearance: Green.
    public void SetVisited()
    {
        currentState = WaypointState.Visited;
        previousState = WaypointState.Visited;

        ApplyColor(visitedColor);
    }

    // Restore the appearance that existed before selection.
    public void RestorePreviousState()
    {
        switch (previousState)
        {
            case WaypointState.Visited:
                SetVisited();
                break;

            default:
                SetNormal();
                break;
        }
    }

    // Apply color to the waypoint ring.
    private void ApplyColor(Color color)
    {
        if (ringMaterial != null)
        {
            ringMaterial.color = color;
        }
    }
}
