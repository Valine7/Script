

//using UnityEngine;
//using UnityEngine.Events;
//using System.Collections;
//using System.Collections.Generic;

//[System.Serializable]
//public class EnemySpawnConfig
//{
//    [Header("敌人生成配置")]
//    public GameObject enemyPrefab; // 敌人预制体
//    public int spawnCount = 1; // 生成数量
//    public float initialDelay = 0f; // 初始延迟（游戏开始后多少秒开始生成）
//    public float spawnInterval = 1f; // 生成间隔（同一配置内敌人之间的间隔）
//    public WaypointSystem waypointSystem; // 使用的路径系统
//}

//public class EnemySpawner : MonoBehaviour
//{
//    [Header("敌人生成配置列表")]
//    public List<EnemySpawnConfig> enemySpawnConfigs = new List<EnemySpawnConfig>();

//    [Header("波次设置")]
//    public int totalWaves = 1; // 总波次数
//    public float waveInterval = 10f; // 波次间隔
//    public bool autoStart = true; // 是否自动开始

//    [Header("事件")]
//    public UnityEvent onSpawningStarted; // 生成开始事件
//    public UnityEvent onWaveStarted; // 波次开始事件
//    public UnityEvent onEnemySpawned; // 敌人生成事件
//    public UnityEvent onWaveCompleted; // 波次完成事件
//    public UnityEvent onSpawningCompleted; // 所有生成完成事件

//    [Header("状态")]
//    [SerializeField] private int currentWave = 0;
//    [SerializeField] private int totalSpawnedCount = 0;
//    [SerializeField] private bool isSpawning = false;
//    [SerializeField] private bool isCompleted = false;
//    [SerializeField] private int activeEnemies = 0;

//    // 公共属性，供其他脚本访问
//    public int CurrentWave => currentWave;
//    public int TotalSpawnedCount => totalSpawnedCount;
//    public bool IsSpawning => isSpawning;
//    public bool IsCompleted => isCompleted;
//    public int ActiveEnemies => activeEnemies;

//    void Start()
//    {
//        // 验证必要组件
//        if (!ValidateComponents())
//            return;

//        if (autoStart)
//        {
//            StartSpawning();
//        }
//    }

//    bool ValidateComponents()
//    {
//        if (enemySpawnConfigs.Count == 0)
//        {
//            Debug.LogError("没有配置敌人生成！");
//            return false;
//        }

//        // 检查每个配置
//        foreach (var config in enemySpawnConfigs)
//        {
//            if (config.enemyPrefab == null)
//            {
//                Debug.LogError("有未指定敌人预制体的配置！");
//                return false;
//            }

//            if (config.waypointSystem == null)
//            {
//                Debug.LogError($"敌人 {config.enemyPrefab.name} 没有指定路径系统！");
//                return false;
//            }

//            if (config.waypointSystem.GetWaypointCount() == 0)
//            {
//                Debug.LogError($"路径系统 {config.waypointSystem.gameObject.name} 没有有效的路径点！");
//                return false;
//            }
//        }

//        return true;
//    }

//    public void StartSpawning()
//    {
//        if (isSpawning || isCompleted)
//            return;

//        StartCoroutine(SpawnWavesRoutine());
//    }

//    IEnumerator SpawnWavesRoutine()
//    {
//        isSpawning = true;
//        isCompleted = false;

//        // 触发生成开始事件
//        onSpawningStarted?.Invoke();

//        // 生成所有波次
//        while (currentWave < totalWaves)
//        {
//            yield return StartCoroutine(SpawnSingleWaveRoutine());

//            currentWave++;

//            // 如果还有下一波，等待间隔
//            if (currentWave < totalWaves)
//            {
//                yield return new WaitForSeconds(waveInterval);
//            }
//        }

//        // 所有波次生成完成
//        isSpawning = false;
//        isCompleted = true;

//        // 触发所有生成完成事件
//        onSpawningCompleted?.Invoke();

//        Debug.Log($"所有敌人生成完成，共生成 {totalSpawnedCount} 个敌人，{currentWave} 波次");
//    }

//    IEnumerator SpawnSingleWaveRoutine()
//    {
//        // 触发波次开始事件
//        onWaveStarted?.Invoke();
//        Debug.Log($"开始第 {currentWave + 1} 波敌人生成");

//        // 为每个配置启动独立的生成协程
//        List<Coroutine> spawnCoroutines = new List<Coroutine>();

//        foreach (var config in enemySpawnConfigs)
//        {
//            if (config.spawnCount > 0)
//            {
//                Coroutine coroutine = StartCoroutine(SpawnEnemiesForConfig(config));
//                spawnCoroutines.Add(coroutine);
//            }
//        }

