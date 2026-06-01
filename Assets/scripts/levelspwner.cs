using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class levelspwner : MonoBehaviour
{
    int levelno;
    public GameObject[] levels;
    // Start is called before the first frame update
    void Start()
    {
        levelno = PlayerPrefs.GetInt("levelno", 0);
        Instantiate(levels[levelno],transform.position,transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
