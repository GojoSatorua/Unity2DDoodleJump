using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject[] platformPrefabs;
    [SerializeField] private BonusCreator bonusCreator;

    [Header("Spawn Area:")]
    [SerializeField] private float minYGap = 1.0f;
    [SerializeField] private float maxYGap = 1.5f;
    [SerializeField] private float spawnAheadDistance = 12f;
    [SerializeField] private float edgePadding = 0.1f;

    [Header("Variables:")]
    [SerializeField] private float basicPlatformSpawnChance = 0.9f;

    private float highestY;
    private Camera mainCam;
    private float lastAspect = -1f;

    private float minX = -2.2f;
    private float maxX = 2.2f;

    private void Start()
    {
        mainCam = Camera.main;
        float baseY = player != null ? player.position.y : transform.position.y;
        highestY = baseY - 2f;

        CalculateSpawnBoundsX();
        SpawnUntil(baseY + spawnAheadDistance);
    }

    private void Update()
    {
        if (platformPrefabs == null || platformPrefabs.Length == 0) return;

        if (mainCam != null && !Mathf.Approximately(mainCam.aspect, lastAspect))
        {
            CalculateSpawnBoundsX();
        }

        float topEdge = mainCam != null
            ? mainCam.transform.position.y + mainCam.orthographicSize
            : (player != null ? player.position.y : highestY);

        float desiredTop = topEdge + spawnAheadDistance;

        
        if (highestY < topEdge)
        {
            highestY = topEdge;
        }

        SpawnUntil(desiredTop);
    }

    private void SpawnUntil(float targetY)
    {
        float safeMinGap = Mathf.Max(0.2f, minYGap);
        float safeMaxGap = Mathf.Max(safeMinGap, maxYGap);

        int safetyCounter = 0;
        while (highestY < targetY && safetyCounter < 200)
        {
            highestY += Random.Range(safeMinGap, safeMaxGap);
            float randomX = Random.Range(minX, maxX);

            GameObject prefab = platformPrefabs[GetPlatformIndex()];
            if (prefab == null)
            {
                safetyCounter++;
                continue;
            }

            Vector3 spawnPos = new Vector3(randomX, highestY, 0f);
            GameObject spawnedPlatform = Instantiate(prefab, spawnPos, Quaternion.identity);

            if (bonusCreator != null)
            {
                bonusCreator.TrySpawn(spawnedPlatform.transform);
            }

            safetyCounter++;
        }
    }

    private int GetPlatformIndex()
    {
        if (platformPrefabs.Length == 1) return 0;
        if (Random.value < basicPlatformSpawnChance) return 0;

        return Random.Range(1, platformPrefabs.Length);
    }

    private void CalculateSpawnBoundsX()
    {
        float halfWidth = mainCam != null ? mainCam.orthographicSize * mainCam.aspect : 2.2f;
        lastAspect = mainCam != null ? mainCam.aspect : -1f;

        float platformHalfWidth = GetMaxPlatformHalfWidth();
        float usableHalfWidth = Mathf.Max(0.5f, halfWidth - platformHalfWidth - edgePadding);

        minX = -usableHalfWidth;
        maxX = usableHalfWidth;
    }

    private float GetMaxPlatformHalfWidth()
    {
        float maxHalfWidth = 0f;

        if (platformPrefabs == null) return maxHalfWidth;

        foreach (GameObject prefab in platformPrefabs)
        {
            if (prefab == null) continue;

            float halfWidth = 0f;
            if (prefab.TryGetComponent(out Collider2D col))
                halfWidth = col.bounds.extents.x;
            else if (prefab.TryGetComponent(out SpriteRenderer sr))
                halfWidth = sr.bounds.extents.x;

            if (halfWidth > maxHalfWidth)
                maxHalfWidth = halfWidth;
        }

        return maxHalfWidth;
    }
}