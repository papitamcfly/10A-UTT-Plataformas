using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerScript : MonoBehaviour
{
    public TextMeshProUGUI textManzanas;
    public TextMeshProUGUI textTimer;
    public TextMeshProUGUI textVidas;
    public GameObject corazon1, corazon2, corazon3;

    //Tiempo del nivel (250 en los niveles, 20 en el bonus)
    public int tiempo_nivel = 250;
    public bool nivel_bonus = false;

    //Sonidos
    public AudioClip sonidoSalto, sonidoDobleSalto, sonidoDanio,
    sonidoFruta, sonidoEnemigo, sonidoMuerte;
    public AudioSource musica;
    public AudioClip musicaMeta;
    AudioSource audioSource;

    float timer;
    int level_timer;
    int num_manzanas;
    int vidas;
    int corazones;
    SpriteRenderer sprite;
    Rigidbody2D rigidbody;
    BoxCollider2D boxCollider;
    public LayerMask layerMask;
    Animator animator;
    bool double_jump;
    bool hit;
    bool control;
    bool water;
    bool muerto;
    bool fin;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        rigidbody = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        double_jump = false;
        hit = false;
        control = true;
        water = false;
        muerto = false;
        fin = false;

        //Archivos persistentes (el segundo numero es el valor si no existe)
        vidas = PlayerPrefs.GetInt("vidas", 5);
        corazones = PlayerPrefs.GetInt("corazones", 3);
        num_manzanas = PlayerPrefs.GetInt("manzanas", 0);

        timer = Time.time;
        level_timer = tiempo_nivel;
        textTimer.SetText("" + level_timer);

        actualizarCanvas();
    }

    // Update is called once per frame
    void Update()
    {
        //Timer
        if (Time.time > timer && !muerto && !fin)
        {
            level_timer--;
            textTimer.SetText("" + level_timer);

            if (level_timer == 0)
            {
                if (nivel_bonus)
                {
                    //En el bonus al acabarse el tiempo regresas al mapa
                    SceneManager.LoadScene(1);
                }
                else
                {
                    //Se acabo el tiempo: pierdes una vida y se reinicia el nivel
                    morir();
                }
            }
            timer++;
        }

        if (control)
        {
            //Control
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                sprite.flipX = true;

                if (Input.GetKey(KeyCode.LeftShift))
                {
                    rigidbody.linearVelocity = new Vector2(-10f, rigidbody.linearVelocity.y);
                    animator.speed = 2;
                }
                else
                {
                    rigidbody.linearVelocity = new Vector2(-5f, rigidbody.linearVelocity.y);
                    animator.speed = 1;
                }
            }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            sprite.flipX = false;

            if (Input.GetKey(KeyCode.LeftShift))
            {
                rigidbody.linearVelocity = new Vector2(10f, rigidbody.linearVelocity.y);
                animator.speed = 2;
            }
            else
            {
                rigidbody.linearVelocity = new Vector2(5f, rigidbody.linearVelocity.y);
                animator.speed = 1;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (water)
            {
                double_jump = true;
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, 4);
                audioSource.PlayOneShot(sonidoSalto);
            }
            else if (isGrounded())
            {
                double_jump = true;
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x , 15f);
                audioSource.PlayOneShot(sonidoSalto);
            }
            else if (double_jump)
            {
                double_jump = false;
                rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x , 15f);
                audioSource.PlayOneShot(sonidoDobleSalto);
            }
        }
        }

        if (!hit && !muerto)
        {
            //Animator
            if (isGrounded() && !Input.GetKey(KeyCode.LeftArrow)
            && !Input.GetKey(KeyCode.RightArrow))
            {
                animator.SetInteger("estado", 0);
            }
            else if (isGrounded() && (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.RightArrow)))
            {
                animator.SetInteger("estado", 1);
            }
            else if (rigidbody.linearVelocity.y > 0)
            {
                if (double_jump)
                   animator.SetInteger("estado", 2);
                else
                    animator.SetInteger("estado", 4);
            }
            else if (rigidbody.linearVelocity.y < 0)
            {
                animator.SetInteger("estado", 3);
            }
        }
    }

    public bool isGrounded()
    {
        return Physics2D.BoxCast(boxCollider.bounds.center,
        boxCollider.bounds.size, 0, Vector2.down,
        0.1f, layerMask);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Meta" && !fin)
        {
            fin = true;
            control = false;
            rigidbody.linearVelocity = new Vector2(0, rigidbody.linearVelocity.y);
            collision.gameObject.GetComponent<Animator>()
            .SetTrigger("metaend");

            //Cambia la musica para indicar que se termino el nivel
            musica.Stop();
            musica.clip = musicaMeta;
            musica.loop = false;
            musica.Play();
        }

        if (collision.gameObject.tag == "Apple")
        {
            num_manzanas++;

            //Cada 5 manzanas se sube una vida y el contador regresa a 0
            if (num_manzanas == 5)
            {
                num_manzanas = 0;
                vidas++;
            }

            guardarDatos();
            actualizarCanvas();
            audioSource.PlayOneShot(sonidoFruta);
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.tag == "Strawberry")
        {
            //Cada fresa recupera un corazon (maximo 3)
            if (corazones < 3)
            {
                corazones++;
            }

            guardarDatos();
            actualizarCanvas();
            audioSource.PlayOneShot(sonidoFruta);
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.tag == "Spikehead")
        {
            collision.gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            collision.gameObject.GetComponent<Rigidbody2D>().freezeRotation = true;
            collision.gameObject.GetComponent<Rigidbody2D>().mass = 100;
            collision.gameObject.GetComponent<Rigidbody2D>().gravityScale = 10;

        }

        if (collision.gameObject.tag == "Trampoline")
        {
            collision.gameObject.GetComponent<Animator>().SetInteger("trampestado", 1);
            rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x , 35f);
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
      if (collision.gameObject.tag == "Fan")
      {
            rigidbody.linearVelocity = new Vector2(0 , 4f);
      }

      if (collision.gameObject.tag == "Water")
      {
            water = true;
            rigidbody.gravityScale = 0.5f;
      }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Trampoline")
        {
            collision.gameObject.GetComponent<Animator>().SetInteger("trampestado", 0);
        }

      if (collision.gameObject.tag == "Water")
      {
            water = false;
            rigidbody.gravityScale = 4;
      }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Rino")
        {
            //Si caes encima del rino lo eliminas
            if (!isGrounded() && transform.position.y > collision.transform.position.y)
            {
                collision.gameObject.GetComponent<BoxCollider2D>().enabled = false;
                collision.gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
                collision.gameObject.GetComponent<Animator>().
                SetTrigger("rinoend");
                rigidbody.linearVelocity =
                new Vector2(rigidbody.linearVelocity.x, 15);
                audioSource.PlayOneShot(sonidoEnemigo);
            }
            else
            {
                morir();
            }
        }

        //El pajaro no se puede eliminar, siempre te quita una vida
        if (collision.gameObject.tag == "Bird")
        {
            if (!isGrounded() && transform.position.y > collision.transform.position.y)
            {
                collision.gameObject.GetComponent<BoxCollider2D>().enabled = false;
                collision.gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
                collision.gameObject.GetComponent<Animator>().
                SetTrigger("birdend");
                rigidbody.linearVelocity =
                new Vector2(rigidbody.linearVelocity.x, 15);
                audioSource.PlayOneShot(sonidoEnemigo);
            }
            else
            {
                morir();
            }
        }

        if (collision.gameObject.tag == "Limite"
        || collision.gameObject.tag == "Spikehead")
        {
            morir();
        }

        //Elementos que quitan corazones
        if (collision.gameObject.tag == "Fire"
        || collision.gameObject.tag == "Saw"
        || collision.gameObject.tag == "Spikes")
        {
            recibirDaño();
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Plataforma")
        {
            transform.SetParent(collision.gameObject.transform);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Plataforma")
        {
            transform.SetParent(null);
        }
    }

    void recibirDaño()
    {
        if (!hit && !muerto)
        {
            corazones--;
            guardarDatos();
            actualizarCanvas();

            if (corazones <= 0)
            {
                morir();
            }
            else
            {
                control = false;
                hit = true;

                audioSource.PlayOneShot(sonidoDanio);
                animator.SetInteger("estado", 5);

                if (sprite.flipX)
                {
                    rigidbody.linearVelocity =
                    new Vector2(10f, 4f);
                }
                else
                {
                    rigidbody.linearVelocity =
                    new Vector2(-10f, 4f);
                }
            }
        }
    }

    void morir()
    {
        if (!muerto && !fin)
        {
            muerto = true;
            control = false;

            audioSource.PlayOneShot(sonidoMuerte);
            rigidbody.linearVelocity = Vector2.zero;
            rigidbody.bodyType = RigidbodyType2D.Static;

            //Al terminar la animacion se llama a gotoDesapperearing
            animator.SetTrigger("delete");
        }
    }

    void guardarDatos()
    {
        PlayerPrefs.SetInt("vidas", vidas);
        PlayerPrefs.SetInt("corazones", corazones);
        PlayerPrefs.SetInt("manzanas", num_manzanas);
    }

    void actualizarCanvas()
    {
        textVidas.SetText("" + vidas);
        textManzanas.SetText("" + num_manzanas);

        corazon1.SetActive(corazones >= 1);
        corazon2.SetActive(corazones >= 2);
        corazon3.SetActive(corazones >= 3);
    }

    public void gotoDesapperearing()
    {
        vidas--;
        corazones = 3;
        guardarDatos();

        if (vidas <= 0)
        {
            //GameOver
            SceneManager.LoadScene(6);
        }
        else
        {
            int level_select = PlayerPrefs.GetInt("level_select");
            switch(level_select)
            {
                case 1:
                    SceneManager.LoadScene(2);
                break;
                case 2:
                    SceneManager.LoadScene(3);
                break;
                case 3:
                    SceneManager.LoadScene(4);
                break;
                case 4:
                    SceneManager.LoadScene(5);
                break;
            }
        }
    }

    public void gotoIdle()
    {
        control = true;
        hit = false;

        animator.SetInteger("estado", 0);
    }
}
