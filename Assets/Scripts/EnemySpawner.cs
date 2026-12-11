using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    private class SpawnEntry
    {
        public GameObject prefab;
        public float weight = 1f;
        public bool spawnsOnGround;

        [System.NonSerialized] public float timer;
    }

    [SerializeField] private SpawnEntry[] entries;

    [Header("Timing")]
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float minInterval = 0.5f;
    [SerializeField] private float rampFactor = 0.98f;
    private float spawnTimer;

    [Header("Spawn Area")]
    [SerializeField] private Transform player;
    [SerializeField] private LayerMask groundLayer;
    private float minSpawn = 0.1f;
    private float maxSpawn = 0.9f;
    private float hitRadius = 0.3f;
    private float minDistToPlayer = 2.8f;
    private float groundOffset = 1f;

    private void Start()
    {
        spawnTimer = spawnInterval;
    }

    private void Update()
    {
        if (entries == null || entries.Length == 0) return;
        spawnTimer -= Time.deltaTime;
        if (spawnTimer >= 0f) return;

        TrySpawn(PickEntry());
        spawnInterval = Mathf.Max(minInterval, spawnInterval * rampFactor);
        spawnTimer = spawnInterval;
    }

    private SpawnEntry PickEntry()
    {
        float total = 0f;
        foreach (SpawnEntry entry in entries)
        {
            total += entry.weight;
        }

        float roll = Random.Range(0f, total);

        foreach (SpawnEntry entry in entries)
        {
            if (roll < entry.weight) return entry;
            roll -= entry.weight;
        }

        return entries[entries.Length - 1]; //fallback
    }

    private void TrySpawn(SpawnEntry entry)
    {
        if (entry == null || entry.prefab == null) return;

        if (TryGetSpawnPosition(entry, out Vector2 pos))
        {
            Instantiate(entry.prefab, pos, Quaternion.identity);
        }
    }

    private bool TryGetSpawnPosition(SpawnEntry entry, out Vector2 position)
    {
        bool validSpawn = false;
        Vector3 spawnPos = new Vector3(0f, 0f, 0f);
        
        while (!validSpawn)
        {
            float xPos = Random.Range(minSpawn, maxSpawn);
            float yPos = Random.Range(minSpawn, maxSpawn);


            Vector3 worldPos = new Vector3(xPos, yPos, 10f);
            spawnPos = Camera.main.ViewportToWorldPoint(worldPos);

            if (entry.spawnsOnGround)
            {
                RaycastHit2D floor = Physics2D.Raycast(spawnPos, Vector2.down, 20f, groundLayer);
                if (!floor) continue;
                spawnPos = floor.point + Vector2.up * groundOffset;
            }

            bool groundSpawn = Physics2D.OverlapCircle(spawnPos, hitRadius, groundLayer) != null;
            bool tooCloseToPlayer = Vector2.Distance(player.position, spawnPos) < minDistToPlayer;

            if (!groundSpawn && !tooCloseToPlayer)
            {
                position = spawnPos;
                return true;
            }
        }

        position = default;
        return false;
    }
}