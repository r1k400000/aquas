using UnityEngine;

// Membuat ikan berenang acak di area laut.
// Script ini ditambahkan otomatis oleh FishManager, jadi tidak wajib dipasang di prefab ikan.
public class FishSwim : MonoBehaviour
{
    [Header("Gerak")]
    public float speed = 2f;
    [Tooltip("Kecepatan berbelok (derajat per detik)")]
    public float turnSpeed = 90f;

    [Header("Arah depan model")]
    [Tooltip("Kalau ikan berenang menyamping, isi: 90 (depan model = sumbu X), -90 (depan = -X), atau 180 (depan = -Z)")]
    public float modelForwardYaw = 0f;

    Vector3 center;
    float radius;
    Terrain terrain;
    Transform waterSurface;
    Vector3 target;
    bool ready;

    public void Init(Vector3 areaCenter, float areaRadius, Terrain t, Transform water)
    {
        center = areaCenter;
        radius = areaRadius;
        terrain = t;
        waterSurface = water;
        speed *= Random.Range(0.8f, 1.2f); // tiap ikan sedikit beda kecepatan
        target = RandomPoint(center, radius, terrain, WaterY);
        ready = true;
    }

    float WaterY { get { return waterSurface != null ? waterSurface.position.y : 0f; } }

    void Update()
    {
        if (!ready) return;

        Vector3 toTarget = target - transform.position;
        if (toTarget.magnitude < 1.5f)
        {
            target = RandomPoint(center, radius, terrain, WaterY);
            return;
        }

        // Putar pelan-pelan ke arah tujuan
        Quaternion desired = Quaternion.LookRotation(toTarget.normalized) * Quaternion.Euler(0f, -modelForwardYaw, 0f);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, desired, turnSpeed * Time.deltaTime);

        // Maju ke arah depan model
        Vector3 forward = transform.rotation * Quaternion.Euler(0f, modelForwardYaw, 0f) * Vector3.forward;
        transform.position += forward * speed * Time.deltaTime;

        // Jaga supaya tidak tembus dasar laut atau keluar dari permukaan air
        Vector3 pos = transform.position;
        float minY = GroundY(terrain, pos, WaterY) + 0.5f;
        float maxY = WaterY - 0.5f;
        if (maxY < minY) maxY = minY;
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }

    static float GroundY(Terrain terrain, Vector3 p, float waterY)
    {
        if (terrain == null) return waterY - 20f;
        return terrain.SampleHeight(p) + terrain.transform.position.y;
    }

    // Titik acak di dalam air, di sekitar pusat area (dipakai juga oleh FishManager)
    public static Vector3 RandomPoint(Vector3 center, float radius, Terrain terrain, float waterY)
    {
        for (int i = 0; i < 20; i++)
        {
            Vector2 c = Random.insideUnitCircle * radius;
            Vector3 p = new Vector3(center.x + c.x, 0f, center.z + c.y);

            float minY = GroundY(terrain, p, waterY) + 1f;
            float maxY = waterY - 1.5f;
            if (maxY - minY < 2f) continue; // terlalu dangkal, cari titik lain

            p.y = Random.Range(minY, maxY);
            return p;
        }

        // Kalau semua titik dangkal, taruh di dekat permukaan
        return new Vector3(center.x, waterY - 2f, center.z);
    }
}