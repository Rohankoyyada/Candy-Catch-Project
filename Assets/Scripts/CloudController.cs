using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class CloudController : MonoBehaviour
{
    public float maxY;

    public float cloud_Spawn_Interval;

    public GameObject[] Clouds;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnClouds());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CloudSpawn()
    {
        int rand = Random.Range(0, Clouds.Length);

        float randomY = Random.Range(-maxY, maxY);

        Vector3 randomPos = new Vector3(transform.position.x,randomY, transform.position.z);

        Instantiate(Clouds[rand], randomPos, transform.rotation);
    }

    IEnumerator SpawnClouds()
    {
        yield return new WaitForSeconds(2f);

        while (true)
        {
            CloudSpawn();

            yield return new WaitForSeconds(cloud_Spawn_Interval);
        }
    }

}
