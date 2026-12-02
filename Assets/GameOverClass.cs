using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverClass : MonoBehaviour
{
    public void botonContinue()
    {
        SceneManager.LoadScene(1);
    }

    public void botonTitulo()
    {
        SceneManager.LoadScene(0);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Se recuperan las vidas para poder seguir jugando
        //(el avance de niveles no se pierde)
        PlayerPrefs.SetInt("vidas", 5);
        PlayerPrefs.SetInt("corazones", 3);
        PlayerPrefs.SetInt("manzanas", 0);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
