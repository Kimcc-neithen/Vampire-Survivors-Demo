using UnityEngine;

public class ExpGem : MonoBehaviour
{
    public int expValue = 1;          // 这个经验球值多少经验值
    public float SrcDetectRadius = 4f; // 磁铁吸引半径（玩家靠近到这个距离开始吸）
    public float moveSpeed = 2f;      // 初始飞行速度

    private Transform playerTransform;
    private bool isBeingAbsorbed = false; // 是否正在被吸取

    void Start()
    {
        // 自动在场景中通过 Tag 找到玩家
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        // 计算经验球和玩家之间的距离
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        // 如果玩家进入了吸取范围，或者已经触发了吸取
        if (distance <= SrcDetectRadius || isBeingAbsorbed)
        {
            isBeingAbsorbed = true;

            // 速度随时间越来越快，经验球会被吸过去
            moveSpeed += Time.deltaTime * 5f; 
            
            // 朝着玩家的方向飞过去
            transform.position = Vector3.MoveTowards(transform.position, playerTransform.position, moveSpeed * Time.deltaTime);
        }
    }

   void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.CompareTag("Player"))
    {
        // 调用玩家属性单例，给玩家加经验
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.AddExperience(expValue);
        }
        // 回收经验球到对象池
        ObjectPool.Instance.ReturnToPool(gameObject); 
    }
}
}