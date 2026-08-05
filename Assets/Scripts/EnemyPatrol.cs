using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Transform[] patrolPoints;
    public float moveSpeed = 1f;
    private int targetIndex = 0;
    private int moveDir = 1;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        Transform target = patrolPoints[targetIndex];
        Vector3 dir = (target.position - transform.position).normalized;
        rb.velocity = dir * moveSpeed;

        if (Vector3.Distance(transform.position, target.position) < 0.25f)
        {
            // 走到第三个点掉头往回走
            if (targetIndex == patrolPoints.Length - 1)
            {
                moveDir = -1;
            }
            // 回到第一个点再向前走
            else if (targetIndex == 0)
            {
                moveDir = 1;
            }
            targetIndex += moveDir;
        }
    }

    // 碰到玩家传送回出生点
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.position = new Vector3(-8, 0.5f, 0);
            Debug.Log("被敌人抓到，返回起点");
        }
    }
}