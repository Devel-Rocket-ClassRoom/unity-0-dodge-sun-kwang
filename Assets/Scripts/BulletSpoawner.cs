using UnityEngine;
using System.Collections.Generic;

public class BulletSpoawner : MonoBehaviour
{
    public List<GameObject> bulletPrefab=new List<GameObject>() { };
   


    public float spawnRateMin=0.5f;
    public float spawnRateMax=3f;
    private Transform target;
    private float spawnRate;
    private float timeAfterspawn;





    void Start()
    {


        GameObject go = GameObject.FindWithTag("Player");
        if (go != null)
        {
            target = go.transform;
        }
        spawnRate = Random.Range(spawnRateMin, spawnRateMax);
    }

 

    void Update()
    {
        timeAfterspawn += Time.deltaTime;
        if (timeAfterspawn >= spawnRate)
        {
            timeAfterspawn = 0f;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax);


            int randomIndex = Random.Range(0, bulletPrefab.Count);
            GameObject bulletGo = Instantiate(bulletPrefab[randomIndex], transform.position, transform.rotation);
            bulletGo.transform.LookAt(target);

        }
    }
}
