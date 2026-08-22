using UnityEngine;
using System.Collections.Generic;

namespace WorldOrogen
{
    /// <summary>
    /// Main planet generator that orchestrates all generation systems.
    /// Ported from the JavaScript implementation using C# 6.0 features.
    /// </summary>
    public class PlanetGenerator : MonoBehaviour
    {
        [Header("Planet Settings")]
        public PlanetConfig config = new PlanetConfig();
        
        [Header("Generated Data")]
        public Region[] regions;
        public Vector3[] vertices;
        public int[][] neighbors;
        public int[] triangles;
        
        [Header("Materials")]
        public Material terrainMaterial;
        public Material oceanMaterial;
        public Material atmosphereMaterial;
        
        private FibonacciSphereGenerator sphereGenerator;
        private SimplexNoise noise;
        private MeshFilter meshFilter;
        private MeshRenderer meshRenderer;
        private MeshCollider meshCollider;
        
        void Awake()
        {
            meshFilter = GetComponent<MeshFilter>();
            meshRenderer = GetComponent<MeshRenderer>();
            meshCollider = GetComponent<MeshCollider>();
            
            if (meshFilter == null)
                meshFilter = gameObject.AddComponent<MeshFilter>();
            if (meshRenderer == null)
                meshRenderer = gameObject.AddComponent<MeshRenderer>();
            if (meshCollider == null)
                meshCollider = gameObject.AddComponent<MeshCollider>();
        }
        
        /// <summary>
        /// Generate a complete planet with the current configuration.
        /// </summary>
        public void GeneratePlanet()
        {
            if (config.seed == -1)
            {
                config.seed = Random.Range(0, int.MaxValue);
            }
            
            // Initialize generators
            noise = new SimplexNoise(config.seed);
            sphereGenerator = new FibonacciSphereGenerator(config.seed);
            
            // Step 1: Generate sphere points
            GenerateSphereMesh();
            
            // Step 2: Generate tectonic plates
            GeneratePlates();
            
            // Step 3: Assign ocean/land
            AssignOceanLand();
            
            // Step 4: Calculate elevations
            CalculateElevations();
            
            // Step 5: Apply terrain sculpting
            ApplyTerrainSculpting();
            
            // Step 6: Generate climate
            GenerateClimate();
            
            // Step 7: Build final mesh
            BuildMesh();
            
            // Step 8: Apply colors
            ApplyColors();
        }
        
        /// <summary>
        /// Generate the base sphere mesh using Fibonacci distribution.
        /// </summary>
        private void GenerateSphereMesh()
        {
            vertices = sphereGenerator.GeneratePoints(config.detail, config.irregularity);
            neighbors = sphereGenerator.BuildNeighborGraph(vertices);
            
            // Initialize regions
            regions = new Region[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                regions[i] = new Region(vertices[i]);
                regions[i].neighbors = neighbors[i];
            }
        }
        
