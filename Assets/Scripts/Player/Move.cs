using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    Vector2 move;
    public float moveSpeed;

    public Boundray boundray;

    void Start()
    {
        boundray = new Boundray();
        boundray.xMax = 8.5f;
        boundray.xMin = -8.5f;
        boundray.yMax = 4.5f;
        boundray.yMin = -4.5f;

    }

    // Update is called once per frame
    void Update()
    {        
        GetInput(out move);
        transform.position += new Vector3(move.x, move.y, 0) * moveSpeed * Time.deltaTime;
        transform.position= new Vector3(
        Mathf.Clamp(transform.position.x, boundray.xMin, boundray.xMax),
        Mathf.Clamp(transform.position.y, boundray.yMin, boundray.yMax), 
        0);

    }



    void GetInput(out Vector2 move)
    {
        move.x = Input.GetAxis("Horizontal");
        move.y = Input.GetAxis("Vertical");
    }
    
}
public class Boundray
{
        public float xMax, xMin, yMax, yMin;
}


