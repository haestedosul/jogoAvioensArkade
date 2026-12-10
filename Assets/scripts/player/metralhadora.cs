using System.Collections;
using UnityEngine;

public class metralhadora : MonoBehaviour
{
    [Header("Modo de Arma (1 = Metralhadora, 2 = Missel)")]
    public int MIsselouMetralha = 1;

    [Header("Tiro - Metralhadora")]
    public GameObject bala;
    public Transform Bico;
    public float intervaloTiro = 0.12f;

    [Header("Tiro - Missel (So Cooldown)")]
    public GameObject prefabMissel;
    public float cooldownMissel = 2.0f;

    [Header("Superaquecimento (Metralhadora)")]
    public float calorMaximo = 100f;
    public float calorPorTiro = 8f;
    public float resfriamentoPorSegundo = 25f;
    public float tempoCooldown = 2.5f;

    private float calorAtual = 0f;
    private float proximoTiro = 0f;
    private float proximoMissel = 0f;
    private bool superaquecida = false;
    private int numeroPlayer = 1;

    public GameObject[] bombas;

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

    public void Atirar()
    {
        if (MIsselouMetralha == 2)
        {
            OnMissel();
        }
        else
        {
            OnMetralhadora();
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
            scriptBala.qualArma = 1;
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

    public void OnMissel()
    {
        if (Time.time < proximoMissel) return;

        proximoMissel = Time.time + cooldownMissel;

        GameObject alvoSpawn = prefabMissel != null ? prefabMissel : bala;
        GameObject novoMissel = Instantiate(alvoSpawn, Bico.position, Bico.rotation);

        bala scriptBala = novoMissel.GetComponent<bala>();
        if (scriptBala != null)
        {
            scriptBala.donoDaBala = numeroPlayer;
            scriptBala.qualArma = 2;
        }
    }
    public void Primary()
    {
        if (superaquecida || Time.time < proximoTiro) return;

        proximoTiro = Time.time + intervaloTiro;
        GameObject novaBala = Instantiate(bala, Bico.position, Bico.rotation);

        bala scriptBala = novaBala.GetComponent<bala>();
        if (scriptBala != null)
        {
            scriptBala.donoDaBala = numeroPlayer;
            scriptBala.qualArma = 1;
        }

        calorAtual += calorPorTiro;
        if (calorAtual >= calorMaximo)
        {
            StartCoroutine(Cooldown());
        }
    }
    public void Secondary()
    {
        if (superaquecida || Time.time < proximoTiro) return;

        proximoTiro = Time.time + intervaloTiro;
        GameObject novaBala = Instantiate(bala, Bico.position, Bico.rotation);

        bala scriptBala = novaBala.GetComponent<bala>();
        if (scriptBala != null)
        {
            scriptBala.donoDaBala = numeroPlayer;
            scriptBala.qualArma = 1;
        }

        calorAtual += calorPorTiro;
        if (calorAtual >= calorMaximo)
        {
            StartCoroutine(Cooldown());
        }
    }
    public void L1()
    {
        if (superaquecida || Time.time < proximoTiro) return;

        proximoTiro = Time.time + intervaloTiro;
        GameObject novaBala = Instantiate(bala, Bico.position, Bico.rotation);

        bala scriptBala = novaBala.GetComponent<bala>();
        if (scriptBala != null)
        {
            scriptBala.donoDaBala = numeroPlayer;
            scriptBala.qualArma = 1;
        }

        calorAtual += calorPorTiro;
        if (calorAtual >= calorMaximo)
        {
            StartCoroutine(Cooldown());
        }
    }
    public void R1()
    {
        if (superaquecida || Time.time < proximoTiro) return;

        proximoTiro = Time.time + intervaloTiro;
        GameObject novaBala = Instantiate(bala, Bico.position, Bico.rotation);

        bala scriptBala = novaBala.GetComponent<bala>();
        if (scriptBala != null)
        {
            scriptBala.donoDaBala = numeroPlayer;
            scriptBala.qualArma = 1;
        }

        calorAtual += calorPorTiro;
        if (calorAtual >= calorMaximo)
        {
            StartCoroutine(Cooldown());
        }
    }
    public void L2()
    {
        if (superaquecida || Time.time < proximoTiro) return;

        proximoTiro = Time.time + intervaloTiro;
        GameObject novaBala = Instantiate(bala, Bico.position, Bico.rotation);

        bala scriptBala = novaBala.GetComponent<bala>();
        if (scriptBala != null)
        {
            scriptBala.donoDaBala = numeroPlayer;
            scriptBala.qualArma = 1;
        }

        calorAtual += calorPorTiro;
        if (calorAtual >= calorMaximo)
        {
            StartCoroutine(Cooldown());
        }
    }
    public void R2()
    {
        if (superaquecida || Time.time < proximoTiro) return;

        proximoTiro = Time.time + intervaloTiro;
        GameObject novaBala = Instantiate(bala, Bico.position, Bico.rotation);

        bala scriptBala = novaBala.GetComponent<bala>();
        if (scriptBala != null)
        {
            scriptBala.donoDaBala = numeroPlayer;
            scriptBala.qualArma = 1;
        }

        calorAtual += calorPorTiro;
        if (calorAtual >= calorMaximo)
        {
            StartCoroutine(Cooldown());
        }
    }


}