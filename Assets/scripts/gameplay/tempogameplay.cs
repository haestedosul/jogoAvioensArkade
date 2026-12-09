using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class tempogameplay : MonoBehaviour
{
    public string nomeDaProximaCena;
    public float tempoDeEspera = 60f;

    void Start()
    {
        StartCoroutine(CarregarCenaAposTempo());
    }

    IEnumerator CarregarCenaAposTempo()
    {
        yield return new WaitForSeconds(tempoDeEspera);
        SceneManager.LoadScene(nomeDaProximaCena);
    }
}
