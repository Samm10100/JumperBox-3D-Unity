using UnityEngine;
using TMPro;

public class Temporizador : MonoBehaviour
{
    [Header("Referencia UI")]
    [SerializeField] private TMP_Text textoTemporizador;

    private float tiempoTranscurrido = 0f;
    private bool estaCorriendo = true;

    void Update()
    {
        if (!estaCorriendo) return;

        // Time.deltaTime se detiene automáticamente si abres el menú de pausa (timeScale = 0)
        tiempoTranscurrido += Time.deltaTime;
        ActualizarTexto();
    }

    private void ActualizarTexto()
    {
        if (textoTemporizador == null) return;

        int minutos = Mathf.FloorToInt(tiempoTranscurrido / 60f);
        int segundos = Mathf.FloorToInt(tiempoTranscurrido % 60f);
        textoTemporizador.text = string.Format("Tiempo: {0:00}:{1:00}", minutos, segundos);
    }

    public void DetenerTemporizador()
    {
        estaCorriendo = false;
    }

    public string ObtenerTiempoTexto()
    {
        int minutos = Mathf.FloorToInt(tiempoTranscurrido / 60f);
        int segundos = Mathf.FloorToInt(tiempoTranscurrido % 60f);
        return string.Format("{0:00}:{1:00}", minutos, segundos);
    }
}
