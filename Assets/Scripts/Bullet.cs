using System;
using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{


    public float speed;

    protected Rigidbody rigidbody;







    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {

        speed = GameObject.FindWithTag("GameManager").GetComponent<GameManager>().bulletspeed;
        rigidbody = GetComponent<Rigidbody>();
        rigidbody.linearVelocity = transform.forward * speed;

        Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        { 
           
            Destroy(gameObject);
            PlayerConsole player = other.GetComponent<PlayerConsole>();
             player.TakeDamage(1);
        }
    }
}
