using UnityEngine;

namespace WorldOrogen
{
    /// <summary>
    /// Editor window for configuring and generating planets.
    /// </summary>
    #if UNITY_EDITOR
    public class PlanetGeneratorEditor : UnityEditor.EditorWindow
    {
        private PlanetGenerator generator;
        private Vector2 scrollPosition;
        
        [UnityEditor.MenuItem("Window/World Orogen/Planet Generator")]
        public static void ShowWindow()
        {
            GetWindow<PlanetGeneratorEditor>("Planet Generator");
        }
        
        void OnGUI()
        {
            GUILayout.Label("World Orogen - Planet Generator", UnityEditor.EditorStyles.boldLabel);
            
            // Find generator in scene
            if (generator == null)
            {
                generator = FindObjectOfType<PlanetGenerator>();
            }
            
            if (generator == null)
            {
                if (GUILayout.Button("Create Planet Generator"))
                {
                    CreatePlanetGenerator();
                }
                return;
            }
            
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            // Planet Structure Section
            DrawSection("Planet Structure", () =>
            {
                generator.config.detail = EditorGUILayout.IntSlider("Detail", generator.config.detail, 5000, 2560000);
                generator.config.irregularity = EditorGUILayout.Slider("Irregularity", generator.config.irregularity, 0f, 1f);
                generator.config.plates = EditorGUILayout.IntSlider("Plates", generator.config.plates, 4, 120);
                generator.config.continents = EditorGUILayout.IntSlider("Continents", generator.config.continents, 1, 10);
                generator.config.roughness = EditorGUILayout.Slider("Roughness", generator.config.roughness, 0f, 0.5f);
                generator.config.continentSizeVariety = EditorGUILayout.Slider("Continent Size Variety", generator.config.continentSizeVariety, 0f, 1f);
                generator.config.landCoverage = EditorGUILayout.Slider("Land Coverage", generator.config.landCoverage, 0f, 1f);
            });
            
            // Terrain Sculpting Section
            DrawSection("Terrain Sculpting", () =>
            {
                generator.config.terrainWarp = EditorGUILayout.Slider("Terrain Warp", generator.config.terrainWarp, 0f, 1f);
                generator.config.smoothing = EditorGUILayout.Slider("Smoothing", generator.config.smoothing, 0f, 1f);
                generator.config.glacialErosion = EditorGUILayout.Slider("Glacial Erosion", generator.config.glacialErosion, 0f, 1f);
                generator.config.hydraulicErosion = EditorGUILayout.Slider("Hydraulic Erosion", generator.config.hydraulicErosion, 0f, 1f);
                generator.config.thermalErosion = EditorGUILayout.Slider("Thermal Erosion", generator.config.thermalErosion, 0f, 1f);
                generator.config.ridgeSharpening = EditorGUILayout.Slider("Ridge Sharpening", generator.config.ridgeSharpening, 0f, 1f);
            });
            
            // Climate Section
            DrawSection("Climate", () =>
            {
                generator.config.temperatureOffset = EditorGUILayout.Slider("Temperature Offset", generator.config.temperatureOffset, -15f, 15f);
                generator.config.precipitationScale = EditorGUILayout.Slider("Precipitation Scale", generator.config.precipitationScale, -1f, 1f);
            });
            
            // Visual Options Section
            DrawSection("Visual Options", () =>
            {
                generator.config.showWireframe = EditorGUILayout.Toggle("Show Wireframe", generator.config.showWireframe);
                generator.config.showPlates = EditorGUILayout.Toggle("Show Plates", generator.config.showPlates);
                generator.config.autoRotate = EditorGUILayout.Toggle("Auto Rotate", generator.config.autoRotate);
                generator.config.showGridLines = EditorGUILayout.Toggle("Show Grid Lines", generator.config.showGridLines);
                generator.config.gridSpacing = EditorGUILayout.Slider("Grid Spacing", generator.config.gridSpacing, 2.5f, 30f);
            });
            
            EditorGUILayout.Space();
            
            // Generation Buttons
            GUILayout.Label("Generation", UnityEditor.EditorStyles.boldLabel);
            
            EditorGUILayout.BeginHorizontal();
            
            if (GUILayout.Button("Generate New Planet", GUILayout.Height(30)))
            {
                generator.GenerateNewPlanet();
            }
            
            if (GUILayout.Button("Regenerate", GUILayout.Height(30)))
            {
                generator.Regenerate();
            }
            
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.LabelField("Seed: " + generator.config.seed);
            
            if (GUILayout.Button("Randomize Seed"))
            {
                generator.config.seed = Random.Range(0, int.MaxValue);
            }
            
            EditorGUILayout.EndScrollView();
            
            // Repaint if auto-rotate is enabled
            if (generator.config.autoRotate)
            {
                Repaint();
            }
        }
        
        private void DrawSection(string title, System.Action drawContents)
        {
            GUILayout.Label(title, UnityEditor.EditorStyles.boldLabel);
            EditorGUI.indentLevel++;
            drawContents();
            EditorGUI.indentLevel--;
            EditorGUILayout.Space();
        }
        
        private void CreatePlanetGenerator()
        {
            GameObject planetObj = new GameObject("Planet");
            generator = planetObj.AddComponent<PlanetGenerator>();
            
            // Add mesh components
            planetObj.AddComponent<MeshFilter>();
            planetObj.AddComponent<MeshRenderer>();
            planetObj.AddComponent<MeshCollider>();
            
            UnityEditor.Selection.activeGameObject = planetObj;
        }
    }
    #endif
}
