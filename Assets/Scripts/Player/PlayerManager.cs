using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instance;// static 静态 面向对象 对象.行为()  什么叫做单例呢？
    public Pause pause;
    public int HP;
    public int maxHP;
    public int HPReflexSpeed;
    public int HPReflexAmount;

    public int level;
    public float nextExp;
    public float currentExp;
    public int Score;
    public GameObject EndGame;

    public bool shield;
    public bool ChildEnhancedx;
    public bool EliminateDanMux;

    public bool Nuclear;
    public bool ChildMaster;
    public bool Rebond;
    public int shieldRebornTime;

    public Boomerang weapon;

    public bool isDead;
    void Awake()//设计模式 软件工程  以前的项目中出现了各种各样的问题，前辈们为了解决这些问题，想出了解决问题的通用解决方案。 此处为《单例模式》
    {
        if (instance == null) // PlayerManager 是一个组件 挂到某个对象上的 PlayerManager的一个实例，是看不见摸不着的
            instance = this;
        else
            Destroy(this);
    }

    void Start()
    {
        level = 1;
        nextExp = 100;
        currentExp = 0;

        shield = false;
        maxHP = 100;
        HP = maxHP;

        weapon = FindObjectOfType<Boomerang>().GetComponent<Boomerang>();

        isDead = false;
    }

    float HPClock = 0;   
    private void Update()
    {
        if (HP < maxHP)
        {
            /*HPClock += Time.deltaTime;*/
            if (HPClock >= HPReflexSpeed)
            {
                HP += HPReflexAmount;
                if(maxHP >= 200)
                    HP += 4;
                else if(maxHP >= 170)
                    HP += 3;
                else if (maxHP >= 150)
                    HP += 2;
                else if (maxHP >= 130)
                    HP += 1;
                HPClock = 0;
            }
        }
        else
        {
            HPClock = 0;
        }

        if(currentExp >= nextExp)
        {
            level++;
            currentExp = 0;
            nextExp = nextExp * 1.25f;
            pause.OnPause();//升级的时候，暂停游戏，提升下一级需求的经验值
        }

    }

    public void Attacked(int damage)
    {
        HP -= damage;
        if (HP <= 0)
        {
            Dead();
        }
    }
    public void Dead()
    {
        isDead = true;
        Time.timeScale = 0;
        EndGame.SetActive(true);//主角死亡的时候，把游戏暂停并打开结算界面
        GameObject.Find("Score").GetComponent<Text>().text = "Score:" + Score;
        Destroy(this.gameObject);
    }

    enum Skill
    {
        AttackUp =1,
        RadiusUp=2,
        HPReflex=3,
        MaxHPUp=4,
        GetChild=5,
        SpeedUp=6,
        ChildEnhanced = 7,
        EliminateDanMu = 8,
        Shielding = 9,
        UltimateChild=11,
        Rebound=12,
        NuClearShielding=13
    }

    public void AttackUp(int k)
    {
        weapon.attack = weapon.attack * k / 100;
    }

    public void RadiusUp(int k)
    {        
        weapon.transform.localScale = weapon.transform.localScale * k / 100;
    }


    public void HPReflex()
    {

    }

    public void MaxHPUp(int k)
    {
        maxHP = maxHP * k / 100;
        HP += 10;
        if (HP > maxHP)
            HP = maxHP;
    }

    public void GetChild()
    {
        weapon.AddChild();
    }
    public void SpeedUp(int k)
    {
        GetComponent<Move>().moveSpeed = GetComponent<Move>().moveSpeed * k / 100;
        weapon.maxSpeed = weapon.maxSpeed * k / 100;
    }
    public void ChildEnhanced(int k)
    {
        foreach (var child in weapon.childrenList)
        {
            child.GetComponent<Child>().attack = child.GetComponent<Child>().attack * k / 100;            
            child.transform.localScale = child.transform.localScale * k / 100;
        }
    }
    public void DestroyDanMu()
    {
        weapon.destroyDanMu = true;
    }
    public void Shielding()
    {
        shield = true;
        shieldRebornTime = 15;
    }
    public void DuplicateChild()
    {
        weapon.DublicateChild();
    }
    public void ReboundDanMu()
    {
        weapon.reboundDanMu = true;
        weapon.destroyDanMu = true;
    }
    public void NuClearShielding()
    {
        shield = true;
        shieldRebornTime = 10;
    }

    
}
