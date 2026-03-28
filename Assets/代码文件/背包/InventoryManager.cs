using UnityEngine;
using System.Collections; // 【修改 1】：必须引入这个，才能用协程处理时间
using UnityEngine.UI;     // 【修改 2】：必须引入这个，才能控制 Image 进度条
public class InventoryManager : MonoBehaviour
{
    // 单例模式：让全宇宙都能直接通过 InventoryManager.Instance 找到它
    public static InventoryManager Instance;

    [Header("核心引用")]
    public GameObject itemPrefab; // 我们用来生成物品的“唯一预制体”
    public Transform mainBagArea; // 主背包区域的父节点（挂载着Grid Layout Group的那个）

    // --- [新增的 UI 和 玩家控制 引用] ---
    [Header("背包界面与控制")]
    public GameObject inventoryPanel;         // 拖入你的 InventoryPanel (包含主背包和魂玉的那一层)
    public PlayerController playerController; // 拖入你场景中的主角 (CurPlayer)
    private bool isInventoryOpen = false;     // 记录背包是否打开


    private SlotUI[] mainSlots;   // 用来存放主背包里所有的格子

    [Header("物品使用读条")]
    public GameObject progressBarContainer; // 【新增】拖入你刚建的 ProgressBarBg 整个物体
    public Image progressBarFill;           // 【新增】拖入里面的 Fill 图片
    private bool isUsingItem = false;       // 【新增】防呆开关：防止玩家在读条时疯狂右键吃别的药

    [Header("装备栏引用")]
    public Transform soulJadeArea;
    [HideInInspector] public SlotUI[] soulJadeSlots; // 存放魂玉格子的数组（给PlayerStats读取用）

    // --- 【新增：武器栏引用】 ---
    public Transform weaponArea;
    [HideInInspector] public SlotUI[] weaponSlots;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // 游戏开始时，自动把主背包区域下的所有格子收集起来登记造册
        if (mainBagArea != null)
        {
            mainSlots = mainBagArea.GetComponentsInChildren<SlotUI>();
        }

        // 【新增】游戏开始时，把魂玉区域下的所有格子收集起来
        if (soulJadeArea != null)
        {
            soulJadeSlots = soulJadeArea.GetComponentsInChildren<SlotUI>();
        }

        if (weaponArea != null)
        {
            weaponSlots = weaponArea.GetComponentsInChildren<SlotUI>();
        }


