using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class PlayerSpawn : NetworkBehaviour
{
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            StartCoroutine(WaitForSpawnManager());
        }
    }

    IEnumerator WaitForSpawnManager()
    {
        // Wait until Main Level and its Spawn Manager are loaded.
        while (PlayerSpawnManager.Instance == null)
        {
            yield return null;
        }

        SpawnAtAssignedPoint();
    }

    public void SpawnAtAssignedPoint()
    {
        if (!IsServer)
            return;

        if (PlayerSpawnManager.Instance == null)
            return;

        Transform spawnPoint =
            PlayerSpawnManager.Instance.GetSpawnPoint(OwnerClientId);

        if (spawnPoint == null)
            return;

        ClientRpcParams clientRpcParams = new ClientRpcParams
        {
            Send = new ClientRpcSendParams
            {
                TargetClientIds = new ulong[] { OwnerClientId }
            }
        };

        ApplySpawnClientRpc(
            spawnPoint.position,
            spawnPoint.rotation,
            clientRpcParams
        );
    }

    [ClientRpc]
    void ApplySpawnClientRpc(
        Vector3 position,
        Quaternion rotation,
        ClientRpcParams clientRpcParams = default)
    {
        if (!IsOwner)
            return;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = position;
            rb.rotation = rotation;
        }
        else
        {
            transform.SetPositionAndRotation(position, rotation);
        }
    }
}
