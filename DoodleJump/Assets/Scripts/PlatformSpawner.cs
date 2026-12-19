using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [Header("References:")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject[] platformPrefabs;
    [SerializeField] private SpawnBonuses spawnBonuses;

    [Header("Spawn Area:")]
    [SerializeField] private float minYGap = 1.0f;
    [SerializeField] private float maxYGap = 1.5f;
    [SerializeField] private float spawnAheadDistance = 12f;
    [Header("Variables:")]
    [SerializeField] 
     private float basicPlatformSpawnChance = 0.9f;
    private float highestY;
    private Camera mainCam;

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
        if (platformPrefabs.Length == 0) return;

        float topEdge = mainCam != null
            ? mainCam.transform.position.y + mainCam.orthographicSize
            : (player != null ? player.position.y : highestY);

        float desiredTop = topEdge + spawnAheadDistance;

        // Страховка: если игрок/камера как-то обогнали highestY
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

            Vector3 spawnPos = new Vector3(randomX, highestY, 0f);
            GameObject spawnedPlatform = Instantiate(platformPrefabs[GetPlatformIndex()], spawnPos, Quaternion.identity);

            if (spawnBonuses != null)
            {
                spawnBonuses.TrySpawnBonus(spawnedPlatform.transform);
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
    minX = -halfWidth;
    maxX = halfWidth;
    }
}