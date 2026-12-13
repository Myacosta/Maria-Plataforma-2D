
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float velocidade = 5f;
    public float velocidadeCorrida = 9f;
    public float forcaPulo = 8f;
    public float velocidadeEscada = 4f;

    public AudioClip somPulo;

    private Rigidbody2D rb;
    private Animator anim;
    private Vector3 posInicial;
    private Vector3 escalaOriginal;
    private bool isGrounded = false;
    private bool naEscada = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        posInicial = transform.position;
        escalaOriginal = transform.localScale;
    }

    void Update()
    {
        if (transform.position.y < -10f)
        {
            transform.position = posInicial;
            rb.linearVelocity = Vector2.zero;
            naEscada = false;
            rb.gravityScale = 1f;

            if (anim != null)
                anim.SetBool("Andando", false);

            return;
        }

        float moverX = Input.GetAxis("Horizontal");
        float moverY = Input.GetAxis("Vertical");
        float vel = velocidade;

        if (anim != null)
        {
            anim.SetBool("Andando", Mathf.Abs(moverX) > 0.1f);
        }

        if (Input.GetKey(KeyCode.LeftShift))
            vel = velocidadeCorrida;

        if (moverX > 0.1f)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(escalaOriginal.x),
                escalaOriginal.y,
                escalaOriginal.z);
        }
        else if (moverX < -0.1f)
        {
            transform.localScale = new Vector3(
                -Mathf.Abs(escalaOriginal.x),
                escalaOriginal.y,
                escalaOriginal.z);
        }

        if (naEscada)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(
                moverX * vel,
                moverY * velocidadeEscada);
        }
        else
        {
            rb.gravityScale = 1f;

            rb.linearVelocity = new Vector2(
                moverX * vel,
                rb.linearVelocity.y);

            if (Input.GetKeyDown(KeyCode.Space)
                && isGrounded)
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    forcaPulo);

                if (somPulo != null && Camera.main != null)
                {
                    AudioSource.PlayClipAtPoint(
                        somPulo,
                        Camera.main.transform.position,
                        0.7f);
                }

                isGrounded = false;
            }
        }
    }

    void FixedUpdate()
    {
        isGrounded = false;

        ContactPoint2D[] contatos =
            new ContactPoint2D[32];

        int quantidade = rb.GetContacts(contatos);

        for (int i = 0; i < quantidade; i++)
        {
            if (contatos[i].normal.y > 0.5f)
            {
                isGrounded = true;
                break;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.gameObject.name.Contains("Escada"))
        {
            naEscada = true;
        }
    }

    void OnTriggerExit2D(Collider2D outro)
    {
        if (outro.gameObject.name.Contains("Escada"))
        {
            naEscada = false;
        }
    }
}
