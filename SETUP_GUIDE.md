# Unity Setup Guide for Shader Pack

## Step-by-Step Setup Instructions

### 1. Create New Unity Project

1. **Open Unity Hub**
2. Click **"New Project"**
3. Select **"3D (URP)"** template (important!)
4. **Project Name:** ShaderPortfolio (or your choice)
5. **Location:** Choose your preferred folder
6. Click **"Create Project"**
7. Wait for Unity to initialize (2-5 minutes)

---

### 2. Verify URP Setup

#### Check Graphics Settings
1. Go to `Edit > Project Settings`
2. Select **"Graphics"** in left panel
3. Verify **"Scriptable Render Pipeline Settings"** has a URP asset assigned
   - Should show: `UniversalRP-HighQuality` or similar
4. If empty, find a URP asset in Project window and drag it here

#### Check Quality Settings
1. In Project Settings, select **"Quality"**
2. For each quality level (Low, Medium, High), ensure **"Rendering"** shows a URP asset
3. Set default quality: **Medium** or **High**

#### Verify Shader Graph Package
1. Go to `Window > Package Manager`
2. Click dropdown (top-left): Select **"Unity Registry"**
3. Find **"Shader Graph"** in list
4. Should show "Installed" - version 12.0+ recommended
5. If not installed, click **"Install"**

---

### 3. Import Project Files

#### Option A: Direct Copy (Recommended)
1. Close Unity
2. Navigate to your Unity project folder
3. Open the **"Assets"** folder
4. Copy all folders from this repository into Assets:
   ```
   Assets/
   ├── Shaders/      (copy entire folder)
   ├── Materials/    (copy entire folder)
   ├── Scenes/       (copy entire folder)
   ├── Scripts/      (copy entire folder)
   ├── Textures/     (copy entire folder)
   └── Models/       (copy entire folder)
   ```
5. Reopen Unity
6. Wait for import/compilation (1-2 minutes)

#### Option B: Unity Package Import
1. In Unity, go to `Assets > Import Package > Custom Package`
2. Navigate to the `.unitypackage` file (if provided)
3. Click **"Open"**
4. In Import window, click **"Import"** (keep all selected)
5. Wait for import

---

### 4. First-Time Configuration

#### Set Up Scenes in Build Settings
1. Go to `File > Build Settings`
2. Click **"Add Open Scenes"** for each demo scene:
   - `ToonDemo`
   - `WaterDemo`
   - `HologramDemo`
   - `Showcase`
3. Click **"Close"**

#### Configure Editor Layout (Optional)
1. Open `Showcase.unity` scene
2. Arrange windows:
   - Scene view (center-top)
   - Game view (center-bottom)
   - Hierarchy (left)
   - Inspector (right)
3. Save layout: `Window > Layouts > Save Layout As...`

---

### 5. Testing Each Shader

#### Test Toon Shader
1. Open `Assets/Scenes/ToonDemo.unity`
2. Click **Play** ▶️
3. **Expected behavior:**
   - Sphere and cube rotate
   - Directional light rotates
   - Hard-edged lighting bands visible
4. In Hierarchy, select `ToonSphere`
5. In Inspector, find Material section
6. Try adjusting `Shadow Steps` slider (1-10)
7. Stop Play mode

#### Test Water Shader
1. Open `Assets/Scenes/WaterDemo.unity`
2. Click **Play** ▶️
3. **Expected behavior:**
   - Water plane shows animated waves
   - Surface distortion visible
   - Transparent (island visible below)
4. Select `WaterPlane` in Hierarchy
5. Adjust `Wave Speed` and `Wave Scale` in Inspector
6. Stop Play mode

#### Test Hologram Shader
1. Open `Assets/Scenes/HologramDemo.unity`
2. Click **Play** ▶️
3. **Expected behavior:**
   - Cyan glowing objects
   - Scan lines moving vertically
   - Edge glow visible
   - Objects rotate slowly
4. Select `HologramCube` in Hierarchy
5. Try different `Base Color` values (green, magenta, etc.)
6. Adjust `Scan Speed` to see effect
7. Stop Play mode

