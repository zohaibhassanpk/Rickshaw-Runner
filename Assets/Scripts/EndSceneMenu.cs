using UnityEngine;
using UnityEngine.SceneManagement;

public class EndSceneMenu : MonoBehaviour
{
    public void PlayAgain()
    {
        SceneManager.LoadScene("GameLevel");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}