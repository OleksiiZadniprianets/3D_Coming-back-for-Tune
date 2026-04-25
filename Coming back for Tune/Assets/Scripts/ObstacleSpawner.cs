using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;

    public float spawnDistance = 20f;
    public float minSpawnTime = 1.8f;
    public float maxSpawnTime = 3.2f;

    public float laneDistance = 3f;

    public int maxObstacles = 8;
    public int currentObstacles = 0;

    [Range(0f, 1f)]
    public float spawnChance = 0.65f;

    private float timer;
    private int lastType = -1;

    void Start()
    {
        timer = Random.Range(minSpawnTime, maxSpawnTime);
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            SpawnObstacle(); 
            timer = 1.5f;    
        }
    }

    void TrySpawnObstacle()
    {
      //  if (currentObstacles >= maxObstacles)
      //      return;

        if (Random.value > spawnChance)
            return;

        SpawnObstacle();
    }

    void SpawnObstacle()
    {
        int lane = Random.Range(-1, 2);

        Vector3 spawnPos = new Vector3(
            lane * laneDistance,
            0.5f,
            transform.position.z + spawnDistance
        );

        GameObject obj = Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
        currentObstacles++;

        SetupObstacle(obj);
    }

    void SetupObstacle(GameObject obj)
    {
        Obstacle obstacle = obj.GetComponent<Obstacle>();

        int type = GetWeightedType();

        switch (type)
        {
            case 0:
                obstacle.type = Obstacle.ObstacleType.Destroyable;
                obj.transform.localScale = new Vector3(1f, 1f, 1f);
                break;

            case 1:
                obstacle.type = Obstacle.ObstacleType.Moving;
                obj.transform.localScale = new Vector3(1f, 1f, 1f);
                obj.AddComponent<MovingObstacle>();
                break;

            case 2:
                obstacle.type = Obstacle.ObstacleType.Fake;
                obj.transform.localScale = new Vector3(1f, 1f, 1f);
                break;

            case 3:
                obstacle.type = Obstacle.ObstacleType.River;
                obj.transform.localScale = new Vector3(1.8f, 1f, 5f);
                break;
        }
    }

    int GetWeightedType()
    {
        int type;

        do
        {
            float roll = Random.value;

            if (roll < 0.35f)
            {
                type = 0; 
            }
            else if (roll < 0.55f)
            {
                type = 1; 
            }
            else if (roll < 0.85f)
            {
                type = 2; 
            }
            else
            {
                type = 3;
            }
        }
        while (type == lastType);

        lastType = type;
        return type;
    }
}