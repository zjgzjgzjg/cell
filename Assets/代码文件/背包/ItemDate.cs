using UnityEngine;

// 物品类型的枚举（对应你的三个背包区域）
public enum ItemType { Consumable, Weapon, SoulJade }
public enum WeaponStyle { None, Melee, Ranged }
// 这个标签让我们可以直接在Unity右键菜单里创建物品数据
[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/ItemData")]
public class ItemData : ScriptableObject
{
    [Header("基础信息")]
    public string itemName;       // 物品名称
    public Sprite itemIcon;       // 物品图标
    public ItemType itemType;     // 物品类型

    [Header("堆叠设置")]
    public bool isStackable;      // 是否可堆叠
    public int maxStack = 99;     // 最大堆叠数量

    // --- 【新增：装备属性加成】 ---
    [Header("装备属性 (仅限魂玉/武器)")]
    public float hpBonus;           // 生命值上限加成 (固定值，如 50 表示 +50血)
    public float atkPercentBonus;   // 攻击力加成 (百分比，如 0.2 表示 +20%攻击)
    public float defPercentBonus;   // 防御力减伤 (百分比，如 0.1 表示抵消 10% 伤害)

    [Header("消耗品属性 (仅限消耗品)")]
    public float healAmount;        // 使用后恢复的血量

    // --- 【新增：商店与描述信息】 ---
    [Header("商店与描述")]
    public int buyPrice = 10;           // 购买价格 (ATP)
    public int sellPrice = 5;           // 出售价格 (预留给以后把物品卖给商店用)
    [TextArea(2, 3)]
    public string description;          // 物品介绍，[TextArea] 可以让输入框变大，方便写多行文字

    [Header("武器设置 (仅限武器)")]
    public GameObject weaponPrefab; // 拖入这把武器在 3D 世界里的模型预制体
    // 【新增】：在 Inspector 里选择它是近战还是远程
    public WeaponStyle weaponStyle;

    // --- 【新增：武器的专属战斗数值】 ---
    public float weaponDamage = 10f; // 武器自带的固定伤害值
    public float attackRate = 1f;    // 攻击间隔（秒），比如 1 表示1秒1次，0.5 表示1秒2次

    // --- 【新增：武器专属攻击音效】 ---
    public AudioClip attackSound;

}