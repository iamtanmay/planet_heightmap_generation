using UnityEngine;
using System.Collections.Generic;

namespace WorldOrogen
{
    /// <summary>
    /// Simplex noise implementation for procedural generation.
    /// Ported from simplex-noise.js using C# 6.0 features.
    /// </summary>
    public class SimplexNoise
    {
        // Skewing factors for 2D and 3D
        private const double F2 = 0.5 * (System.Math.Sqrt(3.0) - 1.0);
        private const double G2 = (3.0 - System.Math.Sqrt(3.0)) / 6.0;
        private const double F3 = 1.0 / 3.0;
        private const double G3 = 1.0 / 6.0;
        
        // Gradient tables
        private static readonly int[][] grad3 = new int[][]
        {
            new int[] {1, 1, 0}, new int[] {-1, 1, 0}, new int[] {1, -1, 0}, new int[] {-1, -1, 0},
            new int[] {1, 0, 1}, new int[] {-1, 0, 1}, new int[] {1, 0, -1}, new int[] {-1, 0, -1},
            new int[] {0, 1, 1}, new int[] {0, -1, 1}, new int[] {0, 1, -1}, new int[] {0, -1, -1}
        };
        
        private static readonly int[][] grad4 = new int[][]
        {
            new int[] {0, 1, 1, 1}, new int[] {0, 1, 1, -1}, new int[] {0, 1, -1, 1}, new int[] {0, 1, -1, -1},
            new int[] {0, -1, 1, 1}, new int[] {0, -1, 1, -1}, new int[] {0, -1, -1, 1}, new int[] {0, -1, -1, -1},
            new int[] {1, 0, 1, 1}, new int[] {1, 0, 1, -1}, new int[] {1, 0, -1, 1}, new int[] {1, 0, -1, -1},
            new int[] {-1, 0, 1, 1}, new int[] {-1, 0, 1, -1}, new int[] {-1, 0, -1, 1}, new int[] {-1, 0, -1, -1},
            new int[] {1, 1, 0, 1}, new int[] {1, 1, 0, -1}, new int[] {1, -1, 0, 1}, new int[] {1, -1, 0, -1},
            new int[] {-1, 1, 0, 1}, new int[] {-1, 1, 0, -1}, new int[] {-1, -1, 0, 1}, new int[] {-1, -1, 0, -1},
            new int[] {1, 1, 1, 0}, new int[] {1, 1, -1, 0}, new int[] {1, -1, 1, 0}, new int[] {1, -1, -1, 0},
            new int[] {-1, 1, 1, 0}, new int[] {-1, 1, -1, 0}, new int[] {-1, -1, 1, 0}, new int[] {-1, -1, -1, 0}
        };
        
        private int[] p;
        private int[] perm;
        private int[] permMod12;
        
        public SimplexNoise(int seed)
        {
            p = new int[256];
            perm = new int[512];
            permMod12 = new int[512];
            
            // Initialize permutation table with seed
            var rng = new System.Random(seed);
            for (int i = 0; i < 256; i++)
            {
                p[i] = i;
            }
            
            // Shuffle based on seed
            for (int i = 255; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                int temp = p[i];
                p[i] = p[j];
                p[j] = temp;
            }
            
            // Extend to 512
            for (int i = 0; i < 512; i++)
            {
                perm[i] = p[i & 255];
                permMod12[i] = perm[i] % 12;
            }
        }
        
        private static double dot(int[] g, double x, double y)
        {
            return g[0] * x + g[1] * y;
        }
        
        private static double dot(int[] g, double x, double y, double z)
        {
            return g[0] * x + g[1] * y + g[2] * z;
        }
        
        private static double dot(int[] g, double x, double y, double z, double w)
        {
            return g[0] * x + g[1] * y + g[2] * z + g[3] * w;
        }
        
        /// <summary>
        /// 2D simplex noise
        /// </summary>
        public double Noise2D(double xin, double yin)
        {
            double n0, n1, n2;
            
            // Skew input space
            double s = (xin + yin) * F2;
            int i = Mathf.FloorToInt(xin + s);
            int j = Mathf.FloorToInt(yin + s);
            
            double t = (i + j) * G2;
            double X0 = i - t;
            double Y0 = j - t;
            double x0 = xin - X0;
            double y0 = yin - Y0;
            
            // Determine which simplex we're in
            int i1, j1;
            if (x0 > y0)
            {
                i1 = 1;
                j1 = 0;
            }
            else
            {
                i1 = 0;
                j1 = 1;
            }
            
            double x1 = x0 - i1 + G2;
            double y1 = y0 - j1 + G2;
            double x2 = x0 - 1.0 + 2.0 * G2;
            double y2 = y0 - 1.0 + 2.0 * G2;
            
            int ii = i & 255;
            int jj = j & 255;
            int gi0 = permMod12[ii + perm[jj]];
            int gi1 = permMod12[ii + i1 + perm[jj + j1]];
            int gi2 = permMod12[ii + 1 + perm[jj + 1]];
            
            // Calculate contribution from three corners
            double t0 = 0.5 - x0 * x0 - y0 * y0;
            if (t0 < 0)
            {
                n0 = 0.0;
            }
            else
            {
                t0 *= t0;
                n0 = t0 * t0 * dot(grad3[gi0], x0, y0);
            }
            
            double t1 = 0.5 - x1 * x1 - y1 * y1;
            if (t1 < 0)
            {
                n1 = 0.0;
            }
            else
            {
                t1 *= t1;
                n1 = t1 * t1 * dot(grad3[gi1], x1, y1);
            }
            
            double t2 = 0.5 - x2 * x2 - y2 * y2;
            if (t2 < 0)
            {
                n2 = 0.0;
            }
            else
            {
                t2 *= t2;
                n2 = t2 * t2 * dot(grad3[gi2], x2, y2);
            }
            
            // Scale to [-1, 1]
            return 70.0 * (n0 + n1 + n2);
        }
        
