using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("配置")]
    public GameObject enemyPrefab; // 刚刚做的怪物预制体
    public float spawnInterval = 2f; // 每2秒刷一只怪
    public float spawnRadius = 10f; // 刷怪圈的半径（确保在屏幕外）

    private Transform playerTransform;
    private float timer;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f; // 重置计时器
        }
    }

    void SpawnEnemy()
{
    Vector2 randomDirection = Random.insideUnitCircle.normalized;
    Vector3 spawnPosition = playerTransform.position + (Vector3)(randomDirection * spawnRadius);

    //  从对象池借一只怪
    ObjectPool.Instance.SpawnFromPool("Enemy", spawnPosition, Quaternion.identity);
}
}