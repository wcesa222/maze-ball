using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int score = 0;
    public int currentLevel = 1;
    public bool isGameOver = false;

    private Text scoreText;
    private Text levelText;
    private Text messageText;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CreateUI();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        currentLevel = scene.buildIndex + 1;
        isGameOver = false;
        UpdateUI();
        HideMessage();
    }

    void CreateUI()
    {
        GameObject canvasObj = new GameObject("UICanvas");
        canvasObj.transform.SetParent(transform);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.AddComponent<GraphicRaycaster>();

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        // === Score panel (top-left) with semi-transparent background ===
        GameObject scorePanel = new GameObject("ScorePanel");
        scorePanel.transform.SetParent(canvasObj.transform, false);
        Image scoreBg = scorePanel.AddComponent<Image>();
        scoreBg.color = new Color(0, 0, 0, 0.5f);
        scoreBg.raycastTarget = false;
        RectTransform scorePanelRect = scorePanel.GetComponent<RectTransform>();
        scorePanelRect.anchorMin = new Vector2(0, 1);
        scorePanelRect.anchorMax = new Vector2(0, 1);
        scorePanelRect.pivot = new Vector2(0, 1);
        scorePanelRect.anchoredPosition = new Vector2(10, -10);
        scorePanelRect.sizeDelta = new Vector2(250, 60);

        // Score text (child of panel)
        scoreText = CreateText("ScoreText", font, 32, Color.yellow, TextAnchor.MiddleLeft);
        scoreText.transform.SetParent(scorePanel.transform, false);
        Outline scoreOutline = scoreText.gameObject.AddComponent<Outline>();
        scoreOutline.effectColor = Color.black;
        scoreOutline.effectDistance = new Vector2(2, 2);
        RectTransform scoreRect = scoreText.GetComponent<RectTransform>();
        scoreRect.anchorMin = Vector2.zero;
        scoreRect.anchorMax = Vector2.one;
        scoreRect.pivot = new Vector2(0.5f, 0.5f);
        scoreRect.offsetMin = new Vector2(10, 0);
        scoreRect.offsetMax = new Vector2(-10, 0);

        // === Level text (top-right) ===
        GameObject levelPanel = new GameObject("LevelPanel");
        levelPanel.transform.SetParent(canvasObj.transform, false);
        Image levelBg = levelPanel.AddComponent<Image>();
        levelBg.color = new Color(0, 0, 0, 0.5f);
        levelBg.raycastTarget = false;
        RectTransform levelPanelRect = levelPanel.GetComponent<RectTransform>();
        levelPanelRect.anchorMin = new Vector2(1, 1);
        levelPanelRect.anchorMax = new Vector2(1, 1);
        levelPanelRect.pivot = new Vector2(1, 1);
        levelPanelRect.anchoredPosition = new Vector2(-10, -10);
        levelPanelRect.sizeDelta = new Vector2(200, 60);

        levelText = CreateText("LevelText", font, 32, Color.cyan, TextAnchor.MiddleRight);
        levelText.transform.SetParent(levelPanel.transform, false);
        Outline levelOutline = levelText.gameObject.AddComponent<Outline>();
        levelOutline.effectColor = Color.black;
        levelOutline.effectDistance = new Vector2(2, 2);
        RectTransform levelRect = levelText.GetComponent<RectTransform>();
        levelRect.anchorMin = Vector2.zero;
        levelRect.anchorMax = Vector2.one;
        levelRect.pivot = new Vector2(0.5f, 0.5f);
        levelRect.offsetMin = new Vector2(10, 0);
        levelRect.offsetMax = new Vector2(-10, 0);

        // === Message text (center) ===
        GameObject msgPanel = new GameObject("MessagePanel");
        msgPanel.transform.SetParent(canvasObj.transform, false);
        Image msgBg = msgPanel.AddComponent<Image>();
        msgBg.color = new Color(0, 0, 0, 0.6f);
        msgBg.raycastTarget = false;
        RectTransform msgPanelRect = msgPanel.GetComponent<RectTransform>();
        msgPanelRect.anchorMin = new Vector2(0.5f, 0.5f);
        msgPanelRect.anchorMax = new Vector2(0.5f, 0.5f);
        msgPanelRect.pivot = new Vector2(0.5f, 0.5f);
        msgPanelRect.anchoredPosition = Vector2.zero;
        msgPanelRect.sizeDelta = new Vector2(800, 200);
        msgPanel.gameObject.SetActive(false);

        messageText = CreateText("MessageText", font, 42, Color.yellow, TextAnchor.MiddleCenter);
        messageText.transform.SetParent(msgPanel.transform, false);
        Outline msgOutline = messageText.gameObject.AddComponent<Outline>();
        msgOutline.effectColor = Color.black;
        msgOutline.effectDistance = new Vector2(2, 2);
        RectTransform msgRect = messageText.GetComponent<RectTransform>();
        msgRect.anchorMin = Vector2.zero;
        msgRect.anchorMax = Vector2.one;
        msgRect.pivot = new Vector2(0.5f, 0.5f);
        msgRect.offsetMin = new Vector2(20, 20);
        msgRect.offsetMax = new Vector2(-20, -20);
        messageText.enabled = true;
    }

    Text CreateText(string name, Font font, int size, Color color, TextAnchor anchor)
    {
        GameObject obj = new GameObject(name);
        Text text = obj.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.color = color;
        text.alignment = anchor;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "\u91d1\u5e01: " + score;
        if (levelText != null)
            levelText.text = "\u7b2c " + currentLevel + " \u5173";
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public void ShowMessage(string msg)
    {
        if (messageText != null)
        {
            messageText.text = msg;
            var panel = messageText.transform.parent;
            if (panel != null) panel.gameObject.SetActive(true);
        }
    }

    public void HideMessage()
    {
        if (messageText != null)
        {
            var panel = messageText.transform.parent;
            if (panel != null) panel.gameObject.SetActive(false);
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        ShowMessage("\u6e38\u620f\u7ed3\u675f\uff01\u88ab\u7ea2\u7403\u6293\u5230\u4e86\n\u6309R\u91cd\u65b0\u5f00\u59cb\u672c\u5173");

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var pbm = player.GetComponent<PlayerBallMove>();
            if (pbm != null) pbm.enabled = false;
            var prb = player.GetComponent<Rigidbody>();
            if (prb != null)
            {
                prb.velocity = Vector3.zero;
                prb.angularVelocity = Vector3.zero;
            }
        }

        var enemy = GameObject.Find("EnemyBall");
        if (enemy != null)
        {
            var eb = enemy.GetComponent<EnemyBall>();
            if (eb != null) eb.Stop();
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
