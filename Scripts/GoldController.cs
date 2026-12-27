using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GoldController : MonoBehaviour
{
    
    public Text TextScroce;
    public AudioSource audiosource;
    public static int scroce; 
    void Start()
    { //Destroy(gameObject);
       TextScroce = GameObject.Find("GoldText").GetComponent<Text>();//取得金幣數量的文字物件
       TextScroce.text = "金幣:" + scroce.ToString();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other) 
    {
        audiosource.Play();
        if(other.CompareTag("Player") && other.GetType() == typeof(CapsuleCollider2D))
        {
                Debug.Log("Gold");
                scroce++;
                TextScroce.text = "金幣:" + scroce.ToString();
                this.gameObject.SetActive(false);
        }
    }
    }

