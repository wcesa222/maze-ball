using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Timer : MonoBehaviour
{
    public TMP_Text timeText;
    public float totalTime = 150;
    private float currentTime;

    void Start()
    {
        currentTime = totalTime;
    }

    void Update()
    {
        currentTime -= Time.deltaTime;
        // 纯英文，所有字体都能显示
        timeText.text = "Time Left: " + Mathf.Round(currentTime).ToString() + " s";
        if (currentTime <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}