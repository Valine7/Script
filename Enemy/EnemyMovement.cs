
using System;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class EnemyMovement : Enemy
{
    [Header("移动设置")]
    public float moveSpeed = 2f;
    public float rotationSpeed = 10f;

    [Header("路径系统引用")]
    public WaypointSystem waypointSystem; // 指定使用的路径系统

    [Header("运行时状态")]
    private int currentWaypointIndex = 0;
    private bool hasReachedEnd = false;

    [Header("旋转控制")]
    private Quaternion targetRotation;
    private bool isRotating = false;
    private float rotationProgress = 0f;
    private Quaternion startRotation;

    // 敌人事件
    public event Action OnEnemyDestroyed; // 敌人销毁事件


    // Enemy 组件引用
    private Enemy enemy;

    void Start()
    {
        // 获取 Enemy 组件
        enemy = GetComponent<Enemy>();
        if (enemy == null)
        {
            Debug.LogError($"{gameObject.name}: 没有找到 Enemy 组件！");
        }

        InitializeMovement();
    }

    // 公开的初始化方法，供生成器调用
    public void InitializeMovement()
    {
        // 检查路径系统引用
        if (waypointSystem == null)
        {
            Debug.LogError($"{gameObject.name}: 未指定路径系统！");
            return;
        }

        // 检查路径点
        if (waypointSystem.GetWaypointCount() > 0)
        {
            // 设置初始位置到第一个路径点
            transform.position = waypointSystem.GetStartPosition();

            // 重置路径索引
            currentWaypointIndex = 0;
            hasReachedEnd = false;

            // 如果有第二个路径点，面向它
            if (waypointSystem.GetWaypointCount() > 1)
            {
                Transform nextWaypoint = waypointSystem.GetWaypoint(1);
                LookAtWaypoint(nextWaypoint);
            }

            Debug.Log($"{gameObject.name}: 已初始化到路径系统 '{waypointSystem.gameObject.name}'");
        }
        else
        {
            Debug.LogError($"{gameObject.name}: 路径系统 '{waypointSystem.gameObject.name}' 没有有效的路径点！");
        }

        targetRotation = transform.rotation;
    }

    void Update()
    {
        if (hasReachedEnd) return;

        MoveAlongPath();

        // 精确的平滑旋转
        if (isRotating)
        {
            rotationProgress += rotationSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, rotationProgress);

            if (rotationProgress >= 1f)
            {
                transform.rotation = targetRotation;
                isRotating = false;
                rotationProgress = 0f;
            }
        }
    }

    void MoveAlongPath()
    {
        // 检查路径系统有效性
        if (waypointSystem == null ||
            currentWaypointIndex >= waypointSystem.GetWaypointCount())
        {
            ReachedDestination();
            return;
        }

        Transform targetWaypoint = waypointSystem.GetWaypoint(currentWaypointIndex);
        if (targetWaypoint == null)
        {
            Debug.LogWarning($"{gameObject.name}: 路径点 {currentWaypointIndex} 为空，跳过");
            currentWaypointIndex++;
            return;
        }

        // 计算方向并移动
        Vector3 direction = (targetWaypoint.position - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;

        // 检查是否到达路径点
        float distanceToWaypoint = Vector3.Distance(transform.position, targetWaypoint.position);
        if (distanceToWaypoint < 0.1f)
        {
            currentWaypointIndex++;

            // 更新到下一个路径点时，立即开始旋转
            if (currentWaypointIndex < waypointSystem.GetWaypointCount())
            {
                Transform nextWaypoint = waypointSystem.GetWaypoint(currentWaypointIndex);
                LookAtWaypoint(nextWaypoint);
            }

            if (currentWaypointIndex >= waypointSystem.GetWaypointCount())
            {
                ReachedDestination();
            }
        }
    }

    void LookAtWaypoint(Transform waypoint)
    {
        if (waypoint == null) return;

        Vector3 direction = (waypoint.position - transform.position).normalized;
        direction.y = 0;

        if (direction == Vector3.zero) return;

        float xDelta = direction.x;

        if (xDelta > 0.01f) // 下一个路径点在X轴正方向
        {
            StartRotation(Quaternion.Euler(0, 0, 0));
        }
        else if (xDelta < -0.01f) // 下一个路径点在X轴负方向
        {
            StartRotation(Quaternion.Euler(0, 180, 0));
        }
    }

    void StartRotation(Quaternion newTargetRotation)
    {
        targetRotation = newTargetRotation;
        startRotation = transform.rotation;
        isRotating = true;
        rotationProgress = 0f;
    }

    void ReachedDestination()
    {
        if (hasReachedEnd) return;

        hasReachedEnd = true;

        // 通知 Enemy 组件到达终点
        if (enemy != null)
        {
            enemy.ReachedDestination();
        }
        else
        {
            // 如果没有 Enemy 组件，使用旧逻辑
            Debug.Log($"{gameObject.name}: 到达终点！");

            if (GameManager.instance != null)
            {
                GameManager.instance.TakeDamage(1);
            }

            Destroy(gameObject);
        }


    }

    // 敌人被攻击销毁
    public void TakeDamage(int damage)
    {
        // 这里可以添加敌人的生命值逻辑
        // 当生命值 <= 0 时调用 DestroyEnemy()
        DestroyEnemy();
    }

    // 销毁敌人
    void DestroyEnemy()
    {
        // 触发敌人销毁事件
        OnEnemyDestroyed?.Invoke();
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        // 清理事件订阅
        OnEnemyDestroyed = null;
    }

    // 调试可视化
    void OnDrawGizmos()
    {
        // 绘制当前朝向
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, transform.forward * 1f);

        // 绘制目标朝向（如果正在旋转）
        if (isRotating)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawRay(transform.position, targetRotation * Vector3.forward * 1f);
        }

        // 显示当前路径信息
#if UNITY_EDITOR
        string pathInfo = waypointSystem != null ?
            $"路径: {waypointSystem.gameObject.name}\n点: {currentWaypointIndex}/{waypointSystem.GetWaypointCount()}" :
            "无路径系统";
        UnityEditor.Handles.Label(transform.position + Vector3.up * 1f, pathInfo);
#endif
    }
}