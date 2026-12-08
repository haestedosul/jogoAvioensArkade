using UnityEngine;

public class bala : MonoBehaviour
{
    public float velocidade = 6f;
    public int donoDaBala;

    void Update()
    {
        transform.Translate(Vector2.up * velocidade * Time.deltaTime);
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Final"))
        {
            Destroy(gameObject);
        }
    }
}