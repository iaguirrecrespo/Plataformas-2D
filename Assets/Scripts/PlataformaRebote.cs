
using UnityEngine;

public class PlataformaRebote : MonoBehaviour
{
    [Header("Configuración del rebote")]
    [SerializeField] private float fuerzaRebote = 15f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    fuerzaRebote
                );

                // Sonido al rebotar.
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.ReproducirRebote();
                }
            }
        }
    }
}
