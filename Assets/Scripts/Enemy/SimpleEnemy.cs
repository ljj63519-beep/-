using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleEnemy : Enemy
{

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
        switch (enemyState) //C# 流程控制 if else , switch case  switch(同学们的年龄) case 18:大一，上大一的课。 case 19:大二，上大二的课
        {
            case State.Idle:
                clock += Time.deltaTime;
                if (clock >= idleTime)
                {
                    enemyState = State.Patrol;
                    clock = 0;
                }
                break;
            case State.Patrol:
                if (clock % 2 < 0.1f)
                {
                    moveDir = new Vector3(0,0,Random.Range(0,45));
                    transform.Rotate(moveDir);
                }
                clock += Time.deltaTime;
                Patrol();
                if (clock >= partrolTime)
                {
                    enemyState = State.Attack;
                    clock = 0;
                }
                break;
            case State.Attack:
                if(clock <0.1f)
                {
                    Vector3 v = PlayerManager.instance.transform.position - transform.position;
                    v.z = 0;
                    Quaternion rotation = Quaternion.FromToRotation(Vector3.up, v);
                    transform.rotation = rotation;
                }
                clock += Time.deltaTime;
                Attack();
                if (clock >= attackTime)
                {
                    enemyState = State.Idle;
                    clock = 0;
                }

                break;
            case State.Dead:

                Dead();
                break;

        }

        transform.position = new Vector3(
        Mathf.Clamp(transform.position.x, boundray.xMin, boundray.xMax),
        Mathf.Clamp(transform.position.y, boundray.yMin, boundray.yMax),
        0);
    }

    protected override void Attack()
    {
        base.Attack();        
        transform.position += transform.up * moveSpeed * Time.deltaTime;
    }

    protected override void Patrol()
    {
        transform.position += transform.up * moveSpeed * Time.deltaTime;
    }

    protected override void Dead()
    {
        base.Dead();
    }
}
