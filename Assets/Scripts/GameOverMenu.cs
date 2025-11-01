using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    private GameSession _activeSession;
    private const string MAIN_MENU_SCENE = "MainMenu";

    void Start()
    {
        InitializeSessionReference();
    }

    private void InitializeSessionReference()
    {
        _activeSession = LocateGameSession();
    }

    private GameSession LocateGameSession()
    {
        return FindFirstObjectByType<GameSession>();
    }

    public void HandleRestartButton()
    {
        ExecuteRestartAction();
    }

    private void ExecuteRestartAction()
    {
        if (IsSessionValid())
        {
            _activeSession.RestartFromLastLevel();
        }
        else
        {
            LoadMainMenuAsFallback();
        }
    }

    public void HandleMenuButton()
    {
        ExecuteMenuAction();
    }

    private void ExecuteMenuAction()
    {
        if (IsSessionValid())
        {
            _activeSession.ReturnToMainMenu();
        }
        else
        {
            LoadMainMenuAsFallback();
        }
    }

    private bool IsSessionValid()
    {
        return _activeSession != null;
    }

    private void LoadMainMenuAsFallback()
    {
        SceneManager.LoadScene(MAIN_MENU_SCENE);
    }
}
