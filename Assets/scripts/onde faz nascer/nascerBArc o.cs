using UnityEngine;
using System.Collections;

public class nascerBArco : MonoBehaviour
{
public GameObject prefab;
    public int quantidade = 5;
    public float intervalo = 4f;

    void Start()
    {
        StartCoroutine(Spawnar());
    }

    IEnumerator Spawnar()
    {
        while(true)
        {
            for (int i = 0; i < quantidade; i++)
            {
                Instantiate(prefab, transform.position, Quaternion.identity);
                yield return new WaitForSeconds(intervalo);
            }
        }
        
    }
}
