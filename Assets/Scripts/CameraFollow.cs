using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;       // 跟随目标（Player）
    public float smoothTime = 0.12f; // 摄像机到达目标的大致时间（越小越紧跟，越大越平滑）
    
    private Vector3 velocity = Vector3.zero; // 供 SmoothDamp 内部使用的引用变量

    void LateUpdate()
    {
        if (target != null)
        {
            // 1. 确定摄像机的目标位置（保持自身的 Z 轴 -10 不变）
            Vector3 targetPosition = new Vector3(target.position.x, target.position.y, transform.position.z);
            
            // 2.使用SmoothDamp（平滑阻尼）算法
            // 它能模拟弹簧原理，既有平滑减速，又不会在高速移动时产生死板的延迟
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
        }
    }
}