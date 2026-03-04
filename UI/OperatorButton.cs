
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class OperatorButton : MonoBehaviour, IPointerDownHandler
{
    [Header("通用UI引用")]
    public Image operatorIcon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI costText;

    [HideInInspector]
    public OperatorData operatorData;

    private Button button; // 可保留，但不再用于点击

    void Start()
    {
        button = GetComponent<Button>();
        // 移除原有的点击监听（如果存在）
        button.onClick.RemoveAllListeners();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // 当手指/鼠标按下时立即开始拖拽
        if (DeploymentManager.instance != null && operatorData != null)
        {
            DeploymentManager.instance.StartOperatorDrag(operatorData);
        }
    }

    // 更新按钮UI（图标、名称、费用）
    public void UpdateButtonUI()
    {
        if (operatorData != null)
        {
            if (operatorIcon != null && operatorData.operatorIcon != null)
                operatorIcon.sprite = operatorData.operatorIcon;
            if (nameText != null)
                nameText.text = operatorData.operatorName;
            if (costText != null)
                costText.text = operatorData.deploymentCost.ToString();
        }
    }

    // 更新按钮状态（部署点数变化时调用）
    public void UpdateButtonState(int currentDeploymentPoints)
    {
        if (button != null && operatorData != null)
        {
            button.interactable = currentDeploymentPoints >= operatorData.deploymentCost && !operatorData.IsActive;
            if (costText != null)
                costText.color = currentDeploymentPoints >= operatorData.deploymentCost ? Color.white : Color.red;
        }
    }
}