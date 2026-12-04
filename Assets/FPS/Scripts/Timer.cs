using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.FPS.Game;

public class Timer : MonoBehaviour
{
    public static Timer Instance { get; private set; }

    [Header("UI Reference")]
    public TextMeshProUGUI timerText;

    private static float s_RunTime;
    private static bool s_RunHasStarted;
    private bool m_IsRunning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "MainScene" || !s_RunHasStarted)
        {
            s_RunTime = 0f;
            s_RunHasStarted = true;
        }

        if (timerText == null)
            CreateTimerUI();

        UpdateUI();
        EventManager.AddListener<AllObjectivesCompletedEvent>(OnObjectivesCompleted);
        EventManager.AddListener<PlayerDeathEvent>(OnPlayerDeath);
        StartTimer();
    }

    private void OnDestroy()
    {
        EventManager.RemoveListener<AllObjectivesCompletedEvent>(OnObjectivesCompleted);
        EventManager.RemoveListener<PlayerDeathEvent>(OnPlayerDeath);

        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        if (!m_IsRunning)
            return;

        s_RunTime += Time.deltaTime;
        UpdateUI();
    }

    public void StartTimer() => m_IsRunning = true;

    public void StopTimer() => m_IsRunning = false;

    public void ResetTimer()
    {
        s_RunTime = 0f;
        s_RunHasStarted = true;
        UpdateUI();
    }

    private void OnObjectivesCompleted(AllObjectivesCompletedEvent evt)
    {
        StopTimer(true);
    }

    private void OnPlayerDeath(PlayerDeathEvent evt)
    {
        StopTimer(false);
        s_RunHasStarted = false;
    }

    public void StopTimer(bool isVictory = false)
    {
        m_IsRunning = false;

        if (!isVictory)
            return;

        PlayerPrefs.SetFloat("LastSpeedrunTime", s_RunTime);

        // Only a completed final level can set the record for the whole run.
        if (SceneManager.GetActiveScene().name == "LunarLandscape3D")
        {
            float bestTime = PlayerPrefs.GetFloat("BestSpeedrunTime", float.MaxValue);
            if (s_RunTime < bestTime)
                PlayerPrefs.SetFloat("BestSpeedrunTime", s_RunTime);

            s_RunHasStarted = false;
        }

        PlayerPrefs.Save();
    }

    private void CreateTimerUI()
    {
        Canvas canvas = null;
        Canvas[] canvases = FindObjectsOfType<Canvas>();
        foreach (Canvas candidate in canvases)
        {
            if (candidate.renderMode != RenderMode.WorldSpace)
            {
                canvas = candidate;
                break;
            }
        }

        if (canvas == null)
        {
            Debug.LogWarning("Timer UI could not find a Canvas in this scene.", this);
            return;
        }

        GameObject timerObject = new GameObject("SpeedrunTimer", typeof(RectTransform), typeof(TextMeshProUGUI));
        timerObject.transform.SetParent(canvas.transform, false);

        RectTransform rectTransform = timerObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0f, 0.5f);
        rectTransform.anchorMax = new Vector2(0f, 0.5f);
        rectTransform.pivot = new Vector2(0f, 0.5f);
        rectTransform.anchoredPosition = new Vector2(24f, 0f);
        rectTransform.sizeDelta = new Vector2(220f, 50f);

        timerText = timerObject.GetComponent<TextMeshProUGUI>();
        timerText.font = TMP_Settings.defaultFontAsset;
        timerText.fontSize = 36f;
        timerText.color = Color.white;
        timerText.alignment = TextAlignmentOptions.TopLeft;
        timerText.raycastTarget = false;
    }

    private void UpdateUI()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(s_RunTime / 60f);
        int seconds = Mathf.FloorToInt(s_RunTime % 60f);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
