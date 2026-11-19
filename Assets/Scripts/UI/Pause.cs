using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    public GameObject UpgradeMenu;//角色升级界面
    public GameObject Button;
    public GameObject button2;
    public GameObject PauseMenu;
    public PlayerManager playerManager;
    private List<int> num;
    void Start()
    {
        num = new List<int>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F2))
        {
            playerManager.level++;
            OnPause();//使用F2按键作为暂停作弊按键，之后应该升级时自动暂停不可手动暂停
        }
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    public void OnPause()//角色升级的时候游戏暂停并跳出升级界面
    {
        Time.timeScale = 0;
        if (playerManager.level % 6 != 0 || (playerManager.Nuclear == true && playerManager.ChildMaster == true && playerManager.Rebond == true))
        {//条件是每到十级且强力升级可用
            num = GetNonRepeatRandomList(3, 1, 6);//这里是在基础升级中5项进行了选择
            if (playerManager.weapon.curChildren >= 4 && num[0] == 4)
                createbutton(1, 1);
            else
                createbutton(1, num[0]);
            if (playerManager.weapon.curChildren >= 4 && num[1] == 4)
                createbutton(2, 2);
            else
                createbutton(2, num[1]);
            if (playerManager.weapon.curChildren >= 4 && num[2] == 4)
                createbutton(3, 3);
            else
                createbutton(3, num[2]);
        }
        else//强力升级
        {
            if (playerManager.ChildEnhancedx == false)
                createbutton(1, 6);
            else
                createbutton(1, 9);
            if (playerManager.EliminateDanMux == false)
                createbutton(2, 7);
            else
                createbutton(2, 10);
            if (playerManager.shield == false)
                createbutton(3, 8);
            else
                createbutton(3, 11);
        }
        UpgradeMenu.SetActive(true);
    }

    public void Resume()//选择升级之后回到正常游戏
    {
        Time.timeScale = 1f;
        DestroyChild(PauseMenu.transform);
        UpgradeMenu.SetActive(false);

    }
    public List<int> GetNonRepeatRandomList(int Number, int minNum, int maxNum)//随机生成不重复整数的函数
    {
        List<int> randomList = new List<int>();
        for (int i = minNum; i < maxNum; i++)
        {
            randomList.Add(i);
        }
        if (Number > maxNum - minNum + 1)
        {
            return randomList;
        }
        List<int> resultList = new List<int>();
        for (int i = 0; i < Number; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, randomList.Count);
            resultList.Add(randomList[randomIndex]);
            randomList.RemoveAt(randomIndex);
        }
        //Debug.Log(resultList[0]);
        //Debug.Log(resultList[1]);
        //Debug.Log(resultList[2]);
        return resultList;
    }

    public void createbutton(int positonx, int number)//用于创建升级按钮
    {
        if (positonx == 1)
        {
            button2 = GameObject.Instantiate(Button);
            button2.transform.parent = PauseMenu.transform;
            button2.transform.localPosition = new Vector3(-300f, 0f, 0f);
            if (number == 1)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().Attack;
            else if (number == 2)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().Radius;
            else if (number == 3)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().HP;
            else if (number == 4)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().minion;
            else if (number == 5)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().Speed;
            else if (number == 6)
                button2.GetComponentInChildren<Text>().text = "随从改装";
            else if (number == 7)
                button2.GetComponentInChildren<Text>().text = "切弹利刃";
            else if (number == 8)
                button2.GetComponentInChildren<Text>().text = "充能护盾";
            else if (number == 9)
                button2.GetComponentInChildren<Text>().text = "随从大师";
            else if (number == 10)
                button2.GetComponentInChildren<Text>().text = "反射利刃";
            else if (number == 11)
                button2.GetComponentInChildren<Text>().text = "核能护盾";

        }
        else if (positonx == 2)
        {
            button2 = GameObject.Instantiate(Button);
            button2.transform.parent = PauseMenu.transform;
            button2.transform.localPosition = new Vector3(0f, 0f, 0f);
            if (number == 1)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().Attack;
            else if (number == 2)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().Radius;
            else if (number == 3)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().HP;
            else if (number == 4)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().minion;
            else if (number == 5)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().Speed;
            else if (number == 6)
                button2.GetComponentInChildren<Text>().text = "随从改装";
            else if (number == 7)
                button2.GetComponentInChildren<Text>().text = "切弹利刃";
            else if (number == 8)
                button2.GetComponentInChildren<Text>().text = "充能护盾";
            else if (number == 9)
                button2.GetComponentInChildren<Text>().text = "随从大师";
            else if (number == 10)
                button2.GetComponentInChildren<Text>().text = "反射利刃";
            else if (number == 11)
                button2.GetComponentInChildren<Text>().text = "核能护盾";
        }
        else
        {
            button2 = GameObject.Instantiate(Button);
            button2.transform.parent = PauseMenu.transform;
            button2.transform.localPosition = new Vector3(300f, 0f, 0f);
            if (number == 1)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().Attack;
            else if (number == 2)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().Radius;
            else if (number == 3)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().HP;
            else if (number == 4)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().minion;
            else if (number == 5)
                button2.GetComponent<Image>().sprite = button2.GetComponent<Resume>().Speed;
            else if (number == 6)
                button2.GetComponentInChildren<Text>().text = "随从改装";
            else if (number == 7)
                button2.GetComponentInChildren<Text>().text = "切弹利刃";
            else if (number == 8)
                button2.GetComponentInChildren<Text>().text = "充能护盾";
            else if (number == 9)
                button2.GetComponentInChildren<Text>().text = "随从大师";
            else if (number == 10)
                button2.GetComponentInChildren<Text>().text = "反射利刃";
            else if (number == 11)
                button2.GetComponentInChildren<Text>().text = "核能护盾";
        }
        button2.gameObject.GetComponent<Resume>().UpgradeType = number;
    }

    public void DestroyChild(Transform Parent)
    {
        for (int i = 0; i < Parent.childCount; i++)
        {
            GameObject child = Parent.GetChild(i).gameObject;
            Destroy(child);
        }
    }
}
