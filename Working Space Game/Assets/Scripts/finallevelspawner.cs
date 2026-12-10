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
    [Tooltip("Number of rows pre-spawned and maintained ahead of the player.")]
    public int poolSize = 10;
    [Tooltip("Distance ahead of the player where spawning begins.")]
    public float spawnDistanceAhead = 25f;
    [Tooltip("Distance between each row along the Z axis.")]
    public float spacingBetween = 6f;
    [Tooltip("Center X position of the row.")]
    public float rowXPosition = 0f;

    [Header("Horizontal Spacing")]
    [Tooltip("Distance between each of the 3 objects when using even spacing.")]
    [Min(0f)]
    public float laneSpacing = 3f;
    [Tooltip("Check to use custom X offsets for each of the 3 objects instead of equal laneSpacing.")]
    public bool useCustomOffsets = false;
    [Tooltip("Custom X offsets relative to Row X Position for the 3 objects (e.g., -4, 0, 5).")]
    public float[] customLaneOffsets = new float[3] { -3f, 0f, 3f };

    [Tooltip("Distance behind the player (or how far the player is in front) before an obstacle despawns.")]
    public float despawnDistanceBehind = 40f;

    [Header("Height Constraints")]
    [Tooltip("The maximum high point an obstacle can spawn at.")]
    public float maxHeight = 6f;
    [Tooltip("The maximum low point (minimum Y coordinate) an obstacle can drop to.")]
    public float minLowestPoint = 1f;

    private const int ObstaclesPerRow = 3;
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
            SpawnObstacleRow();
        }
    }

    void Update()
    {
        if (playerTransform == null || obstaclePrefabs.Count == 0) return;

        // Spawn a new row ahead if needed
        if (playerTransform.position.z + spawnDistanceAhead > nextSpawnZ - spacingBetween)
        {
            SpawnObstacleRow();
        }

        // Despawn obstacles that are behind the player
        while (activeObstacles.Count > 0)
        {
            GameObject oldestObstacle = activeObstacles.Peek();

            if (oldestObstacle == null)
            {
                activeObstacles.Dequeue();
                continue;
            }

            if (playerTransform.position.z > oldestObstacle.transform.position.z + despawnDistanceBehind)
            {
                activeObstacles.Dequeue();
                Destroy(oldestObstacle);
            }
            else
            {
                break;
            }
        }
    }

    private float GetLaneOffset(int index)
    {
        if (useCustomOffsets && customLaneOffsets != null && index < customLaneOffsets.Length)
        {
            return customLaneOffsets[index];
        }

        return (index - 1) * laneSpacing;
    }

    void SpawnObstacleRow()
    {
        Quaternion spawnRotation = Quaternion.Euler(-90f, 0f, 0f);

        for (int i = 0; i < ObstaclesPerRow; i++)
        {
            float spawnX = rowXPosition + GetLaneOffset(i);
            float randomY = Random.Range(minLowestPoint, maxHeight);

            Vector3 spawnPosition = new Vector3(spawnX, randomY, nextSpawnZ);

            int randomIndex = Random.Range(0, obstaclePrefabs.Count);
            GameObject selectedPrefab = obstaclePrefabs[randomIndex];

            GameObject obstacle = Instantiate(selectedPrefab, spawnPosition, spawnRotation);
            activeObstacles.Enqueue(obstacle);
        }

        nextSpawnZ += spacingBetween;
    }

    void OnValidate()
    {
        if (customLaneOffsets == null || customLaneOffsets.Length != ObstaclesPerRow)
        {
            System.Array.Resize(ref customLaneOffsets, ObstaclesPerRow);
        }
    }
}