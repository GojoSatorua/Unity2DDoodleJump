using UnityEngine;

public class SpawnBonuses : MonoBehaviour
{
    [SerializeField] private GameObject bonusPrefab;
    [SerializeField] private float paddingY = 0.25f;
    [SerializeField] private float fallbackOffsetY = 1.4f;
    [SerializeField, Range(0f, 1f)] private float bonusSpawnChance = 0.35f;

    public void TrySpawnBonus(Transform parentPlatform)
    {
        if (bonusPrefab == null || parentPlatform == null) return;
        if (Random.value > bonusSpawnChance) return;

        Vector3 bonusPos = CalculateBonusPosition(parentPlatform);
        GameObject bonus = Instantiate(bonusPrefab, bonusPos, Quaternion.identity);
        bonus.transform.SetParent(parentPlatform);
    }

    private Vector3 CalculateBonusPosition(Transform parentPlatform)
    {
        if (!parentPlatform.TryGetComponent(out Collider2D platformCollider))
        {
            return parentPlatform.position + Vector3.up * fallbackOffsetY;
        }

        float bonusHalfHeight = GetBonusHalfHeight(bonusPrefab);
        float y = platformCollider.bounds.max.y + bonusHalfHeight + paddingY;
        return new Vector3(parentPlatform.position.x, y, parentPlatform.position.z);
    }

    private static float GetBonusHalfHeight(GameObject prefab)
    {
        if (prefab.TryGetComponent(out SpriteRenderer sr))
            return sr.bounds.extents.y;

        if (prefab.TryGetComponent(out Collider2D col))
            return col.bounds.extents.y;

        return 0.4f;
    }
}