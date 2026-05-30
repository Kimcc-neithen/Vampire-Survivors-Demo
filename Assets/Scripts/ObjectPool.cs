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
        Instance = this;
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

    //从池子里“借”一个对象出来用
    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning("对象池中不包含此 Tag: " + tag);
            return null;
        }

        // 从队列头部取出一个对象
        GameObject objectToSpawn = poolDictionary[tag].Dequeue();

        // 激活并设置位置
        objectToSpawn.SetActive(true);
        objectToSpawn.transform.position = position;
        objectToSpawn.transform.rotation = rotation;

        //用完之后重新放回队列尾部，实现循环利用
        poolDictionary[tag].Enqueue(objectToSpawn);

        return objectToSpawn;
    }

    //把对象“还”回池子里（隐藏它）
    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
    }
}