using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TrashPickup : MonoBehaviour
{
    [Header("Referensi")]
    public Inventory inventory;
    public TMP_Text promptText;

    [Header("Pengaturan")]
    [Tooltip("Jarak maksimal player bisa berinteraksi")]
    public float pickupRadius = 2f;

    [Tooltip("Titik tengah deteksi, digeser ke atas dari kaki player")]
    public Vector3 centerOffset = new Vector3(0f, 1f, 0f);

    [Tooltip("Lama pesan hasil (misalnya 'Terjual!') tampil, dalam detik")]
    public float messageDuration = 2f;

    TrashItem currentTrash;//simpan sampah terdekat
    TrashBank currentBank;//simpan bank sampah terdekat
    FishShop currentShop;//simpan toko ikan terdekat (BARU)
    string message = "";//simpan teks sementara 
    float messageTimer;//htng mundur pesan smntr akn hlng

    void Awake()
    {
        if (inventory == null) inventory = GetComponent<Inventory>();//kl inventory blm di+ mk akn cr sendiri inventory
    }

    void Update()
    {
        //BARU: kl panel toko lg kebuka, semua interaksi dihentikan dan teks petunjuk dikosongkan
        if (FishShop.IsAnyOpen)
        {
            if (promptText != null) promptText.text = "";
            return;
        }

        FindNearest();//cr smph, bank smph, or toko ikan plng dkt
        //kl ada psn smntr  dikurangi wktny pln2
        if (messageTimer > 0f) messageTimer -= Time.deltaTime;
        UpdatePrompt();//pembaruan petunjuk
        //cek apkh keyboard kedetek and apkh tombol e ditekan
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (currentShop != null) currentShop.Open();//BARU: kl lg dkt toko ikan mk buka panel toko
            else if (currentBank != null) Sell();//kl lg dkt bank smph mk jual semua
            else if (currentTrash != null) TryPickup(currentTrash);//kl lg dkt sampah mk ambil
        }
    }

    //cari sampah, bank, atau toko yang paling dekat
    void FindNearest()
    {
        //reset target sblmnya
        currentTrash = null;
        currentBank = null;
        currentShop = null;//BARU

        Vector3 center = transform.position + centerOffset;//menentukan titik tengah bola radar
        Collider[] hits = Physics.OverlapSphere(center, pickupRadius, Physics.AllLayers, QueryTriggerInteraction.Collide);//daftar benda sekitar player

        float best = float.MaxValue;//jrk terdekat smntr
        foreach (var hit in hits)//cek benda yg trtngkp radar
        {
            //hitung jarak dr dada player ke tepi terdekat benda 
            float d = (hit.bounds.ClosestPoint(center) - center).sqrMagnitude;
            if (d >= best) continue;//kl bnda lebih jauh dr jrk terdekat smntara mk dilewati

            //BARU: cek apkh benda punya script fishshop (toko ikan)
            FishShop shop = hit.GetComponentInParent<FishShop>();
            if (shop != null)
            {
                best = d;//smpn sbg rekor jrk terdekat baru
                currentShop = shop;//target skrng toko ikan
                currentBank = null;//kosongkan target bank
                currentTrash = null;//kosongkan target sampah
                continue;
            }

            //cek apkh benda punya script trashbank
            TrashBank bank = hit.GetComponentInParent<TrashBank>();
            if (bank != null)
            {
                best = d;//smpn sbg rekor jrk terdekat baru
                currentBank = bank;//target skrng bank sampah
                currentTrash = null;//kosongkan target sampah
                currentShop = null;//kosongkan target toko
                continue;
            }

            //kl bkn bank, apkh benda ini punya trashitem and masih aktif
            TrashItem t = hit.GetComponentInParent<TrashItem>();
            if (t != null && t.gameObject.activeInHierarchy)
            {
                best = d;//smpn sbg rekor jrk terdekat baru
                currentTrash = t;//target skrng sampah ini
                currentBank = null;//ksngkn target bank
                currentShop = null;//kosongkan target toko
            }
        }
    }

    void UpdatePrompt()
    {
        if (promptText == null) return;//kl ngga ada teks ui brhnt

        //kl ada pesan hasil ditampilkan dulu
        if (messageTimer > 0f)
        {
            promptText.text = message;
            return;
        }

        //BARU: kl lg dkt toko ikan
        if (currentShop != null)
        {
            promptText.text = "Tekan E untuk buka " + currentShop.shopName;
        }
        //kl lg dkt bank sampah
        else if (currentBank != null)
        {
            if (inventory.items.Count == 0)//kl gk ada sampah
                promptText.text = currentBank.bankName + ": belum ada sampah untuk dijual";
            else// kl ada tampil tekan e dan tampil jumlah koin kl sampah dijual
                promptText.text = "Tekan E untuk jual sampah di " + currentBank.bankName + " (+" + inventory.TotalValue + " koin)";
        }
        //kl lg deket sampah
        else if (currentTrash != null)
        {
            //gbngn teks info sampah
            string info = currentTrash.itemName + " (" + currentTrash.slotSize + " slot, " + currentTrash.value + " koin)";
            //cek ke inventory apkh slot msh muat
            if (inventory.CanAdd(currentTrash.slotSize))
                promptText.text = "Tekan E untuk ambil " + info;
            else
                promptText.text = "Slot tidak cukup! " + currentTrash.itemName + " butuh " + currentTrash.slotSize + " slot";
        }
        //kl ngga dkt apa2 kosong
        else
        {
            promptText.text = "";
        }
    }

    //fungsi ambil sampah
    void TryPickup(TrashItem item)
    {
        if (inventory.TryAdd(item))//cb masuk inventory, kl berhasil muat
        {
            item.gameObject.SetActive(false);//objek sampah dihilangkan di game
        }
    }

    //fungsi jual semua sampah
    void Sell()
    {
        if (inventory.items.Count == 0)//kl kantong ksng
        {
            ShowMessage("Tidak ada sampah untuk dijual");
            return;
        }

        int earned = inventory.SellAll();//jual semua di inventory
        ShowMessage("Terjual! +" + earned + " koin");//tampil pesan sukses
    }

    //fungsi pembantu buat tampilin pesan sementara
    void ShowMessage(string text)
    {
        message = text;//teks pesan
        messageTimer = messageDuration;//set hitung mundur
    }

    // menampilkan lingkaran jangkauan di Scene View saat Player dipilih
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + centerOffset, pickupRadius);
    }
}