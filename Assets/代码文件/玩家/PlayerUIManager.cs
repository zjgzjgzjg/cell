using UnityEngine;
using UnityEngine.UI; // 控制 Image
using TMPro;          // 控制 TextMeshPro

public class PlayerUIManager : MonoBehaviour
{
    public static PlayerUIManager Instance;

    [Header("血条 UI")]
    public Image hpFillImage;
    public TextMeshProUGUI hpText;

    [Header("属性与资产 UI")]
    public TextMeshProUGUI atkText;
    public TextMeshProUGUI defText;
    public TextMeshProUGUI atpText;

    [Header("游戏结束 UI")]
    public GameObject gameOverPanel; // 拖入你刚做好的 GameOverPanel
    private void Awake()
    {
        // 设置单例模式，方便全局调用
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // 更新血条和血量文字
    public void UpdateHP(float currentHp, float maxHp)
    {
        if (hpFillImage != null) hpFillImage.fillAmount = currentHp / maxHp;
        if (hpText != null) hpText.text = $"{currentHp} / {maxHp}";
    }

    // 更新攻击力和防御力文字
    public void UpdateStats(float atk, float def)
    {
        if (atkText != null) atkText.text = $"攻击: {atk}";
        if (defText != null) defText.text = $"防御: {def}";
    }

    // 更新 ATP 金币文字
    public void UpdateATP(int currentATP)
    {
        if (atpText != null) atpText.text = $"ATP: {currentATP}";
    }

    // 【新增】：呼叫显示游戏结束界面
    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            // 解锁鼠标，方便玩家点击“重新开始”或者“退出”按钮
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}