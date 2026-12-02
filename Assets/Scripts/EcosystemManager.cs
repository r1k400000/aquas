using System;
using UnityEngine;

// Tempelkan ke objek kosong bernama "EcosystemManager".
// Mengatur poin ekosistem, level, dan bonus tiap level (kapasitas kantong + lama napas).
public class EcosystemManager : MonoBehaviour
{
    [Serializable]
    public class LevelInfo
    {
        [Tooltip("Poin yang dibutuhkan untuk naik dari level ini ke level berikutnya (diabaikan di level terakhir)")]
        public int pointsToNext = 5;

        [Tooltip("Total slot kantong sampah di level ini")]
        public int bagSlots = 5;

        [Tooltip("Lama napas di bawah air (detik) di level ini")]
        public float oxygenSeconds = 30f;

        public LevelInfo() { }

        public LevelInfo(int pointsToNext, int bagSlots, float oxygenSeconds)
        {
            this.pointsToNext = pointsToNext;
            this.bagSlots = bagSlots;
            this.oxygenSeconds = oxygenSeconds;
        }
    }

    [Header("Referensi")]
    public Inventory inventory;
    public OxygenSystem oxygen;

    [Header("Daftar level (Element 0 = Level 1, dst.)")]
    public LevelInfo[] levels =
    {
        new LevelInfo(5, 5, 30f),
        new LevelInfo(10, 7, 40f),
        new LevelInfo(15, 9, 50f),
        new LevelInfo(20, 11, 60f),
        new LevelInfo(0, 13, 70f),   // level terakhir
    };

    [Header("Penyimpanan")]
    public bool saveProgress = true;

    [Header("Status saat ini (hanya untuk dilihat)")]
    [SerializeField] int level = 1;
    [SerializeField] int points = 0;

    const string KeyLevel = "EcoLevel";
    const string KeyPoints = "EcoPoints";

    // Dipanggil setiap kali poin atau level berubah (dipakai oleh UI)
    public event Action OnChanged;
    // Dipanggil saat naik level, membawa nomor level baru
    public event Action<int> OnLevelUp;

    public int Level { get { return level; } }
    public int Points { get { return points; } }
    public bool IsMaxLevel { get { return level >= levels.Length; } }
    public int PointsToNext { get { return IsMaxLevel ? 0 : Mathf.Max(1, levels[level - 1].pointsToNext); } }

    public LevelInfo GetInfo(int lvl)
    {
        lvl = Mathf.Clamp(lvl, 1, levels.Length);
        return levels[lvl - 1];
    }

    void Start()
    {
        if (saveProgress)
        {
            level = Mathf.Clamp(PlayerPrefs.GetInt(KeyLevel, 1), 1, levels.Length);
            points = Mathf.Max(0, PlayerPrefs.GetInt(KeyPoints, 0));
        }

        ApplyLevelEffects(false);
        if (OnChanged != null) OnChanged();
    }

    // Menambah poin ekosistem (dipanggil FishManager saat ikan dibeli)
    public void AddPoints(int amount)
    {
        if (amount <= 0) return;

        points += amount;
        bool leveledUp = false;

        while (!IsMaxLevel)
        {
            int need = PointsToNext;
            if (points < need) break;

            points -= need;
            level++;
            leveledUp = true;
        }

        if (IsMaxLevel) points = 0;

        Save();
        ApplyLevelEffects(leveledUp);

        if (OnChanged != null) OnChanged();
        if (leveledUp && OnLevelUp != null) OnLevelUp(level);
    }

    // Menerapkan bonus level ke kantong sampah dan napas
    void ApplyLevelEffects(bool refillOxygen)
    {
        LevelInfo info = GetInfo(level);

        if (inventory != null) inventory.SetMaxSlots(info.bagSlots);
        if (oxygen != null) oxygen.SetMaxOxygen(info.oxygenSeconds, refillOxygen);
    }

    void Save()
    {
        if (!saveProgress) return;
        PlayerPrefs.SetInt(KeyLevel, level);
        PlayerPrefs.SetInt(KeyPoints, points);
        PlayerPrefs.Save();
    }

    // Klik kanan komponen > Reset Ekosistem Tersimpan
    [ContextMenu("Reset Ekosistem Tersimpan")]
    public void ResetSaved()
    {
        PlayerPrefs.DeleteKey(KeyLevel);
        PlayerPrefs.DeleteKey(KeyPoints);
        PlayerPrefs.Save();

        level = 1;
        points = 0;

        if (Application.isPlaying)
        {
            ApplyLevelEffects(true);
            if (OnChanged != null) OnChanged();
        }
        Debug.Log("Data ekosistem dihapus.");
    }
}