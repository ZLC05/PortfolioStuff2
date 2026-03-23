using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float Speed, jumpPWR, DJumpPWR, BasePWR, dashCooldown, dashCooldownReset, dashDistance;
    public int jumpValue, extraJumps, walljumps, WJValue;
    bool isGrounded, facingRight = true, isWallSliding;
    [SerializeField] LayerMask WhatisGround, whatIsWall;
    [SerializeField] Transform groundCheck, wallCheck;
    Rigidbody2D rb;
    public bool allowedDash, canDash;
    // Start is called before the first frame update
    void Start()
    {
        allowedDash = false;
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && allowedDash && canDash)
        {
            playerDash();
        }
        dashCooldown = dashCooldown -1f * Time.deltaTime;
        if(dashCooldown <= 0)
        {
            canDash = true;
        }
        playerJump();
    }
    // Update is called once per frame
    void FixedUpdate ()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0, WhatisGround);
        isWallSliding = Physics2D.OverlapCircle(wallCheck.position, 0, whatIsWall);
        PlayerMove();
    }
    void Flip()
    {
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);
    }
    void playerDash()
    {
        transform.Translate(2, 0, 0);
        canDash = false;
        dashCooldown = dashCooldownReset; 
    }
    void playerJump()
    {
        if (isGrounded == true)
        {
            extraJumps = jumpValue;
            walljumps = WJValue;
        }
        if(isGrounded == false)
        {
            jumpPWR = DJumpPWR;
        }
        else
        {
            jumpPWR = BasePWR;
        }
        if (Input.GetButtonDown("Jump") && extraJumps > 0)
        {
            if(isWallSliding == true && walljumps != 0)
            {
                walljumps--;
                rb.velocity = Vector2.left * 40;
                rb.velocity = Vector2.up * jumpPWR;
                Flip();
            }
            else if(isWallSliding == false)
            {
                rb.velocity = Vector2.up * jumpPWR;
                extraJumps--;
            }

        }
        else if (Input.GetButtonDown("Jump") && extraJumps == 0 && isGrounded == true)
        {
            rb.velocity = Vector2.up * jumpPWR;
        }
    }
    void PlayerMove()
    {
        var horizontal = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(horizontal * Speed * Time.deltaTime, rb.velocity.y);
        if (horizontal < 0 && facingRight)
        {

            Flip();
        }
        if (horizontal > 0 && !facingRight)
        {
            Flip();
        }
        if(isWallSliding == true)
        {

            rb.drag = 8;
        }
        else
        {
            rb.drag = 0;
        }
    }
}
