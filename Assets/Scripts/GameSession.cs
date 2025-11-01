using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    [SerializeField] int startingLives = 3;
    public int playerLives;

    private int _lastPlayedLevel = 1;
    
    private const string GAME_OVER_SCENE = "GameOver";
    private const string MAIN_MENU_SCENE = "MainMenu";

    void Awake()
    {
        EnforceSingletonPattern();
    }

    private void EnforceSingletonPattern()
    {
        int existingInstances = CountExistingInstances();
        
        if (ShouldDestroyDuplicate(existingInstances))
        {
            Destroy(gameObject);
        }
        else
        {
            InitializeAsPersistent();
        }
    }

    private int CountExistingInstances()
    {
        return FindObjectsByType<GameSession>(FindObjectsSortMode.None).Length;
    }

    private bool ShouldDestroyDuplicate(int instanceCount)
    {
        return instanceCount > 1;
    }

    private void InitializeAsPersistent()
    {
        DontDestroyOnLoad(gameObject);
        ResetPlayerLives();
    }

    private void ResetPlayerLives()
    {
        playerLives = startingLives;
    }

    public void ProcessPlayerDeath()
    {
        DecrementLives();
        SaveCurrentLevel();
        
        if (HasNoLivesRemaining())
        {
            LoadGameOverScene();
        }
        else
        {
            RetryCurrentLevel();
        }
    }

    private void DecrementLives()
    {
        playerLives--;
    }

    private void SaveCurrentLevel()
    {
        _lastPlayedLevel = GetCurrentSceneIndex();
    }

    private int GetCurrentSceneIndex()
    {
        return SceneManager.GetActiveScene().buildIndex;
    }

    private bool HasNoLivesRemaining()
    {
        return playerLives <= 0;
    }

    private void LoadGameOverScene()
    {
        SceneManager.LoadScene(GAME_OVER_SCENE);
    }

    private void RetryCurrentLevel()
    {
        SceneManager.LoadScene(_lastPlayedLevel);
    }

    public void RestartFromLastLevel()
    {
        RestoreLivesToFull();
        LoadLastLevel();
    }

    private void RestoreLivesToFull()
    {
        playerLives = startingLives;
    }

    private void LoadLastLevel()
    {
        SceneManager.LoadScene(_lastPlayedLevel);
    }

    public void ReturnToMainMenu()
    {
        DestroySessionInstance();
        LoadMainMenu();
    }

    private void DestroySessionInstance()
    {
        Destroy(gameObject);
    }

    private void LoadMainMenu()
    {
        SceneManager.LoadScene(MAIN_MENU_SCENE);
    }
}
