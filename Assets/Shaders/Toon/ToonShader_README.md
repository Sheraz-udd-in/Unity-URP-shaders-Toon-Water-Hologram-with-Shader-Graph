# Toon Shader (Non-Photorealistic Rendering)

## Overview
A stylized toon shader featuring hard lighting bands, customizable shadow steps, and optional rim lighting for cel-shaded visual styles.

## Features
- **Quantized Lighting**: Hard-edged shadow bands instead of smooth gradients
- **Customizable Shadow Steps**: Control the number of lighting bands (2-5 recommended)
- **Rim Lighting**: Optional edge highlighting for silhouette definition
- **Main Light Integration**: Works with URP's directional light

---

## Shader Graph Setup Instructions

### Step 1: Create the Shader
1. Right-click in `Assets/Shaders/Toon/`
2. Select **Create > Shader Graph > URP > Lit Shader Graph**
3. Name it: `ToonShader`
4. Double-click to open in Shader Graph

### Step 2: Add Properties
Add these properties to the Blackboard (right panel):

| Property Name | Type | Default Value | Description |
|--------------|------|---------------|-------------|
| `_BaseColor` | Color | White (1,1,1,1) | Main lit surface color |
| `_ShadowColor` | Color | Dark Grey (0.3,0.3,0.3,1) | Color for shadowed areas |
| `_RimColor` | Color | White (1,1,1,1) | Edge highlight color |
| `_ShadowSteps` | Float | 3.0 | Number of lighting bands (Range: 1-10) |
| `_RimPower` | Float | 4.0 | Rim light sharpness (Range: 1-10) |
| `_RimIntensity` | Float | 1.0 | Rim light brightness (Range: 0-2) |

**Property Setup Tips:**
- Set Float ranges in the property inspector (e.g., `_ShadowSteps`: Min=1, Max=10)
- Use Mode: "Slider" for better Material Inspector UX

---

## Shader Graph Node Setup

### Section 1: TOON LIGHTING CALCULATION
**Purpose**: Create stepped/quantized lighting instead of smooth shading

```
[Normal Vector] ───┐
                   ├─→ [Dot Product] ─→ [Saturate] ─→ [Multiply (by _ShadowSteps)] ─→ [Floor] ─→ [Divide (by _ShadowSteps)] ─→ stepValue
[Main Light Dir] ──┘
```

**Node Details:**
1. **Normal Vector** (Geometry → Normal Vector, Space: World)
2. **Main Light Direction** (Lighting → Main Light Direction)
3. **Dot Product** (Math → Vector → Dot Product)
4. **Saturate** (Math → Range → Saturate) - Clamps to 0-1
5. **Multiply** (Math → Basic → Multiply) - Connect `_ShadowSteps` property
6. **Floor** (Math → Round → Floor) - Creates hard steps
7. **Divide** (Math → Basic → Divide) - Normalize back by `_ShadowSteps`

**What this does:**
- Calculates NdotL (Normal • Light Direction)
- Multiplies by steps, floors it, then divides → creates quantized bands
- Example: If `_ShadowSteps = 3`, values become 0, 0.33, 0.66, or 1.0

---

### Section 2: COLOR BLENDING
**Purpose**: Blend between base and shadow colors based on lighting

```
[stepValue] ────┐
                ├─→ [Lerp] ──→ toonColor
[_ShadowColor] ─┤    ↑
[_BaseColor] ───────┘
```

**Node Details:**
1. **Lerp** (Math → Interpolation → Lerp)
   - A: `_ShadowColor`
   - B: `_BaseColor`
   - T: `stepValue`

**Result**: Smooth transition between shadow and lit colors based on stepped lighting

---

### Section 3: RIM LIGHT (Optional)
**Purpose**: Add edge glow for silhouette definition

```
[View Direction] ───┐
                    ├─→ [Dot Product] ─→ [One Minus] ─→ [Power (by _RimPower)] ─→ [Multiply (by _RimColor)] ─→ [Multiply (by _RimIntensity)] ─→ rimColor
[Normal Vector] ────┘
```

**Node Details:**
1. **View Direction** (Geometry → View Direction, Space: World)
2. **Normal Vector** (Geometry → Normal Vector, Space: World)
3. **Dot Product** (Math → Vector → Dot Product)
4. **One Minus** (Math → Basic → One Minus) - Inverts to get rim
5. **Power** (Math → Advanced → Power) - Connect `_RimPower` for sharpness
6. **Multiply** (×2) - First by `_RimColor`, then by `_RimIntensity`

**What this does:**
- Detects edges where view direction is perpendicular to surface normal
- Power function sharpens the rim effect
- Multiplies by color and intensity for final glow

