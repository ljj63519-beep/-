using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int attack;
    //[HideInInspector]
    public int curHP;

    public int maxHP;
    public int exp;

    Vector2 move;
    public float moveSpeed;

    public Boundray boundray;

    public State enemyState;

    public float idleTime;
    public float partrolTime;
    public float attackTime;

    public GameObject Explode;

    public enum State
    {
        Idle,
        Patrol,
        Attack,
        Dead,
    }


    protected virtual void Start()
    {
        boundray = new Boundray();
        boundray.xMax = 8.5f;
        boundray.xMin = -8.5f;
        boundray.yMax = 4.5f;
        boundray.yMin = -4.5f;

        curHP = maxHP;
    }

    [HideInInspector]
    public float clock = 0;
    protected Vector3 moveDir;

    public bool isPause=false;
    protected virtual void Update()
    {
        if (isPause) return;
    }
    public void Attacked(int damage)
    {
        curHP -= damage;
        Hurted();
        if (curHP <= 0)
            enemyState = State.Dead;
    }

    protected virtual void Dead()
    {
        Instantiate(Explode);
        PlayerManager.instance.currentExp += exp;//体现出单例模式的方便：縼E俜梦实剿枰亩韵丒
        PlayerManager.instance.Score += exp;
        Destroy(this.gameObject);
    }



    protected virtual void Patrol()
    {        
       
    }

    protected virtual void Attack()
    {

    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerManager.instance.Attacked(attack);
        }
        if (collision.CompareTag("Weapon"))
        {
            int atk = collision.GetComponent<Boomerang>().attack;
            Attacked(atk);
        }
    }

    public void Hurted()
    {
        GetComponent<Animator>().SetBool("Play",true);
    }

    public void HurtedOver()
    {
        GetComponent<Animator>().SetBool("Play", false);
    }
}
