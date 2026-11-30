using UnityEngine;

// DLC: Explosive Barrels. Hit it hard enough and it explodes, shoving everything
// nearby, smashing crates, and setting off any other barrel in range.
public class ExplosiveBarrel : MonoBehaviour
{
    public GameObject explosionPrefab;
    public AudioClip explosionSound;
    public float triggerSpeed = 3.5f;
    public float radius = 3f;
    public float force = 22f;
    public float breakRadius = 1.8f;

    bool exploded = false;
    float armTime;

    void Start()
    {
        // Ignore the bumps of the level settling in its first half second.
        armTime = Time.time + 0.5f;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (Time.time > armTime && collision.relativeVelocity.magnitude > triggerSpeed)
        {
            Explode();
        }
    }

    public void Explode()
    {
        if (exploded)
        {
            return;
        }
        exploded = true;

        Vector2 center = transform.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject)
            {
                continue;
            }

            ExplosiveBarrel other = hit.GetComponent<ExplosiveBarrel>();
            if (other != null)
            {
                other.ExplodeSoon(0.15f);
                continue;
            }

            float distance = Vector2.Distance(center, hit.transform.position);
            Breakable breakable = hit.GetComponent<Breakable>();
            if (breakable != null && distance < breakRadius)
            {
                breakable.Break((Vector2)hit.transform.position - center);
                continue;
            }

            Rigidbody2D body = hit.attachedRigidbody;
            if (body != null && body.bodyType == RigidbodyType2D.Dynamic)
            {
                Vector2 direction = ((Vector2)body.position - center).normalized + Vector2.up * 0.5f;
                float strength = force * (1f - distance / radius);
                body.AddForce(direction.normalized * Mathf.Max(strength, 0f), ForceMode2D.Impulse);
                body.AddTorque(Random.Range(-2f, 2f), ForceMode2D.Impulse);
            }
        }

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position + Vector3.up * 0.6f, Quaternion.identity);
        }
        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, Camera.main.transform.position, 0.8f);
        }
        if (Juice.instance != null)
        {
            Juice.instance.SlowMotion(0.25f, 0.6f);
            Juice.instance.Shake(0.25f, 0.4f);
        }

        Destroy(gameObject);
    }

    public void ExplodeSoon(float delay)
    {
        if (exploded == false)
        {
            Invoke(nameof(Explode), delay);
        }
    }
}
