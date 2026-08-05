using UnityEngine;

public class Money : MonoBehaviour
{
    void Update()
    {
        //金币持续旋转
        transform.Rotate(0, 90 * Time.deltaTime, 0);
    }

    //玩家触碰销毁金币
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
            Debug.Log("收集金币 +1");
        }
    }
}