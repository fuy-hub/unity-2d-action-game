using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public AudioSource audioSource;
    // Start is called before the first frame update
    public void StartGame()
    {
        StartCoroutine(PlayStartDelay(1)); 
    }
    public void ExitGame()
    {
        StartCoroutine(PlayExitDelay(1)); 
        
    }
    private IEnumerator PlayExitDelay(int delay)
    {

        audioSource.Play(); 
        yield return new WaitForSeconds(delay);
        Application.Quit();

    }
    private IEnumerator PlayStartDelay(int delay)
    {
        audioSource.Play(); 
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(1);
    }
}