---

### 6. Exploring Shader Graph

#### Open a Shader for Editing
1. Navigate to `Assets/Shaders/Toon/`
2. Double-click `ToonShader.shadergraph`
3. **Shader Graph Editor** opens
4. You should see:
   - Properties panel (left)
   - Node graph (center)
   - Master Stack (right)

#### Understanding the Layout
- **Blackboard (left):** All shader properties
- **Nodes:** Connected boxes showing logic flow
- **Sticky Notes:** Yellow documentation boxes
- **Master Stack (right):** Final output

#### Making a Simple Change
1. In Blackboard, find `Shadow Steps`
2. Click on it, change default value to `4`
3. Click **"Save Asset"** (top toolbar)
4. Close Shader Graph
5. Open `ToonDemo.unity` and Play
6. Material now starts with 4 shadow steps

---

## Common Setup Issues

### Issue: Shaders are Pink/Magenta
**Cause:** URP not properly configured  
**Fix:**
1. Check `Edit > Project Settings > Graphics`
2. Ensure URP Pipeline Asset is assigned
3. If missing: Create new URP asset (`Assets > Create > Rendering > URP Asset`)
4. Assign to Graphics settings

### Issue: Scripts Have Errors
**Cause:** Wrong Unity version or namespace issues  
**Fix:**
1. Ensure Unity 2021.3 or newer
2. Check Console for specific errors
3. Right-click `Scripts` folder > Reimport
4. Restart Unity if needed

### Issue: Scene View Shows Black Screen
**Cause:** Lighting not baked  
**Fix:**
1. `Window > Rendering > Lighting`
2. Click **"Generate Lighting"**
3. Wait for lightmap bake to complete

### Issue: Materials Don't Show Properties
**Cause:** Shader not compiled  
**Fix:**
1. Select material in Project window
2. In Inspector, click shader dropdown
3. Re-select the shader (e.g., `Shader Graphs/ToonShader`)
4. Properties should appear

---

## Next Steps After Setup

### 1. Customize Materials
- Create duplicates of existing materials
- Try different color combinations
- Adjust property ranges in Shader Graph

### 2. Create New Objects
- Add your own 3D models to `Assets/Models/`
- Apply shader materials to them
- Test in demo scenes

### 3. Extend Shaders
- Add new properties in Shader Graph
- Try adding texture support
- Implement additional effects

### 4. Build & Test
- `File > Build Settings`
- Select platform (PC, Mac, WebGL)
- Click **"Build and Run"**
- Test performance on target hardware

---

## Recommended Unity Settings for Best Experience

### Editor Settings
```
Edit > Preferences > General
✓ Auto Refresh: ON
✓ Compress Assets on Import: OFF (for faster iteration)
```

### Project Settings - Quality
```
Edit > Project Settings > Quality
✓ Select "High" or "Ultra" quality
✓ Anti Aliasing: 4x Multi Sampling (for smooth edges)
✓ Anisotropic Textures: Per Texture
```

### Project Settings - Graphics
```
Edit > Project Settings > Graphics
✓ Transparency Sort Mode: Perspective
✓ Camera-Relative Culling: ON
```

---

## Performance Testing Checklist

Before showcasing or building:

- [ ] Open Profiler (`Window > Analysis > Profiler`)
- [ ] Enter Play mode
- [ ] Check FPS (should be 60+ on decent hardware)
- [ ] Verify draw calls (should be low, <100)
- [ ] Check GPU time (should be <16ms for 60 FPS)
- [ ] Test on target platform (Windows/Mac/WebGL)

---

## Getting Help

If you encounter issues not covered here:

1. **Check Console:** `Window > General > Console` for errors
2. **Check Documentation:** See main README.md
3. **Unity Forums:** Unity community can help with URP issues
4. **Shader Graph Docs:** docs.unity3d.com/Packages/com.unity.shadergraph@latest

---

**Setup complete!** You're ready to explore and customize the shaders. 🎉
