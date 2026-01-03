using System.Threading;
using UnityEngine;

public class TerrainSpawner : MonoBehaviour
{
    public float spawnRate;
    public float timer;
    public GameObject terrain;
    public float terrainWidth = 2f;

    private Vector3 nextSpawnPoint;

    void Start()
    {
        nextSpawnPoint = transform.position;
        spawnTerrain();
        spawnTerrain();
    }

    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            spawnTerrain();
            timer = 0;
        }
    }

    void spawnTerrain()
    {
        Instantiate(terrain, nextSpawnPoint, Quaternion.identity);
        nextSpawnPoint.x += terrainWidth;
    }
}