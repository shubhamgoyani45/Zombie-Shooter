using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class enemymove : MonoBehaviour
{
    float speed = 0.005f;
    bool right, left;
    Animator animator;
    AudioSource aa;
    public AudioClip die;
    GameObject g;
    int score = 0;
    Text scoretxt;
    int sound;
    // Start is called before the first frame update
    void Start()
    {
        score = PlayerPrefs.GetInt("score",0);
        scoretxt = FindAnyObjectByType<Text>();
        scoretxt.text = score.ToString();
        animator = GetComponent<Animator>();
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
    }

    // Update is called once per frame
    void Update()
    {
      
        if (right)
        {
            transform.position = new Vector2(transform.position.x + speed, transform.position.y);
        }
        if (left)
        {
            transform.position = new Vector2(transform.position.x - speed, transform.position.y);
        }
      
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "leftcolide")
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            right = true;
            left = false;
        }

        if (collision.gameObject.tag == "rightcolide")
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            right = false;
            left = true;
        }

        if (collision.gameObject.tag == "bullet"&&this.gameObject.tag!="enemydie")
        {
            this.gameObject.tag = "enemydie";
            score = PlayerPrefs.GetInt("score", 0);
            score += 2000;
            PlayerPrefs.SetInt("score", score);
            scoretxt.text = score.ToString();
            aa.clip = die;
            aa.Play();
            right = false;
            left = false;
            animator.SetBool("isdead", true);
            g = this.gameObject;
            StartCoroutine(offsound());

        }
    }

    IEnumerator offsound()
    {
        yield return new WaitForSeconds(0.5f);
        g.GetComponent<AudioSource>().enabled = false;
    }

}
