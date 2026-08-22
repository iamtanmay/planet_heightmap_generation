using UnityEngine;

/// <summary>
/// Core data structures for planet generation.
/// Ported from the original JavaScript implementation.
/// </summary>

namespace WorldOrogen
{
    /// <summary>
    /// Represents a single region/cell on the planet sphere.
    /// </summary>
    public struct Region
    {
        public Vector3 position;          // Normalized position on sphere
        public float elevation;           // Height above sea level
        public int plateId;               // Tectonic plate ID
        public bool isOcean;              // Is this region underwater
        public int neighborCount;         // Number of adjacent regions
        public int[] neighbors;           // Indices of neighboring regions
        
        // Climate data
        public float temperature;
        public float precipitation;
        public KoppenClimate climateType;
        
        // Ocean floor features
        public bool isMidOceanRidge;
        public bool isTrench;
        public bool isHotspot;
        
        public Region(Vector3 pos)
        {
            position = pos.normalized;
            elevation = 0f;
            plateId = -1;
            isOcean = true;
            neighborCount = 0;
            neighbors = new int[0];
            temperature = 0f;
            precipitation = 0f;
            climateType = KoppenClimate.Af;
            isMidOceanRidge = false;
            isTrench = false;
            isHotspot = false;
        }
    }
    
    /// <summary>
    /// Köppen climate classification types.
    /// </summary>
    public enum KoppenClimate
    {
        // Tropical
        Af,  // Tropical rainforest
        Am,  // Tropical monsoon
        Aw,  // Tropical savanna (wet season in summer)
        As,  // Tropical savanna (wet season in winter)
        
        // Arid
        BWh, // Hot desert
        BWk, // Cold desert
        BSh, // Hot steppe
        BSk, // Cold steppe
        
        // Temperate
        Cfa, // Humid subtropical
        Cfb, // Oceanic
        Cfc, // Subpolar oceanic
        Csa, // Mediterranean (dry summer)
        Csb, // Warm-summer Mediterranean
        Csc, // Cool-summer Mediterranean
        Cwa, // Monsoon-influenced humid subtropical
        Cwb, // Monsoon-influenced oceanic
        Cwc, // Monsoon-influenced subpolar oceanic
        
        // Continental
        Dfa, // Hot-summer humid continental
        Dfb, // Warm-summer humid continental
        Dfc, // Subarctic
        Dfd, // Extremely cold subarctic
        Dwa, // Monsoon-influenced hot-summer humid continental
        Dwb, // Monsoon-influenced warm-summer humid continental
        Dwc, // Monsoon-influenced subarctic
        Dwd, // Monsoon-influenced extremely cold subarctic
        Dsa, // Mediterranean-influenced hot-summer humid continental
        Dsb, // Mediterranean-influenced warm-summer humid continental
        Dsc, // Mediterranean-influenced subarctic
        Dsd, // Mediterranean-influenced extremely cold subarctic
        
        // Polar
        ET,  // Tundra
        EF   // Ice cap
    }
    
    /// <summary>
    /// Tectonic plate boundary type.
    /// </summary>
    public enum BoundaryType
    {
        Convergent,  // Plates colliding
        Divergent,   // Plates separating
        Transform    // Plates sliding past each other
    }
    
    /// <summary>
    /// Configuration for planet generation parameters.
    /// </summary>
    [System.Serializable]
    public class PlanetConfig
    {
        [Header("Planet Structure")]
        [Range(5000, 2560000)]
        public int detail = 204000;
        
        [Range(0f, 1f)]
        public float irregularity = 0.75f;
        
        [Range(4, 120)]
        public int plates = 80;
        
        [Range(1, 10)]
        public int continents = 4;
        
        [Range(0f, 0.5f)]
        public float roughness = 0.40f;
        
        [Range(0f, 1f)]
        public float continentSizeVariety = 0.35f;
        
        [Range(0f, 1f)]
        public float landCoverage = 0.3f;
        
        [Header("Terrain Sculpting")]
        [Range(0f, 1f)]
        public float terrainWarp = 0.75f;
        
        [Range(0f, 1f)]
        public float smoothing = 0.10f;
        
        [Range(0f, 1f)]
        public float glacialErosion = 0.50f;
        
        [Range(0f, 1f)]
        public float hydraulicErosion = 0.50f;
        
        [Range(0f, 1f)]
        public float thermalErosion = 0.10f;
        
        [Range(0f, 1f)]
        public float ridgeSharpening = 0.50f;
        
        [Header("Climate")]
        [Range(-15f, 15f)]
        public float temperatureOffset = 0f;
        
        [Range(-1f, 1f)]
        public float precipitationScale = 0f;
        
        [Header("Visual Options")]
        public bool showWireframe = false;
        public bool showPlates = false;
        public bool autoRotate = false;
        public bool showGridLines = false;
        
        [Range(2.5f, 30f)]
        public float gridSpacing = 15f;
        
        public int seed = -1;
        
        public PlanetConfig()
        {
            if (seed == -1)
            {
                seed = Random.Range(0, int.MaxValue);
            }
        }
    }
}
