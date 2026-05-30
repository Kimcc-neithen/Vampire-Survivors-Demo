using UnityEngine;

[CreateAssetMenu(fileName = "NewLevelData", menuName = "GameData/LevelData")]
public class LevelData : ScriptableObject
{
    [Header("升级所需经验曲线 (索引代表等级，例如元素0代表1级升2级所需经验)")]
    public int[] expRequirements;
}