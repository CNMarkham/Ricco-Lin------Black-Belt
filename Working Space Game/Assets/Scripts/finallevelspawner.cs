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

    [Header("Checkpoint Settings")]
    [Tooltip("Prefab to spawn as a checkpoint every 4-7 rows. Ensure it has a Collider with Is Trigger enabled.")]
    public GameObject checkpointPrefab;
    [Tooltip("Minimum number of rows between checkpoints (inclusive).")]
    [Min(1)]
    public int minRowsBetweenCheckpoints = 4;
    [Tooltip("Maximum number of rows between checkpoints (inclusive).")]
    [Min(1)]
    public int maxRowsBetweenCheckpoints = 7;
    [Tooltip("Y position where the checkpoint spawns.")]
    public float checkpointYOffset = 0f;
    [Tooltip("Euler rotation applied to spawned checkpoints.")]
    public Vector3 checkpointRotationEuler = Vector3.zero;

    [Header("Player Speed Settings")]
    [Tooltip("Move the player forward along world Z using playerMoveSpeed. Disable if another script moves the player.")]
    public bool movePlayerForward = true;
    [Tooltip("Starting forward movement speed of the player.")]
    public float playerMoveSpeed = 10f;
    [Tooltip("How much player speed increases each time a checkpoint is hit.")]
    public float speedIncreasePerCheckpoint = 0.5f;
    [Tooltip("Optional max speed cap. Set to 0 or less for no cap.")]
    public float maxPlayerMoveSpeed = 0f;

    public float CurrentPlayerSpeed => playerMoveSpeed;

    private const int ObstaclesPerRow = 3;
    private Queue<GameObject> activeObstacles = new Queue<GameObject>();
    private float nextSpawnZ;
    private int rowsSinceLastCheckpoint = 0;
    private int nextCheckpointRowInterval;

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

        nextCheckpointRowInterval = GetRandomCheckpointInterval();
        nextSpawnZ = playerTransform.position.z + spawnDistanceAhead;

        for (int i = 0; i < poolSize; i++)
        {
            SpawnObstacleRow();
        }
    }

    void Update()
    {
        if (playerTransform == null || obstaclePrefabs.Count == 0) return;

        if (movePlayerForward)
        {
            playerTransform.Translate(Vector3.forward * playerMoveSpeed * Time.deltaTime, Space.World);
        }

        // Spawn a new row ahead if needed
        if (playerTransform.position.z + spawnDistanceAhead > nextSpawnZ - spacingBetween)
        {
            SpawnObstacleRow();
        }

        // Despawn obstacles/checkpoints that are behind the player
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

    public void IncreasePlayerSpeed()
    {
        playerMoveSpeed += speedIncreasePerCheckpoint;

        if (maxPlayerMoveSpeed > 0f && playerMoveSpeed > maxPlayerMoveSpeed)
        {
            playerMoveSpeed = maxPlayerMoveSpeed;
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

    private int GetRandomCheckpointInterval()
    {
        int min = Mathf.Max(1, minRowsBetweenCheckpoints);
        int max = Mathf.Max(min, maxRowsBetweenCheckpoints);
        return Random.Range(min, max + 1);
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

        rowsSinceLastCheckpoint++;
        if (checkpointPrefab != null && rowsSinceLastCheckpoint >= nextCheckpointRowInterval)
        {
            Vector3 checkpointPos = new Vector3(rowXPosition, checkpointYOffset, nextSpawnZ);
            Quaternion checkpointRot = Quaternion.Euler(checkpointRotationEuler);
            GameObject checkpoint = Instantiate(checkpointPrefab, checkpointPos, checkpointRot);

            CheckpointTrigger trigger = checkpoint.GetComponent<CheckpointTrigger>();
            if (trigger == null)
            {
                trigger = checkpoint.AddComponent<CheckpointTrigger>();
            }
            trigger.Initialize(this);

            activeObstacles.Enqueue(checkpoint);

            rowsSinceLastCheckpoint = 0;
            nextCheckpointRowInterval = GetRandomCheckpointInterval();
        }

        nextSpawnZ += spacingBetween;
    }

    void OnValidate()
    {
        if (customLaneOffsets == null || customLaneOffsets.Length != ObstaclesPerRow)
        {
            System.Array.Resize(ref customLaneOffsets, ObstaclesPerRow);
        }

        if (minRowsBetweenCheckpoints < 1)
        {
            minRowsBetweenCheckpoints = 1;
        }

        if (maxRowsBetweenCheckpoints < minRowsBetweenCheckpoints)
        {
            maxRowsBetweenCheckpoints = minRowsBetweenCheckpoints;
        }
    }

    private class CheckpointTrigger : MonoBehaviour
    {
        private finallevelspawner spawner;
        private bool triggered = false;

        public void Initialize(finallevelspawner owner)
        {
            spawner = owner;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (triggered) return;

            if (other.CompareTag("Player"))
            {
                triggered = true;
                if (spawner != null)
                {
                    spawner.IncreasePlayerSpeed();
                }
            }
        }
    }
}