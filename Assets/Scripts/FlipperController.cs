using UnityEngine;

/// <summary>
/// 翻板通过“旋转刚体 + 移动角度”实现。
/// 翻板 Rigidbody2D 建议设为 Kinematic，否则 MoveRotation 可能不符合预期。
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class FlipperController : MonoBehaviour
{
    [SerializeField] private KeyCode flipKey = KeyCode.LeftArrow;

    [Tooltip("本地Z轴的静止角度（度）的偏移量）")]
    [SerializeField] private float restAngle = -25f;

    [Tooltip("本地Z轴的出手角度（度）的偏移量）")]
    [SerializeField] private float flipAngle = 25f;

    [SerializeField] private float returnSpeed = 12f;
    [SerializeField] private float flipSpeed = 18f;

    private Rigidbody2D rb;
    private float baseRotation;
    private float targetAngle;
    private bool pressed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) Debug.LogError($"{name} 缺少 Rigidbody2D");

        // 把 restAngle / flipAngle 当作“相对当前初始角度”的偏移，避免你手动对齐旋转角导致打偏。
        baseRotation = rb != null ? rb.rotation : 0f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(flipKey)) pressed = true;
        if (Input.GetKeyUp(flipKey)) pressed = false;

        targetAngle = pressed ? baseRotation + flipAngle : baseRotation + restAngle;
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        float current = rb.rotation;
        float stepSpeed = pressed ? flipSpeed : returnSpeed;
        float next = Mathf.MoveTowardsAngle(current, targetAngle, stepSpeed * Time.fixedDeltaTime);

        rb.MoveRotation(next);
    }
}

