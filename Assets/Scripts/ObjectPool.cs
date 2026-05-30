using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    // 单例模式：让全场景的脚本都能通过 ObjectPool.Instance 访问它
    public static ObjectPool Instance;

    [System.Serializable]
    public class Pool
    {
        public string tag;          // 池子的标签（比如 "Bullet", "Enemy"）
        public GameObject prefab;   // 要缓存的预制体模板
        public int size;            // 初始预生成数量
    }

    public List<Pool> pools; // 在 Inspector 里配置的所有对象池列表
    
    // 核心存储结构：用 Dictionary 加上 Queue（队列）实现高性能的 FIFO 管理
    private Dictionary<string, Queue<GameObject>> poolDictionary;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        poolDictionary = new Dictionary<string, Queue<GameObject>>();

        // 初始化，把预制体先生成出来“存”进池子里
        foreach (Pool pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            for (int i = 0; i < pool.size; i++)
            {
                GameObject obj = Instantiate(pool.prefab, transform);
                obj.SetActive(false); // 默认隐藏起来
                objectPool.Enqueue(obj); // 入队存好
            }

            poolDictionary.Add(pool.tag, objectPool);
        }
    }

    // 从池子里“借”一个对象出来用
    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning("对象池中不包含此 Tag: " + tag);
            return null;
        }

        GameObject objectToSpawn = null;

        // 优化点：检查池子里有没有处于隐藏（闲置）状态的物体
        if (poolDictionary[tag].Count > 0)
        {
            objectToSpawn = poolDictionary[tag].Dequeue();
        }
        else
        {
            // 如果原本预生成的数量不够用了，动态实例化一个新的扩容，防止游戏卡死
            // 找到对应的配置项预制体
            Pool targetPool = pools.Find(p => p.tag == tag);
            if (targetPool != null)
            {
                objectToSpawn = Instantiate(targetPool.prefab, transform);
            }
        }

        if (objectToSpawn != null)
        {
            // 激活并设置位置
            objectToSpawn.transform.position = position;
            objectToSpawn.transform.rotation = rotation;
            objectToSpawn.SetActive(true);
        }

        return objectToSpawn;
    }

    // 把对象“还”回池子里（由子弹或怪物自己到期时调用）
    public void ReturnToPool(string tag, GameObject obj)
    {
        if (poolDictionary.ContainsKey(tag))
        {
            obj.SetActive(false); // 隐藏它
            poolDictionary[tag].Enqueue(obj); // 当它彻底应回收时，塞回队列尾部
        }
        else
        {
            Destroy(obj); // 如果找不到池子，就直接销毁，防止内存泄漏
        }
    }
}