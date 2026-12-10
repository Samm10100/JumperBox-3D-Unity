using UnityEngine;

public class PlayerController3D : MonoBehaviour
{
    [Header("Movimiento 2.5D")]
    [SerializeField] private float velocidad = 6f;
    [SerializeField] private float velocidadGiro = 15f;

    [Header("Salto y Doble Salto")]
    [SerializeField] private float fuerzaSalto = 8.2f;
    [SerializeField] private int saltosMaximos = 2; // 1 = normal, 2 = doble salto

    [Header("Detección de Suelo 3D")]
    [SerializeField] private float distanciaSuelo = 0.55f;
    [SerializeField] private Vector3 tamanoCajaSuelo = new Vector3(0.45f, 0.1f, 0.45f);
    [SerializeField] private LayerMask capaSuelo;
    [SerializeField] private bool tocandoElSuelo;

    [Header("Efectos Visuales")]
    [SerializeField] private GameObject prefabParticulasSalto;

    private Rigidbody rb;
    private float inputHorizontal;
    private int saltosRestantes;
    private Quaternion rotacionObjetivo;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rotacionObjetivo = Quaternion.Euler(0f, 0f, 0f);
        saltosRestantes = saltosMaximos;
    }

    void Update()
    {
        // Si el juego está en pausa, ignorar controles y saltos
        if (Time.timeScale == 0f) return;

        // 1. Leer entrada horizontal (-1 izquierda, 0 quieto, 1 derecha)
        inputHorizontal = Input.GetAxisRaw("Horizontal");

        // 2. Girar suavemente la caja en el eje Y para mirar al lado que camina
        if (inputHorizontal > 0)
        {
            rotacionObjetivo = Quaternion.Euler(0f, 0f, 0f);
        }
        else if (inputHorizontal < 0)
        {
            rotacionObjetivo = Quaternion.Euler(0f, 180f, 0f);
        }
        transform.rotation = Quaternion.Lerp(transform.rotation, rotacionObjetivo, Time.deltaTime * velocidadGiro);

        // 3. Detectar suelo con una caja invisible en los pies del jugador
        Vector3 centroDeteccion = transform.position + Vector3.down * distanciaSuelo;
        tocandoElSuelo = Physics.CheckBox(centroDeteccion, tamanoCajaSuelo, Quaternion.identity, capaSuelo);

        if (tocandoElSuelo && rb.linearVelocity.y <= 0.1f)
        {
            saltosRestantes = saltosMaximos;
        }

        // 4. Saltar o ejecutar el doble salto en el aire
        if (Input.GetKeyDown(KeyCode.Space) && saltosRestantes > 0)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, 0f);
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            saltosRestantes--;

            if (prefabParticulasSalto != null)
            {
                Vector3 posicionPies = transform.position + Vector3.down * 0.45f;
                Instantiate(prefabParticulasSalto, posicionPies, Quaternion.Euler(-90f, 0f, 0f));
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ReproducirSalto();
            }
        }
    }

    void FixedUpdate()
    {
        // Movimiento horizontal bloqueando siempre la velocidad en Z a 0
        rb.linearVelocity = new Vector3(inputHorizontal * velocidad, rb.linearVelocity.y, 0f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = tocandoElSuelo ? Color.green : Color.red;
        Vector3 centroDeteccion = transform.position + Vector3.down * distanciaSuelo;
        Gizmos.DrawWireCube(centroDeteccion, tamanoCajaSuelo * 2f);
    }
}
