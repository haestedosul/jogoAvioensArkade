using System.Collections;
using UnityEngine;

public class metralhadora : MonoBehaviour
{
    [Header("Tiro")]
    public GameObject bala;
    public Transform Bico;
    public float intervaloTiro = 0.12f;

    [Header("Superaquecimento")]
    public float calorMaximo = 100f;
    public float calorPorTiro = 8f;
    public float resfriamentoPorSegundo = 25f;
    public float tempoCooldown = 2.5f;

    private float calorAtual = 0f;
    private float proximoTiro = 0f;
    private bool superaquecida = false;
    private int numeroPlayer = 1;

    void Start()
    {
        ComportamentoAvieeiro aviao = GetComponentInParent<ComportamentoAvieeiro>();
        if (aviao != null)
        {
            numeroPlayer = aviao.numeroPlayer;
        }
    }

    void Update()
    {
        if (superaquecida) return;

        if (Time.time > proximoTiro + 0.25f && calorAtual > 0f)
        {
            calorAtual = Mathf.Max(0f, calorAtual - resfriamentoPorSegundo * Time.deltaTime);
        }
    }

    public void OnMetralhadora()
    {
        if (superaquecida || Time.time < proximoTiro) return;

        proximoTiro = Time.time + intervaloTiro;
        GameObject novaBala = Instantiate(bala, Bico.position, Bico.rotation);

        bala scriptBala = novaBala.GetComponent<bala>();
        if (scriptBala != null)
        {
            scriptBala.donoDaBala = numeroPlayer;
        }

        calorAtual += calorPorTiro;
        if (calorAtual >= calorMaximo)
        {
            StartCoroutine(Cooldown());
        }
    }

    private IEnumerator Cooldown()
    {
        superaquecida = true;
        yield return new WaitForSeconds(tempoCooldown);
        calorAtual = 0f;
        superaquecida = false;
    }
}