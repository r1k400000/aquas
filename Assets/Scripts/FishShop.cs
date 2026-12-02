using UnityEngine;
using UnityEngine.InputSystem;

// Tempelkan ke objek Toko Ikan di dunia game (harus punya Collider dengan Is Trigger dicentang).
// Tekan E di dekat toko untuk membuka panel. Tombol Tutup di panel memanggil FishShop.Close.
public class FishShop : MonoBehaviour
{
    public string shopName = "Toko Ikan";

    [Tooltip("Panel toko di Canvas (matikan centang aktifnya di awal)")]
    public GameObject shopPanel;

    // Dipakai script lain untuk tahu apakah ada toko yang sedang terbuka
    public static bool IsAnyOpen;

    bool isOpen;
    CursorLockMode previousLock;
    bool previousVisible;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic()
    {
        IsAnyOpen = false;
    }

    void Start()
    {
        Time.timeScale = 1f;
        if (shopPanel != null) shopPanel.SetActive(false);
    }

    void Update()
    {
        // Tombol Esc juga menutup toko
        if (isOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close();
    }

    public void Open()
    {
        if (shopPanel == null || isOpen) return;

        previousLock = Cursor.lockState;
        previousVisible = Cursor.visible;

        shopPanel.SetActive(true);
        isOpen = true;
        IsAnyOpen = true;

        Time.timeScale = 0f; // game berhenti sementara selama toko terbuka
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Close()
    {
        if (!isOpen) return;

        if (shopPanel != null) shopPanel.SetActive(false);
        isOpen = false;
        IsAnyOpen = false;

        Time.timeScale = 1f;
        Cursor.lockState = previousLock;
        Cursor.visible = previousVisible;
    }

    void OnDisable()
    {
        // Jaga-jaga supaya game tidak terjebak membeku
        if (isOpen)
        {
            isOpen = false;
            IsAnyOpen = false;
            Time.timeScale = 1f;
        }
    }
}