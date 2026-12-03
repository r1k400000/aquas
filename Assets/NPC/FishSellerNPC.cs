
using UnityEngine;
using TMPro;

public class FishSellerNPC : MonoBehaviour
{
    [Header("Pengaturan Toko")]
    public GameObject shopPanel;

    [Header("Petunjuk Interaksi")]
    public TMP_Text interactionPrompt;

    [Header("Tombol Interaksi")]
    public KeyCode interactKey = KeyCode.E;

    private bool playerNearby = false;

    void Start()
    {
        // Menyembunyikan toko saat permainan dimulai
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }

        // Menyembunyikan petunjuk interaksi
        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(interactKey))
        {
            OpenShop();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (interactionPrompt != null)
            {
                interactionPrompt.gameObject.SetActive(true);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (interactionPrompt != null)
            {
                interactionPrompt.gameObject.SetActive(false);
            }

            CloseShop();
        }
    }

    public void OpenShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(false);
        }
    }

    public void CloseShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }
}
