using UnityEngine;

public class Platform : MonoBehaviour
{
    [Header("Variables:")]
    [Range(5f, 20f)]
    [SerializeField] private float jumpForce = 10f;

    private Camera mainCam;

    private void Awake()
    {
        mainCam = Camera.main;
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.relativeVelocity.y < 0.0f && col.gameObject.CompareTag("Player"))
        {
            if (col.gameObject.TryGetComponent(out Rigidbody2D rb))
            {
                rb.linearVelocityY = jumpForce;
            }
        }
    }

    private void OnBecameInvisible()
    {
        if (mainCam != null && transform.position.y < mainCam.transform.position.y)
        {
            Destroy(gameObject);
        }
    }
}