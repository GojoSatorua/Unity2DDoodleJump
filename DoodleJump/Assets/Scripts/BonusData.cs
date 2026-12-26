using UnityEngine;

[CreateAssetMenu(fileName = "BonusData", menuName = "ScriptableObjects/BonusData", order = 1)]
public class BonusData : ScriptableObject
{
    [SerializeField] private GameObject prefab;
    [Min(0)][SerializeField] private int weight = 1;
    [SerializeField] private float paddingY = 0.25f;

    public GameObject Prefab => prefab;
    public int Weight => weight;
    public float PaddingY => paddingY;
}