using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathZone3D : MonoBehaviour
{
    [SerializeField] private string escenaDerrota = "GameOver";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (AudioManager.Instance != null)
            {
                // Si tu método en AudioManager se llama distinto, cámbialo aquí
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