using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleClass : MonoBehaviour
{
    public void botonNewGame()
    {
        //Juego nuevo: se resetean los archivos persistentes
        PlayerPrefs.SetInt("current_progress", 0);
        PlayerPrefs.SetInt("vidas", 5);
        PlayerPrefs.SetInt("corazones", 3);
        PlayerPrefs.SetInt("manzanas", 0);
        SceneManager.LoadScene(1);
    }

    public void botonContinue()
    {
        if (PlayerPrefs.HasKey("current_progress"))
        {
            SceneManager.LoadScene(1);
        }
        else
        {
            //Si no hay partida salvada empieza como juego nuevo
            botonNewGame();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
