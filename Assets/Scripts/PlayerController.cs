
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidadX = 5f;
    [SerializeField] private float fuerzaSalto = 10f;

    private Rigidbody2D rb;
    private bool tocandosuelo = false;
    private Vector3 posicionInicial;

    [Header("Monedas")]
    public int monedas = 0;
    [SerializeField] private TextMeshProUGUI textoMonedas;

    [Header("Temporizador")]
    [SerializeField] private TextMeshProUGUI textoTiempo;
    private float tiempoRestante = 0f;

    [Header("Vidas")]
    [SerializeField] private int vidasMaximas = 3;
    private int vidasActuales;

    [Header("Interfaz de vidas")]
    [SerializeField] private GameObject[] corazones;

    [Header("Invulnerabilidad")]
    [SerializeField] private float duracionInvulnerabilidad = 1.5f;
    [SerializeField] private float intervaloParpadeo = 0.1f;

    private bool esInvulnerable = false;
    private SpriteRenderer spriteRenderer;

    [Header("Llave")]
    private bool tieneLlave = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        posicionInicial = transform.position;

        vidasActuales = vidasMaximas;
        tiempoRestante = 0f;

        ActualizarMonedas();
        ActualizarVidas();
        ActualizarTextoTiempo();
    }

    private void Update()
    {
        Movimiento();
        Salto();
        ActualizarTemporizador();
    }

    private void Movimiento()
    {
        float movimiento = Input.GetAxisRaw("Horizontal");

        rb.linearVelocity = new Vector2(
            movimiento * velocidadX,
            rb.linearVelocity.y
        );
    }

    private void Salto()
    {
        if (Input.GetKeyDown(KeyCode.Space) && tocandosuelo)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                fuerzaSalto
            );

            tocandosuelo = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo") ||
            collision.gameObject.CompareTag("Plataforma"))
        {
            tocandosuelo = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo") ||
            collision.gameObject.CompareTag("Plataforma"))
        {
            tocandosuelo = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo") ||
            collision.gameObject.CompareTag("Plataforma"))
        {
            tocandosuelo = false;
        }
    }

    public void SumarMoneda()
    {
        monedas++;
        ActualizarMonedas();

        ZonaMeta zonaMeta = FindFirstObjectByType<ZonaMeta>();

        if (zonaMeta != null)
            zonaMeta.ComprobarMonedas(monedas);
    }

    private void ActualizarMonedas()
    {
        if (textoMonedas != null)
            textoMonedas.text = "Monedas: " + monedas;
    }

    private void ActualizarTemporizador()
    {
        tiempoRestante += Time.deltaTime;
        ActualizarTextoTiempo();
    }

    private void ActualizarTextoTiempo()
    {
        if (textoTiempo != null)
        {
            int minutos = Mathf.FloorToInt(tiempoRestante / 60);
            int segundos = Mathf.FloorToInt(tiempoRestante % 60);

            textoTiempo.text = minutos.ToString("00") + ":" +
                               segundos.ToString("00");
        }
    }

    public void RecibirDano()
    {
        if (esInvulnerable)
            return;

        vidasActuales--;
        ActualizarVidas();

        if (vidasActuales <= 0)
        {
            GameOver();
            return;
        }

        transform.position = posicionInicial;

        StartCoroutine(Invulnerabilidad());
    }

    private void ActualizarVidas()
    {
        for (int i = 0; i < corazones.Length; i++)
        {
            if (corazones[i] != null)
                corazones[i].SetActive(i < vidasActuales);
        }
    }

    private IEnumerator Invulnerabilidad()
    {
        esInvulnerable = true;

        float tiempoTranscurrido = 0f;

        while (tiempoTranscurrido < duracionInvulnerabilidad)
        {
            if (spriteRenderer != null)
                spriteRenderer.enabled = !spriteRenderer.enabled;

            yield return new WaitForSeconds(intervaloParpadeo);

            tiempoTranscurrido += intervaloParpadeo;
        }

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        esInvulnerable = false;
    }

    public void RecogerLlave()
    {
        tieneLlave = true;
        Debug.Log("¡Has conseguido la llave!");
    }

    public bool TieneLlave()
    {
        return tieneLlave;
    }

    private void GameOver()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameOver");
    }
}
eeeqe