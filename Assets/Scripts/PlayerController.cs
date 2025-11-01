using UnityEngine;
using UnityEngine.InputSystem; 

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueAmount = 1f;
    [SerializeField] float boostSpeed = 30f;
    [SerializeField] float baseSpeed = 20f;

    [Header("Trick System")]
    [SerializeField] float rotationThreshold = 340f;
    [SerializeField] int pointsPerTrick = 100;

    private Rigidbody2D _rigidbody;
    private SurfaceEffector2D _surfaceController;
    private ScoreManager _pointsManager;
    
    private bool _controlsEnabled = true;
    private float _defaultBoostSpeed;
    private float _defaultBaseSpeed;
    private bool _boostEffectActive = false;
    private bool _isOnGround = true;        
    private float _accumulatedRotation = 0f;

    void Start()
    {
        InitializeComponents();
        CacheDefaultSpeeds();
    }

    private void InitializeComponents()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _pointsManager = FindFirstObjectByType<ScoreManager>();
        _surfaceController = FindFirstObjectByType<SurfaceEffector2D>();
    }

    private void CacheDefaultSpeeds()
    {
        if (_boostEffectActive) return;
        
        _defaultBoostSpeed = boostSpeed;
        _defaultBaseSpeed = baseSpeed;
    }

    void FixedUpdate()
    {
        if (!_controlsEnabled) return;
        
        ApplyPlayerRotation();
        AdjustPlayerSpeed();
        TrackAirRotation();
    }

    private void TrackAirRotation()
    {
        if (_isOnGround) return;
        
        float rotationDelta = Mathf.Abs(_rigidbody.angularVelocity) * Time.fixedDeltaTime;
        _accumulatedRotation += rotationDelta;
    }

    public void DisableControls()
    {
        _controlsEnabled = false;
    }

    private void AdjustPlayerSpeed()
    {
        float targetSpeed = IsBoostKeyPressed() ? boostSpeed : baseSpeed;
        _surfaceController.speed = targetSpeed;
    }

    private bool IsBoostKeyPressed()
    {
        return Keyboard.current.upArrowKey.isPressed;
    }

    private void ApplyPlayerRotation()
    {
        if (IsLeftKeyPressed())
        {
            RotateClockwise();
        }
        else if (IsRightKeyPressed())
        {
            RotateCounterClockwise();
        }
    }

    private bool IsLeftKeyPressed()
    {
        return Keyboard.current.leftArrowKey.isPressed;
    }

    private bool IsRightKeyPressed()
    {
        return Keyboard.current.rightArrowKey.isPressed;
    }

    private void RotateClockwise()
    {
        _rigidbody.AddTorque(torqueAmount);
    }

    private void RotateCounterClockwise()
    {
        _rigidbody.AddTorque(-torqueAmount);
    }

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        if (_boostEffectActive) return;

        StoreOriginalSpeeds();
        ApplyMultiplierToSpeeds(multiplier);
        _boostEffectActive = true;

        StartCoroutine(RemoveSpeedBoost(duration));
    }

    private void StoreOriginalSpeeds()
    {
        _defaultBoostSpeed = boostSpeed;
        _defaultBaseSpeed = baseSpeed;
    }

    private void ApplyMultiplierToSpeeds(float multiplier)
    {
        boostSpeed *= multiplier;
        baseSpeed *= multiplier;
    }

    System.Collections.IEnumerator RemoveSpeedBoost(float duration)
    {
        yield return new WaitForSeconds(duration);

        RestoreDefaultSpeeds();
        _boostEffectActive = false;
    }

    private void RestoreDefaultSpeeds()
    {
        boostSpeed = _defaultBoostSpeed;
        baseSpeed = _defaultBaseSpeed;
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (!IsGroundCollision(other)) return;
        
        SetGroundedState(false);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (!IsGroundCollision(other)) return;
        
        SetGroundedState(true);
        EvaluateTrickPerformance();
        ResetRotationCounter();
    }

    private bool IsGroundCollision(Collision2D collision)
    {
        return collision.gameObject.CompareTag("Ground");
    }

    private void SetGroundedState(bool grounded)
    {
        _isOnGround = grounded;
    }

    private void EvaluateTrickPerformance()
    {
        if (_accumulatedRotation < rotationThreshold) return;

        int completedRotations = CalculateCompletedRotations();
        int earnedPoints = CalculateTrickPoints(completedRotations);

        Debug.Log("TRICK SUCCESS! Points: " + earnedPoints);

        AwardTrickPoints(earnedPoints);
    }

    private int CalculateCompletedRotations()
    {
        return Mathf.FloorToInt(_accumulatedRotation / rotationThreshold);
    }

    private int CalculateTrickPoints(int rotations)
    {
        return pointsPerTrick * rotations;
    }

    private void AwardTrickPoints(int points)
    {
        if (_pointsManager == null) return;
        
        _pointsManager.AddScore(points);
    }

    private void ResetRotationCounter()
    {
        _accumulatedRotation = 0f;
    }
}