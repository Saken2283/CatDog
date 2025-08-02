using UnityEngine;

public class DogHead : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;

    void Start() => rb = GetComponent<Rigidbody2D>();

    void Update()
    {
        float x = 0, y = 0;
        if (Input.GetKey(KeyCode.LeftArrow)) x = -1;
        if (Input.GetKey(KeyCode.RightArrow)) x = 1;
        if (Input.GetKey(KeyCode.UpArrow)) y = 1;
        if (Input.GetKey(KeyCode.DownArrow)) y = -1;
        Vector2 input = new Vector2(x, y);
        rb.linearVelocity = input.normalized * speed;
    }
}
