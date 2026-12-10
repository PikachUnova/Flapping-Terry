using UnityEngine;

// Spawns the PipePair prefab. Edit the prefab (Assets/Prefabs/PipePair.prefab) to change how pipes look,
// the size of the gap, or the pipe width. This script only controls timing, speed and height.
public class PipeSpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject pipePrefab;

    [Header("Timing")]
    public float interval = 2.2f;
    public float pipeSpeed = 4f;
    public float speedIncreasePerPoint = 0.08f;
    public float maxPipeSpeed = 9f;

    [Header("Position")]
    public float spawnX = 14f;
    [Tooltip("Range for the height of the gap's center.")]
    public float gapMinY = -0.5f;
    public float gapMaxY = 3.5f;

    float timer = 1f;

    void Start()
    {
        if (pipePrefab == null)
        {
            Debug.LogError("PipeSpawner: assign the PipePair prefab in the Inspector.", this);
            enabled = false;
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = interval;
            Spawn();
        }
    }

    void Spawn()
    {
        float gapY = Random.Range(gapMinY, gapMaxY);
        GameObject instance = Instantiate(pipePrefab, new Vector3(spawnX, gapY, 0f), Quaternion.identity);

        Pipe pipe = instance.GetComponent<Pipe>();
        if (pipe != null)
        {
            int score = GameManager.Instance != null ? GameManager.Instance.Score : 0;
            pipe.speed = Mathf.Min(maxPipeSpeed, pipeSpeed + score * speedIncreasePerPoint);
        }
    }
}
