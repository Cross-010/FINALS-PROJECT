using UnityEngine;
using Unity.Netcode;

public class PlayerRespawn : NetworkBehaviour
{
    private PlayerSpawn playerSpawn;

    void Awake()
    {
        playerSpawn = GetComponent<PlayerSpawn>();
    }

    public void RequestRespawn()
    {
        if (IsOwner)
        {
            RequestRespawnServerRpc();
        }
    }

    [ServerRpc]
    void RequestRespawnServerRpc(ServerRpcParams rpcParams = default)
    {
        if (rpcParams.Receive.SenderClientId != OwnerClientId)
            return;

        RespawnFromServer();
    }

    public void RespawnFromServer()
    {
        if (!IsServer)
            return;

        if (playerSpawn == null)
            playerSpawn = GetComponent<PlayerSpawn>();

        if (playerSpawn != null)
        {
            playerSpawn.SpawnAtAssignedPoint();
        }
        else
        {
            Debug.LogError("PlayerSpawn component not found!");
        }
    }
}