//        // 等待所有配置的敌人生成完成
//        foreach (Coroutine coroutine in spawnCoroutines)
//        {
//            yield return coroutine;
//        }

//        // 触发波次完成事件
//        onWaveCompleted?.Invoke();
//        Debug.Log($"第 {currentWave + 1} 波敌人生成完成");
//    }

//    IEnumerator SpawnEnemiesForConfig(EnemySpawnConfig config)
//    {
//        // 等待该配置的初始延迟
//        if (config.initialDelay > 0)
//        {
//            yield return new WaitForSeconds(config.initialDelay);
//        }

//        // 生成指定数量的敌人
//        for (int i = 0; i < config.spawnCount; i++)
//        {
//            SpawnSingleEnemy(config.enemyPrefab, config.waypointSystem);
//            totalSpawnedCount++;
//            activeEnemies++;

//            // 触发敌人生成事件
//            onEnemySpawned?.Invoke();

//            // 如果不是最后一个敌人，等待配置的间隔时间
//            if (i < config.spawnCount - 1 && config.spawnInterval > 0)
//            {
//                yield return new WaitForSeconds(config.spawnInterval);
//            }
//        }
//    }

//    void SpawnSingleEnemy(GameObject enemyPrefab, WaypointSystem waypointSystem)
//    {
//        Vector3 spawnPosition = waypointSystem.GetStartPosition();
//        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

//        // 设置敌人的路径系统
//        EnemyMovement enemyMovement = newEnemy.GetComponent<EnemyMovement>();
//        if (enemyMovement != null)
//        {
//            enemyMovement.waypointSystem = waypointSystem;
//            enemyMovement.OnEnemyDestroyed += OnEnemyDestroyed; // 订阅敌人销毁事件

//            // 重新初始化敌人的移动系统
//            enemyMovement.InitializeMovement();
//        }
//        else
//        {
//            Debug.LogError($"生成的敌人 {enemyPrefab.name} 没有 EnemyMovement 组件！");
//        }

//        // 设置敌人名称以便识别
//        newEnemy.name = $"{enemyPrefab.name}_{totalSpawnedCount}";

//        Debug.Log($"生成敌人 {newEnemy.name}，使用路径 {waypointSystem.gameObject.name}");
//    }

//    // 敌人销毁时的回调
//    void OnEnemyDestroyed()
//    {
//        activeEnemies--;

//        // 检查是否所有敌人都被消灭
//        if (isCompleted && activeEnemies <= 0)
//        {
//            Debug.Log("所有敌人都已被消灭！");
//        }
//    }

//    // 重置生成器状态
//    public void ResetSpawner()
//    {
//        StopAllCoroutines();
//        currentWave = 0;
//        totalSpawnedCount = 0;
//        activeEnemies = 0;
//        isSpawning = false;
//        isCompleted = false;
//    }

//    // 手动开始下一波
//    [ContextMenu("开始下一波")]
//    public void StartNextWave()
//    {
//        if (!isSpawning && !isCompleted)
//        {
//            StartSpawning();
//        }
//        else if (currentWave < totalWaves)
//        {
//            StartCoroutine(SpawnSingleWaveRoutine());
//            currentWave++;
//        }
//        else
//        {
//            Debug.LogWarning("所有波次已完成！");
//        }
//    }

//    // 手动生成一个指定类型的敌人（用于测试）
//    [ContextMenu("测试生成第一个配置的敌人")]
//    public void SpawnEnemyManually()
//    {
//        if (enemySpawnConfigs.Count > 0)
//        {
//            var config = enemySpawnConfigs[0];
//            SpawnSingleEnemy(config.enemyPrefab, config.waypointSystem);
//            totalSpawnedCount++;
//            activeEnemies++;
//            onEnemySpawned?.Invoke();
//        }
//        else
//        {
//            Debug.LogWarning("没有配置敌人生成！");
//        }
//    }

//    void OnDrawGizmos()
//    {
//        Gizmos.color = isCompleted ? Color.green : (isSpawning ? Color.yellow : Color.magenta);
//        Gizmos.DrawWireCube(transform.position, Vector3.one);

//#if UNITY_EDITOR
//        string status = isCompleted ? "已完成" : (isSpawning ? "生成中" : "等待中");
//        string info = $"多敌人生成器\n状态: {status}\n波次: {currentWave}/{totalWaves}\n活跃敌人: {activeEnemies}";
//        UnityEditor.Handles.Label(transform.position + Vector3.up * 1.5f, info);
//#endif
//    }
//}


