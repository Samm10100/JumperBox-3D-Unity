using UnityEngine;
using TMPro;

public class PlayerRespawn : MonoBehaviour
{
    [Header("Vidas y Respawn")]
    [SerializeField] private int vidas = 3;
    [SerializeField] private TMP_Text textoVidas;

    private Vector3 puntoRespawn;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        puntoRespawn = transform.position; // El punto inicial del nivel es el primer respawn
        ActualizarUI();
    }

    public void GuardarCheckpoint(Vector3 nuevaPosicion)
    {
        puntoRespawn = nuevaPosicion;
    }

    // Devuelve true si pudo reaparecer, o false si ya no le quedan vidas
    public bool IntentarRespawn()
    {
        vidas--;
        ActualizarUI();

        if (vidas > 0)
        {
            transform.SetParent(null); // Desacoplar por si murió desde una plataforma móvil
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.position = puntoRespawn + Vector3.up * 0.5f;
            return true;
        }

        return false;
    }

    private void ActualizarUI()
    {
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + vidas;
        }
    }
}