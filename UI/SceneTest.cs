using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneTest : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //两个类，场景类Scene，场景管理类SceneManager
        //场景跳转
        //SceneManager.LoadScene("MyScene");
        //获取当前场景
        Scene scene = SceneManager.GetActiveScene();
        //场景名称
        Debug.Log("该场景名称为" + scene.name);
        //场景是否已经加载
        Debug.Log("该场景加载情况：" + scene.isLoaded);
        //场景路径
        Debug.Log("该场景路径" + scene.path);
        //场景索引
        Debug.Log("该场景索引" + scene.buildIndex);
        GameObject[] gos = scene.GetRootGameObjects();
        Debug.Log(gos.Length);

        //场景管理类
        //创建新场景
        Scene newScrne = SceneManager.CreateScene("newScene");
        //已加载场景个数
        Debug.Log(SceneManager.sceneCount);
        //卸载场景
        SceneManager.UnloadSceneAsync(newScrne);
        //加载场景
        SceneManager.LoadScene("Scenes2", LoadSceneMode.Additive);
    }
    // Update is called once per frame
    void Update()
    {
    }
}