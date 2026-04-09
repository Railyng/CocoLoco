using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public GameObject mechanicsPanel;

    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void ShowMechanics()
    {
        if (mechanicsPanel != null)
            mechanicsPanel.SetActive(true);
    }

    public void HideMechanics()
    {
        if (mechanicsPanel != null)
            mechanicsPanel.SetActive(false);
    }

    public void ExitGame()
    {
        Debug.Log("Salir del juego");
        Application.Quit();
    }
}