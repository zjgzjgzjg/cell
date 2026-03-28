using UnityEngine;
using UnityEngine.UI; // 【新增】：引入 UI 命名空间
using System.Collections; // 【新增】：引入协程命名空间
public class WeaponManager : MonoBehaviour
{
    [Header("武器挂载点")]
    public Transform weaponHolder; // 刚刚建在右手骨骼下的那个空物体

    // 【新增】：近战与远程的攻击范围设定
    [Header("战斗参数")]
    public float meleeAttackRange = 2f; // 近战判定半径
    public float meleeAttackDistance = 1.5f; // 近战判定中心点离玩家有多远
    public float rangedAttackDistance = 50f; // 远程射击距离

    private GameObject currentWeaponObj; // 当前手里的 3D 武器实例
    private ItemData currentWeaponData;  // 当前手里武器的数据
    // 【新增】：获取动画机，用来控制动作
    private Animator animator;
    // 装备武器
    // 【新增】：获取玩家属性，以便知道砍一刀扣多少血
    private PlayerStats playerStats;

    // --- 【新增：射击视觉反馈】 ---
    [Header("射击视觉反馈")]
    public GameObject crosshairUI;        // 拖入屏幕中心的准心 Image
    public LineRenderer currentLineRenderer; // 装备枪时自动获取它的 LineRenderer
    public Transform currentMuzzlePoint;    // 装备枪时自动获取它的枪口点
    public float laserDuration = 0.05f;   // 激光束显示多长时间 (闪一下)
    // ------------------------------------

    // 【新增】：记录上一次攻击的时间
    private float lastAttackTime = 0f;

    // 【新增】获取发声器
    private AudioSource audioSource;
    private void Start()
    {
        // 游戏开始时自动获取身上的动画机组件
        animator = GetComponent<Animator>();
        playerStats = GetComponent<PlayerStats>(); // 获取主角身上的属性脚本
    }

    // 【新增】：时刻监听鼠标左键点击
    private void Update()
    {
        // 只有在手里有武器，且按下了鼠标左键 (0) 时，才触发攻击
        if (currentWeaponData != null && Input.GetMouseButtonDown(0))
        {
            // --- 【修改：加入攻击间隔(冷却)判断】 ---
            // 只有当前时间 >= 上次攻击时间 + 武器的攻击间隔，才允许再次攻击
            if (Time.time >= lastAttackTime + currentWeaponData.attackRate)
            {
                Attack();
            }
            else
            {
                Debug.Log($"武器还在冷却中！还需要 {(lastAttackTime + currentWeaponData.attackRate) - Time.time:F1} 秒");
            }
        }
    }
    public void EquipWeapon(ItemData weaponData)
    {
        // 1. 如果手里已经有武器了，先把它销毁（收起来）
        if (currentWeaponObj != null)
        {
            Destroy(currentWeaponObj);
            currentWeaponData = null;
        }

        // 1. 隐藏准心和清理之前的 LineRenderer 引用
        if (crosshairUI != null) crosshairUI.SetActive(false);
        currentLineRenderer = null;
        currentMuzzlePoint = null;


        // 如果传入的数据为空，说明是卸下武器，直接结束
        if (weaponData == null || weaponData.weaponPrefab == null) return;

        // 2. 生成新武器的 3D 模型
        currentWeaponData = weaponData;
        currentWeaponObj = Instantiate(weaponData.weaponPrefab, weaponHolder);

        // 3. 强制归位，确保武器完美贴合手部挂载点
        currentWeaponObj.transform.localPosition = Vector3.zero;
        currentWeaponObj.transform.localRotation = Quaternion.identity;
        // 注意：如果你发现生成的武器太大或太小，可以通过调整预制体原本的 Scale 来解决

        // --- 【新增：如果是枪，开启准心并获取 LineRenderer】 ---
        if (currentWeaponData.weaponStyle == WeaponStyle.Ranged)
        {
            if (crosshairUI != null) crosshairUI.SetActive(true);

            // 自动从生成的枪 Prefab 及其子物体里找 MuzzlePoint 和 LineRenderer
            // 假设你的 MuzzlePoint 下挂了 LineRenderer 组件
            currentLineRenderer = currentWeaponObj.GetComponentInChildren<LineRenderer>();

            // 如果 LineRenderer 是挂在 MuzzlePoint 上的，获取它的 Transform
            if (currentLineRenderer != null)
            {
                currentMuzzlePoint = currentLineRenderer.transform;
            }
        }
        // -----------------------------------------------------

        // --- 【新增：切换拿武器的待机/跑步姿势】 ---
        if (animator != null)
        {
            // 我们约定一个动画参数叫 "WeaponStyle" (0=空手, 1=近战, 2=远程)
            if (currentWeaponData.weaponStyle == WeaponStyle.Melee)
                animator.SetInteger("WeaponStyle", 1);
            else if (currentWeaponData.weaponStyle == WeaponStyle.Ranged)
                animator.SetInteger("WeaponStyle", 2);
        }
        // ------------------------------------------
    }

