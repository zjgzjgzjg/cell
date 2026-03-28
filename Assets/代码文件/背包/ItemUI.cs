using UnityEngine;
using UnityEngine.UI;
using TMPro; // 如果你的 num 文本使用的是 TextMeshPro
using UnityEngine.EventSystems;

public class ItemUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    // 需要拖拽赋值的 UI 组件引用
    [Header("UI 组件引用")]
    public Image iconImage;           // 物品图标图片
    public TextMeshProUGUI numText;   // 物品数量文本 (对应你 prefab 里的 num)
    public TextMeshProUGUI nameText; // 【新增】名字文本的引用

    [HideInInspector] public ItemData currentData; // 记住自己的数据源
    [HideInInspector] public int currentAmount;    // 记住自己有多少个

    [HideInInspector] 
    public Transform originalParent; // 记录拖拽前它在哪个格子里
    private CanvasGroup canvasGroup;
    private Transform dragLayer; // 拖拽时所在的顶层区域

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        // 在场景中自动寻找我们即将创建的 DragLayer
        dragLayer = GameObject.Find("DragLayer")?.transform;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // 检查是不是鼠标右键点下来的
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            // 检查这玩意儿到底是不是消耗品（总不能把大刀给吃了吧）
            if (currentData != null && currentData.itemType == ItemType.Consumable)
            {
                // 呼叫大管家，申请使用自己
                InventoryManager.Instance.UseItem(this);
            }
        }
    }



    // A 函数：用于设置此物品 UI 显示哪些数据和数量
    public void SetupItem(ItemData data, int amount)
    {
        currentData = data;
        currentAmount = amount;

        if (data == null) { gameObject.SetActive(false); return; }
        gameObject.SetActive(true);

        if (iconImage != null && data.itemIcon != null)
        {
            iconImage.sprite = data.itemIcon;
            iconImage.preserveAspect = true;
        }

        // --- 【往下是新增的代码：初始化时立刻刷新排版和尺寸】 ---

        // 抬头看看自己当前挂在哪个格子下面
        SlotUI currentSlot = GetComponentInParent<SlotUI>();
        if (currentSlot != null)
        {
            // 如果找到了格子，立刻执行变身和改尺寸的指令
            SetDisplayMode(currentSlot.slotType);
            //SetDisplaySize(currentSlot.slotType);
        }

        // --------------------------------------------------------
        // 注意：这里我们移除了之前关于 numText 显示的逻辑，
        // 因为现在显示逻辑交给了下面的 SetDisplayMode 函数来统筹管理。
    }

    // 【核心新增函数】：根据目标格子类型，切换自己的显示状态
    public void SetDisplayMode(SlotUI.SlotType targetSlotType)
    {
        if (currentData == null) return;

        if (targetSlotType == SlotUI.SlotType.SoulJade)
        {
            // 如果在魂玉栏：显示名字，隐藏数量
            if (nameText != null)
            {
                nameText.gameObject.SetActive(true);
                nameText.text = currentData.itemName;
            }
            if (numText != null) numText.gameObject.SetActive(false);
        }
        else
        {
            // 如果在主背包或武器栏：隐藏名字，按需显示数量
            if (nameText != null) nameText.gameObject.SetActive(false);

            if (numText != null)
            {
                if (currentData.isStackable && currentAmount > 1)
                {
                    numText.gameObject.SetActive(true);
                    numText.text = currentAmount.ToString();
                }
                else
                {
                    numText.gameObject.SetActive(false);
                }
            }
        }

    }

    // 【新增函数】：用于堆叠时实时更新数量显示
    public void UpdateAmount(int newAmount)
    {
        currentAmount = newAmount;

        // 如果有数字文本组件，根据情况决定是否显示
        if (numText != null)
        {
            if (currentData != null && currentData.isStackable && currentAmount > 1)
            {
                numText.gameObject.SetActive(true);
                numText.text = currentAmount.ToString();
            }
            else
            {
                numText.gameObject.SetActive(false);
            }
        }
    }

    // 1. 当鼠标刚开始拖拽时调用
    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent; // 记住老家在哪

        // 把它移动到 DragLayer（最顶层），这样拖动时就不会被其他格子挡住
        if (dragLayer != null) transform.SetParent(dragLayer);

        // 关键：关闭射线遮挡！这样鼠标才能“穿透”图片，检测到下面是哪个格子
        canvasGroup.blocksRaycasts = false;
    }

    // 2. 拖拽过程中调用（让物品跟着鼠标走）
    public void OnDrag(PointerEventData eventData)
    {
        // 这里的鼠标位置需要稍微处理一下，才能完美贴合 UI 坐标
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            (RectTransform)transform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector3 globalMousePos);

        transform.position = globalMousePos;
    }

    // 3. 拖拽松开鼠标时调用
    public void OnEndDrag(PointerEventData eventData)
    {
        // 恢复射线遮挡，让它重新可以被点击
        canvasGroup.blocksRaycasts = true;

        // 如果拖拽结束时，它没有被新的格子接收（比如扔到了背包外面），就让它回老家
        if (transform.parent == dragLayer)
        {
            transform.SetParent(originalParent);
            transform.localPosition = Vector3.zero; // 居中
        }
    }
}