using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class WaveData
{
    public string waveName = "Wave 1";
    public int customerCount = 3;
    public float timeBetweenSpawns = 5f;
    public List<FoodSo> foodList = new List<FoodSo>();
    public int maxMenuTypes = 1;
    public int maxQuantityPerItem = 1;
}
public class WaveManager : MonoBehaviour
{
    [Header("Set Customer")]
    [SerializeField] private Customer customerPrefab;
    [SerializeField] private List<Transform> spawnPoints = new List<Transform>();
    [SerializeField] private float delayAfterSlotFreed = 1.5f;

    [Header("Set all waves")]
    [SerializeField] private List<WaveData> waves = new List<WaveData>();
    [SerializeField] private float initialDelay = 1f;
    [SerializeField] private float timeBetweenWaves = 10f;

    [Header("Game State")]
    [SerializeField] private int timeOutCount = 0;
    [SerializeField] private bool isGameOver = false;

    [Header("UI")]
    [SerializeField] private GameObject GameOverUI;
    [SerializeField] private GameObject GameWinUI;
    [Header("")]
    [SerializeField] private AudioSource doorAudioSource;
    [SerializeField] private AudioSource startSource;
    [SerializeField] private AudioSource winSource;
    [SerializeField] private AudioSource gameOverSource;

    private int currentWaveIndex = 0;
    private bool isSpawningWave = false;
    private Dictionary<Transform, Customer> occupiedPoints = new Dictionary<Transform, Customer>();

    IEnumerator Start()
    {
        foreach (var point in spawnPoints)
        {
            occupiedPoints[point] = null;
        }

        yield return new WaitForSeconds(initialDelay);
        StartNextWave();
    }
    public void StartNextWave()
    {
        if (currentWaveIndex < waves.Count && !isSpawningWave)
        {
            StartCoroutine(SpawnWaveRoutine(waves[currentWaveIndex]));
        }
        else if (currentWaveIndex >= waves.Count)
        {
            Debug.Log("All Waves Cleared");
        }
    }
    private IEnumerator SpawnWaveRoutine(WaveData wave)
    {
        isSpawningWave = true;
        timeOutCount = 0;
        Debug.Log($"Start: {wave.waveName}");

        for (int i = 0; i < wave.customerCount; i++)
        {
            if (isGameOver) yield break;
            if (GetEmptySpawnPoints().Count == 0)
            {
                yield return new WaitUntil(() => GetEmptySpawnPoints().Count > 0);
                yield return new WaitForSeconds(delayAfterSlotFreed);
            }

            SpawnCustomerWithOrder(wave);
            yield return new WaitForSeconds(wave.timeBetweenSpawns);
        }

        isSpawningWave = false;
        yield return new WaitUntil(() => AreAllSpawnPointsEmpty());

        currentWaveIndex++;

        if (currentWaveIndex < waves.Count)
        {
            Debug.Log($"End Wave! พัก {timeBetweenWaves} วินาที...");
            yield return new WaitForSeconds(timeBetweenWaves);
            StartNextWave();
        }
        else
        {
            TriggerGameWin();
        }
    }
    private List<Transform> GetEmptySpawnPoints()
    {
        List<Transform> emptyPoints = new List<Transform>();
        foreach (var point in spawnPoints)
        {
            if (occupiedPoints[point] == null)
            {
                emptyPoints.Add(point);
            }
        }
        return emptyPoints;
    }
    private bool AreAllSpawnPointsEmpty()
    {
        return GetEmptySpawnPoints().Count == spawnPoints.Count;
    }
    private void SpawnCustomerWithOrder(WaveData wave)
    {
        if (wave.foodList == null || wave.foodList.Count == 0)
        {
            Debug.LogWarning("ยังไม่ได้ใส่เมนูใน Allowed Menus ของ Wave นี้!");
            return;
        }

        List<Transform> emptyPoints = GetEmptySpawnPoints();
        if (emptyPoints.Count == 0) return;

        int randomIndex = Random.Range(0, emptyPoints.Count);
        Transform chosenSpawnPoint = emptyPoints[randomIndex];

        Customer newCustomer = Instantiate(customerPrefab, chosenSpawnPoint.position, chosenSpawnPoint.rotation);
        occupiedPoints[chosenSpawnPoint] = newCustomer;

        newCustomer.OnCustomerTimeOut += HandleCustomerTimeOut;
        doorAudioSource.Play();

        int totalItems = Random.Range(1, wave.maxMenuTypes + 1);
        List<FoodSo> selectedOrders = new List<FoodSo>();
        List<int> selectedCounts = new List<int>();

        for (int i = 0; i < totalItems; i++)
        {
            FoodSo randomFood = wave.foodList[Random.Range(0, wave.foodList.Count)];
            int randomCount = Random.Range(1, wave.maxQuantityPerItem + 1);

            selectedOrders.Add(randomFood);
            selectedCounts.Add(randomCount);
        }
        newCustomer.SetOrder(selectedOrders, selectedCounts, totalItems);
    }
    private void HandleCustomerTimeOut()
    {
        if (isGameOver) return;

        timeOutCount++;
        int totalCustomersInWave = waves[currentWaveIndex].customerCount;
        float timeOutRatio = (float)timeOutCount / totalCustomersInWave;
        Debug.Log($"ลูกค้าหมดเวลา! ({timeOutCount}/{totalCustomersInWave} คน | {timeOutRatio * 100f:F0}%)");

        if (timeOutRatio >= 0.5f)
        {
            TriggerGameOver();
        }
    }
    private void TriggerGameOver()
    {
        isGameOver = true;
        StopAllCoroutines();
        Debug.Log("GAME OVER");
        Time.timeScale = 0f;
        gameOverSource.Play();
        startSource.Stop();
        GameOverUI.SetActive(true);
    }

    private void TriggerGameWin()
    {
        isGameOver = true;
        StopAllCoroutines();
        Debug.Log("ผ่านครบทุก Wave แล้ว!");
        Time.timeScale = 0f;
        winSource.Play();
        startSource.Stop();
        GameWinUI.SetActive(true);
    }
    
    
    
}
