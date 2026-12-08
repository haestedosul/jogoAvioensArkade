using UnityEngine;
using System.Collections;
using System.ComponentModel;
public class bomba : MonoBehaviour
{
    public float tempoDiminuindo = 2f;
    public Vector3 escalaFinal = new Vector3(0.2f, 0.2f, 1f);

    public Animator animator;
    public string nomeAnimacaoExplosao = "Explosao";
    public float duracaoAnimacao = 0.6f;

    public AudioSource audioSource;
    public AudioClip somExplosao;
    public void OnBombardear()
    {
        //if(pontos>=6)
        //{
            
        //}
        StartCoroutine(SequenciaBomba());
    }

    IEnumerator SequenciaBomba()
    {
        Vector3 escalaInicial = transform.localScale;
        float tempoPassado = 0f;

        
        while (tempoPassado < tempoDiminuindo)
        {
            tempoPassado += Time.deltaTime;
            float progresso = tempoPassado / tempoDiminuindo;
            transform.localScale = Vector3.Lerp(escalaInicial, escalaFinal, progresso);
            yield return null;
        }

        transform.localScale = escalaFinal;
        audioSource.PlayOneShot(somExplosao);
        animator.Play(nomeAnimacaoExplosao);


        // 3. Espera a animação acabar para destruir a bomba
        yield return new WaitForSeconds(duracaoAnimacao);
        Destroy(gameObject);
    }
}

