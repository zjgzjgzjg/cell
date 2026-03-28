using UnityEngine;
using UnityEngine.EventSystems;

// 添加用于接收拖拽的接口
public class SlotUI : MonoBehaviour, IDropHandler
{
    // 定义这个格子属于哪个区域
    public enum SlotType { Main, Weapon, SoulJade }
    public SlotType slotType = SlotType.Main;

    // 当有物品被拖拽到这个格子上并松开鼠标时，会自动调用这个函数
    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedObj = eventData.pointerDrag;
        if (droppedObj == null) return;

        ItemUI draggedItem = droppedObj.GetComponent<ItemUI>();
        if (draggedItem != null && draggedItem.currentData != null)
        {
            // 1. 获取物品的类型
            ItemType draggedType = draggedItem.currentData.itemType;

            // 2. 核心判定逻辑：查身份证
            bool canAccept = false;

            switch (slotType)
            {
                case SlotType.Main:
                    canAccept = true; // 主背包：海纳百川，啥都收
                    break;
                case SlotType.Weapon:
                    if (draggedType == ItemType.Weapon) canAccept = true; // 武器栏：只收武器
                    break;
                case SlotType.SoulJade:
                    if (draggedType == ItemType.SoulJade) canAccept = true; // 魂玉栏：只收魂玉
                    break;
            }

           
            // 3. 根据判定结果执行动作
            if (canAccept)
            {
                // 检查这个格子当前是否已经有物品了？
                ItemUI existingItem = GetComponentInChildren<ItemUI>();

                if (existingItem != null)
                {
                    // 【情况A：格子里有东西】

                    // 判断：如果是同一种物品，且允许堆叠
                    if (existingItem.currentData == draggedItem.currentData && existingItem.currentData.isStackable)
                    {
                        int totalAmount = existingItem.currentAmount + draggedItem.currentAmount;
                        int maxStack = existingItem.currentData.maxStack;

                        if (totalAmount <= maxStack)
                        {
                            // 完美合并：数量没超标。更新原有物品数量，销毁拖拽的物品。
                            existingItem.UpdateAmount(totalAmount);
                            Destroy(draggedItem.gameObject);
                        }
                        else
                        {
                            // 溢出合并：数量超了。原有物品填满，拖拽物品扣除放入的数量，并自动退回原位。
                            existingItem.UpdateAmount(maxStack);
                            draggedItem.UpdateAmount(totalAmount - maxStack);
                            // 注：这里不需要写退回原位的代码，因为 draggedItem 的父节点没变，
                            // OnEndDrag 会自动把它送回 originalParent。
                        }
                    }
                    else
                    {
                        // 判断：不是同一种物品，或者不可堆叠 -> 【执行交换逻辑】
                        // 把格子里的老物品，送到拖拽物品的老家（originalParent）
                        existingItem.transform.SetParent(draggedItem.originalParent);
                        existingItem.transform.localPosition = Vector3.zero;
                        existingItem.SetDisplayMode(draggedItem.originalParent.GetComponent<SlotUI>().slotType);

                        // 把拖拽的新物品，放到当前格子里
                        draggedItem.transform.SetParent(transform);
                        draggedItem.transform.localPosition = Vector3.zero;
                        draggedItem.SetDisplayMode(this.slotType);
                    }
                }
                else
                {
                    // 【情况B：格子是空的】 -> 直接放进去
                    draggedItem.transform.SetParent(transform);
                    draggedItem.transform.localPosition = Vector3.zero;
                    draggedItem.SetDisplayMode(this.slotType);
                }

                // 【新增这一段】：只要物品发生了合法的移动（穿上、脱下、互换位置），立刻通知玩家刷新属性！
                if (InventoryManager.Instance != null && InventoryManager.Instance.playerController != null)
                {
                    PlayerStats stats = InventoryManager.Instance.playerController.GetComponent<PlayerStats>();
                    if (stats != null)
                    {
                        stats.UpdateEquipmentStats();
                    }
                }

            }
            else
            {
                Debug.Log($"放不进去！这个格子是 {slotType} 专用的，你拿的是 {draggedType}！");
            }
        }
    }
}