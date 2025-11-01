using UnityEngine;
using UnityEngine.SceneManagement; 

public class FinishLine : MonoBehaviour
{
    [SerializeField] float loadDelay = 1f; 
    [SerializeField] ParticleSystem finishEffect;
    [SerializeField] AudioClip finishSFX;

    private const string PLAYER_TAG = "Player";

    // Make sure the Finish Line object has a 2D Collider with "Is Trigger" checked
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsPlayerTrigger(other)) return;
        
        ProcessLevelCompletion();
    }

    private bool IsPlayerTrigger(Collider2D collider)
    {
        return collider.CompareTag(PLAYER_TAG);
    }

    private void ProcessLevelCompletion()
    {
        PlayFinishEffects();
        DisablePlayerInput();
        ScheduleNextLevel();
    }

    private void PlayFinishEffects()
    {
        PlayFinishParticles();
        PlayFinishSound();
    }

    private void PlayFinishParticles()
    {
        if (finishEffect == null) return;
        
        finishEffect.Play();
    }

    private void PlayFinishSound()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        
        if (!CanPlaySound(audioSource)) return;
        
        audioSource.PlayOneShot(finishSFX);
    }

    private bool CanPlaySound(AudioSource source)
    {
        return finishSFX != null && source != null;
    }

    private void DisablePlayerInput()
    {
        PlayerController controller = FindFirstObjectByType<PlayerController>();
        
        if (controller != null)
        {
            controller.DisableControls();
        }
    }

    private void ScheduleNextLevel()
    {
        Invoke(nameof(LoadNextLevel), loadDelay);
    }

    void LoadNextLevel()
    {
        int nextScene = CalculateNextSceneIndex();
        SceneManager.LoadScene(nextScene);
    }

    private int CalculateNextSceneIndex()
    {
        int currentScene = GetCurrentSceneIndex();
        int nextScene = currentScene + 1;
        
        return WrapSceneIndexIfNeeded(nextScene);
    }

    private int GetCurrentSceneIndex()
    {
        return SceneManager.GetActiveScene().buildIndex;
    }

    private int WrapSceneIndexIfNeeded(int sceneIndex)
    {
        int totalScenes = SceneManager.sceneCountInBuildSettings;
        
        if (sceneIndex >= totalScenes)
        {
            return 0;
        }
        
        return sceneIndex;
    }
}
