using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public float countingtime;
    public float maxtime;
    public int wave;
    public int monsternumber;
    public GameObject Simple;
    public GameObject BigSimple;
    public GameObject Rush;
    public GameObject Shoot;
    public GameObject Triple;
    public List<Transform> positionx;

    // Start is called before the first frame update
    void Start()
    {
        GameObject go = Instantiate(Simple);
        go.transform.position = positionx[Random.Range(0, 8)].position;
    }

    // Update is called once per frame
    void Update()
    {
        countingtime -= Time.deltaTime;
        if (countingtime <= 0f)
        {
            countingtime = maxtime;
            if (maxtime >= 5f)
            {
                maxtime -= 0.5f;
            }
            if (wave % 2 == 0)
                monsternumber++;
            if (wave <= 2)
            {
                for (int i = 0; i <= monsternumber; i++)
                {
                    GameObject go = Instantiate(Simple);//Unity动态创建对象的方法
                    go.transform.position = positionx[Random.Range(0, 8)].position;
                }
            }
            else if (wave <= 5)
            {
                for (int i = 0; i <= monsternumber/2; i++)
                {
                    GameObject go = Instantiate(BigSimple);
                    go.transform.position = positionx[Random.Range(0, 8)].position;
                }
                for (int i = 0; i <= monsternumber; i++)
                {
                    GameObject go = Instantiate(Simple);
                    go.transform.position = positionx[Random.Range(0, 8)].position;
                }
            }
            else if (wave <= 10)
            {
                for (int i = 0; i <= monsternumber / 2; i++)
                {
                    GameObject go = Instantiate(BigSimple);
                    go.transform.position = positionx[Random.Range(0, 8)].position;
                }
                for (int i = 0; i <= monsternumber; i++)
                {
                    GameObject go = Instantiate(Simple);
                    go.transform.position = positionx[Random.Range(0, 8)].position;
                }
                for (int i = 0; i <= monsternumber / 3; i++)
                {
                    GameObject go = Instantiate(Rush);
                    go.transform.position = positionx[Random.Range(0, 8)].position;
                }
            }
            else if(wave <= 15)
            {
                GameObject go = Instantiate(Shoot);
                go.transform.position = positionx[Random.Range(0, 8)].position;
                go = Instantiate(Shoot);
                go.transform.position = positionx[Random.Range(0, 8)].position;
                for (int i = 0; i <= monsternumber / 2; i++)
                {
                    go = Instantiate(BigSimple);
                    go.transform.position = positionx[Random.Range(0, 8)].position;
                }
                for (int i = 0; i <= monsternumber / 3; i++)
                {
                    go = Instantiate(Rush);
                    go.transform.position = positionx[Random.Range(0, 8)].position;
                }
            }
            else
            {
                GameObject go = Instantiate(Triple);
                go.transform.position = positionx[Random.Range(0, 8)].position;
                go = Instantiate(Shoot);
                go.transform.position = positionx[Random.Range(0, 8)].position;
                go = Instantiate(Shoot);
                go.transform.position = positionx[Random.Range(0, 8)].position;
                for (int i = 0; i <= monsternumber / 2; i++)
                {
                    go = Instantiate(BigSimple);
                    go.transform.position = positionx[Random.Range(0, 8)].position;
                }
                for (int i = 0; i <= monsternumber / 3; i++)
                {
                    go = Instantiate(Rush);
                    go.transform.position = positionx[Random.Range(0, 8)].position;
                }
            }
            //else if()
            wave++;
        }
    }
}