        CloseInventory();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (isInventoryOpen)
                CloseInventory();
            else
                OpenInventory();
        }

        // 【新增：监听数字键 1 和 2 切换武器】
        // 注意：我们在不开背包的情况下也能切武器，如果打开了商店等界面可以按需屏蔽
        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchWeapon(0); // 0号位就是1号栏
        if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchWeapon(1); // 1号位就是2号栏
    }
    // [新增] 打开背包的具体操作
    public void OpenInventory()
    {
        isInventoryOpen = true;
        if (inventoryPanel != null) inventoryPanel.SetActive(true);

        // 1. 解锁并显示鼠标
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // 2. 拨下玩家的控制开关，禁止移动和转视角
        if (playerController != null) playerController.canControl = false;
    }

    // [新增] 关闭背包的具体操作
    public void CloseInventory()
    {
        isInventoryOpen = false;
        if (inventoryPanel != null) inventoryPanel.SetActive(false);

        // 1. 锁定并隐藏鼠标
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // 2. 恢复玩家的控制开关
        if (playerController != null) playerController.canControl = true;
    }

    // 【新增】：接收物品发来的“使用请求”
    public void UseItem(ItemUI itemToUse)
    {
        // 如果正在读条，就直接拦截，不理他
        if (isUsingItem)
        {
            Debug.Log("正在施法中，别急！");
            return;
        }

        // 没在读条，就开启 2 秒的读条协程
        StartCoroutine(ConsumeRoutine(itemToUse));
    }

    // 【新增】：读条动画与物品扣除的核心逻辑
    private IEnumerator ConsumeRoutine(ItemUI item)
    {
        isUsingItem = true;

        // 1. 把进度条显示出来，并且把进度清零
        if (progressBarContainer != null) progressBarContainer.SetActive(true);
        if (progressBarFill != null) progressBarFill.fillAmount = 0f;

        float useTime = 2f; // 设置读条时间：2 秒
        float timer = 0f;

        // 2. 核心读条循环：在 2 秒内不断把进度条拉满
        while (timer < useTime)
        {
            timer += Time.deltaTime; // 累加真实时间
            if (progressBarFill != null)
            {
                progressBarFill.fillAmount = timer / useTime; // 计算出 0.0 到 1.0 的百分比
            }
            yield return null; // 暂停协程，等待下一帧再继续循环，这是不会卡死游戏的关键！
        }

        // 3. 2 秒结束！隐藏进度条，关掉防呆开关
        if (progressBarContainer != null) progressBarContainer.SetActive(false);
        isUsingItem = false;

        // 4. 结算物品数量
        // 加个安全判断：防止玩家在读条的这 2 秒里手欠，把正在吃的血瓶扔出背包了
        if (item != null && item.gameObject != null)
        {
            if (item.currentAmount > 1)
            {
                // 如果有一打，数量减 1
                item.UpdateAmount(item.currentAmount - 1);
            }
            else
            {
                // 如果是最后一瓶，连着 UI 框一起扬了
                Destroy(item.gameObject);
            }

            Debug.Log($"成功干掉 1 个 {item.currentData.itemName}！");
            // 这里以后可以接你主角加血的代码，比如： playerController.Heal(50);

            
            // 【修改】：不再写死 30f，而是直接读取这个物品自己的 healAmount 属性
            if (playerController != null)
            {
                PlayerStats stats = playerController.GetComponent<PlayerStats>();
                if (stats != null)
                {
                    // 动态读取恢复量！
                    stats.Heal(item.currentData.healAmount);
                }
            }

        }
    }




    // 【核心能力】：外部调用的添加物品接口
    public bool AddItem(ItemData data, int amount)
    {
        if (data == null) return false;

        int remainingAmount = amount; // 记录还有多少个没放进去

        // 1. 如果是可堆叠物品，先满背包找“同类”合并
        if (data.isStackable)
        {
            foreach (SlotUI slot in mainSlots)
            {
                ItemUI itemInSlot = slot.GetComponentInChildren<ItemUI>();
                // 如果格子里有东西，且是同一种物品，且还没达到最大堆叠数
                if (itemInSlot != null && itemInSlot.currentData == data && itemInSlot.currentAmount < data.maxStack)
                {
                    int spaceLeft = data.maxStack - itemInSlot.currentAmount; // 算算还能塞几个

                    if (remainingAmount <= spaceLeft)
                    {
                        // 空间足够，全塞进去！
                        itemInSlot.UpdateAmount(itemInSlot.currentAmount + remainingAmount);
                        return true;
                    }
                    else
                    {
                        // 空间不够，只能塞满当前这格，剩下的继续找下一个格子
                        itemInSlot.UpdateAmount(data.maxStack);
                        remainingAmount -= spaceLeft;
                    }
                }
            }
        }

        // 2. 如果不可堆叠，或者堆叠完还有剩的，就在主背包里找空格子放
        while (remainingAmount > 0)
        {
            SlotUI emptySlot = FindEmptySlot();
            if (emptySlot != null)
            {
                // 找到空格子了！无中生有，实例化一个新的物品
                GameObject newItemObj = Instantiate(itemPrefab, emptySlot.transform,false);
                // --- 【修改这里：彻底重置 UI 的所有坐标和偏移】 ---
                RectTransform rt = newItemObj.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.localPosition = Vector3.zero;  // 3D 坐标归零
                    rt.localScale = Vector3.one;      // 缩放重置
                    rt.anchoredPosition = Vector2.zero; // 【关键】：UI 锚点坐标彻底居中
                                                        // rt.offsetMin = Vector2.zero;        // 强制四边对齐父物体 (格子)
                                                        // rt.offsetMax = Vector2.zero;
                }
                // --------------------------------------------------


                ItemUI newItemUI = newItemObj.GetComponent<ItemUI>();

                // 计算这次要在新格子里放多少个（不能超过最大堆叠数）
                int amountToAdd = Mathf.Min(remainingAmount, data.maxStack);
                newItemUI.SetupItem(data, amountToAdd); // 注入数据并换装！

                remainingAmount -= amountToAdd; // 扣除已放入的数量
            }
            else
            {
                Debug.LogWarning($"背包满了！剩下的 {remainingAmount} 个 {data.itemName} 掉在了地上...");
                return false; // 背包满了，终止操作
            }
        }

        return true; // 完美收工
    }

    // 辅助找空格子的技能
    private SlotUI FindEmptySlot()
    {
        foreach (SlotUI slot in mainSlots)
        {
            if (slot.GetComponentInChildren<ItemUI>() == null)
            {
                return slot; // 如果格子下面没有 ItemUI，说明是空的，返回它！
            }
        }
        return null; // 全满了
    }

    // 【新增：切换武器核心逻辑】
    public void SwitchWeapon(int slotIndex)
    {
        if (weaponSlots == null || slotIndex >= weaponSlots.Length) return;

        // 获取对应的格子
        SlotUI targetSlot = weaponSlots[slotIndex];
        ItemUI itemInSlot = targetSlot.GetComponentInChildren<ItemUI>();

        // 找到主角身上的 WeaponManager
        WeaponManager weaponManager = playerController.GetComponent<WeaponManager>();
        if (weaponManager == null) return;

        // 判断格子里有没有武器
        if (itemInSlot != null && itemInSlot.currentData != null && itemInSlot.currentData.itemType == ItemType.Weapon)
        {
            weaponManager.EquipWeapon(itemInSlot.currentData);
            Debug.Log($"锵！已切换到 {slotIndex + 1} 号武器：{itemInSlot.currentData.itemName}");
        }
        else
        {
            // 格子是空的，或者装的不是武器，就空手
            weaponManager.UnequipWeapon();
            Debug.Log($" {slotIndex + 1} 号武器栏为空，收起武器。");
        }
    }

}