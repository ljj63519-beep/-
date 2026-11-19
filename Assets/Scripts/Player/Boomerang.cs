using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boomerang : MonoBehaviour
{
    public GameObject player;
    public float k;
    public Boundray boundray;
    Rigidbody2D rb;

    public int attack;
    public float attactInterval;
    public float maxSpeed;
    //public int HPReflex;
    public bool destroyDanMu;
    public bool reboundDanMu;

    public GameObject childPrefab;
    public int curChildren;
    public int maxChildren;
    public List<Transform> childPosition;
    public List<GameObject> childrenList;

    public GameObject bullet;
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        boundray = new Boundray();
        boundray.xMax = 9f;
        boundray.xMin = -9f;
        boundray.yMax = 5f;
        boundray.yMin = -5f;

        curChildren = 0;
        maxChildren = 4;
    }

    private void Update()
    {
        //transform.position = new Vector3(
        //Mathf.Clamp(transform.position.x, boundray.xMin, boundray.xMax),
        //Mathf.Clamp(transform.position.y, boundray.yMin, boundray.yMax),
        //0);
    }

    void FixedUpdate()
    {
        Vector3 offset = player.transform.position - transform.position;
        
        //float distance = offset.magnitude;
        //Vector3 dir = offset.normalized;
        //transform.position += offset * k ;
        //transform.position =Vector3.Lerp(transform.position, player.transform.position, 0.5f * k);
        rb.AddForce(offset*k);
        Vector2  speedDir = rb.linearVelocity.normalized;
        rb.linearVelocity= (rb.linearVelocity.magnitude > maxSpeed) ? (maxSpeed* speedDir) : rb.linearVelocity;//��Ŀ���� bool?true:flase

        transform.Rotate(new Vector3(0, 0, 720) * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Enemy"))
        {

            collision.GetComponent<Enemy>().Attacked(attack);
        }
        else if (destroyDanMu && collision.gameObject.CompareTag("EnemyBullet"))
        {
            collision.GetComponent<EnemyBullet>().Dead();

        }
        else if(reboundDanMu && collision.gameObject.CompareTag("EnemyBullet"))
        {
            collision.GetComponent<EnemyBullet>().Dead();
            GameObject go = Instantiate(bullet);
            go.transform.position = collision.transform.position;
            go.transform.rotation = collision.transform.rotation*Quaternion.Euler(0,0,180);
        }
    }
    float clock = 0;
    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Enemy"))
        {
            clock += Time.fixedDeltaTime;
            if(clock>= attactInterval)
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

    public void AddChild()
    {
        if (curChildren < maxChildren)
        {
            GameObject go= Instantiate(childPrefab, childPosition[curChildren]);
            childrenList.Add(go);
            curChildren++;
        }
    }

    public void DublicateChild()
    {
        maxChildren *= 2;
        int tmp = curChildren;
        for (int i = 0; i < tmp; i++)
        {
            AddChild();
        }
    }
}
