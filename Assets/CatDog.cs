using UnityEngine;

public class CatDog : MonoBehaviour
{
    public LineRenderer body;
    public Transform CatHead;
    public Transform DogHead;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        body.SetPosition(0, CatHead.position);
        body.SetPosition(1, DogHead.position);
    }
}
