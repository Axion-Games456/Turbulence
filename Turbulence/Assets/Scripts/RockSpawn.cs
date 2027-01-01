using JetBrains.Annotations;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class RockSpawn : MonoBehaviour
{
    private float spawnTimer;
    [SerializeField] private GameObject rocks;
    [SerializeField] private float spawnInterval;
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnRock();
    }

    // Update is called once per frame
    void Update()
    {
        spawnTimer += Time.deltaTime; // make the timer go up in real time

        if (spawnTimer >= spawnInterval)
        {
            SpawnRock();
            spawnTimer = 0; // reset the timer
        }

    }

    public void SpawnRock()
    {
        Instantiate(rocks,transform.position, transform.rotation); // spawn rocks
    }
}
