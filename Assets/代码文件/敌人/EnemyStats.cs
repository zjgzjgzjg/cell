using UnityEngine;
using UnityEngine.UI;
using System.Collections; // 引入协程
public class EnemyStats : MonoBehaviour
{

    [Header("怪物属性")]
    public float maxHp = 100f;
    // 【新增】：怪物的攻击力，不同怪物可以在 Inspector 里设置不同的值！
    public float attackDamage = 15f;

    private float currentHp;

    private EnemyAI aiBrain;
    private Animator animator;

    [Header("UI 引用")]
    // 【新增】：拖入刚刚做好的 Fill 图片
    public Image healthBarFill;
    public GameObject healthBarCanvas; // 拖入整个 HealthBarCanvas，死了就把它隐藏

    [Header("怪物音效")]
    public AudioClip hitSound;   // 怪物挨打声
    public AudioClip deathSound; // 怪物死亡声

    private AudioSource audioSource;

    private void Start()
    {
        currentHp = maxHp;
        aiBrain = GetComponent<EnemyAI>();
        animator = GetComponent<Animator>();

        // 初始化血条满血
        if (healthBarFill != null) healthBarFill.fillAmount = 1f;

        audioSource = GetComponent<AudioSource>();
    }

    // 接收伤害的函数
    public void TakeDamage(float damage)
    {
        // 如果已经死了，就不再鞭尸受击了
        if (aiBrain != null && aiBrain.isDead) return;

        currentHp -= damage;
        Debug.Log($"【敌人受击】受到 {damage} 点伤害！剩余血量: {currentHp}");

        // --- 【新增：更新血条 UI】 ---
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = currentHp / maxHp;
        }
        // ------------------------------

        // --- 【新增：播放怪物挨打音效】 ---
        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }


        if (currentHp <= 0)
        {
            Die();
        }
        else
        {
            // 没死，触发受击硬直！
            StartCoroutine(HitStunRoutine());
        }
    }
    // 处理挨打僵直的协程
    private IEnumerator HitStunRoutine()
    {
        // 1. 播放受伤动画
        if (animator != null) animator.SetTrigger("Hit");

        // 2. 告诉大脑：你被击僵直了，别动！
        if (aiBrain != null) aiBrain.isStunned = true;

        // 3. 僵直 0.5 秒 (这个时间最好和你的受击动画长度差不多)
        yield return new WaitForSeconds(0.2f);

        // 4. 恢复清醒，继续追杀玩家
        if (aiBrain != null) aiBrain.isStunned = false;
    }
    private void Die()
    {
        Debug.Log("敌人死亡！");
        if (aiBrain != null) aiBrain.isDead = true;

        // 播放死亡动画
        if (animator != null) animator.SetTrigger("Die");


        // 【新增】：怪物死了，把头顶的血条藏起来
        if (healthBarCanvas != null) healthBarCanvas.SetActive(false);

        // 关闭怪物的碰撞体，防止它死了还像一堵墙一样挡路
        Collider coll = GetComponent<Collider>();
        if (coll != null) coll.enabled = false;

        // --- 【新增：播放死亡音效】 ---
        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }
        // 3 秒后让尸体消失
        Destroy(gameObject, 3f);
    }
}