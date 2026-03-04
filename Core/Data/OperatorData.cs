using UnityEngine;

// 干员类型
public enum OperatorType
{
    Ground,    // 地面干员
    Ranged     // 高台干员
}

// 可部署格子类型
public enum TileType
{
    Ground,    // 地面格子
    Ranged     // 高台格子
}


// 干员数据
[System.Serializable]
public class OperatorData
{
    public string operatorName;
    public OperatorType operatorType;
    public GameObject operatorPrefab;
    public int deploymentCost;
    public Sprite operatorIcon;
    public int attackRange;
    public int attack;
    public float attackInterval;


    // 运行时标记：当前是否已有实例存在
    [System.NonSerialized]
    public bool IsActive = false;
}
