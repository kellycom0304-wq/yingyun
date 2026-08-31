using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Playermove : MonoBehaviour
{
    [Header("移动速度")]
    public float moveSpeed = 5f;
    [Header("跳跃力度")]
    public float jumpForce = 10f;
    [Header("最大跳跃次数，2=二段跳")]
    public int maxJumpCount = 2;

    private Rigidbody2D rb;
    public bool isGrounded;
    private bool facingRight = true;
    private int currentJumpCount;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(horizontal * moveSpeed, rb.velocity.y);

        //人物翻转
        if (horizontal > 0 && !facingRight)
            Flip();
        else if (horizontal < 0 && facingRight)
            Flip();

        //按下空格，还有剩余跳跃次数就跳
        if (Input.GetKeyDown(KeyCode.Space) && currentJumpCount < maxJumpCount)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            currentJumpCount++;
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        if (rb.velocity.y <= 0)
        {
            foreach (ContactPoint2D contact in other.contacts)
            {
                if (contact.normal.y > 0.75f)
                {
                    isGrounded = true;
                    //落地重置跳跃次数
                    currentJumpCount = 0;
                    break;
                }
            }
        }
    }
}
