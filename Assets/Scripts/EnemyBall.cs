using UnityEngine;

public class EnemyBall : MonoBehaviour
{
    public float moveSpeed = 2f;

    private Rigidbody rb;
    private Vector3 moveDir;
    private bool stopped = false;
    private float stuckTimer = 0f;
    private Vector3 lastPos;

    static readonly Vector3[] Directions =
    {
        Vector3.forward,
        Vector3.back,
        Vector3.left,
        Vector3.right
    };

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        PickRandomDirection();
        lastPos = transform.position;
    }

    void PickRandomDirection()
    {
        moveDir = Directions[Random.Range(0, Directions.Length)];
        stuckTimer = 0f;
    }

    void FixedUpdate()
    {
        if (stopped) return;

        rb.velocity = moveDir * moveSpeed;

        // Detect if stuck (not moving despite trying)
        float moved = Vector3.Distance(
            new Vector3(transform.position.x, 0, transform.position.z),
            new Vector3(lastPos.x, 0, lastPos.z));

        if (moved < 0.01f)
        {
            stuckTimer += Time.fixedDeltaTime;
            if (stuckTimer > 0.3f)
            {
                PickRandomDirection();
            }
        }
        else
        {
            stuckTimer = 0f;
        }
        lastPos = transform.position;
    }

    void OnCollisionEnter(Collision col)
    {
        if (stopped) return;

        if (col.gameObject.CompareTag("Player"))
        {
            stopped = true;
            rb.velocity = Vector3.zero;
            if (GameManager.Instance != null)
                GameManager.Instance.GameOver();
            return;
        }

        if (col.gameObject.layer == 8) // Walls layer
        {
            PickValidDirection();
        }
    }

    void OnCollisionStay(Collision col)
    {
        if (stopped) return;
        if (col.gameObject.layer == 8)
        {
            stuckTimer += Time.fixedDeltaTime;
            if (stuckTimer > 0.2f)
            {
                PickValidDirection();
            }
        }
    }

    void PickValidDirection()
    {
        var valid = new System.Collections.Generic.List<Vector3>();
        foreach (var d in Directions)
        {
            if (d != moveDir && !Physics.Raycast(
                transform.position, d, 1.2f, 1 << 8))
            {
                valid.Add(d);
            }
        }
        if (valid.Count > 0)
            moveDir = valid[Random.Range(0, valid.Count)];
        else
            moveDir = -moveDir;
        stuckTimer = 0f;
    }

    public void Stop()
    {
        stopped = true;
        if (rb != null) rb.velocity = Vector3.zero;
    }
}
