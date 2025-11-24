using UnityEngine;

public class VectorField3D : MonoBehaviour
{
    public long seed = 100;
    public int sizeX = 32, sizeY = 16, sizeZ = 32;
    public float noiseScale = 0.1f;
    public float strength = 2f;
    public float animationSpeed = 0.2f;

    public Vector3[,,] field;
    float timeOffset;

    void Awake()
    {
        field = new Vector3[sizeX, sizeY, sizeZ];
        timeOffset = Random.value * 100f;
    }

    void Update()
    {
        float t = Time.time * animationSpeed + timeOffset;

        for (int x = 0; x < sizeX; x++)
        for (int y = 0; y < sizeY; y++)
        for (int z = 0; z < sizeZ; z++)
        {
            Vector3 p = new Vector3(x, y, z) * noiseScale + Vector3.one * t;
            field[x, y, z] = CurlNoise(p, seed) * strength;
        }
    }

    public Vector3 Sample(Vector3 worldPos)
    {
        // Normalize position into field coordinates
        Vector3 local = transform.InverseTransformPoint(worldPos);

        float fx = Mathf.Clamp(local.x * sizeX, 0, sizeX - 1);
        float fy = Mathf.Clamp(local.y * sizeY, 0, sizeY - 1);
        float fz = Mathf.Clamp(local.z * sizeZ, 0, sizeZ - 1);

        int x = Mathf.FloorToInt(fx);
        int y = Mathf.FloorToInt(fy);
        int z = Mathf.FloorToInt(fz);

        return field[x, y, z];
    }

    // ---- Curl Noise ----
    public static Vector3 CurlNoise(Vector3 p, long seed)
    {
        float eps = 0.1f;

        float n1 = OpenSimplex2S.Noise3_ImproveXZ(seed, p.x, p.y + eps, p.z) - OpenSimplex2S.Noise3_ImproveXZ(seed, p.x, p.y - eps, p.z);
        float n2 = OpenSimplex2S.Noise3_ImproveXZ(seed, p.x, p.y, p.z + eps) - OpenSimplex2S.Noise3_ImproveXZ(seed, p.x, p.y, p.z - eps);
        float n3 = OpenSimplex2S.Noise3_ImproveXZ(seed, p.x + eps, p.y, p.z) - OpenSimplex2S.Noise3_ImproveXZ(seed, p.x - eps, p.y, p.z);

        return new Vector3(n1, n2, n3).normalized;
    }
}
