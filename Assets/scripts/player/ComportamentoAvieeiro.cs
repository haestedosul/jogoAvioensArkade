using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ComportamentoAvieeiro : MonoBehaviour
{
    public int numeroPlayer = 1;
    public int vida = 1;
    public static float pontosP1 = 0;
    public static float pontosP2 = 0;
    public AudioSource aldio;
    public AudioClip kbom;
    public float tempoEspera = 3f;
    public GameObject explosaoprefaps;
    public float explosionLifetime = 1.5f;
    public voaPassaro voaPassaro;
    public SpriteRenderer spriteRenderer;
    private bool vivo = true;

    void Start()
    {
        pontosP1 = 0;
        pontosP2 = 0;
        vivo = true;
    }

    void Update()
    {
        if (vida <= 0 && vivo)
        {
            vivo = false;
            StartCoroutine(morte());
        }
    }
    IEnumerator morte()
    {
        explode();
        spriteRenderer.enabled = false;
        yield return new WaitForSeconds(tempoEspera);
        SceneManager.LoadScene("GameOver");
    }

    public void explode()
    {
        if (explosaoprefaps == null) return;

        GameObject explosion = Instantiate(explosaoprefaps, transform.position, Quaternion.identity);
        Destroy(explosion, explosionLifetime);

    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if ((other.CompareTag("bala") || other.CompareTag("obstaculo")) && (vivo))
        {
            vida--;
            StartCoroutine(Piscar());
            //aldio.PlayOneShot(kbom);
            Debug.Log("CAPETA" + vida);
        }
    }
    IEnumerator Piscar()
    {
        spriteRenderer.color = Color.red; // ou new Color(1, 1, 1, 0.2f) pra piscar transparente
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }
}