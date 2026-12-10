using UnityEngine;

public class PlataformaMovil : MonoBehaviour
{
    [Header("Recorrido")]
    [Tooltip("Ejemplo: (6, 0, 0) para horizontal o (0, 4, 0) para vertical")]
    [SerializeField] private Vector3 desplazamiento = new Vector3(6f, 0f, 0f);
    [SerializeField] private float velocidad = 3f;
    [SerializeField] private float pausaEnExtremos = 0.5f;

    private Vector3 puntoA;
    private Vector3 puntoB;
    private Vector3 destinoActual;
    private float temporizadorPausa;

    void Start()
    {
        puntoA = transform.position;
        puntoB = puntoA + desplazamiento;
        destinoActual = puntoB;
    }

    void FixedUpdate()
    {
        if (temporizadorPausa > 0f)
        {
            temporizadorPausa -= Time.fixedDeltaTime;
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, destinoActual, velocidad * Time.fixedDeltaTime);

        if (Vector3.Distance(transform.position, destinoActual) < 0.02f)
        {
            destinoActual = (destinoActual == puntoB) ? puntoA : puntoB;
            temporizadorPausa = pausaEnExtremos;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Solo acoplar al jugador si aterrizó encima de la plataforma
        if (collision.gameObject.CompareTag("Player") && collision.transform.position.y > transform.position.y)
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }

    // Dibuja una línea amarilla en la vista Scene para ver el recorrido exacto
    private void OnDrawGizmosSelected()
    {
        Vector3 inicio = Application.isPlaying ? puntoA : transform.position;
        Vector3 fin = inicio + desplazamiento;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(inicio, fin);
        Gizmos.DrawWireCube(fin, new Vector3(4f, 0.5f, 3f));
    }
}