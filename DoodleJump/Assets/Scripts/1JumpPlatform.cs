using UnityEngine;

public class OneJumpPlatform : Platform
{
    protected override void OnCollisionEnter2D(Collision2D col)
    {
        base.OnCollisionEnter2D(col);

        if (col.relativeVelocity.y < 0.0f && col.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}