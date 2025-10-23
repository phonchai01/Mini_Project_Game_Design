using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move4 : MonoBehaviour
{
    float dirX, moveSpeed = 3f;
    bool moveRight = true;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // แก้ไขเงื่อนไขการเปรียบเทียบที่ถูกต้อง
        if (transform.position.x > 76f)
            moveRight = false;
        if (transform.position.x < 73f)
            moveRight = true;

        // เลื่อนวัตถุไปทางขวาหรือซ้าย
        if (moveRight)
            transform.position = new Vector2(transform.position.x + moveSpeed * Time.deltaTime, transform.position.y);
        else
            transform.position = new Vector2(transform.position.x - moveSpeed * Time.deltaTime, transform.position.y);

    }
}
