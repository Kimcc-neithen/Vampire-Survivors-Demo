using UnityEngine;

public class AutoAttack : MonoBehaviour
{
    [Header("攻击设置")]
    public GameObject bulletPrefab;   // 子弹预制体（虽然用了对象池，但保留面板引用作为备用）
    public float attackInterval = 1f; // 基础攻击间隔：1秒攻击一次

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= attackInterval)
        {
            Transform target = FindClosestEnemy();
            if (target != null)
            {
                Fire(target);
                timer = 0f; // 重置计时器
            }
        }
    }

    // 寻找距离最近的怪物，并完美对齐 PlayerStats 升级后的索敌半径
    Transform FindClosestEnemy()
    {
        // 找出场景里所有带 Enemy 标签的物体
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform closestEnemy = null;
        float minDistance = Mathf.Infinity; // 初始设为无穷大
        Vector3 currentPos = transform.position;

        // 默认读取 10f，但如果 PlayerStats 里有更高级的索敌半径，直接以升级后的为准
        float currentScanRadius = 10f;
        if (PlayerStats.Instance != null)
        {
            currentScanRadius = PlayerStats.Instance.detectRadius;
        }

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(enemy.transform.position, currentPos);
            // 只有当怪物在最新的索敌半径内，且距离最近时才锁定
            if (distance < minDistance && distance <= currentScanRadius)
            {
                minDistance = distance;
                closestEnemy = enemy.transform;
            }
        }
        return closestEnemy;
    }

    void Fire(Transform target)
    {
        // 🚀 完美接通你的高级标签对象池，去借一颗标签为 "Bullet" 的子弹
        if (ObjectPool.Instance != null)
        {
            GameObject bulletGo = ObjectPool.Instance.SpawnFromPool("Bullet", transform.position, Quaternion.identity);
            
            if (bulletGo != null)
            {
                Bullet bullet = bulletGo.GetComponent<Bullet>();
                if (bullet != null)
                {
                    // 计算射击方向并传给子弹
                    Vector2 direction = (target.position - transform.position).normalized;
                    bullet.SetDirection(direction);
                }
            }
        }
    }
}