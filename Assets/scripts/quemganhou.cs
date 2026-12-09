using TMPro;
using UnityEngine;

public class quemganhou : MonoBehaviour
{
    [Header("Referências da UI")]
    public TMP_Text textoVencedor;
    public TMP_Text textoMaiorPontuacao;

    [Header("Imagens de Vitória")]
    public GameObject imagemPlayer1;
    public GameObject imagemPlayer2;
    [Tooltip("Opcional: aparece se empatar")]
    public GameObject imagemEmpate;

    [Header("Mensagens")]
    public string msgPlayer1Ganhou = "Player 1 Ganhou!";
    public string msgPlayer2Ganhou = "Player 2 Ganhou!";
    public string msgEmpate = "Empate!";
    public string prefixoPontos = "Pontos: ";

    void Start()
    {
        MostrarResultado();
    }

    public void MostrarResultado()
    {
        float p1 = ComportamentoAvieeiro.pontosP1;
        float p2 = ComportamentoAvieeiro.pontosP2;
        float maiorPontuacao = Mathf.Max(p1, p2);

        if (imagemPlayer1 != null) imagemPlayer1.SetActive(false);
        if (imagemPlayer2 != null) imagemPlayer2.SetActive(false);
        if (imagemEmpate != null) imagemEmpate.SetActive(false);

        if (p1 > p2)
        {
            if (textoVencedor != null) textoVencedor.text = msgPlayer1Ganhou;
            if (imagemPlayer1 != null) imagemPlayer1.SetActive(true);
        }
        else if (p2 > p1)
        {
            if (textoVencedor != null) textoVencedor.text = msgPlayer2Ganhou;
            if (imagemPlayer2 != null) imagemPlayer2.SetActive(true);
        }
        else
        {
            if (textoVencedor != null) textoVencedor.text = msgEmpate;
            if (imagemEmpate != null) imagemEmpate.SetActive(true);
        }

        if (textoMaiorPontuacao != null)
        {
            textoMaiorPontuacao.text = prefixoPontos + Mathf.RoundToInt(maiorPontuacao);
        }
    }
}
