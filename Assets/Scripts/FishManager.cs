using TMPro;
using UnityEngine;

// Tempelkan ke objek kosong bernama "FishManager".
// Tugasnya: membeli ikan (pakai koin), memunculkannya di laut, dan menyimpan jumlah ikan yang dibeli.
public class FishManager : MonoBehaviour
{
    [System.Serializable]
    public class FishType
    {
        public string fishName = "Ikan";
        public int price = 10;
        [Tooltip("Poin ekosistem yang didapat saat ikan ini dibeli")]
        public int ecosystemPoints = 1;
        public GameObject prefab;

        public FishType() { }

        public FishType(string fishName, int price, int ecosystemPoints)
        {
            this.fishName = fishName;
            this.price = price;
            this.ecosystemPoints = ecosystemPoints;
        }
    }

    [Header("Referensi")]
    public Inventory inventory;
    [Tooltip("Seret objek EcosystemManager (boleh kosong kalau belum dipakai)")]
    public EcosystemManager ecosystem;
    public Terrain terrain;
    [Tooltip("Seret objek 'Water Surface'")]
    public Transform waterSurface;
    [Tooltip("Teks pesan di toko, mis. 'Berhasil membeli...' (boleh kosong)")]
    public TMP_Text messageText;

    [Header("Daftar ikan yang dijual (urutannya = nomor tombol)")]
    public FishType[] fishTypes =
    {
        new FishType("Ikan Badut", 10, 1),
        new FishType("Ikan Kakatua", 20, 2),
        new FishType("Kuda Laut", 25, 3),
        new FishType("Penyu", 35, 5),
    };

    [Header("Area ikan berenang")]
    [Tooltip("Objek kosong yang diletakkan di tengah laut tempat ikan berenang")]
    public Transform swimAreaCenter;
    public float swimRadius = 40f;
    [Tooltip("Batas jumlah ikan total supaya game tidak berat")]
    public int maxTotalFish = 40;

    [Header("Penyimpanan")]
    public bool saveProgress = true;

    const string KeyPrefix = "FishCount_";

    Transform container;
    int totalFish;
    float messageTimer;

    void Start()
    {
        container = new GameObject("IkanDibeli").transform;
        if (messageText != null) messageText.text = "";

        if (saveProgress)
        {
            // Munculkan lagi ikan yang pernah dibeli sebelumnya
            for (int i = 0; i < fishTypes.Length; i++)
            {
                int count = PlayerPrefs.GetInt(KeyPrefix + i, 0);
                for (int c = 0; c < count; c++) Spawn(i);
            }
        }
    }

    void Update()
    {
        if (messageTimer > 0f)
        {
            messageTimer -= Time.unscaledDeltaTime; // tetap jalan saat toko membekukan waktu
            if (messageTimer <= 0f && messageText != null) messageText.text = "";
        }
    }

    // Dipanggil dari tombol di toko: OnClick -> FishManager.Buy, isi angka = nomor ikan (mulai 0)
    public void Buy(int index)
    {
        if (index < 0 || index >= fishTypes.Length) return;

        FishType fish = fishTypes[index];
        if (fish.prefab == null) { Show("Prefab ikan belum diisi"); return; }
        if (totalFish >= maxTotalFish) { Show("Laut sudah penuh!"); return; }
        if (!inventory.TrySpend(fish.price)) { Show("Koin tidak cukup! Butuh " + fish.price + " koin"); return; }

        Spawn(index);
        if (ecosystem != null) ecosystem.AddPoints(fish.ecosystemPoints);

        if (saveProgress)
        {
            PlayerPrefs.SetInt(KeyPrefix + index, PlayerPrefs.GetInt(KeyPrefix + index, 0) + 1);
            PlayerPrefs.Save();
        }

        Show("Berhasil membeli " + fish.fishName + "! +" + fish.ecosystemPoints + " poin ekosistem");
    }

    void Spawn(int index)
    {
        FishType fish = fishTypes[index];
        if (fish.prefab == null) return;

        Vector3 center = swimAreaCenter != null ? swimAreaCenter.position : transform.position;
        float waterY = waterSurface != null ? waterSurface.position.y : 0f;

        Vector3 pos = FishSwim.RandomPoint(center, swimRadius, terrain, waterY);
        GameObject go = Instantiate(fish.prefab, pos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), container);

        FishSwim swim = go.GetComponent<FishSwim>();
        if (swim == null) swim = go.AddComponent<FishSwim>();
        swim.Init(center, swimRadius, terrain, waterSurface);

        totalFish++;
    }

    void Show(string text)
    {
        if (messageText != null) messageText.text = text;
        messageTimer = 2.5f;
    }

    // Menghapus data ikan tersimpan (klik kanan komponen > Reset Ikan Tersimpan)
    [ContextMenu("Reset Ikan Tersimpan")]
    void ResetSaved()
    {
        for (int i = 0; i < fishTypes.Length; i++) PlayerPrefs.DeleteKey(KeyPrefix + i);
        PlayerPrefs.Save();
        if (ecosystem != null) ecosystem.ResetSaved();
        Debug.Log("Data ikan tersimpan dihapus.");
    }
}