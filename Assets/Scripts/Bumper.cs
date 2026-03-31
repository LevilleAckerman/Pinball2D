using UnityEngine;

public class Bumper : MonoBehaviour
{
    [SerializeField] private PinballGameManager gameManager;
    [SerializeField] private int points = 100;
    [SerializeField] private float bounceImpulseY = 18f;

    private void Reset()
    {
        // 快速回填：如果场景里已有 GameManager，就自动找到
        gameManager = FindAnyObjectByType<PinballGameManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Ball")) return;

        var ballRb = collision.collider.attachedRigidbody;
        if (ballRb == null) return;

        gameManager?.AddScore(points);

        // 给球向上的反弹力
        ballRb.AddForce(new Vector2(0f, bounceImpulseY), ForceMode2D.Impulse);
    }
}

