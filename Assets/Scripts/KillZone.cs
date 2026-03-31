using UnityEngine;

public class KillZone : MonoBehaviour
{
    [SerializeField] private PinballGameManager gameManager;

    private void Awake()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<PinballGameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball")) return;
        gameManager?.LoseBall();
    }
}

