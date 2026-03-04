//using UnityEngine;
//using UnityEngine.EventSystems;

//public class DeployableTile : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
//{
//    [Header("格子设置")]
//    public TileType tileType = TileType.Ground;
//    public bool isOccupied = false;
//    public Operator deployedOperator;

//    [Header("可视化")]
//    public Material normalMaterial;
//    public Material hoverMaterial;
//    public Material validMaterial;
//    public Material invalidMaterial;

//    private Renderer tileRenderer;
//    private bool isHovered = false;
//    private OperatorType currentDragOperatorType;

//    void Start()
//    {
//        tileRenderer = GetComponent<Renderer>();
//        tileRenderer.material = normalMaterial;
//    }

//    void Update()
//    {
//        // 更新可视化状态
//        UpdateVisualState();
//    }

//    void UpdateVisualState()
//    {
//        if (isOccupied)
//        {
//            tileRenderer.material = normalMaterial;
//            return;
//        }

//        if (isHovered)
//        {
//            // 检查当前拖拽的干员类型是否匹配格子类型
//            bool isValid = IsValidForOperatorType(currentDragOperatorType);
//            tileRenderer.material = isValid ? validMaterial : invalidMaterial;
//        }
//        else
//        {
//            tileRenderer.material = normalMaterial;
//        }
//    }

//    public void OnPointerEnter(PointerEventData eventData)
//    {
//        isHovered = true;

//        // 获取当前拖拽的干员类型
//        if (DeploymentManager.instance != null && DeploymentManager.instance.IsDragging)
//        {
//            currentDragOperatorType = DeploymentManager.instance.CurrentDragOperatorType;
//        }
//    }

//    public void OnPointerExit(PointerEventData eventData)
//    {
//        isHovered = false;
//        currentDragOperatorType = OperatorType.Ground; // 重置
//    }

//    public void OnPointerClick(PointerEventData eventData)
//    {
//        if (isOccupied) return;

//        // 尝试部署干员
//        if (DeploymentManager.instance != null)
//        {
//            DeploymentManager.instance.TryDeployOperator(this);
//        }
//    }

//    // 检查格子是否适合指定的干员类型
//    public bool IsValidForOperatorType(OperatorType operatorType)
//    {
//        switch (operatorType)
//        {
//            case OperatorType.Ground:
//                return tileType == TileType.Ground;
//            case OperatorType.Ranged:
//                return tileType == TileType.Ranged;
//            default:
//                return false;
//        }
//    }

//    // 获取干员放置位置（格子正上方）
//    public Vector3 GetDeploymentPosition()
//    {
//        Bounds bounds = GetComponent<Collider>().bounds;
//        // 返回碰撞体顶部中心的世界坐标
//        return new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
//    }

//    // 部署干员
//    public void DeployOperator(Operator operatorInstance)
//    {
//        isOccupied = true;
//        deployedOperator = operatorInstance;

//        // 设置干员位置
//        operatorInstance.transform.position = GetDeploymentPosition();
//        operatorInstance.CurrentTile = this;

//        //Debug.Log($"在{name}部署了干员{operatorInstance.OperatorName}");
//    }

//    // 移除干员
//    public void RemoveOperator()
//    {
//        isOccupied = false;
//        deployedOperator = null;
//    }

//    void OnDrawGizmos()
//    {
//        Collider col = GetComponent<Collider>();
//        if (col == null) return;

//        Gizmos.color = tileType == TileType.Ground ? Color.green : Color.blue;
//        Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
//    }
//}
using UnityEngine;
using UnityEngine.EventSystems;

public class DeployableTile : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("格子设置")]
    public TileType tileType = TileType.Ground;
    public bool isOccupied = false;
    public Operator deployedOperator;

    [Header("可视化")]
    public Material normalMaterial;
    public Material hoverMaterial;
    public Material validMaterial;   // 可部署时的绿色半透明
    public Material invalidMaterial; // 不可部署时的红色半透明

    private Renderer tileRenderer;

    void Start()
    {
        tileRenderer = GetComponent<Renderer>();
        tileRenderer.material = normalMaterial;
    }

    void Update()
    {
        UpdateVisualState();
    }

    void UpdateVisualState()
    {
        if (isOccupied)
        {
            tileRenderer.material = normalMaterial;
            return;
        }

        if (DeploymentManager.instance != null && DeploymentManager.instance.IsDragging)
        {
            // 拖拽中：仅有效格子显示绿色半透明，无效格子显示普通材质
            bool isValid = IsValidForOperatorType(DeploymentManager.instance.CurrentDragOperatorType);
            tileRenderer.material = isValid ? validMaterial : normalMaterial;
        }
        else
        {
            // 非拖拽：根据悬停状态切换材质（可选）
            tileRenderer.material = isHovered ? hoverMaterial : normalMaterial;
        }
    }

    private bool isHovered = false;

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isOccupied) return;
        if (DeploymentManager.instance != null)
        {
            DeploymentManager.instance.TryDeployOperator(this);
        }
    }

    public bool IsValidForOperatorType(OperatorType operatorType)
    {
        switch (operatorType)
        {
            case OperatorType.Ground:
                return tileType == TileType.Ground;
            case OperatorType.Ranged:
                return tileType == TileType.Ranged;
            default:
                return false;
        }
    }

    public Vector3 GetDeploymentPosition()
    {
        Bounds bounds = GetComponent<Collider>().bounds;
        return new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
    }

    public void DeployOperator(Operator operatorInstance)
    {
        isOccupied = true;
        deployedOperator = operatorInstance;
        operatorInstance.transform.position = GetDeploymentPosition();
        operatorInstance.CurrentTile = this;
    }

    public void RemoveOperator()
    {
        isOccupied = false;
        deployedOperator = null;
    }

    void OnDrawGizmos()
    {
        Collider col = GetComponent<Collider>();
        if (col == null) return;
        Gizmos.color = tileType == TileType.Ground ? Color.green : Color.blue;
        Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
    }
}