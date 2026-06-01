using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class levels : MonoBehaviour
{
    int maxlevel;
    public Button[] levelbtns;
    public Sprite tick,star,twostar,threestar;
    public GameObject[] panels;

    // Start is called before the first frame update
    void Start()
    {
        maxlevel = PlayerPrefs.GetInt("maxlevel", 0);
        for (int i = 0; i <= maxlevel; i++)
        {
            if (i < maxlevel)
            {
                levelbtns[i].interactable = true;
            }
            if (i == maxlevel)
            {
                levelbtns[i].interactable = true;
            }
            if (PlayerPrefs.HasKey("clevel_"+ i))
            {
                levelbtns[i].interactable = true;
                levelbtns[i].GetComponent<Image>().sprite = tick;
            }
            if (PlayerPrefs.HasKey("star_"+i))
            {
                int z = PlayerPrefs.GetInt("star_"+i);
                if (z == 3)
                {
                    levelbtns[i].transform.GetChild(1).gameObject.SetActive(true);
                    levelbtns[i].transform.GetChild(1).GetComponent<Image>().sprite = threestar;
                }
                if (z == 2)
                {
                    levelbtns[i].transform.GetChild(1).gameObject.SetActive(true);
                    levelbtns[i].transform.GetChild(1).GetComponent<Image>().sprite = twostar;
                }
                if (z == 1)
                {
                    levelbtns[i].transform.GetChild(1).gameObject.SetActive(true);
                    levelbtns[i].transform.GetChild(1).GetComponent<Image>().sprite = star;
                }
                if (z == 0)
                {
                    levelbtns[i].transform.GetChild(1).gameObject.SetActive(true);
                    levelbtns[i].transform.GetChild(1).GetComponent<Image>().sprite = star;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onlevelnumbtnclick(int i)
    {
        PlayerPrefs.SetInt("levelno", i);
        SceneManager.LoadScene("play");
    }
}
