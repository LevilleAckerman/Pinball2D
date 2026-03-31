using UnityEngine;

/// <summary>
/// 底部“掉出”检测：球进入触发器即结束。
/// </summary>
public class BallExitZone : MonoBehaviour
{
    [SerializeField] private ReflectGameManager gameManager;

    private void Awake()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<ReflectGameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball")) return;
        gameManager?.BallFellOut();
    }
}

