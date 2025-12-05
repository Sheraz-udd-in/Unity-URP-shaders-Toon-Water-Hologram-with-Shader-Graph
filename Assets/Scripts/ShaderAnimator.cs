using UnityEngine;

/// <summary>
/// Animates shader properties at runtime for dynamic effects.
/// Attach to any GameObject with a Renderer component.
/// </summary>
[RequireComponent(typeof(Renderer))]
public class ShaderAnimator : MonoBehaviour
{
    [Header("Target Material")]
    [Tooltip("Material to animate (uses first material if null)")]
    public Material targetMaterial;

    [Header("Property Animation")]
    [Tooltip("Shader property name to animate (e.g., _RimIntensity, _WaveSpeed)")]
    public string propertyName = "_RimIntensity";

    [Tooltip("Property type to animate")]
    public PropertyType propertyType = PropertyType.Float;

    [Header("Float Animation")]
    [Tooltip("Minimum value for float property")]
    public float minValue = 0f;

    [Tooltip("Maximum value for float property")]
    public float maxValue = 2f;

    [Tooltip("Animation speed")]
    [Range(0.1f, 10f)]
    public float animationSpeed = 1f;

    [Tooltip("Use ping-pong (oscillate) or loop animation")]
    public bool usePingPong = true;

    [Header("Color Animation")]
    [Tooltip("Start color for color animation")]
    public Color colorA = Color.white;

    [Tooltip("End color for color animation")]
    public Color colorB = Color.cyan;

    private Renderer targetRenderer;
    private MaterialPropertyBlock propertyBlock;
    private float animationTime = 0f;

    public enum PropertyType
    {
        Float,
        Color
    }

    private void Start()
    {
        targetRenderer = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();

        // Use instance material if targetMaterial not set
        if (targetMaterial == null && targetRenderer != null)
        {
            targetMaterial = targetRenderer.material;
        }
    }

    private void Update()
    {
        if (targetMaterial == null || string.IsNullOrEmpty(propertyName))
            return;

        animationTime += Time.deltaTime * animationSpeed;

        float t;
        if (usePingPong)
        {
            t = Mathf.PingPong(animationTime, 1f);
        }
        else
        {
            t = Mathf.Repeat(animationTime, 1f);
        }

        switch (propertyType)
        {
            case PropertyType.Float:
                float value = Mathf.Lerp(minValue, maxValue, t);
                targetMaterial.SetFloat(propertyName, value);
                break;

            case PropertyType.Color:
                Color color = Color.Lerp(colorA, colorB, t);
                targetMaterial.SetColor(propertyName, color);
                break;
        }
    }

    /// <summary>
    /// Reset animation to start
    /// </summary>
    public void ResetAnimation()
    {
        animationTime = 0f;
    }

    /// <summary>
    /// Manually set property value
    /// </summary>
    public void SetPropertyFloat(float value)
    {
        if (targetMaterial != null && !string.IsNullOrEmpty(propertyName))
        {
            targetMaterial.SetFloat(propertyName, value);
        }
    }

    /// <summary>
    /// Manually set property color
    /// </summary>
    public void SetPropertyColor(Color color)
    {
        if (targetMaterial != null && !string.IsNullOrEmpty(propertyName))
        {
            targetMaterial.SetColor(propertyName, color);
        }
    }

    private void OnValidate()
    {
        // Ensure min is less than max
        if (minValue > maxValue)
        {
            float temp = minValue;
            minValue = maxValue;
            maxValue = temp;
        }
    }
}
