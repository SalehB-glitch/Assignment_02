using UnityEngine;

// When the game starts, randomly picks one enemy type (prefab / prefab variant)
// and spawns it at a point defined in the scene.
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs; // Enemy_Normal, Enemy_Strong
    [SerializeField] private Transform spawnPoint;

    void Start()
    {
        SpawnRandomEnemy();
    }

    private void SpawnRandomEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError($"{name}: no enemy prefabs assigned.");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogWarning($"{name}: no spawn point assigned, spawning at the spawner position.");
            spawnPoint = transform;
        }

        int index = Random.Range(0, enemyPrefabs.Length);
        GameObject chosenPrefab = enemyPrefabs[index];

        if (chosenPrefab == null)
        {
            Debug.LogError($"{name}: enemy prefab at index {index} is empty.");
            return;
        }

        Instantiate(chosenPrefab, spawnPoint.position, Quaternion.identity);
        Debug.Log($"Spawned enemy type: {chosenPrefab.name}");
    }
}
