using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class LobbyManager : MonoBehaviour
{
    public PlayerSlot playerSlotPrefab; // assign prefab here
    public Transform playerListContainer; // parent object for slots
    public int maxPlayers = 8;
    private List<PlayerSlot> playerSlots = new List<PlayerSlot>();
    private int playerCount = 0;
    public const float JOIN_INTERVAL = 2f;
    public const float READY_TOGGLE_INTERVAL = 2f; // seconds between toggles
    private bool autoJoinActive = true;
    private bool autoReadyToggleActive = true;
    string[] fakeNames = new string[]
    {
        "SniperGod",
        "AFKLegend",
        "Tryhard23",
        "CasualGamer",
        "LagMaster",
        "ProShooter",
        "NoScopeKing",
        "ChillDude"
    };

    List<string> avaliableNames = new List<string>();


    void Start()
    {
      
        avaliableNames = fakeNames.ToList(); // Initialize the avaliableNames list with the fakeNames array
        SpawnSlots();
        StartCoroutine(AutoJoinPlayers());
        StartCoroutine(RandomReadyToggle());
    }

    IEnumerator AutoJoinPlayers()
    {
        while (autoJoinActive)
        {
            string playerName = GetRandomPlayerName();
            AddPlayer(playerName);
            yield return new WaitForSeconds(JOIN_INTERVAL);
            // Remove the assigned name from the avaliableNames list to prevent duplicates
            removeAvaliablePlayerName(playerName);
            // Stop if lobby is full
            if (playerCount >= playerSlots.Count)
            {
                autoJoinActive = false;
            }
        }
    }

    IEnumerator RandomReadyToggle()
    {
        while (autoReadyToggleActive)
        {
            if (playerCount > 0)
            {
                // Pick a random player that has joined
                int index = Random.Range(0, playerCount);
                playerSlots[index].ToggleReady();
            }

            yield return new WaitForSeconds(READY_TOGGLE_INTERVAL);
        }
    }

    public void AddPlayer(string playerName)
    {
        if (playerCount >= playerSlots.Count)
            return;

        playerSlots[playerCount].SetPlayer(playerName);
        playerSlots[playerCount].ToggleReady(); // set ready status
        playerCount++;
    }


    string GetRandomPlayerName()
    {
        int index = Random.Range(0, avaliableNames.Count);
        string randomPlayerName = avaliableNames[index];
        return randomPlayerName;
    }

    void removeAvaliablePlayerName(string playerName)
    {
        // This method can be used to remove a name from the avaliableNames list after it's been assigned to a player
        avaliableNames.Remove(playerName);
    }

    void AddToAvaliablePlayerNames(string playerName)
    {
        // This method can be used to add a name back to the avaliableNames list if a player leaves the lobby
        if (!avaliableNames.Contains(playerName))
        {
            avaliableNames.Add(playerName);
        }
    }


    void SpawnSlots()
    {
        // Spawn empty slots at start
        for (int i = 0; i < maxPlayers; i++)
        {
            PlayerSlot slot = Instantiate(playerSlotPrefab, playerListContainer);
            slot.SetPlayer(""); // empty slot initially
            playerSlots.Add(slot);
        }
    }
}