using UnityEngine;

public class CameraFollow25D : MonoBehaviour
{
    [Header("Configuración de Cámara 2.5D")]
    [SerializeField] private Transform objetivo;
    [SerializeField] private Vector3 desfase = new Vector3(2f, 3.5f, -11f);
    [SerializeField] private float suavizado = 5f;

    void LateUpdate()
    {
        if (objetivo == null) return;

        Vector3 posicionDeseada = objetivo.position + desfase;
        transform.position = Vector3.Lerp(transform.position, posicionDeseada, suavizado * Time.deltaTime);
    }
}
