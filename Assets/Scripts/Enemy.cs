using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("属性设置")]
    public float moveSpeed = 3f;
    
    private Transform playerTransform;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        //利用 Tag 查找玩家。
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void FixedUpdate()
    {
        if (playerTransform != null)
        {
            //计算从“怪物”指向“玩家” Direction 向量
            Vector2 direction = (Vector2)playerTransform.position - rb.position;
            
            //归一化，只取方向
            direction.Normalize();

            //移动怪物
            rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
        }
    }
}