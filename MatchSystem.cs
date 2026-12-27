
using UnityEngine;
using System.Collections.Generic;

public class MatchSystem : MonoBehaviour
{
    public int maxPlayers = 100;
    public int minimumPlayers = 2;

    private List<GameObject> players =
        new List<GameObject>();

    public bool matchRunning = false;

    public void JoinMatch(GameObject player)
    {
        if (matchRunning)
            return;

        if (players.Count >= maxPlayers)
            return;

        if (!players.Contains(player))
        {
            players.Add(player);
            Debug.Log("Player Joined: " + players.Count);
        }
    }

    public void StartMatch()
    {
        if (players.Count < minimumPlayers)
        {
            Debug.Log("Not Enough Players!");
            return;
        }

        matchRunning = true;
        Debug.Log("Battle Royale Match Started!");
    }

    public void EliminatePlayer(GameObject player)
    {
        if (players.Remove(player))
        {
            Debug.Log("Players Remaining: " + players.Count);
        }

        if (players.Count <= 1)
        {
            EndMatch();
        }
    }

    void EndMatch()
    {
        matchRunning = false;
        Debug.Log("MATCH FINISHED!");
    }
}
