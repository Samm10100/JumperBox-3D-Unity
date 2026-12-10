using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPausa : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private GameObject panelPausa;
    [SerializeField] private Slider sliderVolumen;

    [Header("Audio y Escenas")]
    [SerializeField] private AudioMixer mainMixer;
    [SerializeField] private string nombreEscenaMenu = "MainMenu";

    private bool estaPausado = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (panelPausa != null)
        {
            panelPausa.SetActive(false);
        }

        // Recuperar el último volumen guardado
        float volumenGuardado = PlayerPrefs.GetFloat("VolumenMaster", 1f);
        if (sliderVolumen != null)
        {
            sliderVolumen.value = volumenGuardado;
        }
        CambiarVolumen(volumenGuardado);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (estaPausado) Reanudar();
            else Pausar();
        }
    }

    public void Pausar()
    {
        estaPausado = true;
        panelPausa.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Reanudar()
    {
        estaPausado = false;
        panelPausa.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaMenu);
    }

    public void CambiarVolumen(float valor)
    {
        // Convierte la escala lineal del slider (0.0001 a 1) a decibelios (-80 dB a 0 dB)
        float dB = Mathf.Log10(Mathf.Clamp(valor, 0.0001f, 1f)) * 20f;
        mainMixer.SetFloat("VolumenMaster", dB);
        PlayerPrefs.SetFloat("VolumenMaster", valor);
    }
}
