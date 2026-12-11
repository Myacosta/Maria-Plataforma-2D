using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GerenciadorMoedas : MonoBehaviour
{
    public Text textoMoedas;
    public int moedas = 0;
    public GameObject painelVitoria;

    private AudioSource somMoeda;

    void Start()
    {
        somMoeda = GetComponent<AudioSource>();
    }

    public void AdicionarMoeda()
    {
        moedas = moedas + 1;
        textoMoedas.text = "Moedas: " + moedas;

        if (somMoeda != null)
        {
            somMoeda.Play();
        }

        if (moedas >= 5)
        {
            painelVitoria.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void ReiniciarJogo()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ProximaFase()
    {
        Time.timeScale = 1f;

        if (SceneManager.GetActiveScene().name == "SampleScene")
        {
            SceneManager.LoadScene("Fase2");
        }
        else if (SceneManager.GetActiveScene().name == "Fase2")
        {
            SceneManager.LoadScene("Fase3");
        }
    }

    public void JogarNovamente()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }
}