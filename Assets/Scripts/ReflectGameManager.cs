using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 固定球速 + 镜面反射计分 + 掉出结束 + 重玩。
/// </summary>
public class ReflectGameManager : MonoBehaviour
{
    [Header("Ball")]
    [SerializeField] private ReflectBall ball;

    [Header("Score UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text endScoreText;

    [Header("End Panel")]
    [SerializeField] private GameObject endPanel;
    [SerializeField] private Button restartButton;

    [Header("Gameplay")]
    [SerializeField] private int scorePerReflection = 1;
    [SerializeField] private float endTimeScale = 0f;
    [SerializeField] private float resetTimeScale = 1f;

    private int score;
    private bool ended;

    private void Awake()
    {
        if (endPanel != null) endPanel.SetActive(false);
    }

    private void Start()
    {
        restartButton?.onClick.AddListener(Restart);
        Restart();
    }

    public void RegisterReflection(Collider2D hitCollider)
    {
        if (ended) return;
        score += scorePerReflection;
        if (scoreText != null) scoreText.text = $"Score: {score}";
    }

    public void BallFellOut()
    {
        if (ended) return;
        ended = true;

        if (endPanel != null) endPanel.SetActive(true);
        if (endScoreText != null) endScoreText.text = $"Score: {score}";

        Time.timeScale = endTimeScale;
    }

    public void Restart()
    {
        ended = false;
        score = 0;

        if (endPanel != null) endPanel.SetActive(false);

        Time.timeScale = resetTimeScale;
        if (ball != null) ball.ResetBall();

        if (scoreText != null) scoreText.text = $"Score: {score}";
    }
}

