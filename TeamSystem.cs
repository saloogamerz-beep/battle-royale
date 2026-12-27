
using UnityEngine;
using System.Collections.Generic;

public class TeamSystem : MonoBehaviour
{
    public int maxTeamSize = 4;

    public List<GameObject> teamMembers =
        new List<GameObject>();

    public bool AddPlayer(GameObject player)
    {
        if (teamMembers.Count >= maxTeamSize)
        {
            Debug.Log("Team is Full!");
            return false;
        }

        if (teamMembers.Contains(player))
            return false;

        teamMembers.Add(player);

        Debug.Log("Player Joined Team!");

        return true;
    }

    public void RemovePlayer(GameObject player)
    {
        if (teamMembers.Remove(player))
        {
            Debug.Log("Player Left Team!");
        }
    }

    public void ShowTeam()
    {
        Debug.Log("Team Members: " + teamMembers.Count);
    }
}
