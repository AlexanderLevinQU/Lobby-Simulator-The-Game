using UnityEngine;
using TMPro;

public class PlayerSlot : MonoBehaviour
{
    public TextMeshProUGUI playerName;
    public TextMeshProUGUI readyStatus;

    private bool isReady = false;

    public void SetPlayer(string name)
    {
        playerName.text = name;
        SetReady(false);
    }

    public void ToggleReady()
    {
        isReady = !isReady;
        readyStatus.text = isReady ? "Ready" : "Not Ready";
    }

    public void SetReady(bool ready)
    {
        isReady = ready;
        readyStatus.text = "";
    }
}