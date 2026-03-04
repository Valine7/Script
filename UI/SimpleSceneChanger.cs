using UnityEngine;
using UnityEngine.SceneManagement;

public class SimpleSceneChanger : MonoBehaviour
{
    // 在Inspector中设置场景名称
    public string targetSceneName = "Level_02";

    // 这个方法可以绑定到UI按钮
    public void ChangeToTargetScene()
    {
        // 最简单的场景切换 - 会自动卸载当前场景
        SceneManager.LoadScene(targetSceneName);
    }

    // 通过代码直接切换
    public void ChangeToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}