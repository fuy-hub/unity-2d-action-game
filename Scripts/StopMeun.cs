using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StopMeun : MonoBehaviour
{   public static bool GameISStop = false;
    public GameObject StopMenuUI;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(GameISStop)
            {
                Resume();
        }
            else
            {
                Stop();
            }
        }
        
    }
    public void Resume()//回到遊戲畫面
    {
        StopMenuUI.SetActive(false);
        Time.timeScale=1.0f;//1.0表示正常的時間流逝速度。0.0時間將凍結所有事物。
        GameISStop=false;
    }
    public void Stop()
    {
        StopMenuUI.SetActive(true);
        Time.timeScale=0.0f;//1.0表示正常的時間流逝速度。0.0時間將凍結所有事物。
        GameISStop=true;

    }
    public void MainMenu()
    {   GameISStop=false;
        Time.timeScale=1.0f;
        SceneManager.LoadScene("Menu");
        
        
    }
    public void QuitGame()
    {
       Application.Quit();
    }
}
