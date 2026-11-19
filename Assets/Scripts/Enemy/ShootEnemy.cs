using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootEnemy : Enemy
{
    public List<Transform> bulletSpawnerList;
    public GameObject bullet;
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
        switch (enemyState)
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
                    moveDir = new Vector3(0, 0, Random.Range(0, 45));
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
                if (clock < 0.1f)
                {
                    Vector3 v = PlayerManager.instance.transform.position - transform.position;
                    v.z = 0;
                    Quaternion rotation = Quaternion.FromToRotation(Vector3.up, v);
                    transform.rotation = rotation;
                }
                clock += Time.deltaTime;
                Attack();
                enemyState = State.Idle;
                clock = 0;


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
        foreach (var spawner in bulletSpawnerList)
        {
            GameObject go = Instantiate(bullet);
            go.transform.position = spawner.position;
            go.transform.rotation = spawner.rotation;
        }
        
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
