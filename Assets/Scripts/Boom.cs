using UnityEngine;

public class Boom : MonoBehaviour
{
   public float boomDuration = 3f;

    public bool TouchBoom = false;

    // Update is called once per frame
    void Update()
    {
        boomDuration-=Time.deltaTime;
         if (boomDuration <= 0)
        {
            Destroy(gameObject);
        }
        else if (boomDuration <= 0.1)
        {
            TouchBoom = true;
        }
        else if(boomDuration <= 1)
        {
            GetComponent<MeshRenderer>().material.color = Color.red;
        }
        else if (boomDuration <= 2)
        {
            GetComponent<MeshRenderer>().material.color = Color.orange;
        }
      
       
    }
}
