using UnityEngine;
using UnityEngine.Serialization;

public class Collectible : MonoBehaviour
{
    [FormerlySerializedAs("points")]
    [SerializeField] private int _rewardValue = 10;

    [FormerlySerializedAs("scoreManager")]
    [SerializeField] private ScoreManager _scoreRef;

    private const string PLAYER_TAG = "Player";

    private void Start()
    {
        EnsureScoreManager();
    }

    private void EnsureScoreManager()
    {
        if (_scoreRef != null) return;

        _scoreRef = FindExistingScoreManager();
    }

    private ScoreManager FindExistingScoreManager()
    {
        return Object.FindFirstObjectByType<ScoreManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsPlayerCollision(other)) return;

        ProcessCollection();
    }

    private bool IsPlayerCollision(Collider2D collider)
    {
        return collider.CompareTag(PLAYER_TAG);
    }

    private void ProcessCollection()
    {
        GrantReward();
        DestroyCollectible();
    }

    private void GrantReward()
    {
        if (_scoreRef == null) return;
        
        _scoreRef.AddScore(_rewardValue);
    }

    private void DestroyCollectible()
    {
        Destroy(gameObject);
    }
}
