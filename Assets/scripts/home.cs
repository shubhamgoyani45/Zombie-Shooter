using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class home : MonoBehaviour
{
    public GameObject settings;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onplaybtnclick()
    {
        SceneManager.LoadScene("play");
    }

    public void onlevelsbtnclick()
    {
        SceneManager.LoadScene("levels");
    }

    public void onquitbtnclick()
    {
        Application.Quit();
    }

    public void onsettingsbtnclick()
    {
        settings.SetActive(true);
    }

    public void onbtnclick(int i)
    {
        PlayerPrefs.SetInt("sound", i);
        settings.SetActive(false);
    }

    public void offbtnclick(int i)
    {
        PlayerPrefs.SetInt("sound", i);
        settings.SetActive(false);
    }
}
