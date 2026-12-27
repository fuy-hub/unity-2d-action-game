using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
public class HealthBar : MonoBehaviour
{   [Header("數值")]
    public static int HealthCurrent;
    public static int HealthMax;
    private Text Healthtext;

    private  UnityEngine.UI.Image BarImage;
    void Start()
    {
        BarImage=GetComponent<UnityEngine.UI.Image>();
        Healthtext = GameObject.Find("HealthText(1)").GetComponent<Text>();
        HealthCurrent=HealthMax;
       

    }
    
    void Update()
    {   if(BarImage!=null)//避免系統認定的錯誤
         {BarImage.fillAmount = (float)HealthCurrent/(float)HealthMax;
         }
  
    }
}


