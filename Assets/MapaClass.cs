using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MapaClass : MonoBehaviour
{
    public GameObject flagLevel1, flagLevel2,
    flagLevel3, flagLevel4;
    int current_progress;
    int level_select;
    Animator animator;

    //Canvas con el nombre del nivel
    public TextMeshProUGUI textNivel;

    //Sonidos
    public AudioClip sonidoMover, sonidoEntrar;
    AudioSource audioSource;
    bool entrando;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        entrando = false;

        current_progress = PlayerPrefs.GetInt("current_progress");

        switch (current_progress)
        {
            case 0:
                flagLevel1.SetActive(false);
                flagLevel2.SetActive(false);
                flagLevel3.SetActive(false);
                flagLevel4.SetActive(false);

                level_select = 1;

                transform.position = new Vector2(-5.5f, 1.8f);
            break;
            case 1:
                flagLevel1.SetActive(true);
                flagLevel2.SetActive(false);
                flagLevel3.SetActive(false);
                flagLevel4.SetActive(false);

                level_select = 2;

                transform.position = new Vector2(-2.5f, 1.8f);
            break;

            case 2:
                flagLevel1.SetActive(true);
                flagLevel2.SetActive(true);
                flagLevel3.SetActive(false);
                flagLevel4.SetActive(false);

                level_select = 3;

                transform.position = new Vector2(0.5f, 1.8f);
            break;

            case 3:
                flagLevel1.SetActive(true);
                flagLevel2.SetActive(true);
                flagLevel3.SetActive(true);
                flagLevel4.SetActive(false);

                level_select = 4;

                transform.position = new Vector2(3.5f, 1.8f);
            break;

            case 4:
                flagLevel1.SetActive(true);
                flagLevel2.SetActive(true);
                flagLevel3.SetActive(true);
                flagLevel4.SetActive(true);

                level_select = 4;

                transform.position = new Vector2(3.5f, 1.8f);
            break;
        }

        actualizarNombre();
    }

    // Update is called once per frame
    void Update()
    {
        //Mientras se hace la animacion de entrar ya no se puede mover
        if (entrando)
        {
            return;
        }

        if (level_select == 1)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                //No hacer nada
            }

            if (Input.GetKeyDown(KeyCode.RightArrow)
            && current_progress > 0)
            {
                level_select = 2;

                transform.position = new Vector2(-2.5f, 1.8f);
                audioSource.PlayOneShot(sonidoMover);
                actualizarNombre();
            }

            if (Input.GetKeyDown(KeyCode.Return))
            {
                entrando = true;
                audioSource.PlayOneShot(sonidoEntrar);
                animator.SetTrigger("enter");
            }
        }

        else if (level_select == 2)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                level_select = 1;

                transform.position = new Vector2(-5.5f, 1.8f);
                audioSource.PlayOneShot(sonidoMover);
                actualizarNombre();
            }

            if (Input.GetKeyDown(KeyCode.RightArrow)
            && current_progress > 1)
            {
                level_select = 3;

                transform.position = new Vector2(0.5f, 1.8f);
                audioSource.PlayOneShot(sonidoMover);
                actualizarNombre();
            }

            if (Input.GetKeyDown(KeyCode.Return))
            {
                entrando = true;
                audioSource.PlayOneShot(sonidoEntrar);
                animator.SetTrigger("enter");
            }
        }

        else if (level_select == 3)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                level_select = 2;

                transform.position = new Vector2(-2.5f, 1.8f);
                audioSource.PlayOneShot(sonidoMover);
                actualizarNombre();
            }

            if (Input.GetKeyDown(KeyCode.RightArrow)
            && current_progress > 2)
            {
                level_select = 4;

                transform.position = new Vector2(3.5f, 1.8f);
                audioSource.PlayOneShot(sonidoMover);
                actualizarNombre();
            }

            if (Input.GetKeyDown(KeyCode.Return))
            {
                entrando = true;
                audioSource.PlayOneShot(sonidoEntrar);
                animator.SetTrigger("enter");
            }
        }

        else if (level_select == 4)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                level_select = 3;

                transform.position = new Vector2(0.5f, 1.8f);
                audioSource.PlayOneShot(sonidoMover);
                actualizarNombre();
            }

            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                //No hacer nada
            }

            if (Input.GetKeyDown(KeyCode.Return))
            {
                entrando = true;
                audioSource.PlayOneShot(sonidoEntrar);
                animator.SetTrigger("enter");
            }
        }
    }

    void actualizarNombre()
    {
        switch(level_select)
        {
            case 1:
                textNivel.SetText("Nivel 1 - Pradera");
            break;
            case 2:
                textNivel.SetText("Nivel 2 - Caramelo");
            break;
            case 3:
                textNivel.SetText("Nivel 3 - Desierto");
            break;
            case 4:
                textNivel.SetText("Nivel 4 - Nieve");
            break;
        }
    }

    public void enterLevel()
    {
        switch(level_select)
        {
            case 1:
                PlayerPrefs.SetInt("level_select", 1);
                SceneManager.LoadScene(2);
            break;
            case 2:
                PlayerPrefs.SetInt("level_select", 2);
                SceneManager.LoadScene(3);
            break;
            case 3:
                PlayerPrefs.SetInt("level_select", 3);
                SceneManager.LoadScene(4);
            break;
            case 4:
                PlayerPrefs.SetInt("level_select", 4);
                SceneManager.LoadScene(5);
            break;
        }
    }
}
