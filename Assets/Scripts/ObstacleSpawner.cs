using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public float spawnInterval = 1.4f;
    public float spawnDistance = 40f;
    public float laneDistance = 3f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    void SpawnObstacle()
    {
        int lane = Random.Range(0, 3);
        Vector3 spawnPosition = transform.position;
        spawnPosition.x = (lane - 1) * laneDistance;
        spawnPosition.z += spawnDistance;

        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
    }
}
