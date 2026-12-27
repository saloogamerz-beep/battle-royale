
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int totalPlayers = 100;
    public int alivePlayers;
    public bool matchStarted = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        alivePlayers = totalPlayers;
        Debug.Log("Battle Royale Ready!");
    }

    public void StartMatch()
    {
        matchStarted = true;
        Debug.Log("Match Started!");
    }

    public void PlayerEliminated()
    {
        alivePlayers--;

        Debug.Log("Players Alive: " + alivePlayers);

        if (alivePlayers <= 1)
        {
            EndMatch();
        }
    }

    public void EndMatch()
    {
        matchStarted = false;
        Debug.Log("Winner Winner Chicken Dinner!");
    }

    public void RestartMatch()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
