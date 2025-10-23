using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class item_controller : MonoBehaviour
{
    void Start()
    {
        Collider2D c;
        if (!GetComponent<Collider2D>())
        {
            c = gameObject.AddComponent<BoxCollider2D>();
        }
        else
        {
            c = GetComponent<Collider2D>();
        }
        c.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //AudioSource audio = GetComponent<AudioSource>();
        //if (audio != null)  // ตรวจสอบว่า audio ไม่เป็น null
        //{
        //    audio.Play();
        //}

        // เพิ่มการหน่วงเวลาก่อนทำลาย
        Destroy(gameObject, 0.5f); // หรือคุณอาจจะเพิ่มการหน่วงเวลาให้มากขึ้นถ้าจำเป็น

        Text txt;
        txt = GameObject.Find("/Canvas/CoinText").GetComponent<Text>();
        GameManager.nScore += 100;
        txt.text = "" + GameManager.nScore;
    }
}