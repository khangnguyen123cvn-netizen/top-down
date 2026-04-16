using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] enemies;
    [SerializeField] private Transform[] SpawnPoints;
    [SerializeField] private float timeBetweenSpawns = 2f;

    void Start()
    {
        StartCoroutine(SpawnEnemyCouroutine());
    }
    private IEnumerator SpawnEnemyCouroutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(timeBetweenSpawns);
            GameObject enemy = enemies[Random.Range(0,enemies.Length)];
            Transform spawnPoint = SpawnPoints[Random.Range(0,SpawnPoints.Length)];
            Instantiate(enemy,spawnPoint.position,Quaternion.identity);
        }
    } 

}
