using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsPanel : MonoBehaviour
{
    // 继续按钮
    public void OnContinueClick()
    {
        // 隐藏面板并恢复游戏
        gameObject.SetActive(false);
        Time.timeScale = 1f;
    }

    // 放弃按钮（回到主菜单）
    public void OnAbandonClick()
    {
        // 恢复时间缩放（防止回到主菜单后时间仍是0）
        Time.timeScale = 1f;
        // 加载主菜单场景（请替换为你的主菜单场景名称）
        SceneManager.LoadScene("MainMenu");
    }

    // 重开按钮（重新加载当前关卡）
    public void OnRestartClick()
    {
        Time.timeScale = 1f;
        // 重新加载当前场景
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}