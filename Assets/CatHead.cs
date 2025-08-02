using UnityEngine;

public class CatHead : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;

    void Start() => rb = GetComponent<Rigidbody2D>();

    void Update()
    {
        float x = 0, y = 0;
        if (Input.GetKey(KeyCode.A)) x = -1;
        if (Input.GetKey(KeyCode.D)) x = 1;
        if (Input.GetKey(KeyCode.W)) y = 1;
        if (Input.GetKey(KeyCode.S)) y = -1;
        Vector2 input = new Vector2(x, y);
        rb.linearVelocity = input.normalized * speed;
    }
}