        /// <summary>
        /// Generate tectonic plates using farthest-point seeding and flood fill.
        /// </summary>
        private void GeneratePlates()
        {
            // Simplified plate generation - full implementation would be more complex
            int plateCount = config.plates;
            var rng = new System.Random(config.seed);
            
            // Farthest-point sampling for plate seeds
            var seeds = new List<int>(plateCount);
            seeds.Add(rng.Next(regions.Length));
            
            while (seeds.Count < plateCount)
            {
                int bestIndex = -1;
                float maxMinDist = -1f;
                
                for (int i = 0; i < regions.Length; i++)
                {
                    float minDist = float.MaxValue;
                    
                    foreach (int seedIndex in seeds)
                    {
                        float dist = Vector3.Distance(regions[i].position, regions[seedIndex].position);
                        if (dist < minDist)
                            minDist = dist;
                    }
                    
                    if (minDist > maxMinDist)
                    {
                        maxMinDist = minDist;
                        bestIndex = i;
                    }
                }
                
                if (bestIndex >= 0)
                    seeds.Add(bestIndex);
            }
            
            // Assign initial plate IDs to seeds
            for (int i = 0; i < seeds.Count; i++)
            {
                regions[seeds[i]].plateId = i;
            }
            
            // Flood fill to assign remaining regions to plates
            bool changed = true;
            while (changed)
            {
                changed = false;
                
                for (int i = 0; i < regions.Length; i++)
                {
                    if (regions[i].plateId != -1)
                        continue;
                    
                    // Find neighbor with plate ID
                    foreach (int neighborIdx in regions[i].neighbors)
                    {
                        if (regions[neighborIdx].plateId != -1)
                        {
                            regions[i].plateId = regions[neighborIdx].plateId;
                            changed = true;
                            break;
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Assign ocean and land regions based on coverage target.
        /// </summary>
        private void AssignOceanLand()
        {
            int landTarget = Mathf.FloorToInt(regions.Length * config.landCoverage);
            
            // Sort regions by elevation potential (simplified)
            var sortedIndices = new List<int>(regions.Length);
            for (int i = 0; i < regions.Length; i++)
                sortedIndices.Add(i);
            
            // Use y-coordinate as a simple proxy for now (poles vs equator)
            sortedIndices.Sort((a, b) => 
                Mathf.Abs(regions[b].position.y).CompareTo(Mathf.Abs(regions[a].position.y)));
            
            // Assign land to top regions
            for (int i = 0; i < landTarget && i < sortedIndices.Count; i++)
            {
                int idx = sortedIndices[i];
                regions[idx].isOcean = false;
            }
        }
        
        /// <summary>
        /// Calculate elevation values for all regions.
        /// </summary>
        private void CalculateElevations()
        {
            for (int i = 0; i < regions.Length; i++)
            {
                // Base elevation from distance fields (simplified)
                float baseElevation = CalculateBaseElevation(i);
                
                // Add roughness noise
                float noiseValue = (float)noise.FBM3D(
                    regions[i].position.x * 10f,
                    regions[i].position.y * 10f,
                    regions[i].position.z * 10f,
                    octaves: 4,
                    persistence: 0.5f
                );
                
                regions[i].elevation = baseElevation + noiseValue * config.roughness;
                
                // Ocean floor gets negative elevation
                if (regions[i].isOcean && regions[i].elevation > 0f)
                {
                    regions[i].elevation *= -0.5f;
                }
            }
        }
        
        /// <summary>
        /// Calculate base elevation for a region.
        /// </summary>
        private float CalculateBaseElevation(int index)
        {
            // Simplified elevation calculation
            // Full implementation would use distance fields from boundaries
            
            Vector3 pos = regions[index].position;
            float y = Mathf.Abs(pos.y);
            
            // Continents tend to be at mid-latitudes
            float continentProfile = Mathf.Sin(y * Mathf.PI);
            
            return continentProfile * 0.5f;
        }
        
        /// <summary>
        /// Apply terrain sculpting passes (erosion, smoothing, etc.).
        /// </summary>
        private void ApplyTerrainSculpting()
        {
            // Apply thermal erosion
            if (config.thermalErosion > 0f)
            {
                ApplyThermalErosion();
            }
            
            // Apply smoothing
            if (config.smoothing > 0f)
            {
                ApplySmoothing();
            }
            
            // Ridge sharpening could be applied here
            if (config.ridgeSharpening > 0f)
            {
                ApplyRidgeSharpening();
            }
        }
        
        /// <summary>
        /// Simple thermal erosion that softens steep slopes.
        /// </summary>
        private void ApplyThermalErosion()
        {
            float erosionRate = config.thermalErosion * 0.1f;
            float talusAngle = 0.3f; // ~17 degrees
            
            for (int iter = 0; iter < 5; iter++)
            {
                for (int i = 0; i < regions.Length; i++)
                {
                    float avgNeighborElev = 0f;
                    int count = 0;
                    
                    foreach (int neighborIdx in regions[i].neighbors)
                    {
                        avgNeighborElev += regions[neighborIdx].elevation;
                        count++;
                    }
                    
                    if (count > 0)
                    {
                        avgNeighborElev /= count;
                        float diff = regions[i].elevation - avgNeighborElev;
                        
                        if (diff > talusAngle)
                        {
                            regions[i].elevation -= (diff - talusAngle) * erosionRate;
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Smooth elevation values.
        /// </summary>
        private void ApplySmoothing()
        {
            float[] originalElevations = new float[regions.Length];
            for (int i = 0; i < regions.Length; i++)
            {
                originalElevations[i] = regions[i].elevation;
            }
            
            for (int i = 0; i < regions.Length; i++)
            {
                float sum = originalElevations[i];
                int count = 1;
                
                foreach (int neighborIdx in regions[i].neighbors)
                {
                    sum += originalElevations[neighborIdx];
                    count++;
                }
                
                float avg = sum / count;
                regions[i].elevation = Mathf.Lerp(originalElevations[i], avg, config.smoothing);
            }
        }
        
        /// <summary>
        /// Sharpen ridges by accentuating peaks.
        /// </summary>
        private void ApplyRidgeSharpening()
        {
            float sharpenAmount = config.ridgeSharpening * 0.2f;
            
            for (int i = 0; i < regions.Length; i++)
            {
                float maxNeighborElev = float.MinValue;
                
                foreach (int neighborIdx in regions[i].neighbors)
                {
                    if (regions[neighborIdx].elevation > maxNeighborElev)
                    {
                        maxNeighborElev = regions[neighborIdx].elevation;
                    }
                }
                
                if (regions[i].elevation > maxNeighborElev)
                {
                    regions[i].elevation += sharpenAmount;
                }
            }
        }
        
        /// <summary>
        /// Generate climate data (temperature, precipitation, Köppen classification).
        /// </summary>
        private void GenerateClimate()
        {
            // Simplified climate generation
            for (int i = 0; i < regions.Length; i++)
            {
                // Temperature based on latitude
                float latitude = Mathf.Asin(regions[i].position.y);
                float baseTemp = 25f * Mathf.Cos(latitude * 2f); // Warmer at equator
                
                // Elevation cooling
                float elevationCooling = regions[i].elevation * -6.5f; // ~6.5°C per km
                
                regions[i].temperature = baseTemp + elevationCooling + config.temperatureOffset;
                
                // Precipitation (very simplified)
                float basePrecip = 0.5f + 0.5f * Mathf.Sin(latitude * 4f);
                regions[i].precipitation = basePrecip * (1f + config.precipitationScale);
                
                // Classify climate (simplified)
                regions[i].climateType = ClassifyKoppen(regions[i]);
            }
        }
        
        /// <summary>
        /// Classify Köppen climate type for a region.
        /// </summary>
        private KoppenClimate ClassifyKoppen(Region region)
        {
            float temp = region.temperature;
            float precip = region.precipitation;
            
            // Polar climates
            if (temp < -10f)
                return KoppenClimate.EF; // Ice cap
            if (temp < 0f)
                return KoppenClimate.ET; // Tundra
            
            // Arid climates
            if (precip < 0.25f)
            {
                if (temp > 18f)
                    return KoppenClimate.BWh; // Hot desert
                else
                    return KoppenClimate.BWk; // Cold desert
            }
            
            // Tropical climates
            if (temp > 18f)
            {
                if (precip > 0.75f)
                    return KoppenClimate.Af; // Rainforest
                else if (precip > 0.5f)
                    return KoppenClimate.Am; // Monsoon
                else
                    return KoppenClimate.Aw; // Savanna
            }
            
            // Temperate climates
            if (temp > 0f)
            {
                if (precip > 0.6f)
                    return KoppenClimate.Cfb; // Oceanic
                else
                    return KoppenClimate.Csa; // Mediterranean
            }
            
            // Continental climates
            if (precip > 0.5f)
                return KoppenClimate.Dfb; // Humid continental
            else
                return KoppenClimate.Dfc; // Subarctic
        }
        
        /// <summary>
        /// Build the Unity mesh from generated data.
        /// </summary>
        private void BuildMesh()
        {
            // Create mesh from vertices and triangulation
            Mesh mesh = new Mesh();
            mesh.vertices = vertices;
            
            // Generate triangles from neighbor graph (simplified)
            var triList = new List<int>();
            HashSet<long> processedEdges = new HashSet<long>();
            
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 center = vertices[i];
                var neighborVerts = new List<Vector3>();
                
                foreach (int neighborIdx in neighbors[i])
                {
                    neighborVerts.Add(vertices[neighborIdx]);
                }
                
                // Fan triangulation around each vertex
                if (neighborVerts.Count >= 3)
                {
                    for (int j = 1; j < neighborVerts.Count - 1; j++)
                    {
                        triList.Add(i);
                        triList.Add(neighbors[i][j]);
                        triList.Add(neighbors[i][j + 1]);
                    }
                }
            }
            
            triangles = triList.ToArray();
            mesh.triangles = triangles;
            
            // Recalculate normals
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            
            meshFilter.mesh = mesh;
            meshCollider.sharedMesh = mesh;
        }
        
        /// <summary>
        /// Apply colors to the mesh based on elevation and climate.
        /// </summary>
        private void ApplyColors()
        {
            if (meshRenderer == null || terrainMaterial == null)
                return;
            
            meshRenderer.material = terrainMaterial;
        }
        
        /// <summary>
        /// Generate a new planet with a random seed.
        /// </summary>
        [ContextMenu("Generate New Planet")]
        public void GenerateNewPlanet()
        {
            config.seed = Random.Range(0, int.MaxValue);
            GeneratePlanet();
        }
        
        /// <summary>
        /// Regenerate with current settings.
        /// </summary>
        [ContextMenu("Regenerate")]
        public void Regenerate()
        {
            GeneratePlanet();
        }
    }
}
