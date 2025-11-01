using UnityEngine;
using TMPro; 

public class HUDManager : MonoBehaviour
{
    [Header("Assign Text objects")]
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] TextMeshProUGUI speedText;

    private GameSession _sessionReference;
    private Rigidbody2D _playerPhysics;

    private const string LIVES_PREFIX = "Lives: ";
    private const string SPEED_PREFIX = "Speed: ";
    private const string SPEED_FORMAT = "F0";

    void Start()
    {
        InitializeReferences();
        UpdateLivesDisplay();
    }

    private void InitializeReferences()
    {
        _sessionReference = LocateGameSession();
        _playerPhysics = LocatePlayerRigidbody();
    }

    private GameSession LocateGameSession()
    {
        return FindFirstObjectByType<GameSession>();
    }

    private Rigidbody2D LocatePlayerRigidbody()
    {
        PlayerController controller = FindFirstObjectByType<PlayerController>();
        
        if (controller == null) return null;
        
        return controller.GetComponent<Rigidbody2D>();
    }

    private void UpdateLivesDisplay()
    {
        if (!IsSessionValid()) return;
        
        livesText.text = FormatLivesText(_sessionReference.playerLives);
    }

    private bool IsSessionValid()
    {
        return _sessionReference != null;
    }

    private string FormatLivesText(int lives)
    {
        return LIVES_PREFIX + lives;
    }

    void Update()
    {
        RefreshSpeedDisplay();
    }

    private void RefreshSpeedDisplay()
    {
        if (!IsPlayerPhysicsValid()) return;
        
        float currentSpeed = CalculatePlayerSpeed();
        speedText.text = FormatSpeedText(currentSpeed);
    }

    private bool IsPlayerPhysicsValid()
    {
        return _playerPhysics != null;
    }

    private float CalculatePlayerSpeed()
    {
        return _playerPhysics.linearVelocity.magnitude;
    }

    private string FormatSpeedText(float speed)
    {
        return SPEED_PREFIX + speed.ToString(SPEED_FORMAT);
    }
}
