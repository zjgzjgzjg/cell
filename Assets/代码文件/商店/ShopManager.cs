using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance;

    [Header("UI 引用")]
    public GameObject shopPanel;
    public Transform goodsArea;         // 挂载了 GridLayoutGroup 的那个父节点
    public GameObject shopItemPrefab;   // 你刚做好的商品预制体
    public TextMeshProUGUI playerMoneyText;
    public TextMeshProUGUI[] tabButtonText;
  

    [Header("商品配置库 (把想卖的东西拖进来)")]
    public List<ItemData> weaponGoods;     // 武器类商品
    public List<ItemData> soulJadeGoods;   // 魂玉类商品
    public List<ItemData> consumableGoods; // 道具类商品

    private bool isShopOpen = false;

    [Header("购买弹窗 UI")]
    public GameObject purchaseDialog;
    public Image dialogIcon;
    public TextMeshProUGUI dialogNameText;
    public Slider quantitySlider;           // 滑动条
    public TextMeshProUGUI quantityText;    // 显示数量的文本
    public TextMeshProUGUI totalPriceText;  // 显示总价的文本

    private ItemData itemToBuy;             // 记录当前正在买哪个物品
    private int buyQuantity = 1;            // 记录当前打算买多少个



    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        CloseShop(); // 游戏开始时确保商店关闭
    }

    // 打开商店 (由 ShopNPC 脚本调用)
    public void OpenShop()
    {
        isShopOpen = true;
        if (shopPanel != null) shopPanel.SetActive(true);

        // 1. 解锁鼠标，禁用玩家控制 (复用我们之前写在 PlayerController 里的逻辑)
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        if (InventoryManager.Instance != null && InventoryManager.Instance.playerController != null)
        {
            InventoryManager.Instance.playerController.canControl = false;
        }

        // 2. 刷新玩家余额
        UpdatePlayerMoney();

        // 3. 默认打开第一个分类 (武器)
        SwitchTab(0);
    }

    // 关闭商店
    public void CloseShop()
    {
        isShopOpen = false;
        if (shopPanel != null) shopPanel.SetActive(false);

        // 恢复鼠标锁定和玩家控制
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        if (InventoryManager.Instance != null && InventoryManager.Instance.playerController != null)
        {
            InventoryManager.Instance.playerController.canControl = true;
        }
    }

    // 切换标签页 (供 UI Button 点击调用：0=武器, 1=魂玉, 2=道具)
    public void SwitchTab(int tabIndex)
    {

        // --- 改变按钮颜色的核心逻辑 ---
        if (tabButtonText != null)
        {
            // 遍历我们存起来的 3 个按钮的背景图
            for (int i = 0; i < tabButtonText.Length; i++)
            {
                if (tabButtonText[i] != null)
                {
                    // 【核心变色句】
                    // 意思是：如果当前这个按钮的编号 (i) 正好等于玩家点击的分类编号 (tabIndex)，
                    // 就把它变成高亮色 (highlightColor)，否则统统变成普通色 (normalColor)。
                    tabButtonText[i].color = (i == tabIndex) ? Color.red : Color.black;
                }
            }
        }
        // ------------------------------

        // 1. 清空当前货架上的所有商品 (销毁旧的 UI)
        foreach (Transform child in goodsArea)
        {
            Destroy(child.gameObject);
        }

        // 2. 决定要展示哪个列表
        List<ItemData> targetList = new List<ItemData>();
        if (tabIndex == 0) targetList = weaponGoods;
        else if (tabIndex == 1) targetList = soulJadeGoods;
        else if (tabIndex == 2) targetList = consumableGoods;

        // 3. 遍历列表，生成新的商品 UI
        foreach (ItemData item in targetList)
        {
            GameObject newGoodsObj = Instantiate(shopItemPrefab, goodsArea);
            ShopItemUI ui = newGoodsObj.GetComponent<ShopItemUI>();
            if (ui != null)
            {
                ui.SetupItem(item); // 注入数据
            }
        }
    }

    // 更新右下角的余额显示
    public void UpdatePlayerMoney()
    {
        if (InventoryManager.Instance != null && InventoryManager.Instance.playerController != null)
        {
            PlayerStats stats = InventoryManager.Instance.playerController.GetComponent<PlayerStats>();
            if (stats != null && playerMoneyText != null)
            {
                playerMoneyText.text = "当前余额：" + stats.currentATP + " ATP";
            }
        }
    }

    // 接收商品发来的右键点击请求 (预留接口，下一步写弹窗)
    public void OpenPurchaseDialog(ItemData item)
    {
        itemToBuy = item;
        buyQuantity = 1;

        purchaseDialog.SetActive(true);
        if (dialogIcon != null) dialogIcon.sprite = item.itemIcon;
        if (dialogNameText != null) dialogNameText.text = item.itemName;

        // 智能设置滑动条的最大值
        quantitySlider.minValue = 1;

        // 算出玩家最多能买多少个 (防止没钱还乱拉滑动条)
        PlayerStats stats = InventoryManager.Instance.playerController.GetComponent<PlayerStats>();
        int maxCanBuy = stats.currentATP / item.buyPrice;

        if (maxCanBuy < 1) maxCanBuy = 1; // 哪怕买不起1个，也允许显示1，点确认时再提示没钱
        if (!item.isStackable) maxCanBuy = 1; // 武器和魂玉不可堆叠，一次只能买 1 个！
        if (maxCanBuy > 99) maxCanBuy = 99;   // 上限 99 个

        quantitySlider.maxValue = maxCanBuy;
        quantitySlider.value = 1; // 默认拉到 1

        UpdateDialogUI(); // 刷新文字
    }

    // 2. 当玩家拖动滑动条时，自动调用这个函数刷新 UI
    public void OnSliderValueChanged(float value)
    {
        buyQuantity = (int)value;
        UpdateDialogUI();
    }

    // 3. 实时刷新数量和总价文字
    private void UpdateDialogUI()
    {
        if (quantityText != null) quantityText.text = "数量: " + buyQuantity;
        if (totalPriceText != null) totalPriceText.text = "总价: " + (itemToBuy.buyPrice * buyQuantity) + " ATP";
    }

    // 4. 玩家点击“确认购买”按钮
    public void ConfirmPurchase()
    {
        if (itemToBuy == null) return;

        PlayerStats stats = InventoryManager.Instance.playerController.GetComponent<PlayerStats>();
        int totalCost = itemToBuy.buyPrice * buyQuantity;

        // 第一关：检查钱够不够
        if (stats.currentATP >= totalCost)
        {
            // 第二关：尝试塞进背包 (呼叫背包大管家)
            bool canAdd = InventoryManager.Instance.AddItem(itemToBuy, buyQuantity);

            if (canAdd)
            {
                // 扣钱！交货！
                stats.SpendATP(totalCost);
                UpdatePlayerMoney();       // 刷新商店面板的余额
                Debug.Log($"成功购买 {buyQuantity} 个 {itemToBuy.itemName}！");
                ClosePurchaseDialog();     // 关掉弹窗
                //Debug.Log($"成功购买 {buyQuantity} 个 {itemToBuy.itemName}！");
            }
            else
            {
                Debug.LogWarning("背包空间不足，购买失败！");
            }
        }
        else
        {
            Debug.LogWarning("ATP 余额不足，没钱啦！");
        }
    }

    // 5. 玩家点击“取消”按钮
    public void ClosePurchaseDialog()
    {
        purchaseDialog.SetActive(false);
        itemToBuy = null;
    }
}