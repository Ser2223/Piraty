using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine;


public class Player : MonoBehaviour
{
    public float speed = 5f;//скорость персонажа
    public float jumpForce = 8f; //сила прыжка
    private Rigidbody2D rb;//подключение физики
    private float horiz;//переменная для семейства клавиш
    public Transform GroundCheck;
    public float GroundCheckRadius = 0.1f;
    public LayerMask groundMask;
    public bool isGround;
    private Animator anim;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();//получение физики
        anim = GetComponent<Animator>();//получение анимации

    }

    void Update()
    {
        horiz = Input.GetAxis("Horizontal");//добавили кнопки вправо и влево
        rb.linearVelocity = new Vector2(horiz * speed, rb.linearVelocity.y);
        Flip();
        isGround = Physics2D.OverlapCircle(GroundCheck.position, GroundCheckRadius, groundMask);
        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        anim.SetFloat("speed", Mathf.Abs(horiz));
        anim.SetBool("isground", isGround);
    }
    private void Flip()
    {
        if (horiz > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        } else if (horiz < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }

    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GroundCheck.position, GroundCheckRadius);
    } 
}
            

        

                                     









   

        

    

















