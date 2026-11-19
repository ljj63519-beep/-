using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fade : MonoBehaviour
{
    public float countingtime;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        countingtime -= Time.deltaTime;
        if(countingtime <= 0f)
        {
            Destroy(this.gameObject);
        }
    }
}
