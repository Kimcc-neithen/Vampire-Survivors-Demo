using UnityEngine;

public class UpgradeMenu : MonoBehaviour
{
    public static UpgradeMenu Instance; // 单例模式

    [Header("UI 引用绑定")]
    public GameObject upgradePanel; // 拖入你的 UpgradePanel 物体

    private void Awake()
    {
        // 初始化单例
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // 点击 按钮1 触发
    public void OnSelectSkill1()
    {
        Debug.Log("玩家选择了技能 1！");
        
        // 1. 让玩家脚本的子弹速度技能生效
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.UpgradeBulletSpeed();
        }

        // 2. 恢复游戏时间，关闭 UI
        ResumeGame();
    }

    // 点击 按钮2 触发
    public void OnSelectSkill2()
    {
        Debug.Log("玩家选择了技能 2！");
        
        // 1. 让玩家脚本的索敌半径技能生效
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.UpgradeDetectRadius();
        }

        // 2. 恢复游戏时间，关闭 UI
        ResumeGame();
    }

    // 点击 按钮3 触发
    public void OnSelectSkill3()
    {
        Debug.Log("玩家选择了技能 3！");
        
        // 1. 让玩家脚本的满血技能生效
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.RestoreAllHealth();
        }

        // 2. 恢复游戏时间，关闭 UI
        ResumeGame();
    }

    // 公用的恢复游戏状态函数
    void ResumeGame()
    {
        Time.timeScale = 1f;           // 恢复游戏正常时间流速
        upgradePanel.SetActive(false); // 把三选一面板重新藏起来
    }
}