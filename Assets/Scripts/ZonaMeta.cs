
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ZonaMeta : MonoBehaviour
{
    [Header("Cambio de nivel")]
    [SerializeField] private string escenaFinal = "Nivel2";

    [Header("Componentes")]
    [SerializeField] private PuertaControl puertaControl;

    [Header("Interfaz")]
    [SerializeField] private TextMeshProUGUI textoAviso;

    private bool cambiandoEscena = false;

    private void Awake()
    {
        if (puertaControl == null)
        {
            puertaControl = GetComponent<PuertaControl>();
        }
    }

    private void Start()
    {
        if (textoAviso != null)
            textoAviso.gameObject.SetActive(false);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (cambiandoEscena ||
            !collision.gameObject.CompareTag("Player"))
            return;

        PlayerController jugador =
            collision.gameObject.GetComponent<PlayerController>();

        if (jugador == null)
            return;

        ComprobarLlave(jugador);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            OcultarAviso();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (cambiandoEscena ||
            !collision.CompareTag("Player"))
            return;

        PlayerController jugador =
            collision.GetComponent<PlayerController>();

        if (jugador == null)
            return;

        ComprobarLlave(jugador);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            OcultarAviso();
    }

    private void ComprobarLlave(PlayerController jugador)
    {
        if (!jugador.TieneLlave())
        {
            MostrarAviso("Necesitas la llave");
            return;
        }

        // Esperar hasta que la animación de la puerta termine.
        if (puertaControl == null || !puertaControl.EstaAbierta)
        {
            OcultarAviso();
            return;
        }

        OcultarAviso();

        cambiandoEscena = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaFinal);
    }

    public void ComprobarMonedas(int monedas)
    {
        // Las monedas no son necesarias para completar el nivel.
    }

    private void MostrarAviso(string mensaje)
    {
        if (textoAviso != null)
        {
            textoAviso.text = mensaje;
            textoAviso.gameObject.SetActive(true);
        }
    }

    private void OcultarAviso()
    {
        if (textoAviso != null)
            textoAviso.gameObject.SetActive(false);
    }
}
