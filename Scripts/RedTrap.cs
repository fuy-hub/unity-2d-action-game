using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedTrap : MonoBehaviour
{   
    // Start is called before the first frame update
    public float moveSpeed = 2.0f; // 移動速度
    public float moveRange = 2.0f;
    private float o;
    private float minY;     // 最小Y坐標
    private float maxY;     // 最大Y坐標
    private bool movingUp = true; // 標誌物體是否正在向上移動
    void Start()
    {   o=transform.position.y;
        minY = o - moveRange / 2;
        maxY = o + moveRange / 2;

    }

    // Update is called once per frame
    void Update()
    {
        Range1();
    }
    private void OnCollisionEnter2D(Collision2D other) 
    {
        
    }
    void Range1()
    {   if(movingUp)
        {
            transform.Translate(0,moveSpeed*Time.deltaTime,0);
        }
        else
        {
            transform.Translate(0,-moveSpeed*Time.deltaTime,0);
        }
        if(transform.position.y>maxY)
        {
            movingUp=false;
        }
        if(transform.position.y<minY)
        {
            movingUp=true;
        }
    }
}
