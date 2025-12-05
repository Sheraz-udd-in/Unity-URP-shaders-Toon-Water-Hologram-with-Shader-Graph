# Unity Shader Pack - Project Structure

Complete file tree for the Stylized Shader Pack project.

```
Unity Project/
│
├── README.md                              # Main project documentation
├── SETUP_GUIDE.md                         # Step-by-step setup instructions
├── SHADER_PROPERTIES_REFERENCE.md         # Quick reference for all properties
├── .gitignore                             # Git ignore rules for Unity
│
└── Assets/
    │
    ├── Shaders/                           # All shader graph files
    │   ├── Toon/
    │   │   ├── ToonShader.shadergraph     # Cel-shaded NPR shader
    │   │   └── ToonShader_README.md       # Detailed toon shader docs
    │   │
    │   ├── Water/
    │   │   └── WaterWavesShader.shadergraph  # Animated water shader
    │   │
    │   └── Hologram/
    │       └── HologramShader.shadergraph    # Sci-fi hologram shader
    │
    ├── Materials/                         # Pre-configured material assets
    │   ├── Toon/
    │   │   └── Toon_Mat.mat              # Blue toon material (example)
    │   │
    │   ├── Water/
    │   │   └── Water_Mat.mat             # Transparent water material
    │   │
    │   └── Hologram/
    │       └── Hologram_Mat.mat          # Cyan hologram material
    │
    ├── Scenes/                            # Demo and showcase scenes
    │   ├── ToonDemo.unity                # Toon shader demonstration
    │   ├── WaterDemo.unity               # Water shader with environment
    │   ├── HologramDemo.unity            # Hologram in dark room
    │   └── Showcase.unity                # All three shaders together
    │
    ├── Scripts/                           # C# utility scripts
    │   ├── RotateLight.cs                # Rotates directional light
    │   ├── RotateObject.cs               # Rotates game objects
    │   ├── ShaderAnimator.cs             # Animates shader properties
    │   └── CameraController.cs           # Free-flight camera control
    │
    ├── Textures/                          # Texture assets (empty - ready for expansion)
    │   └── (Add normal maps, detail textures here)
    │
    └── Models/                            # 3D model assets (empty - ready for expansion)
        └── (Add custom meshes here)
```

---

## File Descriptions

### Root Level Documentation

| File | Purpose | For Who |
|------|---------|---------|
| `README.md` | Complete project overview, features, usage | Everyone |
| `SETUP_GUIDE.md` | Step-by-step Unity setup instructions | New users |
| `SHADER_PROPERTIES_REFERENCE.md` | Property tables and presets | Artists/Designers |
| `.gitignore` | Git version control ignore rules | Developers |

---

### Shader Files (`.shadergraph`)

#### ToonShader.shadergraph
**Location:** `Assets/Shaders/Toon/`  
**Purpose:** Non-photorealistic rendering with hard-edged lighting  
**Properties:** 6 (colors, steps, rim)  
**Complexity:** Low (~30 instructions)  
**Render Queue:** Opaque  

**Key Features:**
- Quantized NdotL calculation
- Adjustable shadow steps (1-10)
- Optional rim lighting
- Main light integration

---

#### WaterWavesShader.shadergraph
**Location:** `Assets/Shaders/Water/`  
**Purpose:** Animated water surface with wave distortion  
**Properties:** 7 (colors, animation, opacity)  
**Complexity:** Medium (~45 instructions)  
**Render Queue:** Transparent  

**Key Features:**
- Sine/cosine wave animation
- Time-based UV distortion
- Fresnel foam effect
- Alpha transparency

---

#### HologramShader.shadergraph
**Location:** `Assets/Shaders/Hologram/`  
**Purpose:** Sci-fi holographic projection effect  
**Properties:** 8 (color, scan lines, distortion, glow)  
**Complexity:** Medium-High (~50 instructions)  
**Render Queue:** Transparent  

**Key Features:**
- Vertical scan line animation
- Fresnel edge glow
- Distortion wobble
- Optional flicker effect

