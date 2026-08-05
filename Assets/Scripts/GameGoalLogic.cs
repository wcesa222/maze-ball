using UnityEngine;
using UnityEngine.SceneManagement;

public class GameGoalLogic : MonoBehaviour
{
    private bool gameCleared = false;
    private Vector3 startPos;
    private PlayerBallMove playerMove;
    private Rigidbody playerRb;
    private bool isLoadingNext = false;

    void Start()
    {
        GetComponent<Collider>().isTrigger = true;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) player = GameObject.Find("PlayerBall");
        if (player != null)
        {
            startPos = player.transform.position;
            playerMove = player.GetComponent<PlayerBallMove>();
            playerRb = player.GetComponent<Rigidbody>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !gameCleared)
        {
            if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

            gameCleared = true;
            Debug.Log("\u6e38\u620f\u901a\u5173\uff01");

            if (playerMove != null) playerMove.enabled = false;
            if (playerRb != null)
            {
                playerRb.velocity = Vector3.zero;
                playerRb.angularVelocity = Vector3.zero;
            }

            int currentBuildIndex = SceneManager.GetActiveScene().buildIndex;
            int totalScenes = SceneManager.sceneCountInBuildSettings;

            if (currentBuildIndex + 1 < totalScenes)
            {
                isLoadingNext = true;
                if (GameManager.Instance != null)
                    GameManager.Instance.ShowMessage("\u901a\u5173\uff01\u8fdb\u5165\u4e0b\u4e00\u5173...");
                Invoke("LoadNextLevel", 2f);
            }
            else
            {
                if (GameManager.Instance != null)
                    GameManager.Instance.ShowMessage("\u5168\u90e8\u901a\u5173\uff01\n\u91d1\u5e01: " + GameManager.Instance.score + "\n\u6309R\u91cd\u65b0\u5f00\u59cb");
            }
        }
    }

    void LoadNextLevel()
    {
        int currentBuildIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentBuildIndex + 1);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (isLoadingNext) return;

            if (GameManager.Instance != null && GameManager.Instance.isGameOver)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                return;
            }

            if (gameCleared)
            {
                int currentBuildIndex = SceneManager.GetActiveScene().buildIndex;
                int totalScenes = SceneManager.sceneCountInBuildSettings;

                if (currentBuildIndex + 1 >= totalScenes)
                {
                    if (GameManager.Instance != null)
                        GameManager.Instance.score = 0;
                    SceneManager.LoadScene(0);
                }
                else
                {
                    ResetGame();
                }
            }
            else
            {
                ResetGame();
            }
        }
    }

    void ResetGame()
    {
        gameCleared = false;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) player = GameObject.Find("PlayerBall");
        if (player != null)
        {
            player.transform.position = startPos;
            if (playerRb != null)
            {
                playerRb.velocity = Vector3.zero;
                playerRb.angularVelocity = Vector3.zero;
            }
            if (playerMove != null) playerMove.enabled = true;
        }
        if (GameManager.Instance != null)
            GameManager.Instance.HideMessage();
    }
}
