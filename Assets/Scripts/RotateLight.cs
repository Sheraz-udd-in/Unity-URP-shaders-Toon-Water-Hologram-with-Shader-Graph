using UnityEngine;

/// <summary>
/// Rotates a directional light continuously to demonstrate toon shader lighting changes.
/// Attach this to a Directional Light GameObject in the ToonDemo scene.
/// </summary>
public class RotateLight : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Speed of light rotation in degrees per second")]
    [Range(1f, 50f)]
    public float rotationSpeed = 10f;

    [Tooltip("Axis to rotate around")]
    public Vector3 rotationAxis = Vector3.up;

    [Header("Optional: Auto Orbit")]
    [Tooltip("Enable orbital rotation around a target point")]
    public bool enableOrbit = false;

    [Tooltip("Center point for orbital rotation")]
    public Transform orbitTarget;

    [Tooltip("Orbit radius")]
    [Range(1f, 20f)]
    public float orbitRadius = 5f;

    private void Update()
    {
        if (enableOrbit && orbitTarget != null)
        {
            // Orbit around target
            transform.RotateAround(orbitTarget.position, rotationAxis, rotationSpeed * Time.deltaTime);
            transform.LookAt(orbitTarget.position);
        }
        else
        {
            // Simple rotation
            transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime, Space.World);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (enableOrbit && orbitTarget != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(orbitTarget.position, orbitRadius);
            Gizmos.DrawLine(transform.position, orbitTarget.position);
        }
    }
}