    // 清空双手
    public void UnequipWeapon()
    {
        //EquipWeapon(null);

        if (currentWeaponObj != null) Destroy(currentWeaponObj);
        currentWeaponData = null;

        // 【新增】：卸下武器时，恢复空手姿势
        if (animator != null) animator.SetInteger("WeaponStyle", 0);

        // 【新增】：卸下武器时关闭准心
        if (crosshairUI != null) crosshairUI.SetActive(false);

        if (animator != null) animator.SetInteger("WeaponStyle", 0);
    }

    

private void Attack()
    {
        // 【新增】：成功发起攻击时，刷新“上次攻击时间”
        lastAttackTime = Time.time;
        // 告诉动画机：播放攻击动画！
        animator.SetTrigger("Attack");

        // --- 【新增：播放当前武器的专属音效】 ---
        if (audioSource != null && currentWeaponData != null && currentWeaponData.attackSound != null)
        {
            // PlayOneShot 意思是“播放一次”，它允许声音重叠，非常适合连续攻击！
            audioSource.PlayOneShot(currentWeaponData.attackSound);
        }
        // ----------------------------------------

        // 根据不同的武器流派，执行不同的底层逻辑（这部分是为以后做伤害判定留的接口）
        if (currentWeaponData.weaponStyle == WeaponStyle.Melee)
        {
            Debug.Log("【近战攻击】 挥舞洛施刀！(后续可在此添加射线或碰撞检测)");
            StartCoroutine(DealMeleeDamageRoutine());
            //MeleeAttackLogic(); 
        }
        else if (currentWeaponData.weaponStyle == WeaponStyle.Ranged)
        {
            Debug.Log("【远程攻击】 能量枪开火！(后续可在此生成子弹Prefab)");
            ShootLogic();
        }
    }

    // --- 【近战伤害判定：球形范围检测】 ---
    // --- 【修改：近战伤害计算】 ---

    private System.Collections.IEnumerator DealMeleeDamageRoutine()
    {
        yield return new WaitForSeconds(0.3f);
        MeleeAttackLogic();
    }

    private void MeleeAttackLogic()
    {
        Vector3 attackPoint = transform.position + transform.forward * meleeAttackDistance;
        Collider[] hitEnemies = Physics.OverlapSphere(attackPoint, meleeAttackRange);

        bool hitSomething = false;

        // 【核心】：计算总伤害 = 玩家最终攻击力 + 武器固定伤害
        float totalDamage = playerStats.atk + currentWeaponData.weaponDamage;

        foreach (Collider hit in hitEnemies)
        {
            if (hit.CompareTag("Enemy"))
            {
                //// 造成总伤害！
                hit.GetComponent<EnemyStats>().TakeDamage(totalDamage);
                hitSomething = true;
            }
        }

        if (hitSomething) Debug.Log($"?? 砍中敌人！造成了 {totalDamage} 点伤害！");
    }

    // --- 【修改：远程伤害计算】 ---
    private void ShootLogic()
    {
        //if (!Cursor.visible || Cursor.lockState == CursorLockMode.None) return;

        Transform camTransform = Camera.main.transform;
        Vector3 finalHitPoint = Vector3.zero;
        
        // 【核心】：计算总伤害 = 玩家最终攻击力 + 武器固定伤害
        float totalDamage = playerStats.atk + currentWeaponData.weaponDamage;

        if (Physics.Raycast(camTransform.position, camTransform.forward, out RaycastHit hitInfo, rangedAttackDistance))
        {
            finalHitPoint = hitInfo.point;

            if (hitInfo.collider.CompareTag("Enemy"))
            {
                // 造成总伤害！
                hitInfo.collider.GetComponent<EnemyStats>().TakeDamage(totalDamage);
                Debug.Log($"?? 击中敌人！造成了 {totalDamage} 点伤害！");
            }
            else
            {
                Debug.Log("打错了");
            }
        }
        else
        {
            finalHitPoint = camTransform.position + camTransform.forward * rangedAttackDistance;
            Debug.Log("打空了");
        }

        if (currentLineRenderer != null && currentMuzzlePoint != null)
        {
            StartCoroutine(LaserRoutine(finalHitPoint));
        }
    }

    // --- 【新增：激光显示与消失的协程】 ---
    private IEnumerator LaserRoutine(Vector3 hitPoint)
    {
        // 防止意外
        if (currentLineRenderer == null || currentMuzzlePoint == null) yield break;

        // 1. 强制激活 LineRenderer 组件
        currentLineRenderer.enabled = true;

        // 2. 设置激光束的起点和终点
        currentLineRenderer.SetPosition(0, currentMuzzlePoint.position); // 起点是枪口位置
        currentLineRenderer.SetPosition(1, hitPoint);                   // 终点是撞击位置（或最大射程处）

        // 3. 等待 laserDuration 时间 (比如 0.05 秒)
        yield return new WaitForSeconds(laserDuration);

        // 4. 关闭 LineRenderer 组件
        currentLineRenderer.enabled = false;
    }
    // ---------------------------------------

    // 【辅助功能】：在 Unity 编辑器里画出近战的判定范围，方便你调整距离
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 attackPoint = transform.position + transform.forward * meleeAttackDistance;
        Gizmos.DrawWireSphere(attackPoint, meleeAttackRange);
    }
}