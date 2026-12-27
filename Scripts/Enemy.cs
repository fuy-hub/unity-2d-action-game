using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public abstract class Enemy : MonoBehaviour //抽象類別(abstract class)，父類怪物共有屬性
{ [Header("敵人基本數值")]
    public float damage;
    public float health;
    private float flashtime = 0.2f;
    private SpriteRenderer sr;
    private Color orcolor;
    public GameObject bloodeffect;
    public GameObject Gold;
    public GameObject FloatPoint;
    public Transform Enemytransform;
    private PlayerHealth playerHealth;
    private bool isdamage;
    public float damageInterval = 1f; // 每秒傷害的間隔時間
    private float timeSinceLastDamage = 0f;
    // private Rigidbody2D rd; // 記錄距離上次傷害的時間
    public float forceAmount = 10f;



    // Start is called before the first frame update
    public void Start()
    { playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();//找到標籤為 "Player" 的遊戲物件來取得該物件上的 PlayerHealth 組件
        Enemytransform = GetComponent<Transform>();
        sr = GetComponent<SpriteRenderer>();
        orcolor = sr.color;
        // rd = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    public void Update()
    { if (health <= 0)
        {
            Destroy(gameObject); //怪物消失
            Instantiate(Gold, Enemytransform.position, Quaternion.identity); //生成金幣
        }

    }
    public void TakeDamage(float damage) //被調用的方法需要公共化(public)
    {
        health -= damage;
        FlashColor(flashtime); //受擊顏色
        Instantiate(bloodeffect, transform.position, Quaternion.identity); //粒子特效
        Instantiate(FloatPoint, transform.position, Quaternion.identity); //傷害數字
    }
    void FlashColor(float time)
    {
        sr.color = Color.red; //調整SpriteRenderer組件的顏色
        Invoke("ResetColor", time);//延遲幾秒執行ResetColor函式

    }
    void ResetColor()
    {
        sr.color = orcolor; //恢復原色
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player") && other.GetType() == typeof(CapsuleCollider2D)) //檢查碰撞的遊戲物件是否有 "Player" 標籤和碰傳器為橢圓
        { if (playerHealth != null)
            { playerHealth.playerdamage(damage); } //呼叫playerHealth腳本playerdamage方法
        }
    }

    // private void OnCollisionEnter2D(Collision2D other) 
    //{
    // if(other.gameObject.CompareTag("Player")&&other.collider.GetType() == typeof(CapsuleCollider2D)) //確保 other.collider 不為 null檢查碰撞的遊戲物件是否有 "Player" 標籤和碰傳器為橢圓
    // {  
    //if(playerHealth!=null)
    // {   
    // rd.AddForce(Vector2.right*forceAmount,ForceMode2D.Impulse);
    //   playerHealth.playerdamage(damage); 
    //  }//呼叫playerHealth腳本playerdamage方法
    //}
//} 
        
    
        
    private IEnumerator damge(Collision2D other)
    {  
        
    
        isdamage=true;
        yield return new WaitForSeconds(1f);
       
        isdamage=false;
    }
    

}
