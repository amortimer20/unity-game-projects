using UnityEngine;

// Plays a list of sprites once, like a flip book, then removes the object.
public class SpriteAnimation : MonoBehaviour
{
    public Sprite[] frames;
    public float framesPerSecond = 14f;

    SpriteRenderer spriteRenderer;
    float time = 0f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = frames[0];
    }

    void Update()
    {
        // Unscaled time, so the explosion keeps its speed during slow motion.
        time = time + Time.unscaledDeltaTime;
        int frame = (int)(time * framesPerSecond);

        if (frame >= frames.Length)
        {
            Destroy(gameObject);
        }
        else
        {
            spriteRenderer.sprite = frames[frame];
        }
    }
}
