
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("初始值")]
    public int initialPlayerLife = 3;
    public int initialPlayerMoney = 100;

    [Header("当前游戏状态")]
    public int playerLife;
    public int playerMoney;

    [Header("UI 引用")]
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI enemyCountText;
    public TextMeshProUGUI lifeText;

    private float elapsedTime = 0f;
    private int totalEnemies = 0;
    private int defeatedEnemies = 0;

    // 倍速控制相关
    private float currentSpeed = 1f;
    private float speedBeforePause = 1f;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
            // 初始化当前值
            playerLife = initialPlayerLife;
            playerMoney = initialPlayerMoney;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateLifeUI();
        UpdateEnemyCountUI();
        UpdateTimeUI();
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        UpdateTimeUI();
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 重置状态
        elapsedTime = 0f;
        playerLife = initialPlayerLife;
        playerMoney = initialPlayerMoney;

        // 重新查找 UI 组件（根据实际路径调整）
        GameObject canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            timeText = canvas.transform.Find("GameMassage/TimeText")?.GetComponent<TextMeshProUGUI>();
            enemyCountText = canvas.transform.Find("GameMassage/Enemy/EnemyCountText")?.GetComponent<TextMeshProUGUI>();
            lifeText = canvas.transform.Find("GameMassage/HP/LifeText")?.GetComponent<TextMeshProUGUI>();
        }

        // 更新 UI
        UpdateLifeUI();
        UpdateEnemyCountUI();
        UpdateTimeUI();
    }

    // 设置游戏速度
    public void SetGameSpeed(float speed)
    {
        currentSpeed = speed;
        Time.timeScale = speed;
    }

    public void PauseGame()
    {
        if (!Mathf.Approximately(Time.timeScale, 0f))
        {
            speedBeforePause = Time.timeScale;
            Time.timeScale = 0f;
        }
    }

    public void ResumeGame()
    {
        if (Mathf.Approximately(Time.timeScale, 0f))
        {
            Time.timeScale = speedBeforePause;
        }
    }

    public void TogglePause()
    {
        if (Mathf.Approximately(Time.timeScale, 0f))
            ResumeGame();
        else
            PauseGame();
    }

    public void SetTotalEnemies(int total)
    {
        totalEnemies = total;
        defeatedEnemies = 0;
        UpdateEnemyCountUI();
    }

    public void AddDefeatedEnemy()
    {
        defeatedEnemies++;
        UpdateEnemyCountUI();
    }

    public void TakeDamage(int damage)
    {
        playerLife -= damage;
        UpdateLifeUI();
        if (playerLife <= 0) GameOver();
    }

    void UpdateTimeUI()
    {
        if (timeText != null)
        {
            int minutes = Mathf.FloorToInt(elapsedTime / 60);
            int seconds = Mathf.FloorToInt(elapsedTime % 60);
            timeText.text = $"{minutes:00}:{seconds:00}";
        }
    }

    void UpdateEnemyCountUI()
    {
        if (enemyCountText != null)
            enemyCountText.text = $"{defeatedEnemies}/{totalEnemies}";
    }

    void UpdateLifeUI()
    {
        if (lifeText != null)
            lifeText.text = playerLife.ToString();
    }

    void GameOver()
    {
        Debug.Log("游戏结束！");
    }
}