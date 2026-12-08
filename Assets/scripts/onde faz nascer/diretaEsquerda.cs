using UnityEngine;

public class diretaEsquerda : MonoBehaviour
{
 [Header("Movimento")]
    public float speed = 3f;
    public float distance = 4f; // Distância total de ida e volta a partir do ponto inicial

    private Vector3 startPos;
    private int direction = 1; // 1 = direita, -1 = esquerda
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        startPos = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float halfDistance = distance * 0.5f;
        float offsetFromStart = transform.position.x - startPos.x;

        // Inverte a direção ao atingir os limites esquerdo ou direito
        if (offsetFromStart >= halfDistance)
        {
            direction = -1;
        }
        else if (offsetFromStart <= -halfDistance)
        {
            direction = 1;
        }

        // Move no eixo X (2D)
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        // Vira o sprite conforme a direção (ajuste se seu sprite padrão já olhar para a esquerda)
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = (direction < 0);
        }
    }

    // Desenha os limites do patrulhamento no Editor
    void OnDrawGizmosSelected()
    {
        Vector3 origin = Application.isPlaying ? startPos : transform.position;
        float halfDistance = distance * 0.5f;

        Vector3 leftPoint = origin + Vector3.left * halfDistance;
        Vector3 rightPoint = origin + Vector3.right * halfDistance;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(leftPoint, rightPoint);
        Gizmos.DrawWireSphere(leftPoint, 0.15f);
        Gizmos.DrawWireSphere(rightPoint, 0.15f);
    }
}
