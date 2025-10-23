using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move5 : MonoBehaviour
{
    float dirX,moveSpeed = 3f;
    bool moveRight = true;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // แก้ไขเงื่อนไขการเปรียบเทียบที่ถูกต้อง
        if (transform.position.x > 46f)
            moveRight = false;
        if (transform.position.x < 43f)
            moveRight = true;

        // เลื่อนวัตถุไปทางขวาหรือซ้าย
        if (moveRight)
            transform.position = new Vector2(transform.position.x + moveSpeed * Time.deltaTime, transform.position.y);
        else
            transform.position = new Vector2(transform.position.x - moveSpeed * Time.deltaTime, transform.position.y);

    }
}
