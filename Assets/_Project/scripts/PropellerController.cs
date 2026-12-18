
using UnityEngine;

public class PropellerController : MonoBehaviour
{
    [Header("Propeller References")]
    [SerializeField] private Transform propellerFL;
    [SerializeField] private Transform propellerFR;
    [SerializeField] private Transform propellerRL;
    [SerializeField] private Transform propellerRR;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 1500f;

    private bool isSpinning;

    private void Update()
    {
        if (!isSpinning)
            return;

        RotatePropellers();
    }

    private void RotatePropellers()
    {
        float rotationAmount = rotationSpeed * Time.deltaTime;

        propellerFL.Rotate(Vector3.up * rotationAmount, Space.Self);
        propellerRR.Rotate(Vector3.up * rotationAmount, Space.Self);

        propellerFR.Rotate(Vector3.up * -rotationAmount, Space.Self);
        propellerRL.Rotate(Vector3.up * -rotationAmount, Space.Self);
    }

    public void StartPropellers()
    {
        isSpinning = true;
    }

    public void StopPropellers()
    {
        isSpinning = false;
    }
}
