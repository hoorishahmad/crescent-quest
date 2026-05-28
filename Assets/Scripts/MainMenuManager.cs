using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject howToPanel;   // assign in Inspector

    public void PlayGame()
    {
        SceneManager.LoadScene("Crescent Isle");
    }

    public void OpenHowTo()
    {
        howToPanel.SetActive(true);
    }

    public void CloseHowTo()
    {
        howToPanel.SetActive(false);
    }
}
