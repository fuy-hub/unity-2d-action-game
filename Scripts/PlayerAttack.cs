using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    // Start is called before the first frame update
    public float damage=2.5f;
    private Animator Anim;
    public AudioSource audioSource;
    private new PolygonCollider2D collider2D;
    private float time=0.04f;
    private float starttime=0.25f;
    public static bool  isattack;
    void Start()
    {   
        Anim=GameObject.FindGameObjectWithTag("Player").GetComponent<Animator>(); //Anim獲取带有"Player"標籤的物件Animator組件屬性
        collider2D=GetComponent<PolygonCollider2D>(); //collider2D獲取當前腳本附加物件上的PolygonCollider2D組件屬性
        collider2D.enabled=false;
    }

    // Update is called once per frame
    void Update()
    {
        attack();
    }
    void attack()
    {
    if(Input.GetKey(KeyCode.Mouse0))
    {    
        if (isattack)
            return;  // 如果正在攻擊，就提前結束Update函數的執行
        audioSource.Play();
        Anim.SetTrigger("Attack"); //觸發完消失
        StartCoroutine(StartAttack()); //攻擊碰撞器調整
    }
 }
    private IEnumerator StartAttack()
    {   isattack=true;
        yield return new WaitForSeconds(starttime);
        collider2D.enabled=true;
        StartCoroutine(DisAttackCollider2D());  
    }
    private IEnumerator DisAttackCollider2D()
    {
        yield return new WaitForSeconds(time);
        collider2D.enabled=false;
        isattack=false;

    }
    private void OnTriggerEnter2D(Collider2D other) 
    {   if(other.gameObject.CompareTag("Enemy")) //檢查碰撞的遊戲物件是否有 "Enemy(父類)" 標籤
        {
            other.GetComponent<Enemy>().TakeDamage(damage); //在此呼叫other物件的Enemy(父類)腳本TakeDamage方法
        }   
        
    }

}
