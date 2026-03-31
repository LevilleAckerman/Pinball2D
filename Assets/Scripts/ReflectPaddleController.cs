using UnityEngine;

/// <summary>
/// 下方左右移动挡板（水平移动）。
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class ReflectPaddleController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private KeyCode leftKey = KeyCode.LeftArrow;
    [SerializeField] private KeyCode rightKey = KeyCode.RightArrow;

    [Header("Limits (world X)")]
    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // 强制成适合“水平移动挡板”的配置，避免你在 Inspector 里不小心 Freeze Position 导致无法移动。
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearDamping = 0f;
            rb.angularDamping = 0f;
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        float input = 0f;
        if (Input.GetKey(leftKey)) input -= 1f;
        if (Input.GetKey(rightKey)) input += 1f;

        Vector2 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x + input * moveSpeed * Time.fixedDeltaTime, minX, maxX);

        // Kinematic + MovePosition 是最稳定的做法
        rb.MovePosition(pos);
    }
}

