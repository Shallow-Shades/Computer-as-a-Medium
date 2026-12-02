using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class HealthkitSpawn : MonoBehaviour
{
    public GameObject Healthpack;
    public float spawnRange = 5f;

    public bool isSpawned = true;
    void Start()
    {
        StartCoroutine(SpawnHealthkit());
    }

    void Update()
    {
    }
    IEnumerator SpawnHealthkit()
    {
        if(isSpawned == true)
        {
            Spawn();
            yield return new WaitForSeconds(1);
        }
     
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRange, spawnRange);
        float randomY = Random.Range(-spawnRange, spawnRange);

        Vector3 spawnPosition = transform.position = new Vector3(randomX, randomY, 0f);

        Destroy(Instantiate(Healthpack, spawnPosition, Quaternion.identity), 5f);
    }
}
