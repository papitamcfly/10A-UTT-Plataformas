using UnityEngine;

public class BirdClass : MonoBehaviour
{
    Rigidbody2D rigidbody;
    int par_impar;
    float time_move;

    //Velocidad y cada cuantos segundos cambia de direccion
    public float velocidad = 3;
    public float tiempo = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();

        par_impar = 1;
        time_move = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time > time_move)
        {
            if (par_impar % 2 == 0)
            {
                rigidbody.linearVelocity = new Vector2(0, velocidad);
            }
            else
            {
                rigidbody.linearVelocity = new Vector2(0, -velocidad);
            }

            par_impar++;
            time_move = time_move + tiempo;
        }
    }
    public void gotoEnd()
    {
        Destroy(gameObject);
    }
}
