using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    public GameObject targetPre;
    public GameObject infiniteAmmoPre;
    public GameObject fastReloadPre;

    public Transform[] spawns;
    public Transform infAmmoSpawn;
    public Transform fastReloadSpawn;

    public float infiniteAmmoTimer = 30f;
    public bool infTimeUp = false;

    public float fastReloadTimer = 10f;
    public bool fastReloadTimeUp = false;

    public float spawnDelay = 0.6f;



    private List<Transform> availableSpawnPoints = new List<Transform>();

    void Start()
    {
        availableSpawnPoints.AddRange(spawns);
        StartCoroutine(SpawnTargets());
    }

    void Update()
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
    }

    IEnumerator SpawnTargets()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnDelay);

            SpawnTarget();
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
