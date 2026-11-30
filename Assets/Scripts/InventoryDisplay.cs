using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryDisplay : MonoBehaviour
{
    public Inventory inventory;//menghubungkan ke script inventory

    [Tooltip("Teks yang menampilkan 'Slot: 2/5'")]
    public TMP_Text slotText;

    [Tooltip("Isi dengan 5 Image kotak slot, urut dari kiri ke kanan")]
    public Image[] slotImages;

    public Color emptyColor = new Color(1f, 1f, 1f, 0.25f);//kotak awal saat blm ambil

    [Tooltip("Warna kotak kalau sampahnya tidak punya gambar (icon)")]
    public Color filledColor = new Color(0.3f, 0.9f, 0.4f, 1f);

    [Tooltip("Sampah 2-3 slot: tampilkan gambar di semua slot yang dipakai (kalau mati, hanya di slot pertama)")]
    public bool showIconInAllSlots = true;

    Sprite[] defaultSprites;//cdngn tempat buat kotak kosong

    void Awake()
    {
        defaultSprites = new Sprite[slotImages.Length];//bikin ruang sesuai jumlah kotak
        for (int i = 0; i < slotImages.Length; i++)
            if (slotImages[i] != null) defaultSprites[i] = slotImages[i].sprite;//cek ada kotak ngga,kl ada gambar disimpan di default
    }

    //hubungkan ke inventory saat ui aktif kl ada perubahan refresh dipanggil otomatis
    void OnEnable()
    {
        if (inventory != null) inventory.OnChanged += Refresh;
    }

    //diputus sambungan ke inventory kl ui ngga aktif spy refresh tdk dipangging
    void OnDisable()
    {
        if (inventory != null) inventory.OnChanged -= Refresh;
    }

    void Start()
    {
        Refresh();//rapihin kotak diawal
    }

    void Refresh()
    {
        if (inventory == null) return;//kl ngga ada inventory

        int slot = 0;//mulai cek kiri

        foreach (var entry in inventory.items)//ambil sampah satu2 di kntng
        {
            for (int k = 0; k < entry.size && slot < slotImages.Length; k++, slot++)//diulangi sebanyak ukuran sampah
            {
                //cek mau kasih gmbr gk
                //kl iy mk hrs punya gambar and kotak pertama or show aktif
                bool useIcon = entry.icon != null && (k == 0 || showIconInAllSlots);
                //kl useicon y mk diambil gambar dr entry.icon kl x kirim ksng
                ApplyFilled(slot, useIcon ? entry.icon : null);
            }
        }

        // sisanya kosong
        for (; slot < slotImages.Length; slot++)//lnjt dr kotak terakhir
            ApplyEmpty(slot);//panggil applyempty

        if (slotText != null)//kl teks sdh di pasang
            slotText.text = "Slot: " + inventory.UsedSlots + "/" + inventory.maxSlots;//ubah tulisan :Slot: 2/5
    }

    void ApplyFilled(int index, Sprite icon)
    {
        Image img = slotImages[index];//ambil kotak diurutan ke-'indeks'
        if (img == null) return;//kl ngga ada kotak , brhnt

        if (icon != null)//kl dikirim gmbr
        {
            img.sprite = icon;//ganti gmbr kotak ke gmbr sampah
            img.color = Color.white;//ksh warna putih
            img.preserveAspect = true;//ini kunci bentuk gambar spy ngga gepeng
        }
        else
        {
            img.sprite = defaultSprites[index];//pk kotak yg asli
            img.color = filledColor;//wrnany jd hijau tandanya udh terisi
            img.preserveAspect = false;//lps kunci spykotak penuh lg
        }
    }

    void ApplyEmpty(int index)
    {
        Image img = slotImages[index];//ambil kotak di urutan ke-'index'
        if (img == null) return;//kl g ada ktk berhenti

        img.sprite = defaultSprites[index];//balikin gmbr kotak asli
        img.color = emptyColor;//jd putih transparan
        img.preserveAspect = false;//lps kunci spy kotaknya normal
    }
}