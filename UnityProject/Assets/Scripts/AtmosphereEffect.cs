using UnityEngine;

namespace WorldOrogen
{
    /// <summary>
    /// Creates a simple atmosphere shader effect around the planet.
    /// </summary>
    public class AtmosphereEffect : MonoBehaviour
    {
        [Header("Atmosphere Settings")]
        public Color atmosphereColor = new Color(0.35f, 0.6f, 1.0f);
        
        [Range(1.0f, 2.0f)]
        public float atmosphereScale = 1.12f;
        
        [Range(0.1f, 1.0f)]
        public float atmosphereIntensity = 0.55f;
        
        [Range(1.0f, 5.0f)]
        public float rimPower = 3.5f;
        
        private MeshRenderer meshRenderer;
        private Material atmosphereMaterial;
        
        void Start()
        {
            CreateAtmosphere();
        }
        
        void CreateAtmosphere()
        {
            // Create a sphere for the atmosphere
            GameObject atmosSphere = new GameObject("Atmosphere");
            atmosSphere.transform.parent = transform;
            atmosSphere.transform.localPosition = Vector3.zero;
            
            SphereFilter sphereFilter = atmosSphere.AddComponent<SphereFilter>();
            sphereFilter.radius = atmosphereScale;
            
            meshRenderer = atmosSphere.AddComponent<MeshRenderer>();
            
            // Create atmosphere material with rim lighting shader
            Shader rimShader = Shader.Find("Transparent/Diffuse");
            if (rimShader == null)
            {
                rimShader = Shader.Find("Standard");
            }
            
            atmosphereMaterial = new Material(rimShader);
            atmosphereMaterial.color = atmosphereColor;
            atmosphereMaterial.SetFloat("_RimPower", rimPower);
            
            // Enable transparency
            atmosphereMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            atmosphereMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            atmosphereMaterial.SetInt("_ZWrite", 0);
            atmosphereMaterial.DisableKeyword("_ALPHATEST_ON");
            atmosphereMaterial.EnableKeyword("_ALPHABLEND_ON");
            atmosphereMaterial.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            
            meshRenderer.material = atmosphereMaterial;
        }
        
        void Update()
        {
            if (atmosphereMaterial != null)
            {
                atmosphereMaterial.SetColor("_Color", atmosphereColor);
                atmosphereMaterial.SetFloat("_RimPower", rimPower);
            }
        }
        
        /// <summary>
        /// Set the atmosphere color.
        /// </summary>
        public void SetAtmosphereColor(Color color)
        {
            atmosphereColor = color;
            if (atmosphereMaterial != null)
            {
                atmosphereMaterial.color = color;
            }
        }
        
        /// <summary>
        /// Toggle atmosphere visibility.
        /// </summary>
        public void ToggleAtmosphere(bool visible)
        {
            if (meshRenderer != null)
            {
                meshRenderer.enabled = visible;
            }
        }
    }
    
    /// <summary>
    /// Simple component to create a sphere mesh at runtime.
    /// </summary>
    public class SphereFilter : MonoBehaviour
    {
        [Range(0.5f, 5f)]
        public float radius = 1.0f;
        
        [Range(8, 64)]
        public int segments = 32;
        
        void Start()
        {
            GenerateSphere();
        }
        
        void GenerateSphere()
        {
            MeshFilter filter = GetComponent<MeshFilter>();
            if (filter == null)
                filter = gameObject.AddComponent<MeshFilter>();
            
            Mesh mesh = new Mesh();
            
            var vertices = new System.Collections.Generic.List<Vector3>();
            var normals = new System.Collections.Generic.List<Vector3>();
            var uvs = new System.Collections.Generic.List<Vector2>();
            var triangles = new System.Collections.Generic.List<int>();
            
            for (int lat = 0; lat <= segments; lat++)
            {
                float theta = lat * Mathf.PI / segments;
                float sinTheta = Mathf.Sin(theta);
                float cosTheta = Mathf.Cos(theta);
                
                for (int lon = 0; lon <= segments; lon++)
                {
                    float phi = lon * 2f * Mathf.PI / segments;
                    float sinPhi = Mathf.Sin(phi);
                    float cosPhi = Mathf.Cos(phi);
                    
                    float x = cosPhi * sinTheta;
                    float y = cosTheta;
                    float z = sinPhi * sinTheta;
                    
                    vertices.Add(new Vector3(x, y, z) * radius);
                    normals.Add(new Vector3(x, y, z).normalized);
                    uvs.Add(new Vector2((float)lon / segments, (float)lat / segments));
                }
            }
            
            for (int lat = 0; lat < segments; lat++)
            {
                for (int lon = 0; lon < segments; lon++)
                {
                    int first = lat * (segments + 1) + lon;
                    int second = first + segments + 1;
                    
                    triangles.Add(first);
                    triangles.Add(second);
                    triangles.Add(first + 1);
                    
                    triangles.Add(second);
                    triangles.Add(second + 1);
                    triangles.Add(first + 1);
                }
            }
            
            mesh.vertices = vertices.ToArray();
            mesh.normals = normals.ToArray();
            mesh.uv = uvs.ToArray();
            mesh.triangles = triangles.ToArray();
            
            mesh.RecalculateBounds();
            filter.mesh = mesh;
            
            // Add collider
            SphereCollider collider = GetComponent<SphereCollider>();
            if (collider == null)
                collider = gameObject.AddComponent<SphereCollider>();
            
            collider.radius = radius;
        }
    }
}
