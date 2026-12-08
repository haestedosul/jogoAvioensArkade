using UnityEngine;

public class barcoComportamento : MonoBehaviour
{
    public float velocidade = 3f;
    public float vida = 2;
    public Animator animator;
    public AudioSource aldio;
    public AudioClip kbom;

    private int ultimoAtirador = 0;

    void Update()
    {
        transform.Translate(Vector2.down * velocidade * Time.deltaTime);

        if (vida <= 0f)
        {
            if (ultimoAtirador == 1)
            {
                ComportamentoAvieeiro.pontosP1 += 1;
            }
                
            if (ultimoAtirador == 2)
            {
                ComportamentoAvieeiro.pontosP2 += 1;
            }
            // animator.Play("NomeDaAnimacao");
            Destroy(gameObject);
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Final"))
        {
            Destroy(gameObject);
        }
        if (other.CompareTag("bala"))
        {
            bala scriptBala = other.GetComponent<bala>();
            ultimoAtirador = scriptBala.donoDaBala;
            vida--;
            aldio.PlayOneShot(kbom);
    
            Destroy(other.gameObject);
        }
    }
}