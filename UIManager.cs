
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_Text healthText;
    public TMP_Text alivePlayersText;
    public TMP_Text ammoText;
    public GameObject gameOverPanel;
    public GameObject pausePanel;

    public void UpdateHealth(float health)
    {
        if (healthText != null)
            healthText.text = "HP: " + health;
    }

    public void UpdateAlivePlayers(int count)
    {
        if (alivePlayersText != null)
            alivePlayersText.text = "Alive: " + count;
    }

    public void UpdateAmmo(int ammo)
    {
        if (ammoText != null)
            ammoText.text = "Ammo: " + ammo;
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void TogglePause()
    {
        if (pausePanel != null)
        {
            bool isPaused = !pausePanel.activeSelf;
            pausePanel.SetActive(isPaused);
            Time.timeScale = isPaused ? 0f : 1f;
        }
    }
}
