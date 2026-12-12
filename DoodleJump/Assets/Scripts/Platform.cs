using UnityEngine;

public class Platform : MonoBehaviour
{
    [Header("Variables:")]
    [Range(5f, 20f)]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float extraOffset = 2f;

    private Camera mainCam;

    private void Awake()
    {
        mainCam = Camera.main;
    }

    protected virtual void OnCollisionEnter2D(Collision2D col)
    {
        if (col.relativeVelocity.y < 0.0f && col.gameObject.CompareTag("Player"))
        {
            if (col.gameObject.TryGetComponent(out Rigidbody2D rb))
            {
                rb.linearVelocityY = jumpForce;
            }
        }
    }

    protected virtual void Update()
    {
        if (mainCam == null) return;

        float bottomEdge = mainCam.transform.position.y - mainCam.orthographicSize - extraOffset;

        if (transform.position.y < bottomEdge)
        {
            Destroy(gameObject);
        }
    }
}