        /// <summary>
        /// 3D simplex noise
        /// </summary>
        public double Noise3D(double xin, double yin, double zin)
        {
            double n0, n1, n2, n3;
            
            // Skew input space
            double s = (xin + yin + zin) * F3;
            int i = Mathf.FloorToInt(xin + s);
            int j = Mathf.FloorToInt(yin + s);
            int k = Mathf.FloorToInt(zin + s);
            
            double t = (i + j + k) * G3;
            double X0 = i - t;
            double Y0 = j - t;
            double Z0 = k - t;
            double x0 = xin - X0;
            double y0 = yin - Y0;
            double z0 = zin - Z0;
            
            // Determine which simplex we're in
            int i1, j1, k1;
            int i2, j2, k2;
            
            if (x0 >= y0)
            {
                if (y0 >= z0)
                {
                    i1 = 1; j1 = 0; k1 = 0; i2 = 1; j2 = 1; k2 = 0;
                }
                else if (x0 >= z0)
                {
                    i1 = 1; j1 = 0; k1 = 0; i2 = 1; j2 = 0; k2 = 1;
                }
                else
                {
                    i1 = 0; j1 = 0; k1 = 1; i2 = 1; j2 = 0; k2 = 1;
                }
            }
            else
            {
                if (y0 < z0)
                {
                    i1 = 0; j1 = 0; k1 = 1; i2 = 0; j2 = 1; k2 = 1;
                }
                else if (x0 < z0)
                {
                    i1 = 0; j1 = 1; k1 = 0; i2 = 0; j2 = 1; k2 = 1;
                }
                else
                {
                    i1 = 0; j1 = 1; k1 = 0; i2 = 1; j2 = 1; k2 = 0;
                }
            }
            
            double x1 = x0 - i1 + G3;
            double y1 = y0 - j1 + G3;
            double z1 = z0 - k1 + G3;
            double x2 = x0 - i2 + 2.0 * G3;
            double y2 = y0 - j2 + 2.0 * G3;
            double z2 = z0 - k2 + 2.0 * G3;
            double x3 = x0 - 1.0 + 3.0 * G3;
            double y3 = y0 - 1.0 + 3.0 * G3;
            double z3 = z0 - 1.0 + 3.0 * G3;
            
            int ii = i & 255;
            int jj = j & 255;
            int kk = k & 255;
            int gi0 = permMod12[ii + perm[jj + perm[kk]]];
            int gi1 = permMod12[ii + i1 + perm[jj + j1 + perm[kk + k1]]];
            int gi2 = permMod12[ii + i2 + perm[jj + j2 + perm[kk + k2]]];
            int gi3 = permMod12[ii + 1 + perm[jj + 1 + perm[kk + 1]]];
            
            // Calculate contributions
            double t0_ = 0.6 - x0 * x0 - y0 * y0 - z0 * z0;
            if (t0_ < 0)
            {
                n0 = 0.0;
            }
            else
            {
                t0_ *= t0_;
                n0 = t0_ * t0_ * dot(grad3[gi0], x0, y0, z0);
            }
            
            double t1_ = 0.6 - x1 * x1 - y1 * y1 - z1 * z1;
            if (t1_ < 0)
            {
                n1 = 0.0;
            }
            else
            {
                t1_ *= t1_;
                n1 = t1_ * t1_ * dot(grad3[gi1], x1, y1, z1);
            }
            
            double t2_ = 0.6 - x2 * x2 - y2 * y2 - z2 * z2;
            if (t2_ < 0)
            {
                n2 = 0.0;
            }
            else
            {
                t2_ *= t2_;
                n2 = t2_ * t2_ * dot(grad3[gi2], x2, y2, z2);
            }
            
            double t3_ = 0.6 - x3 * x3 - y3 * y3 - z3 * z3;
            if (t3_ < 0)
            {
                n3 = 0.0;
            }
            else
            {
                t3_ *= t3_;
                n3 = t3_ * t3_ * dot(grad3[gi3], x3, y3, z3);
            }
            
            // Scale to [-1, 1]
            return 32.0 * (n0 + n1 + n2 + n3);
        }
        
        /// <summary>
        /// Fractal Brownian Motion - multiple octaves of noise
        /// </summary>
        public double FBM2D(double x, double y, int octaves = 6, double lacunarity = 2.0, double persistence = 0.5)
        {
            double total = 0;
            double frequency = 1;
            double amplitude = 1;
            double maxValue = 0;
            
            for (int i = 0; i < octaves; i++)
            {
                total += Noise2D(x * frequency, y * frequency) * amplitude;
                maxValue += amplitude;
                amplitude *= persistence;
                frequency *= lacunarity;
            }
            
            return total / maxValue;
        }
        
        /// <summary>
        /// Fractal Brownian Motion - 3D version
        /// </summary>
        public double FBM3D(double x, double y, double z, int octaves = 6, double lacunarity = 2.0, double persistence = 0.5)
        {
            double total = 0;
            double frequency = 1;
            double amplitude = 1;
            double maxValue = 0;
            
            for (int i = 0; i < octaves; i++)
            {
                total += Noise3D(x * frequency, y * frequency, z * frequency) * amplitude;
                maxValue += amplitude;
                amplitude *= persistence;
                frequency *= lacunarity;
            }
            
            return total / maxValue;
        }
    }
}
