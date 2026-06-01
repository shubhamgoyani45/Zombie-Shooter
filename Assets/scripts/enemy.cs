using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class enemy : MonoBehaviour
{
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
        scoretxt = FindAnyObjectByType<Text>();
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

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "bullet"&&this.gameObject.tag!="enemydie")
        {
            this.gameObject.tag = "enemydie";
            score = PlayerPrefs.GetInt("score", 0);
            score += 2000;
            PlayerPrefs.SetInt("score", score);
            scoretxt.text = score.ToString();
            aa.clip = die;
            aa.Play();
            animator.SetBool("isdie", true);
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
