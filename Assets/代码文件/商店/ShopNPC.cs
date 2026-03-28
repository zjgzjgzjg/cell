using UnityEngine;
using TMPro;

public class ShopNPC : MonoBehaviour
{
    [Header("UI 提示")]
    public GameObject promptUI; // 拖入场景中 "按 E 打开商店" 的 UI 提示文字

    private bool isPlayerNear = false; // 记录玩家是否在附近

    private void Start()
    {
        // 游戏开始时隐藏提示
        if (promptUI != null) promptUI.SetActive(false);
    }

    private void Update()
    {
        // 如果玩家在附近，并且按下了 E 键
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            OpenShop();
        }
    }

    private void OpenShop()
    {
        if (ShopManager.Instance != null)
        {
            ShopManager.Instance.OpenShop();
        }

        if (promptUI != null) promptUI.SetActive(false);
    }

    // 当有物体进入触发器范围
    private void OnTriggerEnter(Collider other)
    {
        // 检查进入的是不是主角 (需要给 CurPlayer 设置 Tag 为 "Player")
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            if (promptUI != null) promptUI.SetActive(true);
        }
    }

    // 当有物体离开触发器范围
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            if (promptUI != null) promptUI.SetActive(false);
        }
    }
}