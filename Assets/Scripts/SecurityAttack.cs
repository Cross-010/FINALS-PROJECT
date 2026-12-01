using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

public class SecurityAttack : NetworkBehaviour
{
    private Dictionary<ulong, float> lastCaughtTime = new Dictionary<ulong, float>();

    public float respawnCooldown = 1f;

    void OnCollisionEnter(Collision collision)
    {
        TryCatchPlayer(collision.collider);
    }

    void OnTriggerEnter(Collider other)
    {
        TryCatchPlayer(other);
    }

    void TryCatchPlayer(Collider other)
    {
        if (!IsServer)
            return;

        PlayerRespawn playerRespawn = other.GetComponentInParent<PlayerRespawn>();

        if (playerRespawn == null)
            return;

        ulong clientId = playerRespawn.OwnerClientId;

        if (lastCaughtTime.ContainsKey(clientId))
        {
            if (Time.time - lastCaughtTime[clientId] < respawnCooldown)
                return;
        }

        lastCaughtTime[clientId] = Time.time;

        Debug.Log("Security caught Player " + clientId);

        playerRespawn.RespawnFromServer();
    }
}