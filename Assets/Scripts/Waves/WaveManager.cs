using UnityEngine;
using System.Collections;

// Class định nghĩa một nhóm quái vật
[System.Serializable]
public class EnemyGroup
{
    public GameObject enemyPrefab; // Kéo Prefab quái (chạy nhanh, trâu, boss...) vào đây
    public int count;              // Số lượng con quái này
}

// Class định nghĩa 1 Wave (có thể chứa nhiều nhóm quái)
[System.Serializable]
public class WaveConfig
{
    public EnemyGroup[] enemyGroups; // Ví dụ: 5 con thường, sau đó 2 con chạy nhanh
    public float timeBetweenSpawns = 1f; // Tốc độ đẻ quái của wave này
}

public class WaveManager : MonoBehaviour
{
    public EnemySpawner enemySpawner;
    public CardChoiceManager cardManager;

    [Header("Wave Settings")]
    public int currentWave;
    public WaveConfig[] waves; // Mảng này chứa toàn bộ kịch bản các Wave
    public float timeBetweenWaves = 2f;

    private void Start()
    {
        StartCoroutine(RunWaves());
    }

    private IEnumerator RunWaves()
    {
        if (enemySpawner == null) yield break;

        for (int waveIndex = 0; waveIndex < waves.Length; waveIndex++)
        {
            currentWave = waveIndex + 1;
            WaveConfig currentWaveConfig = waves[waveIndex];

            // 1. Sinh quái theo kịch bản của Wave hiện tại
            yield return StartCoroutine(SpawnWave(currentWaveConfig));

            // 2. Đợi quái chết hết
            yield return StartCoroutine(WaitForAllEnemiesToBeDefeated());

            // 3. Logic hiển thị thẻ bài (Cứ 3 wave)
            if (currentWave % 3 == 0 && currentWave < waves.Length)
            {
                if (cardManager != null)
                {
                    cardManager.ShowRandomCards();
                    yield return new WaitUntil(() => Time.timeScale > 0f);
                }
            }

            // 4. Nghỉ chuyển wave
            if (waveIndex < waves.Length - 1)
            {
                yield return new WaitForSeconds(timeBetweenWaves);
            }
        }
    }

    private IEnumerator SpawnWave(WaveConfig config)
    {
        // Duyệt qua từng nhóm quái trong Wave
        foreach (EnemyGroup group in config.enemyGroups)
        {
            // Sinh ra số lượng quái tương ứng của nhóm đó
            for (int i = 0; i < group.count; i++)
            {
                enemySpawner.SpawnEnemy(group.enemyPrefab); // Đẩy đúng prefab đó sang Spawner
                yield return new WaitForSeconds(config.timeBetweenSpawns);
            }
        }
    }

    private IEnumerator WaitForAllEnemiesToBeDefeated()
    {
        while (HasActiveEnemies())
        {
            yield return null;
        }
    }

    private bool HasActiveEnemies()
    {
        if (enemySpawner == null || enemySpawner.enemiesParent == null) return false;

        for (int i = 0; i < enemySpawner.enemiesParent.childCount; i++)
        {
            Transform child = enemySpawner.enemiesParent.GetChild(i);
            if (child.gameObject.activeSelf) return true;
        }
        return false;
    }
}