using UnityEngine;
using UnityEngine.U2D;

public class PathSpawner : MonoBehaviour
{
    [Header("1. Đối tượng cần gán")]
    [SerializeField] SpriteShapeController spriteShapeController;
    [SerializeField] GameObject snowflakePrefab;

    [Header("2. Tùy chỉnh Spawning")]
    [SerializeField] float startOffset = 50f;
    [SerializeField] float spawnInterval = 5f;
    [SerializeField] float verticalOffset = 1.5f;
    [Range(0, 1)]
    [SerializeField] float spawnProbability = 0.7f;

    [Header("3. Tùy chỉnh Độ chính xác")]
    [SerializeField] int stepsPerSegment = 30;

    void Start()
    {
        if (!ValidateRequiredComponents())
        {
            LogMissingComponentsError();
            return;
        }
        
        GenerateItemsAlongPath();
    }

    private bool ValidateRequiredComponents()
    {
        return spriteShapeController != null && snowflakePrefab != null;
    }

    private void LogMissingComponentsError()
    {
        Debug.LogError("Lỗi PathSpawner: Vui lòng gán 'Sprite Shape Controller' và 'Snowflake Prefab' trong Inspector.");
    }

    private void GenerateItemsAlongPath()
    {
        Spline pathSpline = spriteShapeController.spline;
        
        if (!HasSufficientPoints(pathSpline)) return;

        float traveledDistance = 0f;
        float nextSpawnMark = startOffset;

        for (int i = 0; i < pathSpline.GetPointCount() - 1; i++)
        {
            ProcessSplineSegment(pathSpline, i, ref traveledDistance, ref nextSpawnMark);
        }
    }

    private bool HasSufficientPoints(Spline spline)
    {
        return spline.GetPointCount() >= 2;
    }

    private void ProcessSplineSegment(Spline spline, int segmentIndex, ref float traveledDistance, ref float nextSpawnMark)
    {
        Vector2 startPoint = TransformSplinePoint(spline, segmentIndex);
        Vector2 endPoint = TransformSplinePoint(spline, segmentIndex + 1);
        Vector2 controlPoint1 = CalculateForwardTangent(spline, segmentIndex, startPoint);
        Vector2 controlPoint2 = CalculateBackwardTangent(spline, segmentIndex + 1, endPoint);
        
        Vector2 previousPosition = startPoint;

        for (int step = 1; step <= stepsPerSegment; step++)
        {
            float normalizedTime = (float)step / stepsPerSegment;
            Vector2 currentPosition = EvaluateBezierCurve(startPoint, controlPoint1, controlPoint2, endPoint, normalizedTime);
            
            float segmentDistance = Vector2.Distance(previousPosition, currentPosition);
            traveledDistance += segmentDistance;

            if (ShouldSpawnAtDistance(traveledDistance, nextSpawnMark))
            {
                TrySpawnItem(currentPosition);
                nextSpawnMark += spawnInterval;
            }
            
            previousPosition = currentPosition;
        }
    }

    private Vector2 TransformSplinePoint(Spline spline, int index)
    {
        return spriteShapeController.transform.TransformPoint(spline.GetPosition(index));
    }

    private Vector2 CalculateForwardTangent(Spline spline, int index, Vector2 basePoint)
    {
        Vector2 tangent = spriteShapeController.transform.TransformVector(spline.GetRightTangent(index));
        return basePoint + tangent;
    }

    private Vector2 CalculateBackwardTangent(Spline spline, int index, Vector2 basePoint)
    {
        Vector2 tangent = spriteShapeController.transform.TransformVector(spline.GetLeftTangent(index));
        return basePoint + tangent;
    }

    private bool ShouldSpawnAtDistance(float currentDistance, float targetDistance)
    {
        return currentDistance >= targetDistance;
    }

    private void TrySpawnItem(Vector2 pathPosition)
    {
        if (!RollSpawnChance()) return;
        
        Vector2 spawnPosition = CalculateSpawnPosition(pathPosition);
        InstantiateItem(spawnPosition);
    }

    private bool RollSpawnChance()
    {
        return Random.value < spawnProbability;
    }

    private Vector2 CalculateSpawnPosition(Vector2 basePosition)
    {
        return new Vector2(basePosition.x, basePosition.y + verticalOffset);
    }

    private void InstantiateItem(Vector2 position)
    {
        Instantiate(snowflakePrefab, position, Quaternion.identity, transform);
    }

    private Vector2 EvaluateBezierCurve(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        t = Mathf.Clamp01(t);
        float inverseFactor = 1f - t;
        float inverseCubed = inverseFactor * inverseFactor * inverseFactor;
        float inverseSquaredT = 3f * inverseFactor * inverseFactor * t;
        float inverseSquaredTDouble = 3f * inverseFactor * t * t;
        float tCubed = t * t * t;
        
        return inverseCubed * p0 + inverseSquaredT * p1 + inverseSquaredTDouble * p2 + tCubed * p3;
    }
}
