using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Tooltip("Total slot inventaris")]
    public int maxSlots = 5;//kapasitas max kantong

    [Tooltip("Jumlah koin yang dimiliki player")]
    public int coins = 0;//koin awal player

    [Serializable]
    public class Entry //data buat sampah
    {
        public string name;//namanya
        public int size;//ukuran slotnya
        public int value;//nilai tukarnya
        public Sprite icon;//gambarnya
    }

    // daftar sampah yang sedang dibawa 
    public List<Entry> items = new List<Entry>();

    // dipanggil setiap kali isi inventaris atau koin berubah
    public event Action OnChanged;

    //hitung slot yg sdh terpakai
    public int UsedSlots
    {
        get
        {
            int total = 0;
            foreach (var e in items) total += e.size;//cek satu2 semua sampah(e),kdn dijumlahkan 
            return total;
        }
    }

    //hitung sisa slot
    public int FreeSlots { get { return maxSlots - UsedSlots; } }

    // total koin yang akan didapat kalau semua sampah yang dibawa dijual
    public int TotalValue
    {
        get
        {
            int total = 0;
            foreach (var e in items) total += e.value; 
            return total;
        }
    }

    //cek apakah msh muat
    public bool CanAdd(int size)
    {
        return UsedSlots + size <= maxSlots;
    }

    public bool TryAdd(TrashItem item)
    {
        if (!CanAdd(item.slotSize)) return false;//kl kantong ngga muat

        items.Add(new Entry //kl muat maka datanya akan disalin
        {
            name = item.itemName,
            size = item.slotSize,
            value = item.value,
            icon = item.icon
        });
        if (OnChanged != null) OnChanged();//cek kl ada ui nyantol update
        return true;
    }

    
    public int SellAll()
    {
        int earned = TotalValue;//ini total semua koin kl dijual
        coins += earned;//koin sekarang + total koin saat dijual
        items.Clear();//bersihkan item
        if (OnChanged != null) OnChanged();//cek kl ada ui nyantol update
        return earned;
    }

    public void Clear()
    {
        items.Clear();//inventaris dikosongkan
        if (OnChanged != null) OnChanged();//cek kl ada ui nyantol update
    }
}