using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("生成配置")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;

    [Header("波次时间控制")]
    public float startDelay = 5f;     // 开局等待时间 (5秒)
    public float spawnInterval = 2f;  // 每次生成的间隔 (2秒)
    public float waveDuration = 10f;  // 每波持续生成的时间 (10秒)
    public float waveCooldown = 30f;  // 波次之间的冷却时间 (30秒)

    private int currentWave = 1;      // 记录当前是第几波

    private void Start()
    {
        StartCoroutine(WaveRoutine());
    }

    // 核心波次循环协程
    private IEnumerator WaveRoutine()
    {
        // 1. 开局准备时间
        Debug.Log($"? 游戏开始，{startDelay}秒后迎接第一波敌人！");
        yield return new WaitForSeconds(startDelay);

        // 2. 进入无限波次循环
        while (true)
        {
            Debug.Log($"?? 第 {currentWave} 波开始生成！");

            // --- 【阶段A：持续生成 10 秒】 ---
            float timer = 0f;
            while (timer < waveDuration)
            {
                SpawnEnemiesAtAllPoints();
                yield return new WaitForSeconds(spawnInterval);
                timer += spawnInterval; // 计时器增加 2 秒
            }

            Debug.Log($"?? 第 {currentWave} 波生成结束！请清剿残敌！");

            // --- 【阶段B：等待玩家清场】 ---
            // 只要场上还有活着的怪物（或者还没消失的尸体），就一直卡在这里等
            while (AreEnemiesAlive())
            {
                // 每隔 1 秒检查一次，节省性能
                yield return new WaitForSeconds(1f);
            }

            Debug.Log($"?? 恭喜！第 {currentWave} 波已被全部消灭！");

            // --- 【阶段C：30秒安全冷却期】 ---
            Debug.Log($"? 进入安全期！{waveCooldown}秒后下一波将到来！");
            yield return new WaitForSeconds(waveCooldown);

            // 冷却结束，波次+1，进入下一次大循环！
            currentWave++;
            // （未来你可以在这里根据 currentWave 的数值，换更厉害的怪物预制体）
        }
    }

    // 在所有出生点各生成一个敌人
    private void SpawnEnemiesAtAllPoints()
    {
        if (enemyPrefab == null || spawnPoints.Length == 0) return;

        foreach (Transform point in spawnPoints)
        {
            Instantiate(enemyPrefab, point.position, point.rotation);
        }
    }

    // 检查场上是否还有怪物
    private bool AreEnemiesAlive()
    {
        // 寻找场景中所有标签为 "Enemy" 的物体
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        // 如果数组长度大于 0，说明还有怪没死透
        return enemies.Length > 0;
    }
}