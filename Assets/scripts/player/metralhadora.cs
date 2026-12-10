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

    [Header("Prefabs por Metodo (0..7)")]
    public GameObject[] bombas;

    private float calorAtual = 0f;
    private float proximoTiro = 0f;
    private float proximoMissel = 0f;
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
        SpawnarDoArray(0, 1); // bombas[0]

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
        SpawnarDoArray(1, 2); // bombas[1]
    }

    public void Primary() { DispararMetodoArray(2, 3); } // bombas[2]
    public void Secondary() { DispararMetodoArray(3, 4); } // bombas[3]
    public void L1() { DispararMetodoArray(4, 5); } // bombas[4]
    public void R1() { DispararMetodoArray(5, 6); } // bombas[5]
    public void L2() { DispararMetodoArray(6, 7); } // bombas[6]
    public void R2() { DispararMetodoArray(7, 8); } // bombas[7]

    private void DispararMetodoArray(int indice, int tipoArma)
    {
        if (superaquecida || Time.time < proximoTiro) return;

        proximoTiro = Time.time + intervaloTiro;
        SpawnarDoArray(indice, tipoArma);

        calorAtual += calorPorTiro;
        if (calorAtual >= calorMaximo)
        {
            StartCoroutine(Cooldown());
        }
    }

    private void SpawnarDoArray(int indice, int tipoArma)
    {
        GameObject prefabEscolhido = null;

        if (bombas != null && indice >= 0 && indice < bombas.Length && bombas[indice] != null)
        {
            prefabEscolhido = bombas[indice];
        }
        else if (indice == 0)
        {
            prefabEscolhido = bala;
        }
        else if (indice == 1)
        {
            prefabEscolhido = prefabMissel != null ? prefabMissel : bala;
        }

        if (prefabEscolhido == null || Bico == null) return;

        GameObject instanciado = Instantiate(prefabEscolhido, Bico.position, Bico.rotation);
        bala scriptBala = instanciado.GetComponent<bala>();
        if (scriptBala != null)
        {
            scriptBala.donoDaBala = numeroPlayer;
            scriptBala.qualArma = tipoArma;
        }
    }
}