using UnityEngine;

public class SombraGuia : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform jugador;
    [SerializeField] private LayerMask capaSuelo;

    [Header("Ajuste Visual")]
    [SerializeField] private float alturaMaxima = 10f;
    [SerializeField] private float escalaBase = 0.9f;
    [SerializeField] private float escalaMinima = 0.35f;

    private MeshRenderer renderSombra;

    void Start()
    {
        renderSombra = GetComponent<MeshRenderer>();
    }

    void LateUpdate()
    {
        if (jugador == null) return;

        // Lanza un rayo recto hacia abajo desde el centro del jugador
        if (Physics.Raycast(jugador.position, Vector3.down, out RaycastHit impacto, alturaMaxima, capaSuelo))
        {
            renderSombra.enabled = true;
            // Se coloca 0.02 unidades arriba del piso para evitar parpadeo visual (z-fighting)
            transform.position = impacto.point + Vector3.up * 0.02f;

            float factorAltura = Mathf.Clamp01(impacto.distance / alturaMaxima);
            float tamanoActual = Mathf.Lerp(escalaBase, escalaMinima, factorAltura);
            transform.localScale = new Vector3(tamanoActual, 0.01f, tamanoActual);
        }
        else
        {
            // Oculta la sombra si estás sobre el vacío sin suelo debajo
            renderSombra.enabled = false;
        }
    }
}
