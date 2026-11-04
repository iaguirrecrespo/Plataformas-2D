
using UnityEngine;

public class CajaEmpujable : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float masaCaja = 3f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.mass = masaCaja;
    }
}
