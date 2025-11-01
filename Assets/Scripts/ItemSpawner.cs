using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpawnableItem
{
    public GameObject prefab;
    public float spawnWeight = 1f;
    public int minCount = 1;
    public int maxCount = 5;
}

public class ItemSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] SpawnableItem[] spawnableItems;
    [SerializeField] BoxCollider2D spawnArea;
    [SerializeField] int numberOfItems = 15;
    [SerializeField] float minDistanceBetweenItems = 2f;

    [Header("Wave Spawn Settings")]
    [SerializeField] bool enableWaveSpawn = false;
    [SerializeField] float waveInterval = 10f;
    [SerializeField] int itemsPerWave = 5;
    [SerializeField] int maxItemsOnScreen = 30;

    [Header("Dynamic Spawn Settings")]
    [SerializeField] bool enableDynamicSpawn = false;
    [SerializeField] float dynamicSpawnRate = 2f;
    [SerializeField] Transform player;
    [SerializeField] float spawnRangeFromPlayer = 20f;

    [Header("Cleanup Settings")]
    [SerializeField] bool enableAutoCleanup = true;
    [SerializeField] float cleanupDistance = 50f;

    private List<GameObject> _activeItems = new List<GameObject>();
    private Coroutine _waveRoutine;
    private Coroutine _dynamicRoutine;
    private Coroutine _cleanupRoutine;
    private float _weightSum;

    private const int MAX_SPAWN_ATTEMPTS = 30;
    private const float CLEANUP_CHECK_INTERVAL = 5f;
    private const string PLAYER_TAG = "Player";

    void Start()
    {
        FindPlayerIfNeeded();
        ComputeWeightTotal();
        SpawnRandomItems();
        StartOptionalRoutines();
    }

    private void FindPlayerIfNeeded()
    {
        if (player != null) return;

        GameObject playerObj = GameObject.FindGameObjectWithTag(PLAYER_TAG);
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void ComputeWeightTotal()
    {
        _weightSum = 0f;
        foreach (var item in spawnableItems)
        {
            _weightSum += item.spawnWeight;
        }
    }

    private void StartOptionalRoutines()
    {
        if (enableWaveSpawn)
            _waveRoutine = StartCoroutine(WaveSpawnCoroutine());

        if (enableDynamicSpawn)
            _dynamicRoutine = StartCoroutine(DynamicSpawnCoroutine());

        if (enableAutoCleanup)
            _cleanupRoutine = StartCoroutine(CleanupCoroutine());
    }

    void SpawnRandomItems()
    {
        if (!ValidateSpawnConfiguration()) return;

        Bounds spawnBounds = spawnArea.bounds;
        List<Vector2> occupiedPositions = new List<Vector2>();
        int currentCount = GetCurrentItemCount();

        for (int i = 0; i < numberOfItems && currentCount < maxItemsOnScreen; i++)
        {
            SpawnableItem selectedItem = PickRandomItem();
            if (!IsItemValid(selectedItem)) continue;

            int spawnCount = DetermineSpawnCount(selectedItem);

            for (int j = 0; j < spawnCount && currentCount < maxItemsOnScreen; j++)
            {
                Vector2 position = FindValidPosition(spawnBounds, occupiedPositions);

                if (position != Vector2.zero)
                {
                    CreateItemAtPosition(selectedItem.prefab, position);
                    occupiedPositions.Add(position);
                    currentCount++;
                }
            }
        }

        Debug.Log($"Spawned {occupiedPositions.Count} items. Total items on screen: {GetCurrentItemCount()}");
    }

    private bool ValidateSpawnConfiguration()
    {
        if (spawnableItems == null || spawnableItems.Length == 0)
        {
            Debug.LogWarning("No spawnable items configured!");
            return false;
        }
        return true;
    }

    private bool IsItemValid(SpawnableItem item)
    {
        return item != null && item.prefab != null;
    }

    private int DetermineSpawnCount(SpawnableItem item)
    {
        return Random.Range(item.minCount, item.maxCount + 1);
    }

    private SpawnableItem PickRandomItem()
    {
        if (_weightSum <= 0) return null;

        float randomWeight = Random.Range(0f, _weightSum);
        float cumulativeWeight = 0f;

        foreach (var item in spawnableItems)
        {
            cumulativeWeight += item.spawnWeight;
            if (randomWeight <= cumulativeWeight)
                return item;
        }

        return spawnableItems[spawnableItems.Length - 1];
    }

    private Vector2 FindValidPosition(Bounds bounds, List<Vector2> existingPositions)
    {
        for (int attempt = 0; attempt < MAX_SPAWN_ATTEMPTS; attempt++)
        {
            Vector2 candidate = GenerateRandomPosition(bounds);

            if (IsPositionValid(candidate, existingPositions))
                return candidate;
        }

        return Vector2.zero;
    }

    private Vector2 GenerateRandomPosition(Bounds bounds)
    {
        float x = Random.Range(bounds.min.x, bounds.max.x);
        float y = Random.Range(bounds.min.y, bounds.max.y);
        return new Vector2(x, y);
    }

    private bool IsPositionValid(Vector2 position, List<Vector2> existingPositions)
    {
        if (!CheckDistanceFromExistingItems(position, existingPositions))
            return false;

        if (!CheckDistanceFromPlayer(position))
            return false;

        return true;
    }

    private bool CheckDistanceFromExistingItems(Vector2 position, List<Vector2> existingPositions)
    {
        foreach (Vector2 existing in existingPositions)
        {
            if (Vector2.Distance(position, existing) < minDistanceBetweenItems)
                return false;
        }
        return true;
    }

    private bool CheckDistanceFromPlayer(Vector2 position)
    {
        if (player == null) return true;

        return Vector2.Distance(position, player.position) >= minDistanceBetweenItems;
    }

    private IEnumerator WaveSpawnCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(waveInterval);
            ExecuteWaveSpawn();
        }
    }

    private void ExecuteWaveSpawn()
    {
        if (GetCurrentItemCount() >= maxItemsOnScreen) return;

        Bounds bounds = spawnArea.bounds;
        List<Vector2> wavePositions = new List<Vector2>();

        for (int i = 0; i < itemsPerWave; i++)
        {
            if (GetCurrentItemCount() >= maxItemsOnScreen) break;

            SpawnableItem item = PickRandomItem();
            if (!IsItemValid(item)) continue;

            Vector2 position = FindValidPosition(bounds, wavePositions);
            if (position != Vector2.zero)
            {
                CreateItemAtPosition(item.prefab, position);
                wavePositions.Add(position);
            }
        }

        Debug.Log($"Wave spawned {wavePositions.Count} items");
    }

    private IEnumerator DynamicSpawnCoroutine()
    {
        float spawnDelay = 1f / dynamicSpawnRate;

        while (true)
        {
            yield return new WaitForSeconds(spawnDelay);

            if (player != null && GetCurrentItemCount() < maxItemsOnScreen)
            {
                AttemptPlayerProximitySpawn();
            }
        }
    }

    private void AttemptPlayerProximitySpawn()
    {
        if (player == null) return;

        Vector2 spawnPosition = CalculatePositionNearPlayer();

        if (IsTooCloseToPlayer(spawnPosition))
            return;

        SpawnableItem item = PickRandomItem();
        if (IsItemValid(item))
        {
            CreateItemAtPosition(item.prefab, spawnPosition);
        }
    }

    private Vector2 CalculatePositionNearPlayer()
    {
        Bounds bounds = spawnArea.bounds;
        Vector3 playerPos = player.position;

        Vector2 clampedCenter = new Vector2(
            Mathf.Clamp(playerPos.x, bounds.min.x, bounds.max.x),
            Mathf.Clamp(playerPos.y, bounds.min.y, bounds.max.y)
        );

        Vector2 randomOffset = Random.insideUnitCircle * spawnRangeFromPlayer;
        Vector2 finalPosition = clampedCenter + randomOffset;

        finalPosition.x = Mathf.Clamp(finalPosition.x, bounds.min.x, bounds.max.x);
        finalPosition.y = Mathf.Clamp(finalPosition.y, bounds.min.y, bounds.max.y);
        
        return finalPosition;
    }

    private bool IsTooCloseToPlayer(Vector2 position)
    {
        if (player == null) return false;
        
        return Vector2.Distance(position, player.position) < minDistanceBetweenItems;
    }

    private void CreateItemAtPosition(GameObject prefab, Vector2 position)
    {
        GameObject newItem = Instantiate(prefab, position, Quaternion.identity, transform);
        _activeItems.Add(newItem);
        
        if (!newItem.GetComponent<ItemTracker>())
        {
            newItem.AddComponent<ItemTracker>().spawner = this;
        }
    }

    private IEnumerator CleanupCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(CLEANUP_CHECK_INTERVAL);
            RemoveDistantItems();
        }
    }

    private void RemoveDistantItems()
    {
        if (player == null) return;
        
        for (int i = _activeItems.Count - 1; i >= 0; i--)
        {
            if (_activeItems[i] == null)
            {
                _activeItems.RemoveAt(i);
                continue;
            }
            
            float distance = Vector2.Distance(_activeItems[i].transform.position, player.position);
            if (distance > cleanupDistance)
            {
                Destroy(_activeItems[i]);
                _activeItems.RemoveAt(i);
            }
        }
    }

    public void RemoveItemFromList(GameObject item)
    {
        _activeItems.Remove(item);
    }

    public int GetCurrentItemCount()
    {
        _activeItems.RemoveAll(item => item == null);
        return _activeItems.Count;
    }

    public void ClearAllItems()
    {
        foreach (GameObject item in _activeItems)
        {
            if (item != null)
                Destroy(item);
        }
        _activeItems.Clear();
    }

    public void SpawnItemAtPosition(Vector2 position, int itemIndex = -1)
    {
        if (!ValidateSpawnConfiguration()) return;
        
        SpawnableItem item = SelectItemByIndex(itemIndex);
        
        if (IsItemValid(item))
        {
            CreateItemAtPosition(item.prefab, position);
        }
    }

    private SpawnableItem SelectItemByIndex(int index)
    {
        if (index >= 0 && index < spawnableItems.Length)
            return spawnableItems[index];
        
        return PickRandomItem();
    }

    void OnDestroy()
    {
        StopAllSpawnRoutines();
    }

    private void StopAllSpawnRoutines()
    {
        if (_waveRoutine != null)
            StopCoroutine(_waveRoutine);
        
        if (_dynamicRoutine != null)
            StopCoroutine(_dynamicRoutine);
        
        if (_cleanupRoutine != null)
            StopCoroutine(_cleanupRoutine);
    }
}

public class ItemTracker : MonoBehaviour
{
    public ItemSpawner spawner;
    
    void OnDestroy()
    {
        if (spawner != null)
            spawner.RemoveItemFromList(gameObject);
    }
}
