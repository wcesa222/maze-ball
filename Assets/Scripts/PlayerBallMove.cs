using UnityEngine;

public class PlayerBallMove : MonoBehaviour
{
    [Header("Movement")]
    public float forceAmount = 220f;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(moveX, 0f, moveZ);
        
        // 空输入跳过受力，规避零向量归一化bug
        if (inputDir.sqrMagnitude < 0.01f) return;
        
        Vector3 force = inputDir.normalized * forceAmount;
        rb.AddForce(force, ForceMode.Force);
    }
}