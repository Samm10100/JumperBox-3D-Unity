using UnityEngine;
using TMPro;

public class PuertaEscenario : MonoBehaviour
{
    [Header("Requisitos para Desbloquear")]
    [SerializeField] private int monedasNecesarias = 5;

    [Header("Transferencia al Escenario 2")]
    [SerializeField] private Transform destinoEscenario2;

    [Header("Visual y UI")]
    [SerializeField] private Material materialAbierta;
    [SerializeField] private TMP_Text textoAviso;

    private BoxCollider colisionador;
    private MeshRenderer renderPuerta;
    private bool desbloqueada = false;
    private float temporizadorAviso = 0f;

    void Start()
    {
        colisionador = GetComponent<BoxCollider>();
        renderPuerta = GetComponent<MeshRenderer>();

        // Arranca bloqueando físicamente el paso
        colisionador.isTrigger = false;
    }

    void Update()
    {
        // Oculta el aviso después de unos segundos
        if (temporizadorAviso > 0f)
        {
            temporizadorAviso -= Time.deltaTime;
            if (temporizadorAviso <= 0f && textoAviso != null)
            {
                textoAviso.text = "";
            }
        }

        // Revisa si el jugador ya recolectó las monedas del Escenario 1
        if (!desbloqueada && GameManager.Instance != null)
        {
            if (GameManager.Instance.ObtenerMonedasRecolectadas() >= monedasNecesarias)
            {
                DesbloquearPuerta();
            }
        }
    }

    private void DesbloquearPuerta()
    {
        desbloqueada = true;
        colisionador.isTrigger = true; // Deja de ser muro sólido y pasa a ser portal trigger

        if (renderPuerta != null && materialAbierta != null)
        {
            renderPuerta.material = materialAbierta;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReproducirMoneda();
        }

        MostrarAviso("¡Escenario 2 desbloqueado! Cruza la puerta verde.");
    }

    // Cuando choca con la puerta mientras sigue bloqueada
    private void OnCollisionEnter(Collision collision)
    {
        if (!desbloqueada && collision.gameObject.CompareTag("Player"))
        {
            int actuales = GameManager.Instance != null ? GameManager.Instance.ObtenerMonedasRecolectadas() : 0;
            int faltantes = Mathf.Max(0, monedasNecesarias - actuales);
            MostrarAviso("Puerta bloqueada: te faltan " + faltantes + " monedas.");
        }
    }

    // Cuando entra a la puerta ya desbloqueada
    private void OnTriggerEnter(Collider other)
    {
        if (desbloqueada && other.CompareTag("Player") && destinoEscenario2 != null)
        {
            other.transform.SetParent(null);

            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            // Teletransporta al Escenario 2 manteniendo cámara y control
            other.transform.position = destinoEscenario2.position;

            // Guarda el inicio del Escenario 2 como nuevo checkpoint automático
            PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();
            if (respawn != null)
            {
                respawn.GuardarCheckpoint(destinoEscenario2.position);
            }

            MostrarAviso("¡Bienvenido al Escenario 2!");
        }
    }

    private void MostrarAviso(string mensaje)
    {
        if (textoAviso != null)
        {
            textoAviso.text = mensaje;
            temporizadorAviso = 3.5f;
        }
    }
}
