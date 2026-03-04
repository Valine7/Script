using UnityEngine;
using UnityEngine.UI;

public class PauseButton : MonoBehaviour
{
    [Header("状态图标")]
    public Sprite pauseSprite;   // 播放状态显示的图标（点击后暂停）
    public Sprite playSprite;     // 暂停状态显示的图标（点击后播放）

    private Image buttonImage;
    private bool isPaused = false; // 默认为播放状态

    void Start()
    {
        buttonImage = GetComponentInChildren<Image>();
        UpdateSprite();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            OnPauseButtonClick();
        }
    }

    public void OnPauseButtonClick()
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            GameManager.instance.PauseGame();
        }
        else
        {
            GameManager.instance.ResumeGame();
        }
        UpdateSprite();
    }

    void UpdateSprite()
    {
        if (buttonImage != null)
        {
            // 播放状态显示 pauseSprite，暂停状态显示 playSprite
            buttonImage.sprite = isPaused ? playSprite : pauseSprite;
        }
    }
}