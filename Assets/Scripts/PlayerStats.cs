using UnityEngine;
using UnityEngine.UI; // 引入 UI 命名空间，确保后续接入血条时不报错

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance; // 单例模式，方便 UI 脚本直接调用

    [Header("经验与等级")]
    public int currentLevel = 1;
    public int currentExp = 0;
    public int expToNextLevel = 5;

    [Header("玩家核心属性")]
    public float bulletSpeed = 10f;     // 子弹速度
    public float detectRadius = 5f;     // 索敌半径
    public float maxHealth = 100f;      // 最大血量
    public float currentHealth = 100f;  // 当前血量

    [Header("血条 UI 绑定")]
    public Slider healthSlider; // 在这里拖入你的 HealthBar 物体

    private void Awake()
    {
        // 初始化单例
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // 🚀【核心修复】：强行用代码纠正 Unity 面板数值抽风的问题
        // 如果发现由于面板残留导致升级所需经验被卡成 <= 0，强行将其修正为初始的 5 点
        if (expToNextLevel <= 0)
        {
            expToNextLevel = 5;
        }

        // 初始化血条的最大值和当前值
        UpdateHealthBarUI();
    }

    // 外部捡到经验球时调用的函数
    public void AddExperience(int amount)
    {
        currentExp += amount;
        Debug.Log($"经验增加！当前经验: {currentExp} / {expToNextLevel}");

        // 循环检测，防止一口气吃巨量经验连续升级
        if (currentExp >= expToNextLevel)
        {
            LevelUp();
        }
    }

    // 升级核心逻辑
    void LevelUp()
    {
        currentExp -= expToNextLevel;
        currentLevel++;
        Debug.Log($"🎉 恭喜升级！当前等级: {currentLevel}");

        UpdateExpRequirement();

        // 游戏暂停，弹出升级选技能界面
        TriggerUpgradeWindow();
    }

    // 动态调整下一级所需的经验（这里简单地每次升级+5点需求）
    void UpdateExpRequirement()
    {
        expToNextLevel += 5;
    }

    // 触发暂停和UI显示
    void TriggerUpgradeWindow()
    {
        Time.timeScale = 0f; // 游戏彻底定格（时停）
        Debug.Log("【UI提示】请选择你的升级天赋！（游戏已暂停）");
        
        // 精准叫醒 UI 面板
        if (UpgradeMenu.Instance != null && UpgradeMenu.Instance.upgradePanel != null)
        {
            UpgradeMenu.Instance.upgradePanel.SetActive(true);
        }
    }

    // 专门负责让血条在屏幕上变多或变少的函数
    public void UpdateHealthBarUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    // 模拟玩家受到伤害的接口（后续被怪触碰或测试时调用）
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;
        
        Debug.Log($"【玩家掉血】受到了 {damage} 点伤害！当前血量：{currentHealth}/{maxHealth}");
        
        // 实时同步到屏幕血条上
        UpdateHealthBarUI();
    }

    #region ———————— 技能进化数值改变接口 ————————

    // 技能 1：提升子弹速度 50%
    public void UpgradeBulletSpeed()
    {
        bulletSpeed *= 1.5f; 
        Debug.Log($"【数值修改成功】玩家子弹速度已提升 50%！当前速度：{bulletSpeed}");
    }

    // 技能 2：扩大索敌半径 2
    public void UpgradeDetectRadius()
    {
        detectRadius += 2f;
        Debug.Log($"【数值修改成功】玩家索敌半径已扩大 2！当前半径：{detectRadius}");
    }

    // 技能 3：生命值全部全满
    public void RestoreAllHealth()
    {
        currentHealth = maxHealth;
        Debug.Log($"【数值修改成功】玩家生命值已全部全满！当前血量：{currentHealth}/{maxHealth}");
        
        // 满血时，也要立刻刷新屏幕上的血条！
        UpdateHealthBarUI();
    }

    #endregion
}