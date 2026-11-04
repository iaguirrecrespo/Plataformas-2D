
using UnityEngine;

public class EnemigoPatrulla : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 2f;

    [Header("Limites")]
    [SerializeField] private Transform limiteIzquierdo;
    [SerializeField] private Transform limiteDerecho;

    private Rigidbody2D rb;
    private int direccion = 1;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (limiteIzquierdo == null || limiteDerecho == null)
            return;

        rb.MovePosition(
            rb.position + Vector2.right * direccion * velocidad * Time.fixedDeltaTime
        );

        if (direccion == 1 &&
            rb.position.x >= limiteDerecho.position.x)
        {
            direccion = -1;
        }
        else if (direccion == -1 &&
                 rb.position.x <= limiteIzquierdo.position.x)
        {
            direccion = 1;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController jugador =
                collision.gameObject.GetComponent<PlayerController>();

            if (jugador != null)
            {
                jugador.RecibirDano();
            }
        }
    }
}