---

### Section 4: FINAL COLOR COMBINATION
**Purpose**: Combine toon shading with rim light

```
[toonColor] ──┐
              ├─→ [Add] ──→ [Master Stack: Base Color]
[rimColor] ───┘
```

**Node Details:**
1. **Add** (Math → Basic → Add)
2. Connect output to **Fragment > Base Color** in Master Stack

---

## Graph Settings
Configure these in the Graph Inspector:

| Setting | Value |
|---------|-------|
| **Surface Type** | Opaque |
| **Workflow Mode** | Metallic |
| **Two Sided** | Optional (Enable for double-sided rendering) |
| **Cast Shadows** | On |
| **Receive Shadows** | On |

---

## Creating the Material

### Step 1: Generate Material
1. Save the Shader Graph (Ctrl+S)
2. Right-click in `Assets/Materials/Toon/`
3. Create > Material
4. Name: `Toon_Mat`
5. In Inspector, set Shader to: `Shader Graphs/ToonShader`

### Step 2: Adjust Properties
Recommended starting values:
- **Base Color**: Bright color (e.g., #00BFFF - Blue)
- **Shadow Color**: Darker variant (e.g., #003F5C - Dark Blue)
- **Rim Color**: White or complementary color
- **Shadow Steps**: 3
- **Rim Power**: 4
- **Rim Intensity**: 0.8

---

## Demo Scene Setup (ToonDemo.unity)

### Scene Hierarchy
```
ToonDemo
├─ Directional Light (rotatable)
├─ Main Camera
├─ ToonSphere (Sphere with Toon_Mat)
├─ ToonCube (Cube with Toon_Mat)
├─ Character (optional - any model)
└─ LightRotator (Empty GameObject)
```

### Lighting Setup
1. **Directional Light**:
   - Intensity: 1-2
   - Color: Slightly warm white (#FFFACD)
   - Enable shadows
   - Add `RotateLight.cs` script (see Scripts section)

2. **Environment**:
   - Background: Solid Color or simple Skybox
   - Ambient Light: Low intensity (0.2-0.4)

### Testing the Shader
1. Enter Play Mode
2. Observe lighting bands as directional light rotates
3. Adjust Material properties in Inspector during Play Mode:
   - Increase `_ShadowSteps` → More lighting bands
   - Increase `_RimPower` → Sharper rim
   - Change colors → See instant updates

---

## Advanced Techniques

### Multi-Color Toon Shading
For more than 2 colors, add additional Lerp nodes:
```
[stepValue] ─→ [Remap] ─→ [Lerp (Color1, Color2)] ─→ [Lerp (Result, Color3)] ─→ finalColor
```

### Texture Integration
1. Add `_MainTex` (Texture2D) property
2. Sample texture with UV node
3. Multiply with toonColor before adding rim

### Outline Pass (Separate Material)
Create a second material with inverted hull:
- Shader: Unlit Graph
- Vertex Offset: `Normal * OutlineWidth`
- Cull: Front (only render backfaces)
- Color: Black
- Attach to same mesh with separate material slot

---

## Performance Notes
- **Draw Calls**: 1 per object (standard)
- **Instruction Count**: ~25-30 (very lightweight)
- **Mobile Friendly**: Yes (no expensive operations)
- **Batching**: Compatible with static/dynamic batching

**Optimization Tips:**
- Combine meshes with same material to reduce draw calls
- Use texture atlases if applying to many objects
- Rim light adds ~5 instructions (disable if not needed)

---

## Common Issues & Solutions

| Issue | Solution |
|-------|----------|
| **Lighting too smooth** | Increase `_ShadowSteps` value |
| **Harsh/jagged bands** | Ensure Normal Vector space is set to World |
| **Rim too bright** | Lower `_RimIntensity` or adjust `_RimColor` alpha |
| **No shadows** | Enable "Receive Shadows" in Graph Settings |
| **Inverted lighting** | Check Main Light Direction is correct |

---

## Technical Specifications
- **Shader Model**: 4.5+ (URP compatible)
- **Render Pipeline**: Universal Render Pipeline (URP)
- **Precision**: Half (optimized for mobile)
- **Lighting Model**: Custom Non-Photorealistic (NPR)
- **Transparency**: No (use Opaque rendering)

---

## Credits & References
- **Technique**: Cel-shading / Toon shading
- **Inspired by**: Borderlands, Jet Set Radio, Breath of the Wild
- **Implementation**: Shader Graph (URP)

**Next Steps**: See `WaterShader_README.md` for animated water shader setup
