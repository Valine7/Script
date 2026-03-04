
using UnityEngine;
using Spine.Unity;

public class Operator : MonoBehaviour
{
    [Header("干员属性")]
    public string operatorName;
    public OperatorType operatorType;
    public int deploymentCost;
    public int attackRange = 2;
    public int attack = 10;
    public float attackInterval = 2f;

    [Header("Spine动画")]
    public SkeletonAnimation skeletonAnimation; // 拖拽赋值或自动获取
    [SpineAnimation] public string deployAnimationName = "Start";
    [SpineAnimation] public string idleAnimationName = "Idle";

    //[Header("运行时状态")]
    public DeployableTile CurrentTile { get; set; }
    public bool IsDeployed { get; set; }

    private float lastAttackTime;
    private Enemy currentTarget;
    public bool isPreview = false; // 是否是预览模式


    void Awake()
    {
        if (skeletonAnimation == null)
            skeletonAnimation = GetComponent<SkeletonAnimation>();
    }

    void Start()
    {
        if (isPreview)
        {
            // 预览模式：播放 Default 动画（循环）
            if (skeletonAnimation != null)
                skeletonAnimation.AnimationState.SetAnimation(0, "Default", true);
        }
        else
        {
            PlayDeployAnimation(); // 部署模式：播放 Start → Idle
        }
    }



    void PlayDeployAnimation()
    {
        if (skeletonAnimation == null)
        {
            Debug.LogError($"干员 {operatorName} 的 SkeletonAnimation 组件未找到！");
            return;
        }

        if (skeletonAnimation.AnimationState == null)
        {
            Debug.LogError("AnimationState 为空！");
            return;
        }

        // 使用 Inspector 中配置的动画名称
        if (string.IsNullOrEmpty(deployAnimationName))
        {
            Debug.LogWarning("部署动画名称为空，跳过部署动画");
            // 直接播放 Idle
            skeletonAnimation.AnimationState.SetAnimation(0, idleAnimationName, true);
            return;
        }

        var track = skeletonAnimation.AnimationState.SetAnimation(0, deployAnimationName, false);
        if (track == null)
        {
            Debug.LogError($"找不到部署动画 '{deployAnimationName}'，请检查名称是否正确");
            return;
        }

        track.Complete += entry =>
        {
            if (!string.IsNullOrEmpty(idleAnimationName))
            {
                skeletonAnimation.AnimationState.SetAnimation(0, idleAnimationName, true);
            }
        };
    }

    void InitializeOperator()
    {
        IsDeployed = true; // 假设部署后即为部署状态
    }



    void Update()
    {
        if (IsDeployed)
        {
            FindTarget();
            if (currentTarget != null && Time.time - lastAttackTime >= attackInterval)
            {
                Attack();
            }
        }
    }

    void FindTarget()
    {
        Collider[] enemiesInRange = Physics.OverlapSphere(transform.position, attackRange, LayerMask.GetMask("Enemy"));
        if (enemiesInRange.Length > 0)
        {
            currentTarget = enemiesInRange[0].GetComponent<Enemy>();
        }
        else
        {
            currentTarget = null;
        }
    }

    void Attack()
    {
        if (currentTarget != null)
        {
            currentTarget.TakeDamage(attack);
            lastAttackTime = Time.time;
            OnAttack();
        }
    }

    protected virtual void OnAttack()
    {
        // 可在此播放攻击动画
    }

    public void Retreat()
    {
        if (CurrentTile != null)
        {
            CurrentTile.RemoveOperator();
        }
        IsDeployed = false;
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (DeploymentManager.instance != null)
        {
            DeploymentManager.instance.OnOperatorDestroyed(this);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (IsDeployed)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}