using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("HUD en Pantalla")]
    [SerializeField] private TMP_Text textoMonedas;

    [Header("Sistema de Victoria")]
    [SerializeField] private GameObject panelVictoria;
    [SerializeField] private TMP_Text textoMensajeVictoria;
    [SerializeField] private Temporizador temporizador;

    private int monedasRecolectadas = 0;
    private int totalMonedas = 0;
    private bool juegoTerminado = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Time.timeScale = 1f;

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(false);
        }

        // Detecta automáticamente todas las monedas 3D que existan en el escenario
        Moneda3D[] monedasEnEscena = FindObjectsByType<Moneda3D>(FindObjectsSortMode.None);
        totalMonedas = monedasEnEscena.Length;

        ActualizarTextoMonedas();
    }

    public void SumarMoneda(int cantidad)
    {
        if (juegoTerminado) return;

        monedasRecolectadas += cantidad;
        ActualizarTextoMonedas();

        if (totalMonedas > 0 && monedasRecolectadas >= totalMonedas)
        {
            ActivarVictoria();
        }
    }

    private void ActualizarTextoMonedas()
    {
        if (textoMonedas != null)
        {
            textoMonedas.text = "Monedas: " + monedasRecolectadas + " / " + totalMonedas;
        }
    }

    private void ActivarVictoria()
    {
        juegoTerminado = true;

        if (temporizador != null)
        {
            temporizador.DetenerTemporizador();
        }

        if (textoMensajeVictoria != null)
        {
            textoMensajeVictoria.text = "¡Ganaste! Monedas recolectadas: " + monedasRecolectadas;
        }

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    // Útil para el siguiente paso (desbloquear el paso al Escenario 2)
    public int ObtenerMonedasRecolectadas()
    {
        return monedasRecolectadas;
    }
}