# World Orogen - Unity URP Project

This is a Unity 3D Universal Render Pipeline (URP) port of the World Orogen procedural planet generator. The original project was a browser-based JavaScript/Three.js application that created realistic terrestrial planets with tectonic plate simulation, elevation modeling, and climate systems.

## Project Structure

```
UnityProject/
├── Assets/
│   ├── Scenes/           # Unity scene files
│   ├── Scripts/          # C# scripts (C# 6.0 compatible)
│   │   ├── PlanetData.cs           # Core data structures
│   │   ├── SimplexNoise.cs         # Noise generation
│   │   ├── FibonacciSphereGenerator.cs  # Sphere mesh generation
│   │   ├── PlanetGenerator.cs      # Main generation logic
│   │   ├── PlanetCamera.cs         # Camera controls
│   │   └── AtmosphereEffect.cs     # Atmosphere rendering
│   ├── Materials/        # URP materials
│   ├── Textures/         # Texture assets
│   ├── Settings/         # URP settings
│   │   ├── URPAsset.asset
│   │   └── URPRenderer.asset
│   ├── Editor/           # Custom editor tools
│   └── Resources/        # Runtime resources
├── Packages/
│   └── manifest.json     # Package dependencies (URP 14.0.9)
└── ProjectSettings/
    └── ProjectVersion.txt  # Unity version (2022.3.15f1)
```

## Features Ported

### Core Generation Systems
- **Fibonacci Sphere Meshing**: Point distribution on sphere using Fibonacci lattice
- **Tectonic Plate Simulation**: Farthest-point seeding with flood-fill assignment
- **Ocean/Land Assignment**: Coverage-based landmass distribution
- **Elevation Generation**: Distance field-based terrain with noise overlay
- **Terrain Sculpting**: Thermal erosion, smoothing, ridge sharpening
- **Climate System**: Temperature, precipitation, Köppen classification

### Visual Systems
- **URP Rendering**: Universal Render Pipeline for modern graphics
- **Atmosphere Effect**: Rim lighting shader for atmospheric glow
- **Camera Controls**: Orbit, zoom, auto-rotation
- **Editor Window**: Custom inspector for planet configuration

## Requirements

- Unity 2022.3.15f1 or later
- Universal Render Pipeline 14.0.9
- .NET Framework 4.x compatibility level

## Getting Started

1. Open the `UnityProject` folder in Unity Hub
2. Let Unity import all assets
3. Open the `Assets/Scenes/MainScene.unity` scene
4. Access the editor window via **Window > World Orogen > Planet Generator**
5. Click "Create Planet Generator" to add a planet to your scene
6. Configure parameters and click "Generate New Planet"

## Configuration Parameters

### Planet Structure
- **Detail**: Number of vertices (5,000 - 2,560,000)
- **Irregularity**: Randomization of point positions (0-1)
- **Plates**: Number of tectonic plates (4-120)
- **Continents**: Target number of landmasses (1-10)
- **Roughness**: Terrain fractal noise magnitude (0-0.5)
- **Continent Size Variety**: Landmass size variation (0-1)
- **Land Coverage**: Percentage of planet that is land (0-1)

### Terrain Sculpting
- **Terrain Warp**: Domain warping for organic shapes
- **Smoothing**: Blends harsh boundaries
- **Glacial Erosion**: Ice-age carving at high latitudes
- **Hydraulic Erosion**: River valley carving
- **Thermal Erosion**: Slope softening
- **Ridge Sharpening**: Accentuates mountain ridges

### Climate
- **Temperature Offset**: Global temperature adjustment (-15°C to +15°C)
- **Precipitation Scale**: Global moisture adjustment (-1 to +1)

## C# 6.0 Compatibility

All scripts use C# 6.0 features only:
- Auto-property initializers
- Expression-bodied members
- Null-conditional operators
- String interpolation
- Nameof operator
- Exception filters

No C# 7.0+ features (tuples, pattern matching, ref returns, etc.) are used.

## Differences from Browser Version

This Unity port implements the core algorithms from the JavaScript version but with some simplifications:

1. **Reduced Complexity**: Some advanced features like full Delaunay triangulation, super-plates, and hotspot volcanism are simplified
2. **Performance**: Generation runs synchronously (consider using Job System for large planets)
3. **Visual Style**: Uses URP shaders instead of Three.js custom shaders
4. **UI**: Editor window instead of HTML/CSS interface

## Future Enhancements

Potential additions to bring feature parity with the browser version:
- Full Delaunay triangulation for neighbor graphs
- Super-plate boundary detection
- Hotspot volcano chains
- Wind and ocean current simulation
- Export heightmaps and climate maps
- Interactive plate editing
- Multi-threaded generation using Unity Job System

## License

Ported from the original World Orogen project. See the main repository for license details.
