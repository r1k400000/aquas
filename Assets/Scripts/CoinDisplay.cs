using TMPro;
using UnityEngine;

public class CoinDisplay : MonoBehaviour
{
    public Inventory inventory;//hubungkan dengan script Inventory

    //teks jumlah koin
    [Tooltip("Teks yang menampilkan jumlah koin")]
    public TMP_Text coinText;

    //menghubungkan tampilan koin ke inventory saat panel aktif
    void OnEnable()
    {
        if (inventory != null) inventory.OnChanged += Refresh;
    }

    //menonaktifkan tampilan koin ke inventory saat panel tidak aktif
    void OnDisable()
    {
        if (inventory != null) inventory.OnChanged -= Refresh;
    }

    void Start()
    {
        Refresh();//dipanggil pertama game supaya koinnya awal bisa tampil dilyr
    }

    //fungsi buat perbarui teks koin
    void Refresh()
    {
        if (inventory == null || coinText == null) return;
        coinText.text = inventory.coins.ToString();//buat ubah angka koin jadi teks
    }
}