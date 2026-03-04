using UnityEngine;

[System.Serializable]
public class EnemyData
{
    public string enemyName;
    public GameObject enemyPrefab;
    public int health = 100;
    public int damageToPlayer = 1;
    public int moneyReward = 10;
    public float moveSpeed = 2f;
    public Sprite icon; // 用于UI显示
    public Color enemyColor = Color.white; // 敌人颜色
}