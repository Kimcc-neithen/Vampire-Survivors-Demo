using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement; // 引入场景管理，实现重新开始游戏

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance; // 单例模式

    [Header("经验与等级")]
    public int currentLevel = 1;
    public int currentExp = 0;
    public int expToNextLevel = 5;

    [Header("玩家核心属性")]
    public float bulletSpeed = 10f;     
    public float detectRadius = 5f;     
    public float maxHealth = 100f;      
    public float currentHealth = 100f;  

    [Header("血条 UI 联动")]
    public Slider healthSlider; 

    [Header("游戏结束 UI")]
    public GameObject gameOverText; 

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (expToNextLevel <= 0) expToNextLevel = 5;
        UpdateHealthBarUI();
    }

    // 测试自残按键：进游戏按【空格键】自己扣 20 血
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(20f);
        }
    }

    // 刷新血条 UI
    public void UpdateHealthBarUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;  
            healthSlider.value = currentHealth; 
        }
    }

    // 受到伤害接口
    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;

        Debug.Log($"💥 玩家受到伤害！当前血量: {currentHealth} / {maxHealth}");
        
        UpdateHealthBarUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // 死亡结束游戏逻辑
    void Die()
    {
        Debug.Log("💀 GAME OVER！玩家已死亡。");
        
        // 1. 全局时间静止定格
        Time.timeScale = 0f; 

        // 2. 让整个游戏结束面板显示出来
        if (gameOverText != null)
        {
            gameOverText.SetActive(true);
        }
    }

    // “重新开始”按钮绑定的公共函数
    public void RestartGame()
    {
        Debug.Log("🔄 正在重新开始游戏...");

        // 1. 【最关键的一步】：必须手动把时停解冻！否则新开局游戏依然是静止的
        Time.timeScale = 1f; 

        // 2. 重新加载当前正在玩的这一关（实现完美刷新）
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    // 外部捡到经验球时调用的函数
    public void AddExperience(int amount)
    {
        if (currentHealth <= 0) return;

        currentExp += amount;
        if (currentExp >= expToNextLevel)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        currentExp -= expToNextLevel;
        currentLevel++;
        UpdateExpRequirement();
        TriggerUpgradeWindow();
    }

    void UpdateExpRequirement()
    {
        expToNextLevel += 5;
    }

    void TriggerUpgradeWindow()
    {
        if (currentHealth <= 0) return;

        Time.timeScale = 0f; 
        if (UpgradeMenu.Instance != null && UpgradeMenu.Instance.upgradePanel != null)
        {
            UpgradeMenu.Instance.upgradePanel.SetActive(true);
        }
    }

    #region ———————— 技能进化数值改变接口 ————————
    public void UpgradeBulletSpeed() { bulletSpeed *= 1.5f; }
    public void UpgradeDetectRadius() { detectRadius += 2f; }
    public void RestoreAllHealth() { currentHealth = maxHealth; UpdateHealthBarUI(); }
    #endregion
}