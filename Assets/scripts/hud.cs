using UnityEngine;
using TMPro;

public class hud : MonoBehaviour
{

    public TMP_Text textoP1;
    public TMP_Text textoP2;

    void Update()
    {
        if (textoP1 != null) textoP1.text = "P1: " + ComportamentoAvieeiro.pontosP1;
        if (textoP2 != null) textoP2.text = "P2: " + ComportamentoAvieeiro.pontosP2;
    }
}