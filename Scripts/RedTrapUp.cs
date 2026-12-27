using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedTrapUp : MonoBehaviour
{
    // Start is called before the first frame update
    public float moveSpeed = 2.0f; // 移動速度
    public float moveRange = 2.0f;
    private float o;
    private float minY;     // 最小Y坐標
    private float maxY;     // 最大Y坐標
    private bool movingUp = true; // 標誌物體是否正在向上移動
    private PlayerHealth playerHealth;
    public float damage;
    void Start()
    {
        o = transform.position.y;
        minY = o - moveRange / 2;
        maxY = o + moveRange / 2;
    }


    // Update is called once per frame
    void Update()
    {
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();//找到標籤為 "Player" 的遊戲物件來取得該物件上的 PlayerHealth 組件
        nRange1();
    }

    void nRange1()
    {
        if (movingUp)
        {
            transform.Translate(0, moveSpeed * Time.deltaTime, 0);
        }
        else
        {
            transform.Translate(0, -moveSpeed * Time.deltaTime, 0);
        }
        if (transform.position.y > maxY)
        {
            movingUp = false;
        }
        if (transform.position.y < minY)
        {
            movingUp = true;
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player") && other.collider.GetType() == typeof(CapsuleCollider2D)) //確保 other.collider 不為 null檢查碰撞的遊戲物件是否有 "Player" 標籤和碰傳器為橢圓
        {
            if (playerHealth != null)
            {

                playerHealth.playerdamage(damage);
            }
        }
    }
}
