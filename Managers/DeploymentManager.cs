using Spine.Unity;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DeploymentManager : MonoBehaviour
{
    public static DeploymentManager instance;


    [Header("干员数据")]
    public List<OperatorData> availableOperators = new List<OperatorData>();

    [Header("部署列表UI引用")]
    public Transform operatorPanel; // 干员栏父物体
    public GameObject operatorButtonPrefab; // 干员按钮预制体

    //[Header("图层遮罩")]
    public LayerMask tileLayerMask;

    [Header("费用设置")]
    public int deploymentPoints = 10;
    public int maxDeploymentPoints = 99;
    public float recoverInterval = 0.5f;
    private float recoverTimer = 0f;

    [Header("费用UI")]
    public TMPro.TextMeshProUGUI deploymentPointsText; // 拖拽 UI 文本

    [Header("拖拽可视化")]
    public GameObject dragPreviewPrefab;


    // 运行时状态
    private OperatorData currentDragOperator;
    private GameObject dragPreviewInstance;
    private bool isDragging = false;
    private DeployableTile currentHoveredTile;
    private Vector3 lastPreviewPos;
    private float positionThreshold = 0.01f;

    // 公共属性
    public bool IsDragging => isDragging;
    public OperatorType CurrentDragOperatorType => currentDragOperator?.operatorType ?? OperatorType.Ground;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //void Start()
    //{
    //    InitializeOperatorPanel();
    //}
    void Start()
    {
        InitializeOperatorPanel();
        UpdateDeploymentPointsUI();
    }

    //void Update()
    //{
    //    if (isDragging)
    //    {
    //        UpdateDrag();
    //    }
    //}
    void Update()
    {
        if (isDragging)
        {
            UpdateDrag();
        }

        recoverTimer += Time.deltaTime;
        if (recoverTimer >= recoverInterval)
        {
            recoverTimer -= recoverInterval;
            if (deploymentPoints < maxDeploymentPoints)
            {
                deploymentPoints++;
                UpdateDeploymentPointsUI();
            }
        }
    }

    void InitializeOperatorPanel()
    {
        // 清空 operatorPanel 下的所有子物体（假设只有按钮）
        foreach (Transform child in operatorPanel)
        {
            Destroy(child.gameObject);
        }

        foreach (var opData in availableOperators)
        {
            CreateOperatorButton(opData);
        }
    }

    void CreateOperatorButton(OperatorData opData)
    {
        GameObject buttonObj = Instantiate(operatorButtonPrefab, operatorPanel);
        OperatorButton opButton = buttonObj.GetComponent<OperatorButton>();
        if (opButton != null)
        {
            opButton.operatorData = opData; // 直接引用列表中的元素
            opButton.UpdateButtonUI();       // 立即更新图标和文本
        }
        // 注意：不要添加任何 onClick 监听，OperatorButton 已通过 IPointerDownHandler 处理
    }

    public void StartOperatorDrag(OperatorData operatorData)
    {
        Debug.Log($"开始拖拽干员: {operatorData.operatorName}, 预制体: {operatorData.operatorPrefab?.name}");
        if (isDragging) return;
        if (deploymentPoints < operatorData.deploymentCost) return;
        if (operatorData.IsActive) return;

        currentDragOperator = operatorData;
        isDragging = true;

        // 使用干员自己的预制体作为预览（可以复制一个实例，以免影响原预制体）
        if (operatorData.operatorPrefab != null)
        {
            dragPreviewInstance = Instantiate(operatorData.operatorPrefab);
            dragPreviewInstance.transform.SetParent(null);
            dragPreviewInstance.layer = LayerMask.NameToLayer("Preview");
            dragPreviewInstance.SetActive(false);


            // 设置预览模式（如果有预览标志）
            Operator previewOp = dragPreviewInstance.GetComponent<Operator>();
            if (previewOp != null)
            {
                previewOp.isPreview = true;
            }

            // 设置预览动画为 Default
            var skeleton = dragPreviewInstance.GetComponent<SkeletonAnimation>();
            if (skeleton != null)
            {
                skeleton.AnimationState.SetAnimation(0, "Default", true);
            }
        }


        Debug.Log($"开始拖拽干员: {operatorData.operatorName}");
    }

    void UpdateDrag()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, tileLayerMask))
        {
            //Debug.Log($"射线击中: {hit.collider.name}，位置: {hit.point}");
            DeployableTile tile = hit.collider.GetComponent<DeployableTile>();
            currentHoveredTile = tile;

            if (dragPreviewInstance != null)
            {
                dragPreviewInstance.SetActive(true);

                bool isValid = tile != null && !tile.isOccupied && tile.IsValidForOperatorType(currentDragOperator.operatorType);
                //Debug.Log($"干员类型:{currentDragOperator.operatorType}，格子类型:{tile?.tileType}，占用:{tile?.isOccupied}，isValid:{isValid}");

                Vector3 targetPos;
                if (isValid)
                {
                    targetPos = tile.GetDeploymentPosition();
                }
                else
                {
                    targetPos = hit.point;
                }

                // 阈值判断，避免抖动
                if (Vector3.Distance(targetPos, lastPreviewPos) > positionThreshold)
                {
                    dragPreviewInstance.transform.position = targetPos;
                    lastPreviewPos = targetPos;
                }
            }
        }
        else
        {
            currentHoveredTile = null;
            if (dragPreviewInstance != null)
            {
                Plane groundPlane = new Plane(Vector3.up, 0);
                float distance;
                if (groundPlane.Raycast(ray, out distance))
                {
                    Vector3 worldPos = ray.GetPoint(distance);
                    if (Vector3.Distance(worldPos, lastPreviewPos) > positionThreshold)
                    {
                        dragPreviewInstance.transform.position = worldPos;
                        lastPreviewPos = worldPos;
                    }
                    dragPreviewInstance.SetActive(true);
                    Debug.Log($"帧:{Time.frameCount} 平面交点:{worldPos}");
                }
                else
                {
                    dragPreviewInstance.SetActive(false);
                }
            }
        }

        // 鼠标松开时尝试部署
        if (Input.GetMouseButtonUp(0))
        {
            if (currentHoveredTile != null && !currentHoveredTile.isOccupied)
            {
                TryDeployOperator(currentHoveredTile);
            }
            else
            {
                CancelDrag(); // 无效位置或没有格子，取消拖拽
            }
        }

        // 右键或ESC取消拖拽
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
        {
            CancelDrag();
        }
    }
    // 尝试部署干员到指定格子
    public void TryDeployOperator(DeployableTile tile)
    {
        if (!isDragging || currentDragOperator == null) return;
        if (tile.isOccupied) return;
        if (!tile.IsValidForOperatorType(currentDragOperator.operatorType)) return;
        if (deploymentPoints < currentDragOperator.deploymentCost) return;

        // 部署干员
        DeployOperator(tile);

        // 结束拖拽
        EndDrag();
    }

    // 部署干员
    void DeployOperator(DeployableTile tile)
    {
        // 实例化干员
        GameObject operatorObj = Instantiate(currentDragOperator.operatorPrefab);
        Operator operatorComponent = operatorObj.GetComponent<Operator>();

        if (operatorComponent != null)
        {
            // 设置干员属性
            operatorComponent.operatorName = currentDragOperator.operatorName;
            operatorComponent.operatorType = currentDragOperator.operatorType;
            operatorComponent.deploymentCost = currentDragOperator.deploymentCost;
            operatorComponent.attackRange = currentDragOperator.attackRange;
            operatorComponent.attack = currentDragOperator.attack;
            operatorComponent.attackInterval = currentDragOperator.attackInterval;
            operatorComponent.IsDeployed = true;

            // 在格子上部署
            tile.DeployOperator(operatorComponent);

            // 扣除部署点数
            deploymentPoints -= currentDragOperator.deploymentCost;
            UpdateDeploymentPointsUI();

            // 标记干员已激活，并隐藏按钮
            currentDragOperator.IsActive = true;
            HideOperatorButton(currentDragOperator);

            Debug.Log($"成功部署 {currentDragOperator.operatorName}，消耗 {currentDragOperator.deploymentCost} 点数，剩余 {deploymentPoints}");
        }
        else
        {
            Debug.LogError("干员预制体没有Operator组件！");
            Destroy(operatorObj);
        }
    }


    // 结束拖拽
    void EndDrag()
    {
        if (dragPreviewInstance != null)
        {
            Destroy(dragPreviewInstance);
            dragPreviewInstance = null;
        }

        currentDragOperator = null;
        isDragging = false;
        currentHoveredTile = null;
    }

    // 取消拖拽
    void CancelDrag()
    {
        Debug.Log("取消干员部署");
        EndDrag();
    }

    // 撤回干员（可选功能）
    public void RetreatOperator(Operator operatorToRetreat)
    {
        if (operatorToRetreat != null)
        {
            // 返还部分部署点数（可选）
            // deploymentPoints += Mathf.RoundToInt(operatorToRetreat.deploymentCost * 0.5f);

            operatorToRetreat.Retreat();
        }
    }

    // 增加部署点数
    //public void AddDeploymentPoints(int points)
    //{
    //    deploymentPoints += points;
    //    Debug.Log($"获得 {points} 部署点数，当前总数: {deploymentPoints}");
    //}
    public void AddDeploymentPoints(int points)
    {
        deploymentPoints += points;
        if (deploymentPoints > maxDeploymentPoints) deploymentPoints = maxDeploymentPoints;
        UpdateDeploymentPointsUI();
        Debug.Log($"获得 {points} 部署点数，当前总数: {deploymentPoints}");
    }

    private void HideOperatorButton(OperatorData opData)
    {

        for (int i = operatorPanel.childCount - 1; i >= 0; i--)
        {
            Transform child = operatorPanel.GetChild(i);
            if (child == null) continue;
            OperatorButton btn = child.GetComponent<OperatorButton>();
            if (btn != null && btn.operatorData == opData)
            {
                //Debug.Log($"找到按钮 {btn.name}，数据哈希码:{btn.operatorData?.GetHashCode()}，准备隐藏");
                btn.gameObject.SetActive(false);
                //Debug.Log($"按钮 {btn.name} 激活状态: {btn.gameObject.activeSelf}");
                break;
            }

        }
    }

    private void ShowOperatorButton(OperatorData opData)
    {
        for (int i = operatorPanel.childCount - 1; i >= 0; i--)
        {
            Transform child = operatorPanel.GetChild(i);
            if (child == null) continue;
            OperatorButton btn = child.GetComponent<OperatorButton>();
            if (btn != null && btn.operatorData == opData)
            {
                btn.gameObject.SetActive(true);
                break;
            }
        }
    }
    public void OnOperatorDestroyed(Operator op)
    {
        // 根据干员名称查找对应的数据（假设名称唯一）
        foreach (var opData in availableOperators)
        {
            if (opData.operatorName == op.operatorName)
            {
                opData.IsActive = false;
                ShowOperatorButton(opData);
                break;
            }
        }
    }
    void UpdateDeploymentPointsUI()
    {
        if (deploymentPointsText != null)
        {
            deploymentPointsText.text = deploymentPoints.ToString();
        }
    }

}
