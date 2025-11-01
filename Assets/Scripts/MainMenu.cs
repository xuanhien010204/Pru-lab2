using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private const string FIRST_LEVEL_SCENE = "Level1";
    private const string EXIT_LOG_MESSAGE = "Game exited!";

    // Called by the "Start" button
    public void HandleStartButton()
    {
        LoadFirstLevel();
    }

    private void LoadFirstLevel()
    {
        SceneManager.LoadScene(FIRST_LEVEL_SCENE);
    }

    // Called by the "Quit" button
    public void HandleQuitButton()
    {
        LogExitMessage();
        ExitApplication();
    }

    private void LogExitMessage()
    {
        Debug.Log(EXIT_LOG_MESSAGE);
    }

    private void ExitApplication()
    {
        Application.Quit(); // Works only in a built game
    }
}
