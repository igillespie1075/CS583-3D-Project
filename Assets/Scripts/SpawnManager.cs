using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    public GameObject targetPre;
    public GameObject infiniteAmmoPre;
    public GameObject fastReloadPre;
    public GameObject healthPre;
    public GameObject[] obstacles;

    public Transform[] spawns;
    public Transform infAmmoSpawn;
    public Transform fastReloadSpawn;
    public Transform healthSpawn;
    public Transform horizontalObstacleSpawn;
    public Transform verticalObstacleSpawn;

    public float infiniteAmmoTimer = 30f;
    public bool infTimeUp = false;

    public float fastReloadTimer = 10f;
    public bool fastReloadTimeUp = false;

    public float healthTimer = 15f;
    public bool healthTimeUp = false;

    public float minSpawnTime = 3f;
    public float maxSpawnTime = 6.3f;

    public float spawnDelay = 0.6f;

    private GameManager gameManager;



    private List<Transform> availableSpawnPoints = new List<Transform>();

    void Start()
    {
        availableSpawnPoints.AddRange(spawns);
        StartCoroutine(SpawnTargets());
        StartCoroutine(SpawnObstacles());

        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        if (GameManager.isGameActive)
        {
            if (infiniteAmmoTimer > 0)
            {
                infiniteAmmoTimer -= Time.deltaTime;
            }
            else
            {
                infTimeUp = true;
            }

            if (infTimeUp)
            {
                GameObject spawnedPowerUp = Instantiate(infiniteAmmoPre, infAmmoSpawn.position, infAmmoSpawn.rotation);
                infTimeUp = false;
                infiniteAmmoTimer = 30f;
                PowerUpController powerUpController = spawnedPowerUp.GetComponent<PowerUpController>();
                powerUpController.power2 = true;
            }

            if (fastReloadTimer > 0)
            {
                fastReloadTimer -= Time.deltaTime;
            }
            else
            {
                fastReloadTimeUp = true;
            }

            if (fastReloadTimeUp)
            {
                GameObject spawnedPowerUp = Instantiate(fastReloadPre, fastReloadSpawn.position, fastReloadSpawn.rotation);
                fastReloadTimeUp = false;
                fastReloadTimer = 30f;
                PowerUpController powerUpController = spawnedPowerUp.GetComponent<PowerUpController>();
                powerUpController.power1 = true;
            }

            if (healthTimer > 0)
            {
                healthTimer -= Time.deltaTime;
            }
            else
            {
                healthTimeUp = true;
            }

            if (healthTimeUp)
            {
                GameObject spawnedPowerUp = Instantiate(healthPre, healthSpawn.position, healthSpawn.rotation);
                healthTimeUp = false;
                healthTimer = 15f;
                PowerUpController powerUpController = spawnedPowerUp.GetComponent<PowerUpController>();
                powerUpController.health = true;
            }

        }
    }

    IEnumerator SpawnTargets()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnDelay);

            if (GameManager.isGameActive)
            {
                SpawnTarget();
            }
        }
    }

    IEnumerator SpawnObstacles()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(waitTime);
            int randomIndex = Random.Range(0, obstacles.Length);
            if(randomIndex == 0 && GameManager.isGameActive)
            {
                //Instantiate(obstacles[randomIndex], new Vector3(.69f, .51f, -2.65345f), horizontalObstacleSpawn.rotation);
                Instantiate(obstacles[randomIndex], horizontalObstacleSpawn.position, horizontalObstacleSpawn.rotation);

            }
            else if (randomIndex == 1 && GameManager.isGameActive)
            {
                //Instantiate(obstacles[randomIndex], new Vector3(0.316f, 1.851f, -2.964f), verticalObstacleSpawn.rotation);
                Instantiate(obstacles[randomIndex], verticalObstacleSpawn.position, verticalObstacleSpawn.rotation);
            }
        }
    }

    void SpawnTarget()
    {
        if (availableSpawnPoints.Count == 0)
            return;

        int randomIndex = Random.Range(0, availableSpawnPoints.Count);       

        Transform spawnPoint = availableSpawnPoints[randomIndex];

        GameObject targetObject = Instantiate(targetPre, spawnPoint.position, spawnPoint.rotation);    


        TargetController target = targetObject.GetComponent<TargetController>();



        target.spawner = this;
        target.spawnPoint = spawnPoint;

        if (spawnPoint == spawns[0])
        {
            target.moveUp = true;
        }

        if (spawnPoint == spawns[2])
        {
            target.moveDown = true;
        }

        if (spawnPoint == spawns[5])
        {
            target.moveRight = true;
        }

        if (spawnPoint == spawns[6])
        {
            target.moveLeft = true;
        }

        

        availableSpawnPoints.RemoveAt(randomIndex);
    }

    public void FreeSpawnPoint(Transform spawnPoint)
    {
        availableSpawnPoints.Add(spawnPoint);
    }
}
