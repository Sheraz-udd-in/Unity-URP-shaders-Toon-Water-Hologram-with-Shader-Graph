# Shader Properties Quick Reference

Quick lookup table for all shader properties across the three shaders.

---

## 🎨 Toon Shader Properties

| Property | Type | Default | Range | Real-time? | Description |
|----------|------|---------|-------|------------|-------------|
| **Base Color** | Color | Blue (0, 0.75, 1) | N/A | ✅ | Primary surface color in lit areas |
| **Shadow Color** | Color | Dark Blue (0, 0.25, 0.36) | N/A | ✅ | Color shown in shadowed/unlit regions |
| **Rim Color** | Color | White (1, 1, 1) | N/A | ✅ | Edge highlight/silhouette color |
| **Shadow Steps** | Float | 3.0 | 1-10 | ✅ | Number of discrete lighting bands |
| **Rim Power** | Float | 4.0 | 1-10 | ✅ | Controls rim light sharpness/falloff |
| **Rim Intensity** | Float | 1.0 | 0-2 | ✅ | Brightness multiplier for rim effect |

### Recommended Presets

#### **Cartoon Character**
```
Base Color: Vibrant (e.g., #FF6B35)
Shadow Color: Darker variant (#8B3A1E)
Shadow Steps: 3
Rim Color: White
Rim Power: 5
Rim Intensity: 1.2
```

#### **Anime Style**
```
Base Color: Pastel (e.g., #FFB6C1)
Shadow Color: Cool tone (#9B7C8E)
Shadow Steps: 2
Rim Color: Cyan (#00FFFF)
Rim Power: 6
Rim Intensity: 0.8
```

#### **Comic Book**
```
Base Color: Bold primary (e.g., #FF0000)
Shadow Color: Almost black (#1A1A1A)
Shadow Steps: 4
Rim Color: Yellow (#FFFF00)
Rim Power: 4
Rim Intensity: 1.5
```

---

## 🌊 Water Shader Properties

| Property | Type | Default | Range | Real-time? | Description |
|----------|------|---------|-------|------------|-------------|
| **Water Color** | Color | Blue (0, 0.5, 1, 0.7) | N/A | ✅ | Base water tint (with alpha) |
| **Foam Color** | Color | White (1, 1, 1) | N/A | ✅ | Edge/crest color via fresnel |
| **Wave Speed** | Float | 1.0 | 0-5 | ✅ | Animation speed multiplier |
| **Wave Scale** | Float | 5.0 | 1-20 | ✅ | Frequency of wave pattern |
| **Distortion Intensity** | Float | 0.1 | 0-1 | ✅ | UV displacement amount |
| **Opacity** | Float | 0.7 | 0-1 | ✅ | Overall transparency level |
| **Fresnel Power** | Float | 3.0 | 1-10 | ✅ | Edge glow intensity falloff |

### Recommended Presets

#### **Ocean Surface**
```
Water Color: Deep Blue (#0047AB, alpha 0.6)
Foam Color: White (#FFFFFF)
Wave Speed: 0.8
Wave Scale: 8
Distortion Intensity: 0.15
Opacity: 0.6
Fresnel Power: 4
```

#### **Tropical Lagoon**
```
Water Color: Turquoise (#40E0D0, alpha 0.5)
Foam Color: Light Blue (#E0FFFF)
Wave Speed: 1.2
Wave Scale: 6
Distortion Intensity: 0.1
Opacity: 0.5
Fresnel Power: 3
```

#### **Stylized Pool**
```
Water Color: Cyan (#00FFFF, alpha 0.8)
Foam Color: White (#FFFFFF)
Wave Speed: 1.5
Wave Scale: 4
Distortion Intensity: 0.05
Opacity: 0.8
Fresnel Power: 2
```

#### **Toxic Liquid**
```
Water Color: Acid Green (#39FF14, alpha 0.7)
Foam Color: Yellow (#FFFF00)
Wave Speed: 2.0
Wave Scale: 12
Distortion Intensity: 0.2
Opacity: 0.7
Fresnel Power: 5
```

---

## 👻 Hologram Shader Properties

| Property | Type | Default | Range | Real-time? | Description |
|----------|------|---------|-------|------------|-------------|
| **Base Color** | Color | Cyan (0, 1, 1) | N/A | ✅ | Primary hologram tint |
| **Scan Speed** | Float | 2.0 | 0-10 | ✅ | Vertical scan line animation speed |
| **Scan Line Density** | Float | 20.0 | 5-50 | ✅ | Number of horizontal scan lines |
| **Distortion Intensity** | Float | 0.02 | 0-0.1 | ✅ | Vertical wobble/distortion amount |
| **Opacity** | Float | 0.5 | 0-1 | ✅ | Base transparency level |
| **Fresnel Power** | Float | 3.0 | 1-10 | ✅ | Edge glow sharpness |
| **Glow Intensity** | Float | 2.0 | 0-5 | ✅ | Edge glow brightness multiplier |
| **Flicker Speed** | Float | 5.0 | 0-20 | ✅ | Flickering animation rate (0=off) |

### Recommended Presets

#### **Sci-Fi Display**
```
Base Color: Cyan (#00FFFF)
Scan Speed: 2.0
Scan Line Density: 25
Distortion Intensity: 0.02
Opacity: 0.5
Fresnel Power: 3
Glow Intensity: 2
Flicker Speed: 0 (disabled)
```

#### **Unstable Projection**
```
Base Color: Green (#00FF00)
Scan Speed: 4.0
Scan Line Density: 30
Distortion Intensity: 0.05
Opacity: 0.4
Fresnel Power: 4
Glow Intensity: 3
Flicker Speed: 10
```

