using UnityEngine;

public class Planerotation : MonoBehaviour
{

    public float rotation = 60f;
    private Rigidbody rd;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rd= GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Quaternion turn = Quaternion.Euler(0f, rotation * Time.fixedDeltaTime, 0f);
        rd.MoveRotation(rd.rotation * turn);

    }
}
