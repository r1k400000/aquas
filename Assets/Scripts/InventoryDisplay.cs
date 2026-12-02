using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Tempelkan script ini ke objek "InventoryPanel" di Canvas.
// Jumlah kotak slot otomatis mengikuti kapasitas kantong (bertambah saat ekosistem naik level).
public class InventoryDisplay : MonoBehaviour
{
    public Inventory inventory;

    [Tooltip("Teks yang menampilkan 'Slot: 2/5'")]
    public TMP_Text slotText;

    [Tooltip("Kotak slot yang sudah ada (Slot1 sampai Slot5). Kotak tambahan dibuat otomatis dari Slot1.")]
    public Image[] slotImages;

    public Color emptyColor = new Color(1f, 1f, 1f, 0.25f);

    [Tooltip("Warna kotak kalau sampahnya tidak punya gambar (icon)")]
    public Color filledColor = new Color(0.3f, 0.9f, 0.4f, 1f);

    [Tooltip("Sampah 2-3 slot: tampilkan gambar di semua slot yang dipakai (kalau mati, hanya di slot pertama)")]
    public bool showIconInAllSlots = true;

    readonly List<Image> slots = new List<Image>();
    readonly List<Sprite> defaultSprites = new List<Sprite>();
    Image template;

    void Awake()
    {
        // Simpan kotak slot awal dan gambar bawaannya
        foreach (var img in slotImages)
        {
            if (img == null) continue;
            slots.Add(img);
            defaultSprites.Add(img.sprite);
        }
        if (slots.Count > 0) template = slots[0];
    }

    void OnEnable()
    {
        if (inventory != null) inventory.OnChanged += Refresh;
    }

    void OnDisable()
    {
        if (inventory != null) inventory.OnChanged -= Refresh;
    }

    void Start()
    {
        Refresh();
    }

    // Menambah atau mengurangi jumlah kotak slot sesuai kapasitas
    void EnsureSlotCount(int count)
    {
        if (template == null) return;

        while (slots.Count < count)
        {
            Image clone = Instantiate(template, template.transform.parent);
            clone.name = "Slot" + (slots.Count + 1);
            slots.Add(clone);
            defaultSprites.Add(defaultSprites[0]);
        }

        while (slots.Count > count && slots.Count > 1)
        {
            int last = slots.Count - 1;
            Destroy(slots[last].gameObject);
            slots.RemoveAt(last);
            defaultSprites.RemoveAt(last);
        }
    }

    void Refresh()
    {
        if (inventory == null) return;

        EnsureSlotCount(inventory.maxSlots);

        int slot = 0;

        // Isi slot sesuai urutan sampah yang diambil
        foreach (var entry in inventory.items)
        {
            for (int k = 0; k < entry.size && slot < slots.Count; k++, slot++)
            {
                bool useIcon = entry.icon != null && (k == 0 || showIconInAllSlots);
                ApplyFilled(slot, useIcon ? entry.icon : null);
            }
        }

        // Sisanya kosong
        for (; slot < slots.Count; slot++)
            ApplyEmpty(slot);

        if (slotText != null)
            slotText.text = "Slot: " + inventory.UsedSlots + "/" + inventory.maxSlots;
    }

    void ApplyFilled(int index, Sprite icon)
    {
        Image img = slots[index];
        if (img == null) return;

        if (icon != null)
        {
            img.sprite = icon;
            img.color = Color.white;
            img.preserveAspect = true;
        }
        else
        {
            img.sprite = defaultSprites[index];
            img.color = filledColor;
            img.preserveAspect = false;
        }
    }

    void ApplyEmpty(int index)
    {
        Image img = slots[index];
        if (img == null) return;

        img.sprite = defaultSprites[index];
        img.color = emptyColor;
        img.preserveAspect = false;
    }
}