#### **Ghost/Spirit**
```
Base Color: Pale Blue (#B0E0E6)
Scan Speed: 1.0
Scan Line Density: 15
Distortion Intensity: 0.03
Opacity: 0.3
Fresnel Power: 5
Glow Intensity: 1.5
Flicker Speed: 3
```

#### **Energy Field**
```
Base Color: Magenta (#FF00FF)
Scan Speed: 3.0
Scan Line Density: 40
Distortion Intensity: 0.01
Opacity: 0.6
Fresnel Power: 2
Glow Intensity: 4
Flicker Speed: 8
```

#### **Alien Technology**
```
Base Color: Purple (#9400D3)
Scan Speed: 2.5
Scan Line Density: 35
Distortion Intensity: 0.04
Opacity: 0.5
Fresnel Power: 3
Glow Intensity: 2.5
Flicker Speed: 5
```

---

## 🎛️ Runtime Animation Examples

### Using ShaderAnimator.cs Script

#### Pulsing Rim Light (Toon)
```csharp
// Attach to toon object
ShaderAnimator animator = gameObject.AddComponent<ShaderAnimator>();
animator.propertyName = "_RimIntensity";
animator.propertyType = PropertyType.Float;
animator.minValue = 0.5f;
animator.maxValue = 1.5f;
animator.animationSpeed = 2f;
animator.usePingPong = true;
```

#### Flowing Water Speed
```csharp
// Attach to water plane
ShaderAnimator animator = gameObject.AddComponent<ShaderAnimator>();
animator.propertyName = "_WaveSpeed";
animator.propertyType = PropertyType.Float;
animator.minValue = 0.5f;
animator.maxValue = 2.0f;
animator.animationSpeed = 1f;
animator.usePingPong = true;
```

#### Color-Shifting Hologram
```csharp
// Attach to hologram object
ShaderAnimator animator = gameObject.AddComponent<ShaderAnimator>();
animator.propertyName = "_BaseColor";
animator.propertyType = PropertyType.Color;
animator.colorA = Color.cyan;
animator.colorB = Color.magenta;
animator.animationSpeed = 0.5f;
animator.usePingPong = true;
```

---

## 📊 Performance Impact Guide

### Property Performance Cost

| Property Type | Cost | Notes |
|--------------|------|-------|
| **Color** | Very Low | Simple multiply operations |
| **Float (static)** | Very Low | Single scalar value |
| **Float (animated)** | Low | Per-frame update overhead |
| **Texture Sample** | Medium | Memory bandwidth cost |
| **Time-based** | Low | Built-in Unity value |
| **Fresnel Calc** | Low | Dot product + power |
| **UV Distortion** | Low-Medium | Extra texture fetch if used |

### Optimization Tips by Shader

#### Toon Shader
- ✅ Very cheap (30 instructions)
- ✅ No transparency = no overdraw
- ⚠️ Many objects? Enable GPU Instancing
- 💡 Tip: Disable rim light if not visible

#### Water Shader
- ⚠️ Moderate cost (45 instructions)
- ⚠️ Transparency = overdraw concerns
- 💡 Tip: Reduce plane subdivisions (mesh resolution)
- 💡 Tip: Lower Wave Scale if FPS drops

#### Hologram Shader
- ⚠️ Moderate-High cost (50 instructions)
- ⚠️ Transparency + glow = highest overdraw
- 💡 Tip: Reduce Scan Line Density (20 → 15)
- 💡 Tip: Disable Flicker if not needed (set to 0)

---

## 🎨 Color Theory Suggestions

### Complementary Color Pairs (for contrast)
```
Red (#FF0000) ↔ Cyan (#00FFFF)
Orange (#FF8800) ↔ Blue (#0088FF)
Yellow (#FFFF00) ↔ Purple (#8800FF)
Green (#00FF00) ↔ Magenta (#FF00FF)
```

### Analogous Colors (for harmony)
```
Blue → Cyan → Teal
Red → Orange → Yellow
Purple → Magenta → Pink
Green → Lime → Yellow
```

### Toon Shader Color Rules
- **Base Color:** Use vibrant, saturated colors
- **Shadow Color:** 30-50% darker than base, shift hue slightly cooler
- **Rim Color:** Use complementary or white for pop

### Water Shader Color Rules
- **Water Color:** Mid-saturation with 50-80% opacity
- **Foam Color:** Keep light (white or very pale tint)
- **Tip:** Warmer water = tropical, cooler = deep ocean

### Hologram Shader Color Rules
- **Base Color:** High saturation works best
- **Classic Holo:** Cyan (#00FFFF) or Green (#00FF00)
- **Tip:** Magenta/Purple for alien tech, Blue for friendly AI

---

## 📋 Property Debugging Checklist

If shader isn't working as expected:

- [ ] Material Inspector shows all properties?
- [ ] Shader compiled without errors? (Check Console)
- [ ] Property name matches exactly in Shader Graph? (case-sensitive)
- [ ] Property exposed in Blackboard?
- [ ] Property connected to Master Stack output?
- [ ] Material is actually using the correct shader?
- [ ] Object has Mesh Renderer component?
- [ ] In Scene view, shaded mode enabled (not wireframe)?

---

## 🔗 Related Files

- **Main README:** `README.md`
- **Setup Instructions:** `SETUP_GUIDE.md`
- **Shader Files:**
  - `Assets/Shaders/Toon/ToonShader.shadergraph`
  - `Assets/Shaders/Water/WaterWavesShader.shadergraph`
  - `Assets/Shaders/Hologram/HologramShader.shadergraph`

---

**Last Updated:** December 2025
