using UnityEngine;
using UnityEngine.SceneManagement;

public class ObstaculoGiratorio : MonoBehaviour
{
    [Header("Movimiento del Obstáculo")]
    [SerializeField] private float velocidadGiro = 110f;
    [SerializeField] private string escenaDerrota = "GameOver";

    void Update()
    {
        // Gira en el eje Z (como hélice frente a la cámara 2.5D)
        transform.Rotate(0f, 0f, velocidadGiro * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (AudioManager.Instance != null)
            {
                // Usa aquí el mismo nombre de método de derrota que dejaste en DeathZone3D
                AudioManager.Instance.ReproducirDerrota();
            }

            PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();
            if (respawn != null && respawn.IntentarRespawn())
            {
                return;
            }

            SceneManager.LoadScene(escenaDerrota);
        }
    }
}

