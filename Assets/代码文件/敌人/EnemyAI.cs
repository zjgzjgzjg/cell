using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("目标设置")]
    public Transform target; // 玩家 

    [Header("AI 参数")]
    
    public float attackRange = 2f;   // 能够打到玩家的攻击距离
    public float attackCooldown = 2f; // 攻击间隔时间 (秒)

    private NavMeshAgent agent;
    private Animator animator;
    private float lastAttackTime = 0f;

    // 状态开关
    public bool isDead = false;
    public bool isStunned = false;

    // 【新增】：缓存玩家的 Stats 脚本，方便时刻查看玩家死没死
    private PlayerStats targetStats;

    [Header("怪物音效")]
    public AudioClip attackSound; // 怪物挥拳/咆哮声

    private AudioSource audioSource;
    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) target = playerObj.transform;
        }
        if (target != null)
        {
            targetStats = target.GetComponent<PlayerStats>();
        }

        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (isDead || isStunned || target == null)
        {
            if (agent.isOnNavMesh) agent.isStopped = true;
            return;
        }

        float distanceToTarget = Vector3.Distance(target.position, transform.position);

        if (targetStats != null && targetStats.isDead)
        {
            if (agent.isOnNavMesh) agent.isStopped = true;
            if (animator != null) animator.SetFloat("Speed", 0f); // 停止播放跑步动画
            return; // 核心：直接 return，不再执行下面的追击和攻击逻辑！
        }

        if (distanceToTarget <= attackRange)
        {
            // --- 【状态：攻击】 ---
            if (agent.isOnNavMesh) agent.isStopped = true;
            FaceTarget();

            if (Time.time >= lastAttackTime + attackCooldown)
            {
                AttackPlayer();
            }
        }
        else
        {
            // --- 【状态：无限追击】 ---
            // 只要没进攻击范围，就不管多远直接朝玩家跑！
            if (agent.isOnNavMesh)
            {
                agent.isStopped = false;
                agent.SetDestination(target.position);
            }
        }

        // 同步动画速度
        if (animator != null)
        {
            float speed = agent.velocity.magnitude;
            animator.SetFloat("Speed", speed);
        }
    }

    private void AttackPlayer()
    {

        lastAttackTime = Time.time;
        //if (animator != null) animator.SetTrigger("Attack");
        //Debug.Log("?? 怪物发起了攻击！");

        // 开启一个攻击判定协程
        StartCoroutine(DealDamageRoutine());
    }

    // 【新增】：处理攻击伤害和动画延迟的协程
    private System.Collections.IEnumerator DealDamageRoutine()
    {
        // 1. 播放攻击动画
        if (animator != null) animator.SetTrigger("Attack");
        Debug.Log("?? 怪物发起了攻击！");

        // 2. 稍微等个 0.5 秒（也就是怪物的拳头挥到一半、快要打中玩家的时候）
        // 如果你的怪物攻击动画很快，这里可以改成 0.3f
        yield return new WaitForSeconds(0.3f);

        // 3. 0.5 秒后，检查怪物是不是在此期间被打死了或者被僵直打断了
        if (isDead || isStunned) yield break;

        // 4. 检查玩家是不是还在攻击范围内 (稍微给点容错距离，+0.5f)
        float distance = Vector3.Distance(target.position, transform.position);
        if (distance <= attackRange + 0.5f)
        {
            // 抓取玩家身上的 PlayerStats 脚本，并扣血！
            PlayerStats pStats = target.GetComponent<PlayerStats>();
            EnemyStats myStats = GetComponent<EnemyStats>(); // 获取自己的攻击力

            if (pStats != null && myStats != null)
            {
                pStats.TakeDamage(myStats.attackDamage);
            }
        }
        else
        {
            Debug.Log("躲过去了！怪物挥空了！");
        }

        // --- 【新增：播放怪物攻击音效】 ---
        if (audioSource != null && attackSound != null)
        {
            audioSource.PlayOneShot(attackSound);
        }
    }
    private void FaceTarget()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // 现在只画出红色的攻击范围即可
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
