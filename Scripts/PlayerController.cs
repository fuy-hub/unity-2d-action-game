using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{   [Header("基本移動參數")]
    public float runspeed = 5f;
    public float Jumpspeed = 6.5f;
    public float DoubleJumpspeed = 5.5f;
   //public float flyspeed = 5f;
    [Header("Dash參數")]
    public float dashspeed = 100f;
    private float dashingtime = 0.2f;
    private float dashcd = 2f;
    private bool candash = true;
    private bool isdashing = false; //預設為flase
    float k2=1; //判斷移動方向
    [Header("Dash殘影參數")]
    private float dashTimeLeft;
    private float lastDash = -10f;
    [Header("取得資料")]
    private Rigidbody2D playerRd; //宣告MyRigidbody2D容器的變數rd
    private BoxCollider2D Myfeet; //宣告BoxCollider2變數
    private Animator MyAnim;
    private TrailRenderer trail;
    public GameObject PlayerAfterimage;
    public GameObject Afterimage;
    [Header("CD UI組件")]
    public Image cdImage;

    [Header("判斷是否二段跳")]
    private bool isGround;
    private bool canDouleJump;
    public int num = 5;
    float Afterimagetime;
    


    void Start()
    {
        playerRd = GetComponent<Rigidbody2D>(); //將帶有此腳本的物件的鋼體屬性賦予變數playerR
        Myfeet = GetComponent<BoxCollider2D>(); //將腳碰撞箱屬性賦予變數Myfeet
        MyAnim = GetComponent<Animator>();
        trail = GetComponent<TrailRenderer>();
        trail.enabled = false; //尾跡是否啟用
    }

    // Update is called once per frame
    void Update()
    {
        if (isdashing)
        {
            return;
        }//衝刺時不執行此函式其他程式碼,直至衝刺結束，衝刺時有硬值
        playerAnimflip();
        checkGround();
        run();
        Jump();
        switchAnimation();
        //attack();
        dash();
      
    }
    void playerAnimflip() 
    { 
        bool plyerHasXAxisSpeed = Mathf.Abs(playerRd.velocity.x) > Mathf.Epsilon;
        if (plyerHasXAxisSpeed)
        {
            if (playerRd.velocity.x > 0.1f) //向右
            {
                transform.localRotation = Quaternion.Euler(0, 0, 0);
            }
            if (playerRd.velocity.x < -0.1f) //向左
            {
                transform.localRotation = Quaternion.Euler(0, 180, 0);
            }
        }
    }
    void run()
    {
        float ki = Input.GetAxis("Horizontal"); //GetAxis函數介於-1和1之間賦值給變數ki,水平方向(左右),垂直方向(上下)為Vertical     //float k=Input.GetAxis("Vertical");
        Vector2 playvel = new Vector2(ki * runspeed, playerRd.velocity.y); //創建Vector2(二維向量)物件,屬性 名稱(水平分量,垂直分量),ki是水平方向,m是速度變數,垂直分量是維持原來y的速度
        playerRd.velocity = playvel; //修改剛體速度(velocity)變為playvel變數
        bool plyerHasXAxisSpeed = Mathf.Abs(playerRd.velocity.x) > Mathf.Epsilon;
        MyAnim.SetBool("Run", plyerHasXAxisSpeed);
    }
    void Jump()
    {
        if (Input.GetButtonDown("Jump"))
        {
            if (isGround)//ture
            { MyAnim.SetBool("Jump", true);
                Vector2 jumpvel = new Vector2(0, Jumpspeed);
                playerRd.velocity = jumpvel; //方向向上(Vector2.up)
                canDouleJump = true;
            }
            else
            {
                if (canDouleJump)
                {
                    MyAnim.SetBool("Double Jump", true);
                    Vector2 DoubleJumpvel = new Vector2(0, DoubleJumpspeed);
                    playerRd.velocity = Vector2.up * DoubleJumpvel;
                    canDouleJump = false;
                }
            }
        }

    }
    void checkGround()
    {
        isGround = Myfeet.IsTouchingLayers(LayerMask.GetMask("Ground"));
        //"isGround = Myfeet 是否接觸到層級(LayerMask 取得層級("Ground"));"
    }
    // void fly()
    // {
    //     if (Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.D))
    //     {
    //         Vector2 flyvel_Right = new Vector2(flyspeed, flyspeed);
    //         playerRd.velocity = flyvel_Right;
    //     }
    //     if (Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.A))
    //     {
    //         Vector2 flyvel_Left = new Vector2(-flyspeed, flyspeed);
    //         playerRd.velocity = flyvel_Left;
    //     }

    // }
    void dash()
    {   dashTimeLeft = dashingtime;
        lastDash = Time.time;

        if (Input.GetAxisRaw("Horizontal") != 0) //當移動時執行
            k2 = Input.GetAxisRaw("Horizontal"); //測x軸移動方向

        if (Input.GetKey(KeyCode.Mouse1) && candash) //按左鍵且可衝刺
        {
            ShadowPool.instance.GetFormPool();
            StartCoroutine(Dash()); //調用衝刺協程  
        }

        cdImage.fillAmount -= 1.0f / dashcd * Time.deltaTime;  //每1秒減0.5衝刺圖標
    }
    void switchAnimation()//角色動作
    {
        if (playerRd.velocity.y < 0f && !isGround)//在地面上移動velocity.y(在空中是跳還是降落)不穩定多加 !isGround
        {
            if (!PlayerAttack.isattack)
                MyAnim.SetBool("Fall", true);
            MyAnim.SetBool("Jump", false);
            MyAnim.SetBool("Double Fall", true);
            MyAnim.SetBool("Double Jump", false);
        }
        else if (isGround)
        {
            MyAnim.SetBool("Fall", false);
            MyAnim.SetBool("Idle", true);
            MyAnim.SetBool("Double Fall", false);
            //   Debug.Log("isGround");
        }

    }
    private IEnumerator Dash()
    {
        candash = false;
        isdashing = true; 

        cdImage.fillAmount = 1; //CD圖全滿
        float DashBeforeGravity = playerRd.gravityScale; //重力儲存
        playerRd.gravityScale = 0f; //重力歸零，衝刺是水平式的
        playerRd.velocity = new Vector2(transform.localScale.x * dashspeed * k2, 0f);//transform.localScale.x=1,物件縮放程度
        MyAnim.SetTrigger("Dash");
        trail.enabled = true;
        yield return new WaitForSeconds(dashingtime); //衝刺持續時間

        playerRd.gravityScale = DashBeforeGravity;
        isdashing = false;
        trail.enabled = false;
        yield return new WaitForSeconds(dashcd); //public格式會異常,衝刺後cd時間
        candash = true;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "die")
        {
            Debug.Log("You die");
            transform.position = new Vector3(0, 0, 0);
        }
    }
    private void OnCollisionEnter2D(Collision2D other) 
    {
        if(other.gameObject.CompareTag("RedTrap"))
            Debug.Log("red");
        
    }
}

    




       
    

        


     
    
    
    

    

