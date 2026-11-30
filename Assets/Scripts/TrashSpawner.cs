using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;//fitur khusus editor
#endif

public class TrashSpawner : MonoBehaviour
{
    [Header("Wajib diisi")]
    public Terrain terrain;//tempat taruh train

    [Tooltip("Isi dengan prefab sampah. Prefab yang dimasukkan 2x akan lebih sering muncul.")]
    public GameObject[] prefabs;//daftar sampah

    [Header("Pengaturan sebaran")]
    public int count = 30;//total sampah yg mau disebar

    [Tooltip("Ukuran area (X dan Z) dengan pusat di posisi objek ini")]
    public Vector2 areaSize = new Vector2(100f, 100f);//luas area bua sebaran sampah

    [Tooltip("Jarak minimal antar sampah")]
    public float minDistance = 3f;//jarak minim antar sampah

    [Tooltip("Geser tinggi sampah dari permukaan tanah (negatif = lebih tenggelam)")]
    public float heightOffset = 0f;//geser ketinggian dr tanah misal mau lebih tenggelam gt

    public bool randomRotationY = true;

    [Tooltip("Variasi ukuran acak (1 = tidak diubah)")]
    public Vector2 randomScale = new Vector2(1f, 1f);//ini buat akur ukuran acak (min,max)

    [Header("Hasil")]
    [Tooltip("Sampah hasil sebaran dimasukkan ke objek ini. Kosongkan untuk memakai objek ini sendiri.")]
    public Transform container;//folder buat tampung sampah hasil sebaran di hierarchy

    //kl container diisi pakai container itu, kl ngga ada pk objek TrashSpawner sendiri 
    public Transform Container { get { return container != null ? container : transform; } }

#if UNITY_EDITOR
    public void Spawn()// kl tombol "sebar sampah" diklik 
    {
        if (terrain == null)//kl terrain & prefabs blm diisi
        {
            Debug.LogError("TrashSpawner: kolom Terrain belum diisi.");
            return;
        }
        if (prefabs == null || prefabs.Length == 0)
        {
            Debug.LogError("TrashSpawner: daftar Prefabs masih kosong.");
            return;
        }

        var placed = new List<Vector3>();//koordinat semua sampah yg berhasil ditaruh
        Vector3 center = transform.position;//titik tengah area sebaran
        int spawned = 0;//hitung brp sampah yg berhasil ditaruh

        for (int i = 0; i < count; i++)//perulangan sesuai jumlah sampah
        {
            bool found = false;//blm ada posisi 
            Vector3 pos = Vector3.zero;//simpan posisiyg terpilih
            //coba cr titik acak maks 30x per sampah
            for (int attempt = 0; attempt < 30 && !found; attempt++)
            {
                //acak koordinat x&z di dlm kotak areasize(dr -setlebar smp setlebar)
                float x = center.x + Random.Range(-areaSize.x * 0.5f, areaSize.x * 0.5f);
                float z = center.z + Random.Range(-areaSize.y * 0.5f, areaSize.y * 0.5f);

                Vector3 p = new Vector3(x, 0f, z);
                //hitung tinggi permukaan train tpt di titik(x,z)+posisi Y terrain +offset
                p.y = terrain.SampleHeight(p) + terrain.transform.position.y + heightOffset;

                //cek semua smph yg sdh ditaruh, apkh titiknya terlalu dekat
                bool tooClose = false;
                foreach (var q in placed)
                {
                    //hitung jrk mendatar(x & z), kl krng dr minDistance artinya terlalu dkt
                    if ((new Vector2(q.x, q.z) - new Vector2(p.x, p.z)).sqrMagnitude < minDistance * minDistance)
                    {
                        tooClose = true;
                        break;//stop cr titik br
                    }
                }
                if (!tooClose) { pos = p; found = true; }// kl aman posisi dikunci
            }

            if (!found) continue;//kl 30x ttp ngga nemu tmpt, lewati sampah ini

            //pilih 1 prefab sampah scr acak dr daftar prefab
            GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
            if (prefab == null) continue;

            //munculkan objek smphke dlm scane
            GameObject go;
            if (PrefabUtility.IsPartOfPrefabAsset(prefab))
                go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, Container);//ttp terhubung sbg prefab
            else
                go = Instantiate(prefab, Container);//kl bukan prefab, duplikat biasa

            go.transform.position = pos;//taruh diposisi yg sudah ditemukan td
            if (randomRotationY)//kl putar acak aktif,putar smb Y antara 0-360 derajat
                go.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            float s = Random.Range(randomScale.x, randomScale.y);//ambil angka ukuran acak
            go.transform.localScale *= s;//dikalikan ukuran objek dgn angka tsb

            Undo.RegisterCreatedObjectUndo(go, "Spawn Sampah");//daftarkan ke ctrl+z agar di-undo di unity
            placed.Add(pos);//mencatat posisi spy sampah berikutnya tdk menabrak ditempat ini
            spawned++;
        }

        Debug.Log($"TrashSpawner: {spawned} dari {count} sampah berhasil disebar.");
    }

    //ktk pas klik tombol "hapus sampah"
    public void ClearSpawned()
    {
        Transform c = Container;//ambil folder penampungan
        //hitung mundur dr anak terakhir ke anak 1
        for (int i = c.childCount - 1; i >= 0; i--)
        {
            //apkh objek ini punya script item?kl iya, hapus
            if (c.GetChild(i).GetComponent<TrashItem>() != null)
                Undo.DestroyObjectImmediate(c.GetChild(i).gameObject);
        }
    }

    void OnDrawGizmosSelected()//gmbr kotak garis kuning di scene view pas objek spawner diklik
    {
        Gizmos.color = new Color(1f, 0.8f, 0f, 1f);
        Gizmos.DrawWireCube(transform.position, new Vector3(areaSize.x, 2f, areaSize.y));
    }
#endif
}

#if UNITY_EDITOR
[CustomEditor(typeof(TrashSpawner))]
public class TrashSpawnerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();//tampilkan semua kolom pengaturan normal diatasnya
        EditorGUILayout.Space();//ksh jarak kosong sdkt

        var spawner = (TrashSpawner)target;//ambil script TrashSpawner

        //bikin tombol 30px bertuliskan "Sebar Sampah", kl diklik maka spawn dijalankan
        if (GUILayout.Button("Sebar Sampah", GUILayout.Height(30)))
            spawner.Spawn();

        //bikin tombol kedua yg bertulis "Hapus Sampah Hasil Sebar",kl diklik ClearSpawned akan dijalankan
        if (GUILayout.Button("Hapus Sampah Hasil Sebar"))
            spawner.ClearSpawned();
    }
}
#endif