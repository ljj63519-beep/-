using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("Awake被调用...当前时间为："+Time.realtimeSinceStartup);
    }

    private void Start()
    {
        Debug.Log("Start被调用...当前时间为：" + Time.realtimeSinceStartup);
    }
}
