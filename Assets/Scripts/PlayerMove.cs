using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 2.5f;
    public float turnSpeed = 15f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // 初始化强制把俯仰角度清零，保证初始不会朝上
        transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);
    }

    void FixedUpdate()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 moveDir = new Vector3(h, 0, v).normalized;

        // 移动
        Vector3 offset = moveDir * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(transform.position + offset);

        // 只计算水平面左右转向，完全忽略上下高度，不会仰头
        if (moveDir.magnitude > 0.05f)
        {
            // 目标旋转只修改Y轴，X Z永远保持0
            float targetY = Quaternion.LookRotation(moveDir, Vector3.up).eulerAngles.y;
            transform.eulerAngles = new Vector3(0, Mathf.LerpAngle(transform.eulerAngles.y, targetY, turnSpeed * Time.fixedDeltaTime), 0);
        }
    }
}