using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class EnemySpawnConfig
{
    [Header("敌人生成配置")]
    public GameObject enemyPrefab; // 敌人预制体
    public int spawnCount = 1; // 生成数量
    public float initialDelay = 0f; // 初始延迟（游戏开始后多少秒开始生成）
    public float spawnInterval = 1f; // 生成间隔（同一配置内敌人之间的间隔）
    public WaypointSystem waypointSystem; // 使用的路径系统
}

public class EnemySpawner : MonoBehaviour
{
    [Header("敌人生成配置列表")]
    public List<EnemySpawnConfig> enemySpawnConfigs = new List<EnemySpawnConfig>();

    [Header("波次设置")]
    public int totalWaves = 1; // 总波次数
    public float waveInterval = 10f; // 波次间隔
    public bool autoStart = true; // 是否自动开始

    [Header("事件")]
    public UnityEvent onSpawningStarted; // 生成开始事件
    public UnityEvent onWaveStarted; // 波次开始事件
    public UnityEvent onEnemySpawned; // 敌人生成事件
    public UnityEvent onWaveCompleted; // 波次完成事件
    public UnityEvent onSpawningCompleted; // 所有生成完成事件

    [Header("状态")]
    [SerializeField] private int currentWave = 0;
    [SerializeField] private int totalSpawnedCount = 0;
    [SerializeField] private bool isSpawning = false;
    [SerializeField] private bool isCompleted = false;
    [SerializeField] private int activeEnemies = 0;

    [Header("游戏内信息")]
    public TextMeshProUGUI enemyCountText; // 拖拽UI文本，显示格式 "已销毁/总数"

    private int totalEnemiesInLevel; // 总敌人数
    private int destroyedEnemies;    // 已销毁敌人数

    // 公共属性，供其他脚本访问
    public int CurrentWave => currentWave;
    public int TotalSpawnedCount => totalSpawnedCount;
    public bool IsSpawning => isSpawning;
    public bool IsCompleted => isCompleted;
    public int ActiveEnemies => activeEnemies;

    void Start()
    {
        CalculateTotalEnemies();
        if (GameManager.instance != null)
            GameManager.instance.SetTotalEnemies(totalEnemiesInLevel);

        if (!ValidateComponents())
            return;

        if (autoStart)
        {
            StartSpawning();
        }
    }

    void CalculateTotalEnemies()
    {
        totalEnemiesInLevel = 0;
        foreach (var config in enemySpawnConfigs)
        {
            totalEnemiesInLevel += config.spawnCount;
        }
        totalEnemiesInLevel *= totalWaves; // 如果每波配置相同，否则需更精确计算
    }

    bool ValidateComponents()
    {
        if (enemySpawnConfigs.Count == 0)
        {
            Debug.LogError("没有配置敌人生成！");
            return false;
        }

        // 检查每个配置
        foreach (var config in enemySpawnConfigs)
        {
            if (config.enemyPrefab == null)
            {
                Debug.LogError("有未指定敌人预制体的配置！");
                return false;
            }

            if (config.waypointSystem == null)
            {
                Debug.LogError($"敌人 {config.enemyPrefab.name} 没有指定路径系统！");
                return false;
            }

            if (config.waypointSystem.GetWaypointCount() == 0)
            {
                Debug.LogError($"路径系统 {config.waypointSystem.gameObject.name} 没有有效的路径点！");
                return false;
            }
        }

        return true;
    }

    public void StartSpawning()
    {
        if (isSpawning || isCompleted)
            return;

        StartCoroutine(SpawnWavesRoutine());
    }

    IEnumerator SpawnWavesRoutine()
    {
        isSpawning = true;
        isCompleted = false;

        // 触发生成开始事件
        onSpawningStarted?.Invoke();

        // 生成所有波次
        while (currentWave < totalWaves)
        {
            yield return StartCoroutine(SpawnSingleWaveRoutine());

            currentWave++;

            // 如果还有下一波，等待间隔
            if (currentWave < totalWaves)
            {
                yield return new WaitForSeconds(waveInterval);
            }
        }

        // 所有波次生成完成
        isSpawning = false;
        isCompleted = true;

        // 触发所有生成完成事件
        onSpawningCompleted?.Invoke();

        Debug.Log($"所有敌人生成完成，共生成 {totalSpawnedCount} 个敌人，{currentWave} 波次");
    }

