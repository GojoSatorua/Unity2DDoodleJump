using System.Collections.Generic;
using UnityEngine;

public class BonusCreator : MonoBehaviour
{
    [Header("Spawn Settings")]
    [Range(0f, 1f)][SerializeField] private float bonusSpawnChance = 0.25f;
    [SerializeField] private float fallbackOffsetY = 0.8f;
    [SerializeField] private float horizontalJitter = 0f;
    [SerializeField] private List<BonusData> bonusEntries = new();

    public void TrySpawn(Transform parentPlatform)
    {
        if (parentPlatform == null || bonusEntries == null || bonusEntries.Count == 0) return;
        if (Random.value > bonusSpawnChance) return;

        BonusData selected = PickWeightedBonus();
        if (selected == null || selected.Prefab == null) return;

        Vector3 bonusPos = CalculateBonusPosition(parentPlatform, selected);
        GameObject bonus = Instantiate(selected.Prefab, bonusPos, Quaternion.identity);
        bonus.transform.SetParent(parentPlatform);
    }

    private BonusData PickWeightedBonus()
    {
        int totalWeight = 0;
        for (int i = 0; i < bonusEntries.Count; i++)
        {
            BonusData entry = bonusEntries[i];
            if (entry != null && entry.Prefab != null && entry.Weight > 0)
                totalWeight += entry.Weight;
        }

        if (totalWeight <= 0) return null;

        int roll = Random.Range(0, totalWeight);
        for (int i = 0; i < bonusEntries.Count; i++)
        {
            BonusData entry = bonusEntries[i];
            if (entry == null || entry.Prefab == null || entry.Weight <= 0) continue;

            if (roll < entry.Weight)
                return entry;

            roll -= entry.Weight;
        }

        return null;
    }

    private Vector3 CalculateBonusPosition(Transform parentPlatform, BonusData bonusData)
    {
        float x = parentPlatform.position.x + Random.Range(-horizontalJitter, horizontalJitter);

        if (!parentPlatform.TryGetComponent(out Collider2D platformCollider))
        {
            return new Vector3(x, parentPlatform.position.y + fallbackOffsetY, parentPlatform.position.z);
        }

        float halfHeight = GetPrefabHalfHeight(bonusData.Prefab);
        float y = platformCollider.bounds.max.y + halfHeight + bonusData.PaddingY;
        return new Vector3(x, y, parentPlatform.position.z);
    }

    private static float GetPrefabHalfHeight(GameObject prefab)
    {
        if (prefab.TryGetComponent(out SpriteRenderer sr))
            return sr.bounds.extents.y;

        if (prefab.TryGetComponent(out Collider2D col))
            return col.bounds.extents.y;

        return 0.4f;
    }
}