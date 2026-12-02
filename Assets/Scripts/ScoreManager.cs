using UnityEngine;
using Unity.Netcode;
using TMPro;

public class ScoreManager : NetworkBehaviour
{
    public int requiredQuota = 5;
    public TMP_Text quotaText;

    private NetworkVariable<int> score = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private bool gameClearStarted = false;

    public override void OnNetworkSpawn()
    {
        score.OnValueChanged += OnScoreChanged;
        UpdateQuotaUI();
    }

    public override void OnNetworkDespawn()
    {
        score.OnValueChanged -= OnScoreChanged;
    }

    private void OnScoreChanged(int oldValue, int newValue)
    {
        UpdateQuotaUI();
    }

    public void AddScore()
    {
        if (!IsServer) return;

        score.Value++;

        UpdateQuotaUI();

        if (score.Value >= requiredQuota && !gameClearStarted)
        {
            gameClearStarted = true;

            NetworkManager.Singleton.SceneManager.LoadScene("Game Clear", UnityEngine.SceneManagement.LoadSceneMode.Single);
        }
    }

    public int GetScore()
    {
        return score.Value;
    }

    public bool QuotaReached()
    {
        return score.Value >= requiredQuota;
    }

    public void UpdateQuotaUI()
    {
        if (quotaText != null)
        {
            quotaText.text = score.Value + " / " + requiredQuota;
        }
    }
}
