using UnityEngine;
using UnityEngine.InputSystem;
public class voaPassaro : MonoBehaviour
{
    public float velocidade = 6f;
    public Rigidbody2D rb;

    private Vector2 inputMovimento;

    public void OnMove(InputValue value)
    {
        inputMovimento = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        if (rb == null) return;
        rb.linearVelocity = inputMovimento * velocidade;
    }
}
