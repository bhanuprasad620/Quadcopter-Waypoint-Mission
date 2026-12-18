
using UnityEngine;

public class WaypointLabelBillboard : MonoBehaviour
{
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (mainCamera == null)
            return;

        // Match the camera's rotation.
        transform.rotation = mainCamera.transform.rotation;
    }
}
