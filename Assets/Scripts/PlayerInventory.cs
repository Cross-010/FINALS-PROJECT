using UnityEngine;
using Unity.Netcode;

public class PlayerInventory : NetworkBehaviour
{
    public const int InventoryCapacity = 5;

    private readonly NetworkList<int> inventoryItems = new NetworkList<int>();

    public NetworkList<int> Items => inventoryItems;

    public int ItemCount => inventoryItems.Count;

    public bool HasSpace()
    {
        return ItemCount < InventoryCapacity;
    }

    public void AddItemServer(int itemID)
    {
        if (!IsServer || !HasSpace())
            return;

        inventoryItems.Add(itemID);
    }

    public void ClearInventoryServer()
    {
        if (!IsServer)
            return;

        inventoryItems.Clear();
    }
}
