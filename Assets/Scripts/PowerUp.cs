using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField] float speedMultiplier = 1.5f; 
    [SerializeField] float duration = 5f;

    private const string PLAYER_TAG = "Player";
    private const float DESTROY_DELAY_OFFSET = 1f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsPlayerCollision(other)) return;
        
        ProcessPowerUpCollection(other);
    }

    private bool IsPlayerCollision(Collider2D collider)
    {
        return collider.CompareTag(PLAYER_TAG);
    }

    private void ProcessPowerUpCollection(Collider2D playerCollider)
    {
        ApplyBoostToPlayer(playerCollider);
        DisableVisuals();
        ScheduleDestruction();
    }

    private void ApplyBoostToPlayer(Collider2D playerCollider)
    {
        PlayerController controller = ExtractPlayerController(playerCollider);
        
        if (controller == null) return;
        
        controller.ApplySpeedBoost(speedMultiplier, duration);
    }

    private PlayerController ExtractPlayerController(Collider2D collider)
    {
        return collider.GetComponent<PlayerController>();
    }

    private void DisableVisuals()
    {
        HideSpriteRenderer();
        DisableTriggerCollider();
    }

    private void HideSpriteRenderer()
    {
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.enabled = false;
        }
    }

    private void DisableTriggerCollider()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }
    }

    private void ScheduleDestruction()
    {
        float destroyTime = duration + DESTROY_DELAY_OFFSET;
        Destroy(gameObject, destroyTime);
    }
}
