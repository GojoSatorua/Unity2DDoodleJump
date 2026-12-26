using UnityEngine;

public class PlatformJetpackSpawner : MonoBehaviour
{
    [SerializeField] private GameObject pickupPrefab;
    [Range(0f, 1f)][SerializeField] private float spawnChance = 0.1f;
    [SerializeField] private float paddingY = 0.25f;
    [SerializeField] private float horizontalJitter = 0.35f;
    [SerializeField] private Vector3 fallbackOffset = new Vector3(0f, 1.4f, 0f);
    [SerializeField] private bool attachToPlatform = true;
    [SerializeField] private bool avoidExistingBonus = true;

    private void Start()
    {
        if (pickupPrefab == null) return;
        if (avoidExistingBonus && transform.childCount > 0) return;
        if (Random.value > spawnChance) return;

        Vector3 spawnPos = CalculateSpawnPosition();
        Transform parent = attachToPlatform ? transform : null;
        Instantiate(pickupPrefab, spawnPos, Quaternion.identity, parent);
    }

    private Vector3 CalculateSpawnPosition()
    {
        float x = transform.position.x + Random.Range(-horizontalJitter, horizontalJitter);

        if (!TryGetComponent(out Collider2D platformCollider))
        {
            return transform.position + fallbackOffset;
        }

        float pickupHalfHeight = GetPickupHalfHeight(pickupPrefab);
        float y = platformCollider.bounds.max.y + pickupHalfHeight + paddingY;
        return new Vector3(x, y, transform.position.z);
    }

    private static float GetPickupHalfHeight(GameObject prefab)
    {
        if (prefab.TryGetComponent(out SpriteRenderer sr))
            return sr.bounds.extents.y;

        if (prefab.TryGetComponent(out Collider2D col))
            return col.bounds.extents.y;

        return 0.4f;
    }
}