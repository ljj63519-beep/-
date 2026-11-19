using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public int attack;
    public float speed;
    private void Start()
    {
        Invoke("Dead", 3);
    }

    private void Update()
    {
        transform.position += transform.up * speed*Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerManager>().Attacked(attack);
            Dead();
        }
    }

    public void Dead()
    {
        Destroy(this.gameObject);
    }
}
