using UnityEngine;

public class SettingsButton : MonoBehaviour
{
    public GameObject settingsPanel; // 拖拽 SettingsPanel 到此处

    void Start()
    {
        // 确保面板初始是隐藏的
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    // 由按钮点击事件调用
    public void OnSettingsButtonClick()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            // 可选：暂停游戏
            Time.timeScale = 0f;
        }
    }
}