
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
    private Vector3 posicionInicial;

    [Header("Doble salto")]
    [SerializeField] private int saltosMaximos = 2;
    [SerializeField] private float esperaEntreSaltos = 2f;
    [SerializeField] private TextMeshProUGUI textoCooldownDobleSalto;

    private int saltosDisponibles;
    private float tiempoFinCooldown;
    private bool cooldownActivo;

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

        saltosDisponibles = saltosMaximos;
        cooldownActivo = false;
        tiempoFinCooldown = 0f;

        ActualizarMonedas();
        ActualizarVidas();
        ActualizarTextoTiempo();
        ActualizarTextoCooldown();
    }

    private void Update()
    {
        Movimiento();
        Salto();
        ActualizarTemporizador();
        ActualizarTextoCooldown();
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
        if (!Input.GetKeyDown(KeyCode.Space))
            return;

        if (saltosDisponibles <= 0)
            return;

        // Segundo salto: comprobar cooldown.
        if (saltosDisponibles == 1)
        {
            if (cooldownActivo)
                return;

            cooldownActivo = true;
            tiempoFinCooldown = Time.time + esperaEntreSaltos;

            // Sonido del doble salto.
            if (AudioManager.Instance != null)
                AudioManager.Instance.ReproducirDobleSalto();
        }

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            fuerzaSalto
        );

        saltosDisponibles--;
    }

    private void ActualizarTextoCooldown()
    {
        if (textoCooldownDobleSalto == null)
            return;

        if (cooldownActivo && Time.time >= tiempoFinCooldown)
        {
            cooldownActivo = false;
        }

        if (cooldownActivo)
        {
            float restante = Mathf.Max(
                0f,
                tiempoFinCooldown - Time.time
            );

            textoCooldownDobleSalto.text =
                "Doble salto en: " + restante.ToString("F1") + " s";
        }
        else if (saltosDisponibles == saltosMaximos)
        {
            textoCooldownDobleSalto.text = "Doble salto disponible";
        }
        else if (saltosDisponibles == 1)
        {
            textoCooldownDobleSalto.text = "Doble salto disponible";
        }
        else
        {
            textoCooldownDobleSalto.text =
                "Aterriza para recuperar el doble salto";
        }
    }

    private void ComprobarAterrizaje(Collision2D collision)
    {
        if (rb.linearVelocity.y > 0.1f)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contacto = collision.GetContact(i);

            if (contacto.normal.y > 0.5f)
            {
                saltosDisponibles = saltosMaximos;
                break;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ComprobarAterrizaje(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        ComprobarAterrizaje(collision);
    }

    public void SumarMoneda()
    {
        monedas++;
        ActualizarMonedas();

        // Sonido al recoger moneda.
        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirMoneda();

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
            // Sonido de muerte.
            if (AudioManager.Instance != null)
                AudioManager.Instance.ReproducirMuerte();

            GameOver();
            return;
        }

        // Sonido al recibir daño.
        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirDano();

        transform.position = posicionInicial;

        saltosDisponibles = saltosMaximos;
        cooldownActivo = false;
        tiempoFinCooldown = 0f;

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

        // Sonido al recoger la llave.
        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirLlave();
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
