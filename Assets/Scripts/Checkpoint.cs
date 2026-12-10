using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private Renderer rendererBandera;
    [SerializeField] private Material materialActivo;

    private bool activado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (activado || !other.CompareTag("Player")) return;

        PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();
        if (respawn != null)
        {
            activado = true;
            respawn.GuardarCheckpoint(transform.position);

            if (rendererBandera != null && materialActivo != null)
            {
                rendererBandera.material = materialActivo;
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ReproducirMoneda();
            }
        }
    }
}