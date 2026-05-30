using UnityEngine;

public class AutoAttack : MonoBehaviour
{
    [Header("攻击设置")]
    public GameObject bulletPrefab; // 子弹预制体
    public float attackInterval = 1f; // 1秒攻击一次
    public float scanRadius = 10f; // 扫描怪物的半径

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
                timer = 0f;
            }
        }
    }

    //算法：寻找距离最近的物体
    Transform FindClosestEnemy()
    {
        // 找出场景里所有带 Enemy 标签的物体
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform closestEnemy = null;
        float minDistance = Mathf.Infinity; // 初始设为无穷大
        Vector3 currentPos = transform.position;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(enemy.transform.position, currentPos);
            if (distance < minDistance && distance <= scanRadius)
            {
                minDistance = distance;
                closestEnemy = enemy.transform;
            }
        }
        return closestEnemy;
    }

    void Fire(Transform target)
{
    //从对象池借一颗子弹
    GameObject bulletGo = ObjectPool.Instance.SpawnFromPool("Bullet", transform.position, Quaternion.identity);
    
    Bullet bullet = bulletGo.GetComponent<Bullet>();
    if (bullet != null)
    {
        Vector2 direction = target.position - transform.position;
        bullet.SetDirection(direction);
    }
}
}