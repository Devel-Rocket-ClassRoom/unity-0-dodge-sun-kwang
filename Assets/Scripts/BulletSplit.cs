using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class BulletSplit : Bullet
{



    public GameObject miniBullet;

    private float splitInterval=1f;
    private float splitTimer=0f;


    RotationDriveMode rotationDriveMode;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {

        base.Start();
    }
    void Update()
    {
        splitTimer+= Time.deltaTime;
        if (splitTimer >= splitInterval)
        {
            GameObject miniBullet1 = Instantiate(miniBullet, transform.position, transform.rotation);
            GameObject miniBullet2 = Instantiate(miniBullet, transform.position, transform.rotation*Quaternion.Euler(0,45,0));
            GameObject miniBullet3 = Instantiate(miniBullet, transform.position, transform.rotation * Quaternion.Euler(0, -45, 0));
        
            splitTimer =0f;
         
            Destroy(gameObject);
        }

    }

}
