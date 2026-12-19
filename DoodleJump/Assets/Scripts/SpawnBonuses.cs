using UnityEngine;

public class SpawnBonuses : MonoBehaviour
{
    [SerializeField] private GameObject bonusPrefab;
    [SerializeField] private float bonusOffsetY = 0.8f;
    [SerializeField, Range(0f, 1f)] private float bonusSpawnChance = 0.35f;

    public void TrySpawnBonus(Transform parentPlatform)
    {
        if (bonusPrefab == null) return;
        if (Random.value > bonusSpawnChance) return;

        Vector3 bonusPos = parentPlatform.position + Vector3.up * bonusOffsetY;
        GameObject bonus = Instantiate(bonusPrefab, bonusPos, Quaternion.identity);

        if (parentPlatform != null)
        {
            bonus.transform.SetParent(parentPlatform);
        }
    }
}
