using UnityEngine;

public class volna : MonoBehaviour
{
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        float moveX = Time.time * 0.03f;
        float moveY = Time.time * 0.02f;
        rend.material.SetTextureOffset("_BumpMap", new Vector2(moveX, moveY));
        rend.material.SetTextureOffset("_BaseMap", new Vector2(moveX * 0.5f, moveY * 0.5f));
    }
}