---

### Material Files (`.mat`)

#### Toon_Mat.mat
**Shader:** ToonShader  
**Default Colors:** Blue base, dark blue shadows, white rim  
**Use Cases:** Characters, stylized props, comic-style assets  

#### Water_Mat.mat
**Shader:** WaterWavesShader  
**Default Colors:** Blue water, white foam  
**Use Cases:** Oceans, lakes, pools, liquid surfaces  

#### Hologram_Mat.mat
**Shader:** HologramShader  
**Default Colors:** Cyan hologram  
**Use Cases:** Sci-fi displays, projections, ghost effects  

---

### Scene Files (`.unity`)

#### ToonDemo.unity
**Focus:** Toon Shader  
**Contents:**
- 2 rotating objects (sphere, cube) with Toon_Mat
- Rotating directional light (RotateLight.cs)
- Free camera (CameraController.cs)

**Purpose:** Demonstrate cel-shading and rim lighting

---

#### WaterDemo.unity
**Focus:** Water Shader  
**Contents:**
- Large water plane (5x5 units) with Water_Mat
- Central island (sphere)
- Directional light with shadows
- Fog for atmosphere

**Purpose:** Showcase water animation and transparency

---

#### HologramDemo.unity
**Focus:** Hologram Shader  
**Contents:**
- 2 rotating hologram objects with Hologram_Mat
- Dark environment (low ambient)
- Cyan point light for accent
- Black skybox

**Purpose:** Display hologram scan lines and glow

---

#### Showcase.unity
**Focus:** All Three Shaders  
**Layout:**
- Left: Toon sphere (-6, 1, 0)
- Center: Water plane (0, 0, 0)
- Right: Hologram cube (6, 1, 0)
- Camera: (0, 3, -12) looking down 20°

**Purpose:** Portfolio presentation and comparison

---

### Script Files (`.cs`)

#### RotateLight.cs
**Attach To:** Directional Light  
**Purpose:** Continuously rotate light to show toon shading changes  
**Properties:**
- `rotationSpeed` - Degrees per second
- `rotationAxis` - Rotation axis (default: Y-up)
- `enableOrbit` - Orbit around target point

**Usage:** Attached to directional light in ToonDemo

---

#### RotateObject.cs
**Attach To:** Any GameObject with mesh  
**Purpose:** Rotate objects to showcase shaders from all angles  
**Properties:**
- `rotationSpeedX/Y/Z` - Rotation per axis
- `rotationSpace` - Local or world space
- `enableOscillation` - Sine wave rotation instead

**Usage:** Attached to demo objects in all scenes

---

#### ShaderAnimator.cs
**Attach To:** Any GameObject with Renderer  
**Purpose:** Animate shader properties at runtime  
**Properties:**
- `propertyName` - Shader property to animate (e.g., "_RimIntensity")
- `propertyType` - Float or Color
- `minValue/maxValue` - Animation range
- `animationSpeed` - Speed multiplier
- `usePingPong` - Oscillate or loop

**Usage:** Optional - add to objects for dynamic effects

---

#### CameraController.cs
**Attach To:** Main Camera  
**Purpose:** Free-flight camera for exploring demo scenes  
**Controls:**
- WASD - Move forward/back/left/right
- Q/E - Move down/up
- Right-click + drag - Look around
- Shift - Sprint

**Properties:**
- `moveSpeed` - Movement speed (default: 5)
- `lookSensitivity` - Mouse sensitivity (default: 2)
- `smoothLook` - Enable smooth rotation

**Usage:** Attached to Main Camera in all demo scenes

---

## Asset Dependencies

### Required Unity Packages
```
com.unity.render-pipelines.universal (12.0+)
com.unity.shadergraph (12.0+)
```

### Optional Extensions
```
com.unity.recorder - For recording demo videos
com.unity.postprocessing - Add bloom, color grading
```

---

## Scene Object Hierarchy

