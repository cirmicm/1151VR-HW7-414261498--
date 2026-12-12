using System.Collections.Generic;
using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [System.Serializable]
    public class CoinSpawnEntry
    {
        public string label;
        public GameObject prefab;
        public int moneyValue = 10;
        [Min(0f)] public float rate = 1f; // 出現權重
    }

    [Header("關聯參考")]
    [SerializeField] private GameDirector director;

    [Header("生成與掉落參數")]
    [SerializeField] private float spawnInterval = 1.0f;
    [SerializeField] private float fallSpeed = 5f;
    [SerializeField] private float spawnY = 8f;
    [SerializeField] private float minX = -6f;
    [SerializeField] private float maxX = 6f;
    [SerializeField] private float zPosition = 0f;

    [Header("金幣 / 銀幣 / 銅幣設定")]
    [SerializeField] private List<CoinSpawnEntry> coinEntries = new List<CoinSpawnEntry>();

    private float timer;
    private bool isSpawning = true;

    public void StopSpawning()
    {
        isSpawning = false;
    }

    private void Update()
    {
        if (!isSpawning || coinEntries == null || coinEntries.Count == 0) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnRandomCoin();
        }
    }

    private void SpawnRandomCoin()
    {
        CoinSpawnEntry selected = PickByRate();
        if (selected == null || selected.prefab == null) return;

        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, zPosition);

        GameObject coinObj = Instantiate(selected.prefab, spawnPos, Quaternion.identity);
        FallingCoin fallingCoin = coinObj.GetComponent<FallingCoin>();
        if (fallingCoin != null)
        {
            fallingCoin.Initialize(director, fallSpeed, selected.moneyValue);
        }
    }

    private CoinSpawnEntry PickByRate()
    {
        float totalRate = 0f;
        foreach (var entry in coinEntries)
        {
            if (entry.prefab != null && entry.rate > 0f)
            {
                totalRate += entry.rate;
            }
        }

        if (totalRate <= 0f) return coinEntries[0];

        float roll = Random.Range(0f, totalRate);
        float cumulative = 0f;

        foreach (var entry in coinEntries)
        {
            if (entry.prefab == null || entry.rate <= 0f) continue;
            cumulative += entry.rate;
            if (roll <= cumulative)
            {
                return entry;
            }
        }

        return coinEntries[0];
    }
}