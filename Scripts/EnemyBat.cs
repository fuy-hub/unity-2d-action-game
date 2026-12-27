using System.Collections;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using UnityEngine;

public class EnemyBat : Enemy
{   [Header("等待時間與移動速度")]
    public float speed=2f;
    private float waittime;
    private float startwaittime=1f;
    [Header("由空物件定義目標位置和左下角位置與右上角位置")]
    public Transform movePos;
    public Transform leftDowPos;
    public Transform rightUpPos;
    public float attackcd;
    private CapsuleCollider2D ca;
    private BoxCollider2D box;


    // Start is called before the first frame update
    public  void Start()
    {
        base.Start();
        box=GetComponent<BoxCollider2D>();
        ca = GameObject.Find("player").GetComponent<CapsuleCollider2D>();
        waittime =startwaittime;
        movePos.position=GetRandomPos();
    }

    // Update is called once per frame
    public  void Update()
    {   
        base.Update(); //來調用父類別(Enemy)的Update方法，MonoBehaviour類， 怪物消失，生成金幣
        transform.position= Vector2.MoveTowards(transform.position,movePos.position,speed*Time.deltaTime);//Vector2.MoveTowards(起始位置,目標位置,速度)
        if(Vector2.Distance(transform.position,movePos.position)<0.1f)
        {
            if(waittime<=0)
            {   
                movePos.position=GetRandomPos(); // movePos=rndPos
                waittime=startwaittime;
            }
            else
            {
                waittime-=Time.deltaTime;//等待一秒
            }
        }
     //   StartCoroutine(Dash());
    }
    Vector2 GetRandomPos() //左下右上空物件之間隨位移隨機目標的位置
    {
        Vector2 rndPos=new Vector2(Random.Range(leftDowPos.position.x,rightUpPos.position.x),Random.Range(leftDowPos.position.y,rightUpPos.position.y));//Random.Range(min, max);
        return rndPos; //返回隨機的位置
    }
    private IEnumerator Dash()
    {
        ca.enabled = true;
        yield return new WaitForSeconds(attackcd);
        ca.enabled = false;


    }

}

