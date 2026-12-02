using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Tempelkan ke objek "EcosystemPanel" di Canvas.
// Menampilkan bar ekosistem, level, dan pesan saat naik level.
public class EcosystemDisplay : MonoBehaviour
{
    public EcosystemManager ecosystem;

    [Tooltip("Slider bar ekosistem")]
    public Slider bar;

    [Tooltip("Teks level, mis. 'Ekosistem Lv 2'")]
    public TMP_Text levelText;

    [Tooltip("Teks poin, mis. '3/10' (boleh kosong)")]
    public TMP_Text pointsText;

    [Tooltip("Teks pesan 'Level naik!' (boleh kosong)")]
    public TMP_Text levelUpText;

    public float popupDuration = 4f;

    float popupTimer;

    void OnEnable()
    {
        if (ecosystem == null) return;
        ecosystem.OnChanged += Refresh;
        ecosystem.OnLevelUp += ShowLevelUp;
    }

    void OnDisable()
    {
        if (ecosystem == null) return;
        ecosystem.OnChanged -= Refresh;
        ecosystem.OnLevelUp -= ShowLevelUp;
    }

    void Start()
    {
        if (bar != null) bar.interactable = false; // supaya tidak bisa digeser dengan mouse
        if (levelUpText != null) levelUpText.gameObject.SetActive(false);
        Refresh();
    }

    void Update()
    {
        // Pakai waktu asli supaya tetap jalan saat toko membekukan game
        if (popupTimer > 0f)
        {
            popupTimer -= Time.unscaledDeltaTime;
            if (popupTimer <= 0f && levelUpText != null) levelUpText.gameObject.SetActive(false);
        }
    }

    void Refresh()
    {
        if (ecosystem == null) return;

        if (bar != null)
        {
            bar.minValue = 0f;
            bar.maxValue = ecosystem.IsMaxLevel ? 1f : ecosystem.PointsToNext;
            bar.value = ecosystem.IsMaxLevel ? 1f : ecosystem.Points;
        }

        if (levelText != null)
            levelText.text = "Ekosistem Lv " + ecosystem.Level;

        if (pointsText != null)
            pointsText.text = ecosystem.IsMaxLevel ? "MAX" : ecosystem.Points + "/" + ecosystem.PointsToNext;
    }

    void ShowLevelUp(int newLevel)
    {
        if (levelUpText == null) return;

        EcosystemManager.LevelInfo info = ecosystem.GetInfo(newLevel);
        levelUpText.text = "LEVEL " + newLevel + "!\nKantong " + info.bagSlots + " slot, napas " + info.oxygenSeconds + " detik";
        levelUpText.gameObject.SetActive(true);
        popupTimer = popupDuration;
    }
}