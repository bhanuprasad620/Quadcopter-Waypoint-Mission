
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionHUDController : MonoBehaviour
{
    [Header("Waypoint Progress UI")]
    [SerializeField] private TMP_Text waypointProgressText;
    [SerializeField] private Image progressFill;

    [Header("Mission Status UI")]
    [SerializeField] private TMP_Text missionStatusText;
    [SerializeField] private TMP_Text currentTargetText;
    [SerializeField] private TMP_Text flightStatusText;

    // Update waypoint progress.
    public void SetWaypointProgress(int visited, int total)
    {
        if (total <= 0)
        {
            Debug.LogWarning("Total waypoint count must be greater than zero.");
            return;
        }

        float progress = (float)visited / total;
        progress = Mathf.Clamp01(progress);

        if (progressFill != null)
            progressFill.fillAmount = progress;

        if (waypointProgressText != null)
            waypointProgressText.text = $"Waypoints: {visited}/{total}";
    }

    // Update mission status.
    public void SetMissionStatus(string status)
    {
        if (missionStatusText != null)
            missionStatusText.text = $"Mission: {status}";
    }

    // Update current waypoint target.
    public void SetCurrentTarget(int waypointNumber)
    {
        if (currentTargetText != null)
            currentTargetText.text = $"Current Target: Waypoint {waypointNumber}";
    }

    public void ClearCurrentTarget()
    {
        if (currentTargetText != null)
            currentTargetText.text = "Current Target: None";
    }

    // Update drone flight status.
    public void SetFlightStatus(string status)
    {
        if (flightStatusText != null)
            flightStatusText.text = $"Flight: {status}";
    }
}
