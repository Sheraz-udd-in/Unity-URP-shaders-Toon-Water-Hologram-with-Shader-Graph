# Stylized Shader Pack
**Unity URP Shader Graph Collection: Toon, Water & Hologram**

![Unity Version](https://img.shields.io/badge/Unity-2021.3%2B-blue)
![URP](https://img.shields.io/badge/URP-12.0%2B-green)
![License](https://img.shields.io/badge/license-MIT-orange)

A professional collection of three stylized shaders built with Unity's Shader Graph for Universal Render Pipeline (URP). Perfect for portfolio demonstrations, game prototypes, and learning advanced shader techniques.

---

## 📦 What's Included

### 🎨 **Three Complete Shaders**
1. **Toon Shader** - Non-photorealistic cel-shaded rendering
2. **Water Shader** - Animated water with wave distortion
3. **Hologram Shader** - Sci-fi holographic effect with scan lines

### 🎬 **Four Demo Scenes**
- `ToonDemo.unity` - Showcase toon shading with rotating light
- `WaterDemo.unity` - Water plane with island environment
- `HologramDemo.unity` - Dark room with glowing holograms
- `Showcase.unity` - All three shaders in one scene

### 🛠️ **Utility Scripts**
- `RotateLight.cs` - Animate directional lights
- `RotateObject.cs` - Rotate objects to showcase shaders
- `ShaderAnimator.cs` - Runtime shader property animation
- `CameraController.cs` - Free-flight camera for demos

---

## 🚀 Quick Start

### Prerequisites
- **Unity 2021.3 or newer**
- **Universal Render Pipeline (URP) 12.0+**
- **Shader Graph package** (included with URP)

### Installation

1. **Create New Unity Project**
   - Open Unity Hub
   - Click "New Project"
   - Select **3D (URP)** template
   - Name: "Shader Portfolio" (or your choice)
   - Click "Create Project"

2. **Import Project Files**
   - Copy all folders from this repository into your project's `Assets/` folder
   - Wait for Unity to compile

3. **Verify URP Setup**
   - Go to `Edit > Project Settings > Graphics`
   - Ensure a URP Pipeline Asset is assigned
   - Go to `Edit > Project Settings > Quality`
   - Verify URP Asset is set for quality levels

4. **Open Demo Scenes**
   - Navigate to `Assets/Scenes/`
   - Double-click `Showcase.unity` to see all shaders
   - Press Play ▶️

---

## 🎨 Shader Details

### 1️⃣ Toon Shader (Cel-Shaded)

**Location:** `Assets/Shaders/Toon/ToonShader.shadergraph`  
**Material:** `Assets/Materials/Toon/Toon_Mat.mat`

#### Features
- ✅ Quantized lighting (hard-edged shadow bands)
- ✅ Customizable shadow steps (1-10)
- ✅ Rim lighting for edge highlights
- ✅ Main light integration
- ✅ Mobile-friendly performance

#### Properties

| Property | Type | Range | Default | Description |
|----------|------|-------|---------|-------------|
| `_BaseColor` | Color | - | Blue | Main lit surface color |
| `_ShadowColor` | Color | - | Dark Blue | Shadow/unlit areas color |
| `_RimColor` | Color | - | White | Edge highlight color |
| `_ShadowSteps` | Float | 1-10 | 3 | Number of lighting bands |
| `_RimPower` | Float | 1-10 | 4 | Rim light sharpness |
| `_RimIntensity` | Float | 0-2 | 1 | Rim light brightness |

#### Implementation Notes
```
1. Calculate NdotL (Normal · LightDirection)
2. Quantize: floor(NdotL * Steps) / Steps
3. Lerp between BaseColor and ShadowColor
4. Calculate rim: pow(1 - NdotV, RimPower)
5. Add rim light to final color
```

#### Best Use Cases
- Character models
- Stylized environments
- Cartoon/anime aesthetics
- Low-poly games

---

### 2️⃣ Water Shader (Animated Waves)

**Location:** `Assets/Shaders/Water/WaterWavesShader.shadergraph`  
**Material:** `Assets/Materials/Water/Water_Mat.mat`

#### Features
- ✅ Sine/cosine wave animation
- ✅ Time-based UV distortion
- ✅ Fresnel-based foam/edge effects
- ✅ Transparency support
- ✅ Customizable wave parameters

#### Properties

| Property | Type | Range | Default | Description |
|----------|------|-------|---------|-------------|
| `_WaterColor` | Color | - | Blue | Base water color |
| `_FoamColor` | Color | - | White | Edge foam color |
| `_WaveSpeed` | Float | 0-5 | 1 | Animation speed |
| `_WaveScale` | Float | 1-20 | 5 | Wave frequency/density |
| `_DistortionIntensity` | Float | 0-1 | 0.1 | UV distortion amount |
| `_Opacity` | Float | 0-1 | 0.7 | Transparency level |
| `_FresnelPower` | Float | 1-10 | 3 | Edge glow intensity |

#### Implementation Notes
```
1. Calculate wave offset:
   waveX = sin(UV.x * Scale + Time * Speed)
   waveY = cos(UV.y * Scale + Time * Speed)
2. Distort UVs: UV + wave * Intensity
3. Calculate fresnel: 1 - dot(ViewDir, Normal)
4. Blend WaterColor with FoamColor using fresnel
5. Output with alpha transparency
```

#### Best Use Cases
- Ocean/lake surfaces
- Puddles and water pools
- Stylized water features
- Top-down water planes

---

### 3️⃣ Hologram Shader (Sci-Fi Effect)

**Location:** `Assets/Shaders/Hologram/HologramShader.shadergraph`  
**Material:** `Assets/Materials/Hologram/Hologram_Mat.mat`

#### Features
- ✅ Animated scan lines (vertical panning)
- ✅ Vertical UV distortion
- ✅ Fresnel edge glow
- ✅ Optional flicker effect
- ✅ Full transparency control

#### Properties

| Property | Type | Range | Default | Description |
|----------|------|-------|---------|-------------|
| `_BaseColor` | Color | - | Cyan | Hologram base color |
| `_ScanSpeed` | Float | 0-10 | 2 | Scan line animation speed |
| `_ScanLineDensity` | Float | 5-50 | 20 | Number of scan lines |
| `_DistortionIntensity` | Float | 0-0.1 | 0.02 | Vertical distortion amount |
| `_Opacity` | Float | 0-1 | 0.5 | Base transparency |
| `_FresnelPower` | Float | 1-10 | 3 | Edge glow sharpness |
| `_GlowIntensity` | Float | 0-5 | 2 | Edge glow brightness |
| `_FlickerSpeed` | Float | 0-20 | 5 | Flicker animation speed |

#### Implementation Notes
```
1. Generate scan pattern:
   scan = frac(UV.y * Density + Time * Speed)
   pattern = step(0.5, scan)
2. Apply vertical distortion:
   offset = sin(UV.y * 20 + Time * 3) * Intensity
3. Calculate fresnel edge glow:
   glow = pow(1 - dot(ViewDir, Normal), Power)
4. Combine: BaseColor * scanPattern + glow
5. Output with opacity + fresnel alpha
```

#### Best Use Cases
- Sci-fi interfaces
- Projections and displays
- Ghost/spirit effects
- Futuristic technology

---

## 🎮 Demo Scene Guide

### ToonDemo Scene
**Purpose:** Demonstrate toon shader with dynamic lighting

**Contents:**
- 2 rotating objects with Toon material
- Rotating directional light
- Camera with free-flight controller

**Controls:**
- Right-click + drag to look around
- WASD to move, Q/E for up/down
- Shift to sprint

**What to Observe:**
- Watch lighting bands change as light rotates
- Notice rim light on silhouettes
- Adjust `_ShadowSteps` in material inspector during play mode

---

### WaterDemo Scene
**Purpose:** Showcase animated water shader

**Contents:**
- Large water plane (5x5 units scaled)
- Central island sphere
- Directional light with soft shadows
- Fog for atmospheric depth

**What to Observe:**
- Wave animation over time
- UV distortion creating surface movement
- Fresnel effect on edges
- Transparency revealing island below

**Tip:** Adjust `_WaveSpeed` and `_WaveScale` while playing

---

### HologramDemo Scene
**Purpose:** Display hologram effect in ideal environment

**Contents:**
- 2 rotating hologram objects
- Dark environment (low ambient)
- Cyan point light
- Black background

**What to Observe:**
- Scan lines moving vertically
- Edge glow (fresnel effect)
- Vertical distortion wobble
- Transparency and depth

**Tip:** Try different `_BaseColor` values (green, magenta, orange)

---

### Showcase Scene
**Purpose:** Compare all three shaders in one scene

**Layout:**
- **Left:** Toon sphere (position: -6, 1, 0)
- **Center:** Water plane (position: 0, 0, 0)
- **Right:** Hologram cube (position: 6, 1, 0)

**Camera positioned:** (0, 3, -12) with 20° downward angle

**Best for:**
- Screenshots/portfolio presentation
- Side-by-side comparison
- Feature reel recording

---

## 🔧 Customization Guide

### Creating New Materials

1. **Duplicate Existing Material**
   - Right-click material in Project window
   - Select "Duplicate"
   - Rename (e.g., `Toon_Mat_Red`)

2. **Adjust Properties**
   - Select material
   - Edit properties in Inspector
   - Changes save automatically

3. **Apply to Objects**
   - Drag material onto scene object
   - Or assign in Mesh Renderer component

---

### Modifying Shaders in Shader Graph

1. **Open Shader Graph**
   - Double-click `.shadergraph` file
   - Shader Graph Editor window opens

2. **Understanding the Layout**
   - **Blackboard (left):** Properties panel
   - **Main Graph (center):** Node connections
   - **Master Stack (right):** Output nodes
   - **Sticky Notes:** Documentation labels

3. **Adding New Properties**
   - Click "+" in Blackboard
   - Choose property type (Float, Color, etc.)
   - Set default value and range
   - Drag into graph to use

4. **Node Organization**
   - Use Groups to organize related nodes
   - Add Sticky Notes for documentation
   - Keep logical flow left-to-right

5. **Saving Changes**
   - Click "Save Asset" button (top-left)
   - Unity recompiles shader automatically
   - Changes apply to all materials using shader

---

### Performance Optimization Tips

#### For Mobile Devices
```hlsl
// In Shader Graph settings:
- Precision: Half (instead of Float)
- Disable "Cast Shadows" on transparent shaders
- Reduce texture samples
- Minimize branching (if/step nodes)
```

#### For VR
```hlsl
// Recommendations:
- Enable Stereo Rendering Mode
- Use LOD (Level of Detail) for complex shaders
- Limit transparent overdraw (water/hologram)
- Profile with Unity Profiler
```

#### General Optimization
- **Batch Objects:** Use same material on multiple objects
- **Static Batching:** Mark non-moving objects as "Static"
- **GPU Instancing:** Enable in material inspector
- **Occlusion Culling:** Use for large scenes

---

## 📊 Technical Specifications

### Shader Performance Metrics

| Shader | Approx. Instructions | Draw Calls | Mobile-Friendly | VR-Ready |
|--------|---------------------|------------|-----------------|----------|
| **Toon** | ~30 | 1 per object | ✅ Yes | ✅ Yes |
| **Water** | ~45 | 1 per plane | ⚠️ Moderate | ⚠️ Moderate |
| **Hologram** | ~50 | 1 per object | ⚠️ Moderate | ⚠️ Moderate |

**Notes:**
- Water and Hologram use transparency (higher fillrate cost)
- Toon shader is most efficient
- All shaders support GPU instancing

---

### Compatibility

| Feature | Toon | Water | Hologram |
|---------|------|-------|----------|
| **URP Support** | ✅ | ✅ | ✅ |
| **Built-in RP** | ❌ | ❌ | ❌ |
| **HDRP** | ❌ | ❌ | ❌ |
| **Shader Model** | 4.5+ | 4.5+ | 4.5+ |
| **Mobile** | ✅ | ⚠️ | ⚠️ |
| **VR** | ✅ | ⚠️ | ⚠️ |
| **WebGL** | ✅ | ✅ | ✅ |

---

## 🎯 Portfolio Usage

### Recommended Portfolio Presentation

#### 1. **Video Showcase**
```
Sequence:
1. Showcase scene overview (5 seconds)
2. Toon shader close-up with rotating light (8 seconds)
3. Water shader with wave animation (8 seconds)
4. Hologram shader with scan lines (8 seconds)
5. Shader Graph node view (5 seconds per shader)
6. Material inspector showing properties (3 seconds)

Total: ~40-50 seconds
```

#### 2. **Screenshots to Include**
- ✅ All three shaders in Showcase scene
- ✅ Shader Graph node layout (each shader)
- ✅ Material inspector with properties
- ✅ Individual demo scenes
- ✅ Frame Debugger showing draw calls

#### 3. **Portfolio Description Template**
```markdown
## Stylized Shader Pack (Unity URP)

**Technologies:** Unity Shader Graph, URP, C#, HLSL  
**Features:**
- 3 production-ready shaders (Toon, Water, Hologram)
- Fully procedural with exposed parameters
- Optimized for real-time rendering
- Mobile and VR compatible

**Technical Highlights:**
- Custom NPR lighting model with quantized steps
- Time-based UV animation for water effects
- Fresnel calculations for edge glow
- ~30-50 shader instructions (lightweight)

**[View Demo Video] | [GitHub Repository]**
```

---

## 🐛 Troubleshooting

### Common Issues

#### **Shaders appear pink/magenta**
**Problem:** Shader compilation error  
**Solution:**
1. Check Console for errors (Window > General > Console)
2. Ensure URP is installed (Window > Package Manager)
3. Verify Graphics settings use URP Pipeline Asset
4. Reimport shader (right-click > Reimport)

#### **Materials don't update when changing shader**
**Problem:** Shader Graph not saving  
**Solution:**
1. Open Shader Graph
2. Make a small change (move a node)
3. Click "Save Asset" (Ctrl+S)
4. Close and reopen Shader Graph window

#### **Water/Hologram not transparent**
**Problem:** Render queue or surface type  
**Solution:**
1. Open Shader Graph
2. Go to Graph Inspector (top-right icon)
3. Set Surface Type: Transparent
4. Set Blend Mode: Alpha
5. Save shader

#### **Performance issues (low FPS)**
**Problem:** Too many transparent objects  
**Solution:**
1. Reduce number of transparent objects
2. Lower `_ScanLineDensity` on hologram
3. Decrease water plane resolution
4. Enable GPU Instancing on materials
5. Use Unity Profiler to identify bottleneck

#### **Scripts showing errors**
**Problem:** Missing Unity namespaces  
**Solution:**
1. Ensure using Unity 2021.3+
2. Check script files have proper `using UnityEngine;`
3. Reimport Scripts folder
4. Restart Unity if needed

---

## 📚 Learning Resources

### Understanding the Techniques

#### **Toon Shading (Cel-Shading)**
- **Concept:** Quantize light values to create distinct bands
- **Math:** `floor(NdotL * steps) / steps`
- **Used in:** Borderlands, Zelda: Breath of the Wild, Guilty Gear

#### **Procedural Water**
- **Concept:** Use time + trigonometry for wave motion
- **Math:** `sin(UV.x * scale + time * speed)`
- **Used in:** Sea of Thieves, Raft, Subnautica (simplified versions)

#### **Hologram Effects**
- **Concept:** Scan lines + fresnel + distortion
- **Math:** `frac(UV.y * density + time * speed)` for scan lines
- **Used in:** Cyberpunk games, Halo, Star Wars games

### Recommended Next Steps
1. **Add texture support** to Toon shader
2. **Create outline pass** for Toon shader (inverted hull technique)
3. **Add foam texture** to Water shader
4. **Implement depth fade** for Water shader
5. **Add glitch effect** to Hologram shader

---

## 🤝 Credits & Acknowledgments

**Created by:** [Your Name]  
**Date:** December 2025  
**Engine:** Unity 2021.3+  
**Pipeline:** Universal Render Pipeline (URP)

### Techniques Inspired By:
- **Toon Shader:** Classic cel-shading from anime games
- **Water Shader:** Stylized water from indie games
- **Hologram Shader:** Sci-fi VFX from AAA titles

### Tools Used:
- Unity Shader Graph
- Visual Studio Code
- Git for version control

---

## 📄 License

This project is licensed under the **MIT License** - see below for details:

```
MIT License

Copyright (c) 2025 [Your Name]

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

---

## 📧 Contact

**Portfolio:** [Your Website]  
**GitHub:** [Your GitHub]  
**LinkedIn:** [Your LinkedIn]  
**Email:** [Your Email]

**Looking for a Technical Artist or Shader Developer?** Feel free to reach out!

---

## ⭐ Additional Notes

### Future Improvements
- [ ] Add dissolve effect shader
- [ ] Create force field shader
- [ ] Implement vertex displacement waves
- [ ] Add outline pass for toon shader
- [ ] Create shader variants for different styles

### Version History
- **v1.0** (December 2025) - Initial release with 3 shaders

---

**Thank you for checking out this shader pack!** 🎨✨

If you use this in your project, I'd love to see it - feel free to share!
