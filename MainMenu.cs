
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "Game";

    public GameObject settingsPanel;
    public GameObject modeSelectionPanel;

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void SelectGameMode()
    {
        if (modeSelectionPanel != null)
            modeSelectionPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
