using UnityEngine;
using System.Collections.Generic;

namespace WorldOrogen
{
    /// <summary>
    /// Generates Fibonacci sphere point distributions for planet mesh.
    /// Ported from sphere-mesh.js and planet-mesh.js using C# 6.0 features.
    /// </summary>
    public class FibonacciSphereGenerator
    {
        private SimplexNoise noise;
        
        public FibonacciSphereGenerator(int seed)
        {
            noise = new SimplexNoise(seed);
        }
        
        /// <summary>
        /// Generate points distributed on a sphere using the Fibonacci lattice.
        /// </summary>
        /// <param name="count">Number of points to generate</param>
        /// <param name="irregularity">Amount of randomization (0-1)</param>
        /// <returns>Array of normalized Vector3 positions</returns>
        public Vector3[] GeneratePoints(int count, float irregularity = 0.75f)
        {
            var points = new List<Vector3>(count);
            var rng = new System.Random();
            
            double goldenAngle = Mathf.PI * (3f - Mathf.Sqrt(5f));
            
            for (int i = 0; i < count; i++)
            {
                // Standard Fibonacci sphere formula
                double y = 1f - (i / (float)(count - 1)) * 2f; // y from 1 to -1
                double radius = Mathf.Sqrt(1f - (float)(y * y));
                double theta = goldenAngle * i;
                
                double x = Mathf.Cos((float)theta) * (float)radius;
                double z = Mathf.Sin((float)theta) * (float)radius;
                
                Vector3 point = new Vector3((float)x, (float)y, (float)z).normalized;
                
                // Apply irregularity (jittering)
                if (irregularity > 0f)
                {
                    Vector3 jitter = GenerateJitter(point, irregularity);
                    point = (point + jitter).normalized;
                }
                
                points.Add(point);
            }
            
            return points.ToArray();
        }
        
        /// <summary>
        /// Generate a jitter vector based on noise for point irregularity.
        /// </summary>
        private Vector3 GenerateJitter(Vector3 position, float irregularity)
        {
            // Use noise to create deterministic but random-looking jitter
            float scale = irregularity * 0.1f;
            
            float nx = (float)noise.Noise3D(position.x * 10, position.y * 10, position.z * 10);
            float ny = (float)noise.Noise3D(position.y * 10, position.z * 10, position.x * 10);
            float nz = (float)noise.Noise3D(position.z * 10, position.x * 10, position.y * 10);
            
            Vector3 jitter = new Vector3(nx, ny, nz) * scale;
            return jitter;
        }
        
        /// <summary>
        /// Generate Voronoi cell neighbors using Delaunay triangulation approximation.
        /// This is a simplified version - full Delaunay would be more complex.
        /// </summary>
        public int[][] BuildNeighborGraph(Vector3[] points)
        {
            int count = points.Length;
            var neighbors = new int[count][];
            
            // For each point, find nearest neighbors
            // This is O(n²) but acceptable for moderate counts
            // For production, use a spatial partitioning structure
            
            float angleThreshold = Mathf.Cos(Mathf.Deg2Rad * 15f); // ~15 degrees
            
            for (int i = 0; i < count; i++)
            {
                var neighborList = new List<int>();
                Vector3 pi = points[i];
                
                for (int j = 0; j < count; j++)
                {
                    if (i == j) continue;
                    
                    Vector3 pj = points[j];
                    float dotProduct = Vector3.Dot(pi, pj);
                    
                    // Points within angular threshold are neighbors
                    if (dotProduct > angleThreshold)
                    {
                        neighborList.Add(j);
                    }
                }
                
                neighbors[i] = neighborList.ToArray();
            }
            
            return neighbors;
        }
        
        /// <summary>
        /// Calculate the area of a spherical triangle given three vertices.
        /// </summary>
        public float SphericalTriangleArea(Vector3 a, Vector3 b, Vector3 c)
        {
            // Using spherical excess formula
            float A = Vector3.Angle(a, b) * Mathf.Deg2Rad;
            float B = Vector3.Angle(b, c) * Mathf.Deg2Rad;
            float C = Vector3.Angle(c, a) * Mathf.Deg2Rad;
            
            float s = (A + B + C) / 2f;
            float excess = s - Mathf.PI;
            
            return excess; // Area on unit sphere
        }
    }
}
