using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RushEnemy : Enemy
{
    public int dashSpeed;
    float startDashTimer;
    bool isDashing;

    public Sprite smple;
    public Sprite rush;


    protected override void Start()
    {
        base.Start();
        startDashTimer = attackTime;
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
                    isDashing = true;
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
                    startDashTimer = attackTime;
                    isDashing = false;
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
        if (isDashing)
        {
            GetComponent<SpriteRenderer>().sprite = rush;
            startDashTimer -= Time.deltaTime;
            if (startDashTimer <= 0)
            {
                isDashing = false;
                GetComponent<SpriteRenderer>().sprite = smple;
            }
            else
            {
                transform.position += transform.up * dashSpeed * Time.deltaTime;
            }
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
