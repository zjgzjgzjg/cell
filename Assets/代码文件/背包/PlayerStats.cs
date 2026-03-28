using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("基础属性 (脱下所有装备时的裸体属性)")]
    public float baseMaxHp = 100f;  // 默认 100
    public float baseAtk = 1f;      // 默认 1
    public float baseDef = 0f;      // 默认 0 (0%)

    [Header("当前最终属性 (计算装备加成后)")]
    public float maxHp;
    public float currentHp;
    public float atk;
    public float def;

    [Header("货币系统")]
    public int currentATP = 0;      // 默认为 0

    // 【新增】：死亡状态标记和组件引用
    public bool isDead = false;
    private Animator animator;

    [Header("玩家音效")]
    public AudioClip hitSound; // 玩家挨打的惨叫声

    private AudioSource audioSource;

    private void Start()
    {
        // 游戏刚开始时，计算一次属性，并把血加满
        UpdateEquipmentStats();
        currentHp = maxHp;
        animator = GetComponent<Animator>(); // 获取主角身上的动画机
        // 【新增：呼叫 UI 管家刷新界面】
        if (PlayerUIManager.Instance != null)
        {
            PlayerUIManager.Instance.UpdateHP(currentHp, maxHp);
            PlayerUIManager.Instance.UpdateStats(atk, def);
            PlayerUIManager.Instance.UpdateATP(currentATP);
        }

        audioSource = GetComponent<AudioSource>();

    }

    // 【核心计算】：每次穿上/脱下魂玉时，都需要调用这个函数重新计算属性
    public void UpdateEquipmentStats()
    {
        // 1. 先将最终属性重置为基础裸体属性
        maxHp = baseMaxHp;
        atk = baseAtk;
        def = baseDef;

        float totalAtkPercent = 0f; // 累计所有的攻击力百分比加成

        // 2. 真实读取逻辑：通过大管家遍历所有的魂玉格子
        if (InventoryManager.Instance != null && InventoryManager.Instance.soulJadeSlots != null)
        {
            foreach (SlotUI slot in InventoryManager.Instance.soulJadeSlots)
            {
                // 看看这个格子里有没有物品
                ItemUI equippedItem = slot.GetComponentInChildren<ItemUI>();

                if (equippedItem != null && equippedItem.currentData != null)
                {
                    // 如果有物品，就把它的加成累加到玩家身上
                    maxHp += equippedItem.currentData.hpBonus;
                    totalAtkPercent += equippedItem.currentData.atkPercentBonus;
                    def += equippedItem.currentData.defPercentBonus;
                }
            }
        }

        // 3. 计算最终攻击力 (基础攻击 * (1 + 百分比加成))
        atk = baseAtk * (1f + totalAtkPercent);

        // 4. 防御力上限控制 (最高抵消 80% 伤害，防止变成无敌状态)
        def = Mathf.Clamp(def, 0f, 0.8f);
        // 【新增：呼叫 UI 管家更新atk和def】
        if (PlayerUIManager.Instance != null )
        {
            PlayerUIManager.Instance.UpdateStats(atk, def);
        }

        // 5. 如果当前血量超过了新的上限，强制修正
        if (currentHp > maxHp) currentHp = maxHp;

        Debug.Log($"玩家属性已刷新：最大生命 {maxHp}, 攻击力 {atk}, 减伤比例 {def * 100}%");
    }

    // --- 【受击与恢复逻辑】 ---
    public void TakeDamage(float incomingDamage)
    {
        // 计算被防御力抵消后的最终伤害
        if (isDead) return;

        float finalDamage = incomingDamage * (1f - def);

        currentHp -= finalDamage;
        Debug.Log($"受到攻击！原伤害 {incomingDamage}，抵消后受到 {finalDamage} 点伤害。剩余血量：{currentHp}");

        // 【新增：呼叫 UI 管家更新血条】
        if (PlayerUIManager.Instance != null)
        {
            PlayerUIManager.Instance.UpdateHP(currentHp, maxHp);
        }

        // --- 【新增：播放玩家挨打音效】 ---
        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }

        if (currentHp <= 0)
        {
            Die();
        }
    }

    // 【新增】：主角死亡核心逻辑
    private void Die()
    {
        isDead = true;
        Debug.Log("?? 玩家死亡！");

        // 1. 播放死亡动画 (注意：记得去 Animator 里加一个叫 Die 的 Trigger！)
        if (animator != null) animator.SetTrigger("Die");

        // 2. 剥夺玩家的控制权和攻击权 (防诈尸)
        // 假设你有这些脚本，把它们禁用掉
        // GetComponent<PlayerController>().enabled = false;
        // GetComponent<WeaponManager>().enabled = false;

        // 3. 开启 2 秒倒计时协程
        StartCoroutine(GameOverRoutine());
    }

    // 【新增】：倒计时弹出 UI 协程
    private System.Collections.IEnumerator GameOverRoutine()
    {
        // 等待 2 秒钟，让玩家欣赏自己倒地的动画
        yield return new WaitForSeconds(2f);

        // 2 秒后，呼叫大管家弹出 UI
        if (PlayerUIManager.Instance != null)
        {
            PlayerUIManager.Instance.ShowGameOver();
        }

        // （可选）让游戏时间彻底静止
        // Time.timeScale = 0f; 
    }

    public void Heal(float amount)
    {
        currentHp += amount;
        if (currentHp > maxHp) currentHp = maxHp;
        Debug.Log($"恢复了 {amount} 点生命，当前血量：{currentHp}");
    }

    // --- 【货币系统接口】 ---
    public void AddATP(int amount)
    {
        currentATP += amount;
        Debug.Log($"获得 {amount} ATP！当前余额：{currentATP}");
    }

    public bool SpendATP(int amount)
    {
        if (currentATP >= amount)
        {
            currentATP -= amount;

            // 【新增：呼叫 UI 管家更新钱币】
            if (PlayerUIManager.Instance != null)
            {
                PlayerUIManager.Instance.UpdateATP(currentATP);
            }

            Debug.Log($"消费 {amount} ATP 成功！当前余额：{currentATP}");

            return true;
        }
        Debug.Log("ATP 不足！");
        return false;
    }

    
}