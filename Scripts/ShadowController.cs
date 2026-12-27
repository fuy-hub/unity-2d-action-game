using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShadowController : MonoBehaviour
{
    // Start is called before the first frame update
    private Transform player;
    private SpriteRenderer thisSprite;
    private SpriteRenderer playerSprite;
    private Color color;
    [Header("時間控制參數")]
    private float activeTime=1; //顯示時間
    public float activeStart; //開始顯示的時間點
    [Header("不透明度控制")]
    private float alpha;
    private float alphaSet=1; //初始值
    private float alphaMultiplier=0.8f;
    int h=1;
    private void OnEnable() //當此物件(shadow)被啟用時執行
    {
        player=GameObject.FindGameObjectWithTag("Player").transform;
        thisSprite=GetComponent<SpriteRenderer>();
        playerSprite=player.GetComponent<SpriteRenderer>();

        alpha=alphaSet;

        thisSprite.sprite=playerSprite.sprite;
        
    
        transform.position=player.position;
        
        
    
        transform.localScale=player.localScale;
        transform.rotation=player.rotation;
        activeStart=Time.time;
     
        

    }
   
    // Update is called once per frame
    void FixedUpdate()
    {   
        alpha*=alphaMultiplier; //透明太快
        color=new Color(0.5f,0.5f,1,alpha);//(red,green,blue,alpha=透明度)
        thisSprite.color=color;
        if(Time.time>=activeStart+activeTime)
        {
            //返回對象池
            ShadowPool.instance.ReturnPool(this.gameObject);
        }
    }
    private IEnumerable Alpha()
    {
        yield return new WaitForSeconds(0.2f);
    }
}
