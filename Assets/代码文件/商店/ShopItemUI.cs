using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

// 引入 IPointerClickHandler 接口来监听鼠标点击
public class ShopItemUI : MonoBehaviour, IPointerClickHandler
{
    [Header("UI 组件")]
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descText;
    public TextMeshProUGUI priceText;

    private ItemData currentData; // 记录自己卖的是什么

    // 接收数据并更新 UI
    public void SetupItem(ItemData data)
    {
        currentData = data;

        if (iconImage != null && data.itemIcon != null) iconImage.sprite = data.itemIcon;
        if (nameText != null) nameText.text = data.itemName;
        if (descText != null) descText.text = data.description;
        if (priceText != null) priceText.text =data.buyPrice + " ATP";
    }

    // 监听鼠标点击
    public void OnPointerClick(PointerEventData eventData)
    {
        // 如果是鼠标右键点击
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (currentData != null)
            {
                // 呼叫商店大管家，申请打开购买弹窗
                ShopManager.Instance.OpenPurchaseDialog(currentData);
            }
        }
    }
}