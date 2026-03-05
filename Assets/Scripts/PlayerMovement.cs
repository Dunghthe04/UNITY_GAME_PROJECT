using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //Các biến để điều chỉnh tốc độ di chuyển, lực nhảy, và các lớp mặt đất và tường
    //SerializeField cho phép chỉnh sửa các biến này trong Unity Editor mà không cần phải làm chúng public
    [SerializeField] private float speed;
    [SerializeField] private float jumpPower;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    private Rigidbody2D body;
    private Animator animator;
    private BoxCollider2D BoxCollider;
    private float wallJumpCoooldown;
    private float horizontalInput;

    //Awake là một phương thức được gọi khi đối tượng được khởi tạo, nó được sử dụng để lấy các thành phần cần thiết như Rigidbody2D, Animator và BoxCollider2D
    private void Awake()
    {
        body= GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        BoxCollider= GetComponent<BoxCollider2D>();
    }
    //Update là một phương thức được gọi mỗi khung hình, nó xử lý việc nhận input từ người chơi, cập nhật trạng thái của nhân vật, và thực hiện các hành động như di chuyển và nhảy
    private void Update()
    {
        //Nhận input từ người chơi để di chuyển trái phải
        horizontalInput = Input.GetAxis("Horizontal");

        //Đảo ngược hướng của nhân vật dựa trên hướng di chuyển
        if (horizontalInput > 0.01f)
        {
            transform.localScale = Vector3.one;//(1, 1, 1);
        }
        else if (horizontalInput < -0.01f)
        {
            transform.localScale= new Vector3(-1, 1, 1);
        }

        //set animator
        //nếu horizontalInput khác 0, tức là nhân vật đang di chuyển, thì set "run" thành true, ngược lại set thành false
        animator.SetBool("run", horizontalInput != 0);
        //set "grounded" thành true nếu nhân vật đang đứng trên mặt đất, ngược lại set thành false
        animator.SetBool("grounded", isGrounded());

        //Nếu wallJumpCoooldown lớn hơn 0.2f, tức là đã đủ thời gian để thực hiện một cú nhảy tường mới, thì cho phép di chuyển và nhảy
        if (wallJumpCoooldown > 0.2f)
        {
            //Di chuyển nhân vật theo hướng input và tốc độ đã thiết lập
            body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);

            //Nếu nhân vật đang đứng trên tường và không đứng trên mặt đất, thì tắt trọng lực và đặt vận tốc thành 0 để nhân vật có thể dính vào tường
            if (onwall() && !isGrounded())
            {
                //Tắt trong lực để nhân vật có thể dính vào tường
                body.gravityScale = 0;
                //Đặt vận tốc thành 0 để nhân vật không bị rơi xuống khi dính vào tường
                body.velocity = Vector2.zero;
            }
            //nếu đang không đứng trên tường hoặc đang đứng trên mặt đất, thì bật lại trọng lực để nhân vật có thể rơi xuống
            else
            {
                body.gravityScale = 7;
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }
        }
        //Nếu wallJumpCoooldown chưa đủ 0.2f, tức là đang trong thời gian hồi chiêu của cú nhảy tường, thì tăng giá trị của wallJumpCoooldown theo thời gian
        else
        {
            wallJumpCoooldown += Time.deltaTime;
        }
    }
    private void Jump()
    {
        //nếu ở đất
        if(isGrounded())
        {
            //Đặt vận tốc của nhân vật theo phương y thành jumpPower để thực hiện cú nhảy, còn phương x giữ nguyên để không ảnh hưởng đến việc di chuyển ngang
            body.velocity = new Vector2(body.velocity.x, jumpPower);
            //bật trigger "jump" trong Animator để kích hoạt animation nhảy
            animator.SetTrigger("jump");
        }
        //nếu đang đứng trên tường và không đứng trên mặt đất, thì thực hiện cú nhảy tường
        else if (onwall() && !isGrounded())
        {
            //nếu ko ấn phím nào-> thực hiện cú nhảy tường hướng ngược lại 
            if (horizontalInput == 0)
            {
                //Đặt vận tốc của nhân vật theo phương x thành ngược lại với hướng hiện tại (dựa trên localScale.x) và một giá trị cố định (10), còn phương y giữ nguyên để không ảnh hưởng đến việc nhảy 
                body.velocity = new Vector2(-Mathf.Sign(transform.localScale.x)*10, 0);
                //Đảo ngược hướng của nhân vật để hướng về phía tường sau khi nhảy
                transform.localScale = new Vector3(-Mathf.Sign(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            //còn nếu có input hướng trái hoặc phải, thì thực hiện cú nhảy tường theo hướng đó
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

    //isGrounded() sử dụng BoxCast để kiểm tra xem có collider nào thuộc lớp groundLayer nằm ngay dưới nhân vật hay không, nếu có thì trả về true, ngược lại trả về false
    private bool isGrounded()
    {
         RaycastHit2D hit = Physics2D.BoxCast(
            BoxCollider.bounds.center,//vị trí trung tâm của BoxCollider
            BoxCollider.bounds.size,//kích thước của BoxCollider
            0f,           //góc quay của BoxCast, ở đây là 0 vì chúng ta không cần quay
            Vector2.down,//hướng của BoxCast, ở đây là hướng xuống dưới để kiểm tra mặt đất
            0.1f//khoảng cách của BoxCast, ở đây là 0.1f để kiểm tra một khoảng nhỏ ngay dưới nhân vật
            , groundLayer);//lớp mặt đất để kiểm tra, chỉ trả về true nếu có collider thuộc lớp này được phát hiện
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
