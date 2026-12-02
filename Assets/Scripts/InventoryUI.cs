using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class InventoryUI : MonoBehaviour
{
    [Header("Inventory Slots")]
    public Image[] itemIcons = new Image[5];

    [Header("Item Sprites")]
    public Sprite[] itemSprites = new Sprite[5];

    private PlayerInventory localInventory;

    void Update()
    {
        if (localInventory != null)
            return;

        PlayerInventory[] inventories = FindObjectsByType<PlayerInventory>();

        foreach (PlayerInventory inventory in inventories)
        {
            if (inventory.IsOwner && inventory.IsSpawned)
            {
                localInventory = inventory;
                localInventory.Items.OnListChanged += OnInventoryChanged;

                UpdateInventoryUI();
                break;
            }
        }
    }

    void OnDestroy()
    {
        if (localInventory != null)
        {
            localInventory.Items.OnListChanged -= OnInventoryChanged;
        }
    }

    void OnInventoryChanged(NetworkListEvent<int> changeEvent)
    {
        UpdateInventoryUI();
    }

    void UpdateInventoryUI()
    {
        for (int i = 0; i < itemIcons.Length; i++)
        {
            if (itemIcons[i] == null)
                continue;

            if (i < localInventory.ItemCount)
            {
                int itemID = localInventory.Items[i];

                if (itemID >= 0 && itemID < itemSprites.Length)
                {
                    itemIcons[i].sprite = itemSprites[itemID];
                    itemIcons[i].enabled = itemSprites[itemID] != null;
                }
            }
            else
            {
                itemIcons[i].enabled = false;
            }
        }
    }
}