    IEnumerator SpawnSingleWaveRoutine()
    {
        // 触发波次开始事件
        onWaveStarted?.Invoke();
        Debug.Log($"开始第 {currentWave + 1} 波敌人生成");

        // 为每个配置启动独立的生成协程
        List<Coroutine> spawnCoroutines = new List<Coroutine>();

        foreach (var config in enemySpawnConfigs)
        {
            if (config.spawnCount > 0)
            {
                Coroutine coroutine = StartCoroutine(SpawnEnemiesForConfig(config));
                spawnCoroutines.Add(coroutine);
            }
        }

        // 等待所有配置的敌人生成完成
        foreach (Coroutine coroutine in spawnCoroutines)
        {
            yield return coroutine;
        }

        // 触发波次完成事件
        onWaveCompleted?.Invoke();
        Debug.Log($"第 {currentWave + 1} 波敌人生成完成");
    }

    IEnumerator SpawnEnemiesForConfig(EnemySpawnConfig config)
    {
        // 等待该配置的初始延迟
        if (config.initialDelay > 0)
        {
            yield return new WaitForSeconds(config.initialDelay);
        }

        // 生成指定数量的敌人
        for (int i = 0; i < config.spawnCount; i++)
        {
            SpawnSingleEnemy(config.enemyPrefab, config.waypointSystem);
            totalSpawnedCount++;
            activeEnemies++;

            // 触发敌人生成事件
            onEnemySpawned?.Invoke();

            // 如果不是最后一个敌人，等待配置的间隔时间
            if (i < config.spawnCount - 1 && config.spawnInterval > 0)
            {
                yield return new WaitForSeconds(config.spawnInterval);
            }
        }
    }

    void SpawnSingleEnemy(GameObject enemyPrefab, WaypointSystem waypointSystem)
    {
        Vector3 spawnPosition = waypointSystem.GetStartPosition();
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        // 设置敌人的路径系统
        EnemyMovement enemyMovement = newEnemy.GetComponent<EnemyMovement>();
        if (enemyMovement != null)
        {
            enemyMovement.waypointSystem = waypointSystem;
            enemyMovement.InitializeMovement();
        }
        else
        {
            Debug.LogError($"生成的敌人 {enemyPrefab.name} 没有 EnemyMovement 组件！");
        }

        // 订阅 Enemy 的事件
        Enemy enemyComponent = newEnemy.GetComponent<Enemy>();
        if (enemyComponent != null)
        {
            enemyComponent.OnEnemyDied += OnEnemyKilled;          // 死亡时
            enemyComponent.OnEnemyReachedEnd += OnEnemyReached;   // 到达终点时
        }

        newEnemy.name = $"{enemyPrefab.name}_{totalSpawnedCount}";
        Debug.Log($"生成敌人 {newEnemy.name}，使用路径 {waypointSystem.gameObject.name}");
    }

    // 敌人被击杀
    void OnEnemyKilled(Enemy enemy)
    {
        activeEnemies--;
    }

    // 敌人到达终点
    void OnEnemyReached(Enemy enemy)
    {
        activeEnemies--;
    }


    // 重置生成器状态
    public void ResetSpawner()
    {
        StopAllCoroutines();
        currentWave = 0;
        totalSpawnedCount = 0;
        activeEnemies = 0;
        isSpawning = false;
        isCompleted = false;
    }

    // 手动开始下一波
    [ContextMenu("开始下一波")]
    public void StartNextWave()
    {
        if (!isSpawning && !isCompleted)
        {
            StartSpawning();
        }
        else if (currentWave < totalWaves)
        {
            StartCoroutine(SpawnSingleWaveRoutine());
            currentWave++;
        }
        else
        {
            Debug.LogWarning("所有波次已完成！");
        }
    }

    // 手动生成一个指定类型的敌人（用于测试）
    [ContextMenu("测试生成第一个配置的敌人")]
    public void SpawnEnemyManually()
    {
        if (enemySpawnConfigs.Count > 0)
        {
            var config = enemySpawnConfigs[0];
            SpawnSingleEnemy(config.enemyPrefab, config.waypointSystem);
            totalSpawnedCount++;
            activeEnemies++;
            onEnemySpawned?.Invoke();
        }
        else
        {
            Debug.LogWarning("没有配置敌人生成！");
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = isCompleted ? Color.green : (isSpawning ? Color.yellow : Color.magenta);
        Gizmos.DrawWireCube(transform.position, Vector3.one);

#if UNITY_EDITOR
        string status = isCompleted ? "已完成" : (isSpawning ? "生成中" : "等待中");
        string info = $"多敌人生成器\n状态: {status}\n波次: {currentWave}/{totalWaves}\n活跃敌人: {activeEnemies}";
        UnityEditor.Handles.Label(transform.position + Vector3.up * 1.5f, info);
#endif
    }
}