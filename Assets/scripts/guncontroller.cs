using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class guncontroller : MonoBehaviour
{
    public GameObject bulletpfb, spwnpoint;
    int[] levelbullet = { 3, 3, 3, 4, 4, 4 };
    int spwnesbullet;
    int levelno;
    public GameObject ball;
    float x;
    GameObject[] baals;
    int baalsdestroy;
    AudioSource aa;
    public AudioClip fire;
    int score;
    public Text scoretxt;
    int sound;
    // Start is called before the first frame update
    void Start()
    {
        
        x = -10f;
        levelno = PlayerPrefs.GetInt("levelno",0);
        baals = new GameObject[levelbullet[levelno]];
        baalsdestroy = levelbullet[levelno];
        aa = GetComponent<AudioSource>();
        sound = PlayerPrefs.GetInt("sound", 1);
        if (sound == 1)
        {
            aa.enabled = true;
        }
        if (sound == 2)
        {
            aa.enabled = false;
        }
        for (int i = 0; i < levelbullet[levelno]; i++)
        {
            x += 0.50f;
            Vector2 pos = new Vector2(x, 4.48f);
            GameObject g = Instantiate(ball,pos,Quaternion.identity);
            baals[i] = g;
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 mousepos = Input.mousePosition;
        Vector2 gunpos = Camera.main.WorldToScreenPoint(transform.position);
        Vector2 offset = new Vector2(mousepos.x-gunpos.x, mousepos.y-gunpos.y);
        float angle = Mathf.Atan2(offset.y, offset.x)*Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0,0,angle);

        if (Input.GetMouseButtonUp(0))
        {
            spwnesbullet++;
            if (spwnesbullet <= levelbullet[levelno])
            {
                spwnbullet();
            }
        }

        
    }

    void spwnbullet()
    {

        GameObject g = Instantiate(bulletpfb, spwnpoint.transform.position, Quaternion.identity);
        aa.clip = fire;
        aa.Play();
        Vector3 dir = (Input.mousePosition-Camera.main.WorldToScreenPoint(transform.position)).normalized;
        g.GetComponent<Rigidbody2D>().AddForce(dir*800);
        Destroy(g,4f);
        Destroy(baals[baalsdestroy-1]);
        baalsdestroy--;
        StartCoroutine(wincheck());
    }

    IEnumerator wincheck()
    {
        yield return new WaitForSeconds(4f);
        win();
    }
    void win()
    {
        GameObject[] g = GameObject.FindGameObjectsWithTag("enemy");
  
        if (g.Length==0)
        {
            score = PlayerPrefs.GetInt("score", 0);
            if (baalsdestroy == 3)
            {
                score += 9000;
                PlayerPrefs.SetInt("score", score);
                scoretxt.text = score.ToString();
                if (levelno == 3 ||levelno== 4 ||levelno== 5)
                {
                    int i = 3;
                    PlayerPrefs.SetInt("star_"+levelno, i);
                }
            }
            if (baalsdestroy == 2)
            {
                score += 6000;
                PlayerPrefs.SetInt("score", score);
                scoretxt.text = score.ToString();
                if (levelno == 0 || levelno == 1 || levelno == 2)
                {
                    int i = 3;
                    PlayerPrefs.SetInt("star_"+levelno, i);
                }
                if (levelno == 3 || levelno == 4 || levelno == 5)
                {
                    int i = 2;
                    PlayerPrefs.SetInt("star_"+levelno, i);
                }
            }
            if (baalsdestroy == 1)
            {
                score += 3000;
                PlayerPrefs.SetInt("score", score);
                scoretxt.text = score.ToString();
                if (levelno == 0 || levelno == 1 || levelno == 2)
                {
                    int i = 2;
                    PlayerPrefs.SetInt("star_"+levelno, i);
                }
                if (levelno == 3 || levelno == 4 || levelno == 5)
                {
                    int i = 1;
                    PlayerPrefs.SetInt("star_"+levelno, i);
                }
            }
            if (baalsdestroy == 0)
            {
                if (levelno == 0 || levelno == 1 || levelno == 2)
                {
                    int i = 1;
                    PlayerPrefs.SetInt("star_"+levelno, i);
                }
                if (levelno == 3 || levelno == 4 || levelno == 5)
                {
                    int i = 1;
                    PlayerPrefs.SetInt("star_"+levelno, i);
                }
            }
            StartCoroutine(loadwin());
        }
        if (g.Length != 0 && baalsdestroy == 0)
        {
            score = 0;
            PlayerPrefs.SetInt("score", score);
            SceneManager.LoadScene("retry");
        }
    }

    IEnumerator loadwin()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("win");
    }
    
}
