

using UnityEngine;

public class WaypointSystem : MonoBehaviour
{
    [Header("路径点列表（按顺序设置）")]
    public Transform[] waypoints;

    [Header("路径可视化设置")]
    public Color pathColor = Color.red; // 路径线颜色
    public Color waypointColor = Color.red; // 路径点颜色
    public Color startPointColor = Color.green; // 起点颜色
    public Color endPointColor = Color.blue; // 终点颜色
    public float waypointSize = 0.2f; // 路径点大小

    // 在Scene视图中绘制路径连线（便于调试）
    void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length < 2) return;

        // 绘制路径线
        Gizmos.color = pathColor;
        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            if (waypoints[i] != null && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            }
        }

        // 绘制路径点
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;

            // 设置不同颜色：起点、终点、中间点
            if (i == 0)
                Gizmos.color = startPointColor; // 起点
            else if (i == waypoints.Length - 1)
                Gizmos.color = endPointColor; // 终点
            else
                Gizmos.color = waypointColor; // 中间点

            Gizmos.DrawSphere(waypoints[i].position, waypointSize);

            // 显示路径点编号
#if UNITY_EDITOR
            UnityEditor.Handles.Label(waypoints[i].position + Vector3.up * 0.3f, i.ToString());
#endif
        }
    }

    // 获取路径点数量
    public int GetWaypointCount()
    {
        return waypoints != null ? waypoints.Length : 0;
    }

    // 获取指定索引的路径点
    public Transform GetWaypoint(int index)
    {
        if (waypoints != null && index >= 0 && index < waypoints.Length)
            return waypoints[index];
        return null;
    }

    // 获取起点位置
    public Vector3 GetStartPosition()
    {
        if (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
            return waypoints[0].position;
        return Vector3.zero;
    }
}