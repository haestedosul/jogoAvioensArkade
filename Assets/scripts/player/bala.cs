using UnityEngine;

public class bala : MonoBehaviour
{
    public GameObject Bomba;
    public float velocidade;
    public int donoDaBala;
    public int qualArma;

    void Update()
    {
        if (qualArma == 1)
        {
            Metralhadora();
        }
        if (qualArma == 2)
        {
            Missel();
        }
        if (qualArma == 3)
        {
            Primary();
        }
        if (qualArma == 4)
        {
            Secondary();
        }
        if (qualArma == 5)
        {
            L1();
        }
        if (qualArma == 6)
        {
            R1();
        }
        if (qualArma == 7)
        {
            L2();
        }
        if (qualArma == 8)
        {
            R2();
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Final"))
        {
            Destroy(gameObject);
        }
        if (qualArma == 2 && other.CompareTag("obstaculo") || other.CompareTag("Final"))
        {
            Instantiate(Bomba, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }

    public void Metralhadora()
    {
        velocidade = 6f;
        donoDaBala = 1;
        transform.Translate(Vector2.up * velocidade * Time.deltaTime);
    }

    public void Missel()
    {
        velocidade = 4f;
        donoDaBala = 4;
        transform.Translate(Vector2.up * velocidade * Time.deltaTime);
    }

    public void Primary()
    {
        velocidade = 6f;
        donoDaBala = 1;
        transform.Translate(Vector2.up * velocidade * Time.deltaTime);
    }

    public void Secondary()
    {
        velocidade = 6f;
        donoDaBala = 1;
        transform.Translate(Vector2.up * velocidade * Time.deltaTime);
    }

    public void L1()
    {
        velocidade = 6f;
        donoDaBala = 1;
        transform.Translate(Vector2.up * velocidade * Time.deltaTime);
    }

    public void R1()
    {
        velocidade = 6f;
        donoDaBala = 1;
        transform.Translate(Vector2.up * velocidade * Time.deltaTime);
    }

    public void L2()
    {
        velocidade = 6f;
        donoDaBala = 1;
        transform.Translate(Vector2.up * velocidade * Time.deltaTime);
    }

    public void R2()
    {
        velocidade = 6f;
        donoDaBala = 1;
        transform.Translate(Vector2.up * velocidade * Time.deltaTime);
    }
}