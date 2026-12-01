using UnityEngine;
using Unity.Netcode;

public class PlayerSpawnManager : MonoBehaviour
{
    public static PlayerSpawnManager Instance;

    public Transform[] spawnPoints = new Transform[4];

    void Awake()
    {
        Instance = this;
    }

    public Transform GetSpawnPoint(ulong clientId)
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("No spawn points assigned!");
            return null;
        }

        int spawnIndex = (int)(clientId % (ulong)spawnPoints.Length);

        if (spawnPoints[spawnIndex] == null)
        {
            Debug.LogError("Spawn point is missing!");
            return null;
        }

        return spawnPoints[spawnIndex];
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}