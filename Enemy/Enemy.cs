
//using UnityEngine;
//using System;

//public class Enemy : MonoBehaviour
//{

//    [Header("敌人属性")]
//    public string enemyName;
//    public int maxHealth = 100;
//    public int currentHealth;
//    public int damageToPlayer = 1; // 到达终点时对玩家造成的伤害
//    public int moneyReward = 10;   // 击败后获得的金钱奖励

//    [Header("移动引用")]
//    public EnemyMovement movement;

//    //[Header("事件")]
//    public event Action<Enemy> OnEnemyDied;     // 敌人死亡事件
//    public event Action<Enemy> OnEnemyReachedEnd; // 到达终点事件
//    public event Action<Enemy, int> OnEnemyDamaged; // 受到伤害事件

//    void Start()
//    {
//        InitializeEnemy();
//    }

//    void InitializeEnemy()
//    {
//        currentHealth = maxHealth;

//        // 获取移动组件引用
//        if (movement == null)
//        {
//            movement = GetComponent<EnemyMovement>();
//        }
//    }

//    // 受到伤害
//    public void TakeDamage(int damage)
//    {
//        if (currentHealth <= 0) return; // 已经死亡

//        currentHealth -= damage;

//        // 触发受伤事件
//        OnEnemyDamaged?.Invoke(this, damage);


//        // 检查是否死亡
//        if (currentHealth <= 0)
//        {
//            Die();
//        }
//        else
//        {
//            // 受伤效果（可选）
//            OnHurt();
//        }
//    }

//    // 受伤效果
//    void OnHurt()
//    {
//        // 可以添加受伤闪烁效果
//        StartCoroutine(HurtFlash());
//    }

//    System.Collections.IEnumerator HurtFlash()
//    {
//        Renderer renderer = GetComponent<Renderer>();
//        if (renderer != null)
//        {
//            Color originalColor = renderer.material.color;
//            renderer.material.color = Color.red;
//            yield return new WaitForSeconds(0.1f);
//            renderer.material.color = originalColor;
//        }
//    }

//    // 死亡
//    void Die()
//    {
//        // 触发死亡事件
//        OnEnemyDied?.Invoke(this);

//        // 死亡效果
//        OnDeath();

//        // 销毁敌人
//        Destroy(gameObject, 0.1f); // 稍微延迟以便播放效果

//        Debug.Log($"{enemyName} 被击败！奖励 {moneyReward} 金钱");
//    }

//    // 死亡效果
//    void OnDeath()
//    {
//        // 可以添加死亡动画、音效、粒子效果等
//        // 例如：播放爆炸粒子、死亡动画等
//    }

//    // 到达终点
//    public void ReachedDestination()
//    {
//        // 触发到达终点事件
//        OnEnemyReachedEnd?.Invoke(this);

//        // 对玩家造成伤害
//        if (GameManager.instance != null)
//        {
//            GameManager.instance.TakeDamage(damageToPlayer);
//        }

//        // 销毁敌人
//        Destroy(gameObject);

//        Debug.Log($"{enemyName} 到达终点！玩家受到 {damageToPlayer} 点伤害");
//    }

//    // 设置敌人数据
//    public void SetEnemyData(EnemyData data)
//    {
//        enemyName = data.enemyName;
//        maxHealth = data.health;
//        currentHealth = data.health;
//        damageToPlayer = data.damageToPlayer;
//        moneyReward = data.moneyReward;
//        // 可以设置移动速度等
//        if (movement != null)
//        {
//            movement.moveSpeed = data.moveSpeed;
//        }
//    }

//    // 可视化生命值（在Scene视图中显示）
//    void OnDrawGizmos()
//    {
//        // 绘制生命值条
//        DrawHealthBar();
//    }

//    void DrawHealthBar()
//    {
//#if UNITY_EDITOR
//        if (Application.isPlaying)
//        {
//            Vector3 position = transform.position + Vector3.up * 2f;
//            float healthPercent = (float)currentHealth / maxHealth;

//            // 绘制背景条
//            UnityEditor.Handles.color = Color.red;
//            UnityEditor.Handles.DrawSolidRectangleWithOutline(
//                new Rect(position.x - 1f, position.y, 2f, 0.2f),
//                new Color(1, 0, 0, 0.2f),
//                Color.red
//            );

//            // 绘制当前生命值
//            UnityEditor.Handles.color = Color.green;
//            UnityEditor.Handles.DrawSolidRectangleWithOutline(
//                new Rect(position.x - 1f, position.y, 2f * healthPercent, 0.2f),
//                new Color(0, 1, 0, 0.5f),
//                Color.green
//            );

