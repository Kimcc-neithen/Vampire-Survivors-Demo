using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("基础配置")]
    public float lifeTime = 3f; // 子弹最长存活 3 秒
    
    private Vector2 moveDirection;
    private float lifeTimer; 

    void OnEnable()
    {
        lifeTimer = 0f; 
    }

    // 接收从 AutoAttack 传过来的方向
    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;

        // 让子弹的头自动朝向飞行方向，看起来更逼真
        if (moveDirection != Vector2.zero)
        {
            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    void FixedUpdate()
    {
        // 动态读取 PlayerStats 升级后的子弹速度，让技能 1 真正有用！
        float currentSpeed = 10f;
        if (PlayerStats.Instance != null)
        {
            currentSpeed = PlayerStats.Instance.bulletSpeed;
        }

        // 让子弹朝方向飞过去
        transform.Translate(moveDirection * currentSpeed * Time.fixedDeltaTime, Space.World);

        // 寿命倒计时
        lifeTimer += Time.fixedDeltaTime;
        if (lifeTimer >= lifeTime)
        {
            // 回收子弹时，必须带上标签 "Bullet" 还给对应的池子
            if (ObjectPool.Instance != null)
            {
                ObjectPool.Instance.ReturnToPool("Bullet", gameObject); 
            }
        }
    }

    // 击中怪物时的触发器回调
    void OnTriggerEnter2D(Collider2D collision)
    {
        // 保底检查，如果子弹本身已经被隐藏了（已经被别的东西回收了），就直接拦截，防止重复触发
        if (!gameObject.activeSelf) return;

        if (collision.CompareTag("Enemy"))
        {
            if (ObjectPool.Instance != null)
            {
                // 爆率 100%！在怪物死掉的位置，通过池子生成一个经验球
                ObjectPool.Instance.SpawnFromPool("ExpGem", collision.transform.position, Quaternion.identity);

                // 带上标签 "Enemy" 回收怪物物体
                ObjectPool.Instance.ReturnToPool("Enemy", collision.gameObject); 

                // 带上标签 "Bullet" 回收当前子弹自身
                ObjectPool.Instance.ReturnToPool("Bullet", gameObject);           
            }
        }
    }
}