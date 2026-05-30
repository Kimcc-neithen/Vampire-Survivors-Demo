using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;
    
    private Vector2 moveDirection;
    private float lifeTimer; 

    void OnEnable()
    {
        lifeTimer = 0f; 
    }

    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;
    }

    void FixedUpdate()
    {
        transform.Translate(moveDirection * speed * Time.fixedDeltaTime, Space.World);

        lifeTimer += Time.fixedDeltaTime;
        if (lifeTimer >= lifeTime)
        {
            ObjectPool.Instance.ReturnToPool(gameObject); 
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            // 直接从对象池里拿一个经验球出来
            // 这里的标签 "ExpGem" 要跟ObjectPool 里的配置对齐
            ObjectPool.Instance.SpawnFromPool("ExpGem", collision.transform.position, Quaternion.identity);

            // 回收怪物和子弹
            ObjectPool.Instance.ReturnToPool(collision.gameObject); 
            ObjectPool.Instance.ReturnToPool(gameObject);           
        }
    }
}