using UnityEngine;

public class BreakableTarget : MonoBehaviour
{
    [SerializeField] private PinballGameManager gameManager;
    [SerializeField] private int points = 50;

    private Collider2D col;
    private bool broken;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        if (gameManager == null) gameManager = FindAnyObjectByType<PinballGameManager>();
    }

    // 目标用 Trigger 才能稳定触发“一次性命中”
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball")) return;
        if (broken) return;
        if (gameManager == null) return;

        broken = true;
        gameManager.AddScore(points);

        if (col != null) col.enabled = false;
    }
}