### ToonDemo.unity
```
Scene Root
├── Main Camera (CameraController.cs)
├── Directional Light (RotateLight.cs)
├── ToonSphere (RotateObject.cs)
│   └── MeshRenderer → Toon_Mat
└── ToonCube (RotateObject.cs)
    └── MeshRenderer → Toon_Mat
```

### WaterDemo.unity
```
Scene Root
├── Main Camera (CameraController.cs)
├── Directional Light
├── WaterPlane
│   └── MeshRenderer → Water_Mat
└── Island
    └── MeshRenderer → Standard material
```

### HologramDemo.unity
```
Scene Root
├── Main Camera (CameraController.cs)
├── Point Light (Cyan, Intensity: 2)
├── HologramCube (RotateObject.cs)
│   └── MeshRenderer → Hologram_Mat
└── HologramSphere (RotateObject.cs)
    └── MeshRenderer → Hologram_Mat
```

### Showcase.unity
```
Scene Root
├── Main Camera (CameraController.cs)
├── Directional Light (RotateLight.cs)
├── ToonSphere_Left (RotateObject.cs)
│   └── MeshRenderer → Toon_Mat
├── WaterPlane_Center
│   └── MeshRenderer → Water_Mat
└── HologramCube_Right (RotateObject.cs)
    └── MeshRenderer → Hologram_Mat
```

---

## Extension Points (Future Work)

### Empty Folders Ready for Expansion

#### Textures/
Add files here:
- Normal maps for water detail
- Color ramps for toon shader
- Noise textures for hologram glitches
- Main texture support for shaders

#### Models/
Add files here:
- Character meshes for toon shader
- Animated creatures
- Sci-fi props for hologram
- Custom environment assets

---

## Build Configuration

### Recommended Build Settings

```
Platform: Windows/Mac/Linux Standalone
Architecture: x86_64
Graphics API: Direct3D11 (Windows) / Metal (Mac)
Quality: High
Anti-aliasing: 4x MSAA
VSync: On (for 60 FPS cap)
```

### Build Size Estimate
```
Empty URP Project: ~50 MB
This Shader Pack: +5 MB
Total: ~55 MB
```

---

## Version Control Best Practices

### What to Commit (Included)
✅ All `.shadergraph` files  
✅ All `.mat` files  
✅ All `.cs` scripts  
✅ All `.unity` scenes  
✅ All `.md` documentation  
✅ `.gitignore` file  

### What NOT to Commit (Ignored)
❌ `Library/` folder  
❌ `Temp/` folder  
❌ `Obj/` folder  
❌ `Build/` folder  
❌ `.vs/` folder  
❌ `*.csproj`, `*.sln` files  
❌ User settings  

---

## Quick Command Reference

### Unity Editor Shortcuts
```
Ctrl + S       - Save current file
Ctrl + P       - Play/Stop
F              - Frame selected object
Shift + Space  - Maximize focused window
Ctrl + D       - Duplicate selection
Delete         - Delete selection
```

### Shader Graph Shortcuts
```
Ctrl + S       - Save shader
Space          - Search/create node
A              - Add node to selection
Delete         - Delete selected nodes
F              - Frame all nodes
```

---

## Performance Profiling Commands

### In Editor
```
Window > Analysis > Profiler
Window > Analysis > Frame Debugger
Window > Rendering > Lighting (for lightmap baking)
```

### Build Testing
```
1. File > Build Settings
2. Check "Development Build"
3. Check "Autoconnect Profiler"
4. Build and Run
5. Open Profiler in editor (will auto-connect)
```

---

## Troubleshooting File Issues

### Scene Won't Open
- Check Console for errors
- Try opening another scene first
- Reimport scene file (right-click > Reimport)

### Shader Shows Pink
- Check URP asset is assigned in Graphics settings
- Verify Shader Graph package installed
- Reimport shader file

### Material Lost Properties
- Re-select shader in material inspector
- Check shader compiled without errors
- Create new material from shader

---

**Project created:** December 2025  
**Unity Version:** 2021.3+  
**Render Pipeline:** Universal Render Pipeline (URP)  
**Total Files:** 20+ files across 7 folders
