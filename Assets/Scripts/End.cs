using UnityEngine;
using UnityEngine.SceneManagement;

public class End : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // 仅蓝色玩家触发
        if (other.CompareTag("Player"))
        {
            int currentSceneNum = SceneManager.GetActiveScene().buildIndex;
            // 判断是否为第三关（最后一关）
            if (currentSceneNum == 2)
            {
                Debug.Log("恭喜全部通关！");
            }
            else
            {
                Debug.Log("前往下一关");
                SceneManager.LoadScene(currentSceneNum + 1);
            }
        }
    }
}