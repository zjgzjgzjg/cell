using UnityEngine;

public class TestItemUI : MonoBehaviour
{
    [Header("想刷出的物品")]
    public ItemData testItemData;
    public int testAmount = 1;

    void Update()
    {
        // 每当按下键盘的 空格键 (Space) 时，就让管家给包里塞东西
        if (Input.GetKeyDown(KeyCode.K))
        {
            if (InventoryManager.Instance != null && testItemData != null)
            {
                InventoryManager.Instance.AddItem(testItemData, testAmount);
                Debug.Log("获得物品：" + testItemData.itemName + " x" + testAmount);
            }
        }
    }
}