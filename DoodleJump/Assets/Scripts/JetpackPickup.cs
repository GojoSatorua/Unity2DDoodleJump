using UnityEngine;

public class JetpackPickup : MonoBehaviour
{
    [SerializeField] private int chargesToGrant = 1;
    [SerializeField] private float duration = 3f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var bonus = other.GetComponent<JetpackBonus>();
        if (bonus == null) return;

        bonus.GrantJetpack(chargesToGrant, duration);
        Destroy(gameObject);
    }
}