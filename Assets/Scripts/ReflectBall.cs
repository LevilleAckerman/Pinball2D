using UnityEngine;

/// <summary>
/// 球：固定速度，撞到墙/挡板后按“镜面反射”更新速度方向，并保持速度大小不变。
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class ReflectBall : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ReflectGameManager gameManager;

    [Header("Movement")]
    [SerializeField] private float fixedSpeed = 8f;
    [Tooltip("初始方向（会被归一化）")]
    [SerializeField] private Vector2 initialDirection = new Vector2(0.7f, 0.7f);

    [Tooltip("重开/放置后短暂忽略计分/反射，避免一进入就算分")]
    [SerializeField] private float scoreEnableDelay = 0.08f;

    [Header("Spawning")]
    [SerializeField] private Transform spawnPoint;

    [Header("Manual Reflection Boundaries")]
    [SerializeField] private Collider2D leftWall;
    [SerializeField] private Collider2D rightWall;
    [SerializeField] private Collider2D topWall;
    [SerializeField] private Collider2D paddle;
    [SerializeField] private float paddleInfluence = 0.35f;
    [SerializeField] private float paddleCatchTolerance = 0.03f;

    private Rigidbody2D rb;
    private CircleCollider2D circleCol;
    private float enableScoreTime;
    private Vector2 lastDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        circleCol = GetComponent<CircleCollider2D>();
    }

    private void Start()
    {
        ResetBall();
    }

    private void FixedUpdate()
    {
        if (rb == null) return;
        if (lastDirection.sqrMagnitude < 0.0001f) return;
        if (leftWall == null || rightWall == null || topWall == null || paddle == null)
        {
            rb.linearVelocity = lastDirection * fixedSpeed;
            return;
        }

        Vector2 pos = rb.position;
        Vector2 vel = lastDirection.normalized * fixedSpeed;
        Vector2 next = pos + vel * Time.fixedDeltaTime;
        float radius = GetWorldRadius();
        bool reflected = false;
        Collider2D reflectedBy = null;

        Bounds lb = leftWall.bounds;
        Bounds rbounds = rightWall.bounds;
        Bounds tb = topWall.bounds;
        Bounds pb = paddle.bounds;

        // 左墙：x 反向
        if (vel.x < 0f && next.x - radius <= lb.max.x)
        {
            next.x = lb.max.x + radius;
            vel.x = Mathf.Abs(vel.x);
            reflected = true;
            reflectedBy = leftWall;
        }

        // 右墙：x 反向
        if (vel.x > 0f && next.x + radius >= rbounds.min.x)
        {
            next.x = rbounds.min.x - radius;
            vel.x = -Mathf.Abs(vel.x);
            reflected = true;
            reflectedBy = rightWall;
        }

        // 顶墙：y 反向
        if (vel.y > 0f && next.y + radius >= tb.min.y)
        {
            next.y = tb.min.y - radius;
            vel.y = -Mathf.Abs(vel.y);
            reflected = true;
            reflectedBy = topWall;
        }

        // 挡板：仅在“由上往下”穿过挡板顶边时反弹，避免侧边误判
        if (vel.y < 0f)
        {
            float paddleTop = pb.max.y;
            bool crossedTop = (pos.y - radius) >= (paddleTop - paddleCatchTolerance) &&
                              (next.y - radius) <= (paddleTop + paddleCatchTolerance);

            bool withinX = next.x >= (pb.min.x - radius) && next.x <= (pb.max.x + radius);
            bool abovePaddle = pos.y >= paddleTop;

            if (crossedTop && withinX && abovePaddle)
            {
                next.y = paddleTop + radius + paddleCatchTolerance;
                vel.y = Mathf.Abs(vel.y);

                float halfW = Mathf.Max(pb.extents.x, 0.001f);
                float offset = Mathf.Clamp((next.x - pb.center.x) / halfW, -1f, 1f);
                vel.x += offset * paddleInfluence * fixedSpeed;

                reflected = true;
                reflectedBy = paddle;
            }
        }

        lastDirection = vel.normalized;
        rb.MovePosition(next);
        rb.linearVelocity = lastDirection * fixedSpeed;

        if (reflected && Time.time >= enableScoreTime)
            gameManager?.RegisterReflection(reflectedBy);
    }

    public void ResetBall()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (circleCol == null) circleCol = GetComponent<CircleCollider2D>();

        // 手动运动 + 手动反射：不使用物理碰撞反弹
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.useFullKinematicContacts = true;
        rb.gravityScale = 0f;
        rb.angularVelocity = 0f;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
        transform.position = pos;
        transform.rotation = Quaternion.identity;

        Vector2 dir = initialDirection;
        if (dir.sqrMagnitude < 0.0001f) dir = Vector2.right;

        lastDirection = dir.normalized;
        rb.linearVelocity = lastDirection * fixedSpeed;

        enableScoreTime = Time.time + scoreEnableDelay;
    }

    private float GetWorldRadius()
    {
        if (circleCol == null) return 0.5f;

        Vector3 lossy = transform.lossyScale;
        float maxScale = Mathf.Max(Mathf.Abs(lossy.x), Mathf.Abs(lossy.y));
        return circleCol.radius * maxScale;
    }
}

