using UnityEngine;
using System.Collections.Generic;

public class ItemSpawner : MonoBehaviour
{
    public List<GameObject> items;
    public float width= 7.8f;
    public float height = 7.8f;
    public float spawnInterval = 5f;
    public float spawnTimer = 0f;

    public GameObject boomPrefab;
    public float boomwidth = 7.5f;
    public float boomheight = 7.5f;
    public float boomTime = 0f;
    public float boomInterval = 2f;

    public List<GameObject> boomList = new List<GameObject>() { };


    // Update is called once per frame
    void Update()
    {
        spawnTimer+=Time.deltaTime;
        if (spawnTimer > spawnInterval)
        {
            int randomIndex = Random.Range(0, items.Count);
            float X =Random.Range(-width,width);
            float Z = Random.Range(-height, height);
            Instantiate(items[randomIndex], new Vector3(X,0.5f, Z),transform.rotation, transform);
            spawnTimer = 0f;

        }

        boomTime += Time.deltaTime;
        if (boomTime > boomInterval)
        {
            float X = Random.Range(-boomwidth, boomwidth);
            float Z = Random.Range(-boomheight, boomheight);
            Instantiate(boomPrefab, new Vector3(X, 0.1f, Z), transform.rotation, transform);

            boomTime = 0f;

        }
    }
}
