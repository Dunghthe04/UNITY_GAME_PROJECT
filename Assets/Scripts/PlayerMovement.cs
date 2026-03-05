using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumpPower;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    private Rigidbody2D body;
    private Animator animator;
    private BoxCollider2D BoxCollider;
    private float wallJumpCoooldown;
    private float horizontalInput;
    private void Awake()
    {
        body= GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        BoxCollider= GetComponent<BoxCollider2D>();
    }
    private void Update()
    {
         horizontalInput = Input.GetAxis("Horizontal");
        
        if(horizontalInput > 0.01f)
        {
            transform.localScale = Vector3.one;
        }
        else if (horizontalInput < -0.01f)
        {
            transform.localScale= new Vector3(-1, 1, 1);
        }
       
        //set animator
        animator.SetBool("run", horizontalInput != 0);
        animator.SetBool("grounded", isGrounded());
        if (wallJumpCoooldown > 0.2f)
        {
            
            body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);
            if(onwall() && !isGrounded())
            {
                body.gravityScale = 0;
                body.velocity = Vector2.zero;
            }
            else
            {
                body.gravityScale = 7;
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }
        }
        else
        {
            wallJumpCoooldown += Time.deltaTime;
        }
    }
    private void Jump()
    {
        if(isGrounded())
        {
            body.velocity = new Vector2(body.velocity.x, jumpPower);
            animator.SetTrigger("jump");
        }else if (onwall() && !isGrounded())
        {
            if (horizontalInput == 0)
            {
            body.velocity = new Vector2(-Mathf.Sign(transform.localScale.x)*10, 0);
                transform.localScale = new Vector3(-Mathf.Sign(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
            {
                body.velocity = new Vector2(-Mathf.Sign(transform.localScale.x) * 3, 6);

            }
            wallJumpCoooldown = 0;
        }
     
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
    
    }
    private bool isGrounded()
    {
         RaycastHit2D hit = Physics2D.BoxCast(
            BoxCollider.bounds.center,
            BoxCollider.bounds.size,
            0f,           
            Vector2.down,
            0.1f
            , groundLayer);
        return hit.collider!=null;
    }
    private bool onwall()
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            BoxCollider.bounds.center,
            BoxCollider.bounds.size,
            0f,           
            new Vector2(transform.localScale.x,0),
            0.1f
            , wallLayer);
        return hit.collider != null;
    }

}