//            // 显示生命值文本
//            UnityEditor.Handles.Label(position + Vector3.up * 0.3f, $"{currentHealth}/{maxHealth}");
//        }
//#endif
//    }


//}

using UnityEngine;
using System;

public class Enemy : MonoBehaviour
{

    [Header("敌人属性")]
    public string enemyName;
    public int maxHealth = 100;
    public int currentHealth;
    public int damageToPlayer = 1; // 到达终点时对玩家造成的伤害
    public int moneyReward = 10;   // 击败后获得的金钱奖励

    [Header("移动引用")]
    public EnemyMovement movement;

    //[Header("事件")]
    public event Action<Enemy> OnEnemyDied;     // 敌人死亡事件
    public event Action<Enemy> OnEnemyReachedEnd; // 到达终点事件
    public event Action<Enemy, int> OnEnemyDamaged; // 受到伤害事件

    void Start()
    {
        InitializeEnemy();
    }

    void InitializeEnemy()
    {
        currentHealth = maxHealth;

        // 获取移动组件引用
        if (movement == null)
        {
            movement = GetComponent<EnemyMovement>();
        }
    }

    // 受到伤害
    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return; // 已经死亡

        currentHealth -= damage;

        // 触发受伤事件
        OnEnemyDamaged?.Invoke(this, damage);


        // 检查是否死亡
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // 受伤效果（可选）
            OnHurt();
        }
    }

    // 受伤效果
    void OnHurt()
    {
        // 可以添加受伤闪烁效果
        StartCoroutine(HurtFlash());
    }

    System.Collections.IEnumerator HurtFlash()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            Color originalColor = renderer.material.color;
            renderer.material.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            renderer.material.color = originalColor;
        }
    }

    // 死亡
    void Die()
    {
        OnEnemyDied?.Invoke(this);
        OnDeath();
        // 通知 GameManager 增加消灭数
        if (GameManager.instance != null)
            GameManager.instance.AddDefeatedEnemy();
        Destroy(gameObject, 0.1f);
        Debug.Log($"{enemyName} 被击败！奖励 {moneyReward} 金钱");
    }

    // 到达终点（无需修改，已调用 TakeDamage）
    public void ReachedDestination()
    {
        OnEnemyReachedEnd?.Invoke(this);
        if (GameManager.instance != null)
        {
            GameManager.instance.TakeDamage(damageToPlayer);
            GameManager.instance.AddDefeatedEnemy(); // 敌人到达终点也计入消灭数
        }
        Destroy(gameObject);
        Debug.Log($"{enemyName} 到达终点！玩家受到 {damageToPlayer} 点伤害");
    }

    // 死亡效果
    void OnDeath()
    {
        // 可以添加死亡动画、音效、粒子效果等
        // 例如：播放爆炸粒子、死亡动画等
    }


    // 设置敌人数据
    public void SetEnemyData(EnemyData data)
    {
        enemyName = data.enemyName;
        maxHealth = data.health;
        currentHealth = data.health;
        damageToPlayer = data.damageToPlayer;
        moneyReward = data.moneyReward;
        // 可以设置移动速度等
        if (movement != null)
        {
            movement.moveSpeed = data.moveSpeed;
        }
    }

    // 可视化生命值（在Scene视图中显示）
    void OnDrawGizmos()
    {
        // 绘制生命值条
        DrawHealthBar();
    }

    void DrawHealthBar()
    {
#if UNITY_EDITOR
        if (Application.isPlaying)
        {
            Vector3 position = transform.position + Vector3.up * 2f;
            float healthPercent = (float)currentHealth / maxHealth;

            // 绘制背景条
            UnityEditor.Handles.color = Color.red;
            UnityEditor.Handles.DrawSolidRectangleWithOutline(
                new Rect(position.x - 1f, position.y, 2f, 0.2f),
                new Color(1, 0, 0, 0.2f),
                Color.red
            );

            // 绘制当前生命值
            UnityEditor.Handles.color = Color.green;
            UnityEditor.Handles.DrawSolidRectangleWithOutline(
                new Rect(position.x - 1f, position.y, 2f * healthPercent, 0.2f),
                new Color(0, 1, 0, 0.5f),
                Color.green
            );

            // 显示生命值文本
            UnityEditor.Handles.Label(position + Vector3.up * 0.3f, $"{currentHealth}/{maxHealth}");
        }
#endif
    }


}