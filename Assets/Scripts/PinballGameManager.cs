using TMPro;
using UnityEngine;

/// <summary>
/// 2D 经典弹球的“最小可玩”核心管理器。
/// 管理：球生成/发射、生命次数、分数、UI 与 Game Over 状态。
/// </summary>
[DefaultExecutionOrder(-100)]
public class PinballGameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D ball;
    [SerializeField] private Transform ballSpawnPoint;

    [Header("Gameplay")]
    [SerializeField] private int startingBalls = 3;
    [SerializeField] private float launchImpulseX = 0f;
    [SerializeField] private float launchImpulseY = 12f;

    [Header("UI (TMP)")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text ballsText;
    [SerializeField] private TMP_Text messageText;

    private int score;
    private int ballsLeft;
    private bool ballLive;

    public bool IsBallLive => ballLive;
    public Rigidbody2D BallRb => ball;

    private void Awake()
    {
        if (messageText != null) messageText.gameObject.SetActive(false);
    }

    private void Start()
    {
        ballsLeft = startingBalls;
        score = 0;

        StartNewBall();
        RefreshUI();
    }

    private void Update()
    {
        // Game Over 后按 R 重开
        if (ballsLeft <= 0 && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            if (messageText != null) messageText.gameObject.SetActive(false);

            ballsLeft = startingBalls;
            score = 0;
            StartNewBall();
            RefreshUI();
        }
    }

    public void StartNewBall()
    {
        if (ball == null || ballSpawnPoint == null) return;

        ballLive = false;

        ball.linearVelocity = Vector2.zero;
        ball.angularVelocity = 0f;
        ball.transform.position = ballSpawnPoint.position;
        ball.transform.rotation = Quaternion.identity;

        ball.Sleep();
        RefreshUI();
    }

    public void LaunchBall()
    {
        if (ball == null || ballSpawnPoint == null) return;
        if (ballLive) return;
        if (ballsLeft <= 0) return;

        ballLive = true;

        ball.WakeUp();
        ball.linearVelocity = Vector2.zero;
        ball.angularVelocity = 0f;

        ball.AddForce(new Vector2(launchImpulseX, launchImpulseY), ForceMode2D.Impulse);

        if (messageText != null) messageText.gameObject.SetActive(false);
        RefreshUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        RefreshUI();
    }

    public void LoseBall()
    {
        if (!ballLive) return; // 防止重复触发扣血

        ballsLeft--;

        if (ballsLeft <= 0)
        {
            ballLive = false;
            if (messageText != null)
            {
                messageText.text = "Game Over\n按 R 重开";
                messageText.gameObject.SetActive(true);
            }

            // 暂停物理，防止再触发 LoseBall
            Time.timeScale = 0f;
            return;
        }

        StartNewBall();
    }

    private void RefreshUI()
    {
        if (scoreText != null) scoreText.text = $"Score: {score}";
        if (ballsText != null) ballsText.text = $"Balls: {ballsLeft}";
    }
}

