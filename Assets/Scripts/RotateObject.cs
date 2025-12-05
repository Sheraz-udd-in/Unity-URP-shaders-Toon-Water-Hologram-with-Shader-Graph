using UnityEngine;

/// <summary>
/// Continuously rotates a GameObject on specified axes.
/// Useful for demo scenes to showcase shaders from multiple angles.
/// </summary>
public class RotateObject : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Rotation speed on X axis (degrees per second)")]
    public float rotationSpeedX = 0f;

    [Tooltip("Rotation speed on Y axis (degrees per second)")]
    public float rotationSpeedY = 30f;

    [Tooltip("Rotation speed on Z axis (degrees per second)")]
    public float rotationSpeedZ = 0f;

    [Header("Rotation Mode")]
    [Tooltip("Use local or world space for rotation")]
    public Space rotationSpace = Space.Self;

    [Header("Animation")]
    [Tooltip("Enable oscillating rotation (sine wave)")]
    public bool enableOscillation = false;

    [Tooltip("Oscillation amplitude")]
    [Range(0f, 180f)]
    public float oscillationAmplitude = 45f;

    [Tooltip("Oscillation frequency")]
    [Range(0.1f, 10f)]
    public float oscillationFrequency = 1f;

    private Quaternion initialRotation;

    private void Start()
    {
        initialRotation = transform.rotation;
    }

    private void Update()
    {
        if (enableOscillation)
        {
            // Oscillating rotation
            float angle = Mathf.Sin(Time.time * oscillationFrequency) * oscillationAmplitude;
            transform.rotation = initialRotation * Quaternion.Euler(0, angle, 0);
        }
        else
        {
            // Continuous rotation
            Vector3 rotation = new Vector3(
                rotationSpeedX * Time.deltaTime,
                rotationSpeedY * Time.deltaTime,
                rotationSpeedZ * Time.deltaTime
            );

            transform.Rotate(rotation, rotationSpace);
        }
    }

    /// <summary>
    /// Reset to initial rotation
    /// </summary>
    public void ResetRotation()
    {
        transform.rotation = initialRotation;
    }
}
