using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{
    [SerializeField] ParticleSystem crashEffect;
    [SerializeField] AudioClip crashSFX;

    private bool _crashProcessed = false;
    private AudioSource _audioPlayer;
    
    private const string GROUND_TAG = "Ground";
    private const string OBSTACLE_TAG = "Obstacle";

    void Start()
    {
        InitializeAudioSource();
    }

    private void InitializeAudioSource()
    {
        _audioPlayer = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (ShouldProcessGroundTrigger(other))
        {
            InitiateCrash();
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (ShouldProcessObstacleCollision(other))
        {
            InitiateCrash();
        }
    }

    private bool ShouldProcessGroundTrigger(Collider2D collider)
    {
        return collider.CompareTag(GROUND_TAG) && !_crashProcessed;
    }

    private bool ShouldProcessObstacleCollision(Collision2D collision)
    {
        return collision.gameObject.CompareTag(OBSTACLE_TAG) && !_crashProcessed;
    }

    private void InitiateCrash()
    {
        if (_crashProcessed) return;

        _crashProcessed = true;

        DisablePlayerMovement();
        PlayCrashVisuals();
        PlayCrashAudio();
        NotifyGameSession();
    }

    private void DisablePlayerMovement()
    {
        PlayerController controller = FindFirstObjectByType<PlayerController>();
        if (controller != null)
        {
            controller.DisableControls();
        }
    }

    private void PlayCrashVisuals()
    {
        if (crashEffect == null) return;
        
        crashEffect.Play();
    }

    private void PlayCrashAudio()
    {
        if (!CanPlayCrashSound()) return;
        
        _audioPlayer.PlayOneShot(crashSFX);
    }

    private bool CanPlayCrashSound()
    {
        return crashSFX != null && _audioPlayer != null;
    }

    private void NotifyGameSession()
    {
        GameSession session = FindFirstObjectByType<GameSession>();
        if (session != null)
        {
            session.ProcessPlayerDeath();
        }
    }

    void ReloadScene()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}
