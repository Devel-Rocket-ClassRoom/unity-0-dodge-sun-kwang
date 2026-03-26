using Unity.VisualScripting;
using UnityEngine;

public class PlayerConsole : MonoBehaviour
{
    public float normalSpeed = 12f;
    public GameManager gameManager;
    public Rigidbody rigidbody;
    private bool isSpeedUp = false;
    public float upSpeed = 24f;
    public float speedUpDuration = 5f;
    public float speedUpTimer = 0f;

    GameManager gm;
    private bool isbulletSpeed = false;
    public float bulletspeedDuration = 10f;
    public float bulletspeedTimer = 0f;

    public int health = 3;

    public float healthTimer = 0;
    public float healthDuration = 2f;
    private bool ishealth = false;

    public float blinkinterval = 0.1f;
    public float blinkTimer = 0f;
    private MeshRenderer meshRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        gm = GameObject.FindWithTag("GameManager").GetComponent<GameManager>();
        meshRenderer= GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 direction = new Vector3(h, 0f, v);
        float speed = normalSpeed;

        if (isSpeedUp)
        {
            speed=upSpeed;
            speedUpTimer+=Time.deltaTime;
        }
        if (speedUpTimer > speedUpDuration)
        {
            speedUpTimer = 0f;
            isSpeedUp = false;
        }

        if (isbulletSpeed)
        {
            
            bulletspeedTimer += Time.deltaTime;
        }
        if (bulletspeedTimer > bulletspeedDuration)
        {
            bulletspeedTimer = 0f;
            gm.bulletspeed = 8f;
            isbulletSpeed = false;
            GameObject[] bullets = GameObject.FindGameObjectsWithTag("Bullet");
            foreach (GameObject bullet in bullets)
            {
                Bullet bulletScript = bullet.GetComponent<Bullet>();
                if (bulletScript != null)
                {
                    bulletScript.speed = 8f;
                }
            }
        }


        if (ishealth)
        {
            healthTimer += Time.deltaTime;
            blinkTimer += Time.deltaTime;
        }
        if (ishealth && blinkinterval < blinkTimer)
        {
            blinkTimer = 0f;
            meshRenderer.enabled = !meshRenderer.enabled;

        }
        if (healthTimer > healthDuration)
        {
            healthTimer = 0f;
            ishealth = false;
            meshRenderer.enabled=true;
        }



        direction = Vector3.ClampMagnitude(direction, 1f);
      rigidbody.linearVelocity = direction*speed;


    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Boom"))
        {
            if (other.GetComponent<Boom>().TouchBoom)
            {
                TakeDamage(1);
                Destroy(other.gameObject);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SpeedUp"))
        {

            speedUpTimer = 0f;
            isSpeedUp = true;
            Destroy(other.gameObject);

        }

        if (other.CompareTag("BulletSpeed"))
        {

            bulletspeedTimer = 0f;
            isbulletSpeed = true;
            gm.bulletspeed = 4f;
            GameObject[] bullets = GameObject.FindGameObjectsWithTag("Bullet");
            foreach (GameObject bullet in bullets)
            {
                Bullet bulletScript = bullet.GetComponent<Bullet>();
                if (bulletScript != null)
                {
                    bulletScript.speed = 4f;
                }
            }

            Destroy(other.gameObject);
        }

        if (other.CompareTag("BulletSpeed"))
        {
            isbulletSpeed = true;
            gm.bulletspeed = 4f;
            GameObject[] bullets = GameObject.FindGameObjectsWithTag("Bullet");
            foreach (GameObject bullet in bullets)
            {
                Bullet bulletScript = bullet.GetComponent<Bullet>();
                if (bulletScript != null)
                {
                    bulletScript.speed = 4f;
                }
            }

            Destroy(other.gameObject);
        }

        if (other.CompareTag("BulletClear"))
        {
            GameObject[] bullets = GameObject.FindGameObjectsWithTag("Bullet");

            foreach (GameObject bullet in bullets)
            {
                Destroy(bullet);
            }
            Destroy(other.gameObject);
        }

    }

    public void TakeDamage(int damage)
    {
        if (!ishealth)
        {
            health -= damage;
            if (health <= 0)
            {
                Die();
            }
            ishealth = true;
        }

    }


    public void Die()
    {
        gameObject.SetActive(false);

        gameManager.EndGame();
    }


}
