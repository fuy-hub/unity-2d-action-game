using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{   public  float Health=1000;
    private float hp;
    //血量
    public int num;
    public float time;
    public float dietime;

    private Color orcolor;
    private SpriteRenderer sr;
    public Text TextHealth;
    private Renderer myRender;
    private Animator amin; 
    private Rigidbody2D rd; // 記錄距離上次傷害的時間
    public float damgecd;
    private CapsuleCollider2D ca;
    public float forceAmount = 10f;
    
    
 
    void Start()
    {
        hp = Health;
        sr =GetComponent<SpriteRenderer>();
        ca=GetComponent<CapsuleCollider2D>();
        orcolor =sr.color;
        myRender=GetComponent<Renderer>();
        amin=GetComponent<Animator>();
        TextHealth=GameObject.Find("HealthText(1)").GetComponent<Text>();//放入物件
        HealthBar.HealthMax=(int)Health;
        HealthBar.HealthCurrent=(int)Health; //一開始生命條
        TextHealth.text="       "+HealthBar.HealthCurrent.ToString()+"/"+HealthBar.HealthMax.ToString();
       
        // rd.AddForce(Vector2.left*forceAmount,ForceMode2D.Impulse);
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    public void playerdamage(float damage )
    {   
       
        Health-=damage;
        StartCoroutine(cap());
        HealthBar.HealthCurrent=(int)Health; //目前生命條隨生命變化
        TextHealth.text="       "+HealthBar.HealthCurrent.ToString()+"/"+HealthBar.HealthMax.ToString(); //目前生命值目前生命/最大生命上限

        if (Health<=0)
        {  TextHealth.text="       0/0"; //生命值沒有負的
            amin.SetTrigger("Death");
            Invoke("KillPlayer",1f);
            //transform.position=Vector3.zero;
            
        }
        BlinkPlayer(num,time);
    }
    void BlinkPlayer(int numBlinks,float times) //受傷閃爍
    {
        StartCoroutine(Doblinks(numBlinks,times));
    }
    void KillPlayer() //消除玩家
    {
        //Destroy(gameObject);
        transform.position = Vector3.zero;
        Debug.Log("You die");
        Invoke("hp1", 2f);
        
    }
    void hp1()
    {
        Health =hp ;
        HealthBar.HealthMax = (int)hp;
        HealthBar.HealthCurrent = (int)hp; //一開始生命條
        TextHealth.text = "       " + HealthBar.HealthCurrent.ToString() + "/" + HealthBar.HealthMax.ToString();

    }
    IEnumerator Doblinks(int numBlinks,float times)
    {
        for(int i=0;i<numBlinks*2;i++)
        {
            myRender.enabled=!myRender.enabled;
            yield return new WaitForSeconds(times);
        }
        myRender.enabled =true;
    }
    private IEnumerator cap() //受傷後受傷間隔
    {
        ca.enabled = false;
        yield return new WaitForSeconds(damgecd);
        ca.enabled = true;


    }
}


