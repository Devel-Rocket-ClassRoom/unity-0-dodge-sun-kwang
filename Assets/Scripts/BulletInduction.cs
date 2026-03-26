
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class BulletInduction : Bullet
{

    private float detectionInterval=0.3f;
    private float detectionTimer = 0f;
    private GameObject target;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {

        base.Start();
    }
    void Update()
    {
        detectionTimer +=Time.deltaTime;
        if (detectionTimer > detectionInterval)
        {
            target = GameObject.FindWithTag("Player");
            if (target != null)
            {
                gameObject.transform.LookAt(target.transform);
                rigidbody.linearVelocity = transform.forward * speed;
            }
            else
            {
                rigidbody.linearVelocity = transform.forward * speed;
            }
            detectionTimer = 0f;
        }


    }

}
