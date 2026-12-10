using UnityEngine;

public class Moneda3D : MonoBehaviour
{
    [Header("Configuración de Moneda")]
    [SerializeField] private int valor = 1;

    [Header("Animación 3D")]
    [SerializeField] private float velocidadRotacion = 120f;
    [SerializeField] private float amplitudFlotacion = 0.15f;
    [SerializeField] private float velocidadFlotacion = 3f;

    [Header("Efectos Visuales")]
    [SerializeField] private GameObject prefabParticulasMoneda;

    private Vector3 posicionInicial;
    private bool recolectada = false;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        // Girar la moneda continuamente
        transform.Rotate(0f, velocidadRotacion * Time.deltaTime, 0f, Space.World);

        // Movimiento suave de flotación vertical
        float nuevaY = posicionInicial.y + Mathf.Sin(Time.time * velocidadFlotacion) * amplitudFlotacion;
        transform.position = new Vector3(posicionInicial.x, nuevaY, posicionInicial.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (recolectada) return;

        if (other.CompareTag("Player"))
        {
            recolectada = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SumarMoneda(valor);
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ReproducirMoneda();
            }

            if (prefabParticulasMoneda != null)
            {
                Instantiate(prefabParticulasMoneda, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}
