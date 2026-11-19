using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int attack;
    public float speed;

    private void Start()
    {
        Invoke("Dead",3);   
    }
    private void Update()
    {
        transform.position += transform.up * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<Enemy>().Attacked(attack);
            Dead();
        }
    }

    void Dead()
    {
        Destroy(this.gameObject);
    }
}
