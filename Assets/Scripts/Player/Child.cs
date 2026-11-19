using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Child : MonoBehaviour
{
    //public Transform parent;
    
    Rigidbody2D rb;

    public int attack;
    public float attactInterval;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(0, 0, 720) * Time.deltaTime);
    }

    private void FixedUpdate()
    {
        transform.Rotate(new Vector3(0,0,30)*Time.fixedDeltaTime);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.GetComponent<Enemy>().Attacked(attack);
        }
    }

    float clock;
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            clock += Time.fixedDeltaTime;
            if (clock >= attactInterval)
            {
                collision.GetComponent<Enemy>().Attacked(attack);
                clock = 0;
            }

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        clock = 0;
    }
}
