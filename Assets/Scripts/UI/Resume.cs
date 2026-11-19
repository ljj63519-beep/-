using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Resume : MonoBehaviour
{
    public Pause pause;
    public int UpgradeType;
    public Sprite Attack;
    public Sprite Radius;
    public Sprite HP;
    public Sprite minion;
    public Sprite Speed;

    //AttackUp =1,
    //RadiusUp=2,
    //HPReflex=3,
    //MaxHPUp=4,
    //GetChild=5,
    //SpeedUp=6,
    //ChildEnhanced = 7,
    //EliminateDanMu = 8,
    //Shielding = 9,
    //UltimateChild=11,
    //Rebound=12,
    //NuClearShielding=13
    // Start is called before the first frame update
    void Start()
    {
        this.GetComponent<Button>().onClick.AddListener(OnClick);
        pause = GameObject.Find("EventSystem").GetComponent<Pause>();
    }

    void OnClick()//点击按钮后完成升级，并且返回正常游戏
    {
        //这里里面的参数要调整
        if (UpgradeType == 1)
            PlayerManager.instance.AttackUp(110);
        else if (UpgradeType == 2)
            PlayerManager.instance.RadiusUp(105);
        else if (UpgradeType == 3)
            PlayerManager.instance.MaxHPUp(110);
        else if (UpgradeType == 4)
            PlayerManager.instance.GetChild();
        else if (UpgradeType == 5)
            PlayerManager.instance.SpeedUp(105);

        else if (UpgradeType == 6)
        {
            PlayerManager.instance.ChildEnhanced(150);
            PlayerManager.instance.ChildEnhancedx = true;
        }
            
        else if (UpgradeType == 7)
        {
            PlayerManager.instance.DestroyDanMu();
            PlayerManager.instance.EliminateDanMux = true;
        }
            
        else if (UpgradeType == 8)
        {
            PlayerManager.instance.Shielding();
            PlayerManager.instance.shield = true;
        }
        
        //else if (UpgradeType == 10)
        //    PlayerManager.instance
        else if (UpgradeType == 9)
        {
            PlayerManager.instance.DuplicateChild();
            PlayerManager.instance.ChildMaster = true;
        }    
        else if (UpgradeType == 10)
        {
            PlayerManager.instance.ReboundDanMu();
            PlayerManager.instance.Rebond = true;
        }
        
        else if (UpgradeType == 11)
        {
            PlayerManager.instance.NuClearShielding();
            PlayerManager.instance.Nuclear = true;
        }      
        pause.Resume();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
