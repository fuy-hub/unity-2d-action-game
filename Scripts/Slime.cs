using System.Collections;
using System.Collections.Generic;
// using Unity.VisualScripting;
// using UnityEditor.Experimental.GraphView;
using UnityEngine;


public class Slime : Enemy
{   
    private float SlimeSpeed=5f;
    private float rangeSpeed;
    private Animator SlimeAnim;
    
    [Header("追蹤ai")]
    public float speed;
    public float radius;
    private bool isGround;
    private float distance;
    

    [Header("取物件資料")]
    private Rigidbody2D rd1;
    private Vector2 direction;
    private Transform playerTransform;
    private CircleCollider2D Myround;
    private BoxCollider2D Mybox;
   
    // Start is called before the first frame update
    public void Start()
    {   base.Start();
        SlimeAnim=GetComponent<Animator>();
       rd1=GetComponent<Rigidbody2D>();
        Myround=GetComponent<CircleCollider2D>();
        Mybox=GetComponent<BoxCollider2D>();
        playerTransform=GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        
    }

    // Update is called once per frame
    public void Update()
    {
        base.Update();
        checkGround();
        if(isGround)
        {
            
        track();
        }
        Flip();
    }
 
    public void Flip()
    {   
    bool slimeHasXAxisSpeed = Mathf.Abs(rd1.velocity.x) > Mathf.Epsilon;
 
     Vector2 direction = playerTransform.position - transform.position;
     direction.Normalize(); //取向量x約0.9
       // Debug.Log(Mathf.Round(direction.x));
     if (slimeHasXAxisSpeed)
    {if(Mathf.Round(direction.x)==-1)
    {       
            transform.localRotation=Quaternion.Euler(0,0,0);
    }
    if(Mathf.Round(direction.x)==1)
    {       
            transform.localRotation=Quaternion.Euler(0,180,0);
    }

    }
    }
    public void track()
    {
        
       
        distance =(transform.position - playerTransform.position).sqrMagnitude; //xy轉為平方距離(sqrMagnitude)。
        Vector2 direction = playerTransform.position - transform.position;//兩點xy距離
        direction.Normalize();//取向量約0.9
            
    if(distance < radius) //當距離小於增測範圍
    {
        
        Vector2 smlievel= new Vector2(Mathf.Round(direction.x)*speed, 0); //Mathf.Round(direction.x)捨到最近的整數1,0,-1
        rd1.velocity = smlievel;
        bool slimeHasXAxisSpeed = Mathf.Abs(rd1.velocity.x) > Mathf.Epsilon;
        SlimeAnim.SetBool("Run",slimeHasXAxisSpeed); //移動動畫
    }
    else
    {
          
          bool slimeHasXAxisSpeed = Mathf.Abs(rd1.velocity.x) > Mathf.Epsilon;
        SlimeAnim.SetBool("Run",slimeHasXAxisSpeed);
    }//待機動畫
    }
    void checkGround()//是否觸地
     {
       
        isGround = Myround.IsTouchingLayers(LayerMask.GetMask("Ground"));
         isGround = Mybox.IsTouchingLayers(LayerMask.GetMask("Ground"));
    }
    }
    
    // float xDifference = playerTransform.position.x - transform.position.x;//兩x軸差值
    // transform.position = Vector2.MoveTowards(transform.position, playerTransform.position,speed * Time.deltaTime); //transform.position向playerTransform.position以speed速度移動
    // Vector2 playvel = new Vector2(ki * 1f, rd.velocity.y);//創建Vector2(二維向量)物件,屬性 名稱(水平分量,垂直分量),ki是水平方向,m是速度變數,垂直分量是維持原來y的速度
    // direction = (playerTransform.position.x - transform.position.x)/Mathf.Abs((playerTransform.position.x - transform.position.x));
    // float  sign= Mathf.Sign(xDifference); //取1或-1最近
    // Debug.Log(Mathf.Round(direction.x));


