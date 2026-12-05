using UnityEngine;

public class player : MonoBehaviour
{
    public float speed = 5F; //скорость персонажа
    public float jumpForce = 8f;
    private Rigidbody2D rb;//подключение физики
    private float horiz; //переменная для семейства клавиш
    public Transform groundCheck;
    private float groundCheckRadius = 0.1f;
    public LayerMask groundMask;
    public bool isGround;
    private Animator anim;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    
    void Update()
    {
        horiz = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(horiz*speed,rb.linearVelocity.y);
        Flip();
        if (Input.GetKeyDown(KeyCode.Space)&& isGround)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        isGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundMask);
        anim.SetFloat("speed",Mathf.Abs(horiz));
        anim.SetBool("ground", isGround);
    }
    private void Flip()
    {
        if(horiz > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x),transform.localScale.y,transform.localScale.z);
        }
        if (horiz < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position,groundCheckRadius);
    }
}
