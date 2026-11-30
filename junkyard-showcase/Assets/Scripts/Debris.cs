using UnityEngine;

// A broken piece: tumbles for a moment, then fades out and removes itself.
public class Debris : MonoBehaviour
{
    public float lifetime = 2.5f;
    public float fadeTime = 0.6f;

    SpriteRenderer spriteRenderer;
    float age = 0f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        age = age + Time.deltaTime;

        float fadeStart = lifetime - fadeTime;
        if (age > fadeStart)
        {
            Color color = spriteRenderer.color;
            color.a = 1f - (age - fadeStart) / fadeTime;
            spriteRenderer.color = color;
        }

        if (age > lifetime)
        {
            Destroy(gameObject);
        }
    }
}
