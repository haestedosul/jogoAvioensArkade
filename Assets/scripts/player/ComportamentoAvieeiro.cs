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

    void Start()
    {
        pontosP1 = 0;
        pontosP2 = 0;
    }

    void Update()
    {
        if (vida <= 0)
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("bala") || other.CompareTag("obstaculo"))
        {
            vida--;
            aldio.PlayOneShot(kbom);
            Debug.Log("CAPETA" + vida);
        }
    }
}