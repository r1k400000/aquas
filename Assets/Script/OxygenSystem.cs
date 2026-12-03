using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OxygenSystem : MonoBehaviour
{
    [Header("Oksigen")]
    public float maxOxygen = 30f;
    public float refillSpeed = 10f;

    [Header("Air")]
    [Tooltip("Dipakai kalau kolom Water Surface di bawah dikosongkan")]
    public float waterSurfaceY = 73f;
    [Tooltip("Opsional: seret objek 'Water Surface'. Tingginya dipakai otomatis, jadi tidak perlu mengetik angka.")]
    public Transform waterSurface;
    public float headOffset = 1.5f;

    [Header("Nyawa (Hati)")]
    [Tooltip("Jumlah nyawa di awal")]
    public int maxLives = 3;
    [Tooltip("Nyawa saat ini (bisa dilihat berkurang di Inspector saat Play)")]
    public int currentLives;
    [Tooltip("Seret gambar hati dari HeartsPanel, urut dari kiri ke kanan (Heart1, Heart2, Heart3)")]
    public Image[] heartImages;
    [Tooltip("Warna hati yang sudah hilang")]
    public Color lostHeartColor = new Color(1f, 1f, 1f, 0.2f);
    [Tooltip("Opsional: gambar hati kosong. Kalau diisi, hati yang hilang berganti gambar ini")]
    public Sprite emptyHeartSprite;
    [Tooltip("Opsional: suara saat nyawa berkurang")]
    public AudioSource loseLifeSound;

    [Header("Respawn")]
    public Transform respawnPoint;   // kosongkan untuk pakai posisi awal Player

    [Header("UI Bar")]
    public Slider oxygenSlider;
    public Image fillImage;
    public Color normalColor = new Color(0f, 0.8f, 1f);
    public Color lowColor = Color.red;
    [Range(0f, 1f)] public float lowThreshold = 0.3f;

    [Header("Peringatan")]
    public TMP_Text warningText;     // drag WarningText
    public Image redFlash;           // drag RedFlash
    public float maxFlashAlpha = 0.35f;
    public AudioSource warningSound; // opsional
    public float blinkSpeed = 6f;

    [Header("Debug (hanya untuk dilihat saat Play)")]
    public float debugOxygen;
    public bool debugHeadUnderwater;

    float currentOxygen;
    CharacterController cc;
    Vector3 startPosition;
    Quaternion startRotation;
    Sprite[] fullHeartSprites;       // simpan gambar hati penuh bawaan

    void Start()
    {
        currentOxygen = maxOxygen;
        cc = GetComponent<CharacterController>();
        startPosition = transform.position;
        startRotation = transform.rotation;

        // nyawa mulai penuh
        currentLives = maxLives;
        fullHeartSprites = new Sprite[heartImages.Length];
        for (int i = 0; i < heartImages.Length; i++)
            if (heartImages[i] != null) fullHeartSprites[i] = heartImages[i].sprite;
        UpdateHearts();

        if (oxygenSlider != null)
        {
            oxygenSlider.minValue = 0f;
            oxygenSlider.maxValue = maxOxygen;
            oxygenSlider.value = maxOxygen;
        }
        if (warningText != null) warningText.gameObject.SetActive(false);
        if (redFlash != null) redFlash.color = new Color(1f, 0f, 0f, 0f);
    }

    void Update()
    {
        float surfaceY = waterSurface != null ? waterSurface.position.y : waterSurfaceY;
        bool headUnderwater = (transform.position.y + headOffset) < surfaceY;

        if (headUnderwater) currentOxygen -= Time.deltaTime;
        else currentOxygen += refillSpeed * Time.deltaTime;

        currentOxygen = Mathf.Clamp(currentOxygen, 0f, maxOxygen);

        debugOxygen = currentOxygen;
        debugHeadUnderwater = headUnderwater;

        if (oxygenSlider != null) oxygenSlider.value = currentOxygen;

        bool isLow = headUnderwater && (currentOxygen / maxOxygen) <= lowThreshold;
        float blink = (Mathf.Sin(Time.time * blinkSpeed) + 1f) * 0.5f; // 0 sampai 1

        // Bar berkedip merah
        if (fillImage != null)
        {
            if (isLow) fillImage.color = Color.Lerp(lowColor, Color.white, blink * 0.5f);
            else fillImage.color = normalColor;
        }

        // Teks peringatan
        if (warningText != null)
        {
            warningText.gameObject.SetActive(isLow);
            if (isLow)
            {
                Color c = warningText.color;
                c.a = Mathf.Lerp(0.3f, 1f, blink);
                warningText.color = c;
            }
        }

        // Layar merah berkedip
        if (redFlash != null)
        {
            float targetAlpha = isLow ? Mathf.Lerp(0.05f, maxFlashAlpha, blink) : 0f;
            Color c = redFlash.color;
            c.a = Mathf.Lerp(c.a, targetAlpha, Time.deltaTime * 10f);
            redFlash.color = c;
        }

        // Suara
        if (warningSound != null)
        {
            if (isLow && !warningSound.isPlaying) warningSound.Play();
            else if (!isLow && warningSound.isPlaying) warningSound.Stop();
        }

        // BARU: napas habis -> nyawa berkurang (bukan langsung respawn)
        if (currentOxygen <= 0f) LoseLife();
    }

    // BARU: kurangi 1 nyawa. Kalau masih ada nyawa, napas diisi penuh lagi. Kalau habis, baru respawn.
    void LoseLife()
    {
        currentLives--;
        UpdateHearts();

        if (loseLifeSound != null) loseLifeSound.Play();

        // layar merah sekilas sebagai tanda kena
        if (redFlash != null)
        {
            Color c = redFlash.color;
            c.a = 0.6f;
            redFlash.color = c;
        }

        if (currentLives <= 0)
        {
            Respawn(); // semua nyawa habis
        }
        else
        {
            currentOxygen = maxOxygen; // masih punya nyawa: napas diisi penuh, lanjut di tempat
            if (warningSound != null) warningSound.Stop();
        }
    }

    // BARU: perbarui tampilan hati sesuai jumlah nyawa
    void UpdateHearts()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            Image img = heartImages[i];
            if (img == null) continue;

            // hati di luar jumlah maxLives disembunyikan
            img.gameObject.SetActive(i < maxLives);

            bool alive = i < currentLives;
            img.color = alive ? Color.white : lostHeartColor;

            if (emptyHeartSprite != null)
                img.sprite = alive ? fullHeartSprites[i] : emptyHeartSprite;
        }
    }

    // Mengubah lama napas (dipakai saat ekosistem naik level)
    public void SetMaxOxygen(float value, bool refill)
    {
        maxOxygen = Mathf.Max(1f, value);
        if (oxygenSlider != null) oxygenSlider.maxValue = maxOxygen;
        currentOxygen = refill ? maxOxygen : Mathf.Min(currentOxygen, maxOxygen);
    }

    void Respawn()
    {
        Vector3 pos = respawnPoint != null ? respawnPoint.position : startPosition;
        Quaternion rot = respawnPoint != null ? respawnPoint.rotation : startRotation;

        if (cc != null) cc.enabled = false;
        transform.SetPositionAndRotation(pos, rot);
        if (cc != null) cc.enabled = true;

        currentOxygen = maxOxygen;

        // BARU: nyawa dikembalikan penuh setelah respawn
        currentLives = maxLives;
        UpdateHearts();

        if (redFlash != null) redFlash.color = new Color(1f, 0f, 0f, 0f);
        if (warningText != null) warningText.gameObject.SetActive(false);
        if (warningSound != null) warningSound.Stop();
    }
}