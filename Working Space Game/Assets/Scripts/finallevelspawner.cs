using UnityEngine;
using System.Collections.Generic;

public class finallevelspawner : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag your Player transform here. If left empty, it will auto-find by 'Player' tag.")]
    public Transform playerTransform;
    [Tooltip("List of obstacle prefabs to randomly choose from. (Make sure ObstacleCollisionHandler is attached to these prefabs!)")]
    public List<GameObject> obstaclePrefabs = new List<GameObject>();

    [Header("Spawn & Despawn Settings")]
    [Tooltip("Number of obstacles pre-spawned and maintained ahead of the player.")]
    public int poolSize = 10;
    [Tooltip("Distance ahead of the player where spawning begins.")]
    public float spawnDistanceAhead = 25f;
    [Tooltip("Distance between each obstacle in the row.")]
    public float spacingBetween = 6f;
    [Tooltip("The fixed X position (the 'row' line) where obstacles will spawn.")]
    public float rowXPosition = 0f;
    [Tooltip("Distance behind the player (or how far the player is in front) before an obstacle despawns.")]
    public float despawnDistanceBehind = 40f;

    [Header("Height Constraints")]
    [Tooltip("The maximum high point an obstacle can spawn at.")]
    public float maxHeight = 6f;
    [Tooltip("The maximum low point (minimum Y coordinate) an obstacle can drop to.")]
    public float minLowestPoint = 1f;

    private Queue<GameObject> activeObstacles = new Queue<GameObject>();
    private float nextSpawnZ;

    void Start()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
            else
            {
                Debug.LogError("finallevelspawner: Player transform not found! Please assign it or tag your player as 'Player'.");
                return;
            }
        }

        if (obstaclePrefabs == null || obstaclePrefabs.Count == 0)
        {
            Debug.LogError("finallevelspawner: No obstacle prefabs assigned in the list!");
            return;
        }

        nextSpawnZ = playerTransform.position.z + spawnDistanceAhead;

        for (int i = 0; i < poolSize; i++)
        {
            SpawnObstacle();
        }
    }

    void Update()
    {
        if (playerTransform == null || obstaclePrefabs.Count == 0) return;

        // Spawn a new obstacle ahead if needed
        if (playerTransform.position.z + spawnDistanceAhead > nextSpawnZ - spacingBetween)
        {
            SpawnObstacle();
        }

        // Despawn obstacles that are 40 units behind the player
        if (activeObstacles.Count > 0)
        {
            GameObject oldestObstacle = activeObstacles.Peek();

            if (oldestObstacle != null)
            {
                if (playerTransform.position.z > oldestObstacle.transform.position.z + despawnDistanceBehind)
                {
                    activeObstacles.Dequeue();
                    Destroy(oldestObstacle);
                }
            }
            else
            {
                activeObstacles.Dequeue();
            }
        }
    }

    void SpawnObstacle()
    {
        float randomY = Random.Range(minLowestPoint, maxHeight);
        Vector3 spawnPosition = new Vector3(rowXPosition, randomY, nextSpawnZ);

        int randomIndex = Random.Range(0, obstaclePrefabs.Count);
        GameObject selectedPrefab = obstaclePrefabs[randomIndex];

        // Instantiate prefab (which should already have the ObstacleCollisionHandler and a Collider attached)
        GameObject obstacle = Instantiate(selectedPrefab, spawnPosition, Quaternion.identity);

        activeObstacles.Enqueue(obstacle);
        nextSpawnZ += spacingBetween;
    }
}