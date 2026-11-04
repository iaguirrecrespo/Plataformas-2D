
using System.Collections;
using UnityEngine;

public class PuertaControl : MonoBehaviour
{
    [Header("Componentes")]
    [SerializeField] private Animator animator;
    [SerializeField] private BoxCollider2D colliderPuerta;

    private bool puertaAbriendose = false;
    private bool puertaAbierta = false;

    public bool EstaAbierta
    {
        get { return puertaAbierta; }
    }

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (colliderPuerta == null)
        {
            colliderPuerta = GetComponent<BoxCollider2D>();
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (puertaAbriendose ||
            puertaAbierta ||
            !collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        PlayerController jugador =
            collision.gameObject.GetComponent<PlayerController>();

        if (jugador != null && jugador.TieneLlave())
        {
            AbrirPuerta();
        }
    }

    private void AbrirPuerta()
    {
        puertaAbriendose = true;

        // Sonido al comenzar a abrir la puerta.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReproducirPuerta();
        }

        animator.SetTrigger("Abrir");

        StartCoroutine(EsperarApertura());
    }

    private IEnumerator EsperarApertura()
    {
        yield return null;

        while (!animator.GetCurrentAnimatorStateInfo(0)
            .IsName("AnimacionAbrirPuerta"))
        {
            yield return null;
        }

        while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        colliderPuerta.isTrigger = true;

        puertaAbierta = true;

        Debug.Log("¡Puerta abierta!");
    }
}
