using UnityEngine;
using UnityEngine.UI;

public class SpeedButton : MonoBehaviour
{
    [Header("倍速档位图标")]
    public Sprite[] speedSprites;   // 索引0:1x, 1:2x的图标

    private int currentIndex = 0;    // 0:1x, 1:2x
    private float[] speeds = { 1f, 2f };
    private Image buttonImage;

    void Start()
    {
        buttonImage = GetComponentInChildren<Image>();
        UpdateSprite();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            OnSpeedButtonClick();
        }
    }

    public void OnSpeedButtonClick()
    {
        // 如果游戏处于暂停状态（Time.timeScale == 0），则忽略点击
        if (Mathf.Approximately(Time.timeScale, 0f))
            return;

        currentIndex = (currentIndex + 1) % speeds.Length;
        float newSpeed = speeds[currentIndex];
        GameManager.instance.SetGameSpeed(newSpeed);
        UpdateSprite();
    }

    void UpdateSprite()
    {
        if (buttonImage != null && speedSprites.Length > currentIndex)
        {
            buttonImage.sprite = speedSprites[currentIndex];
        }
    }
}