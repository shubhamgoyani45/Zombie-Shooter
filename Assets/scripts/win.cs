using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class win : MonoBehaviour
{
    int levelno,maxlevel;
    int score;
    public Text scoretxt;
    // Start is called before the first frame update
    void Start()
    {
        score = PlayerPrefs.GetInt("score", 0);
        scoretxt.text = score.ToString();
        levelno = PlayerPrefs.GetInt("levelno",0);
        PlayerPrefs.SetInt("clevel_"+levelno,0);
        maxlevel = PlayerPrefs.GetInt("maxlevel", 0);
        levelno++;
        PlayerPrefs.SetInt("levelno", levelno);
        if (levelno > maxlevel)
        {
            maxlevel = levelno;
            PlayerPrefs.SetInt("maxlevel", maxlevel);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onnextbtnclick()
    {
        score = 0;
        PlayerPrefs.SetInt("score", 0);
        SceneManager.LoadScene("play");
    }

    public void onquitbtnclick()
    {
        Application.Quit();
    }
}
