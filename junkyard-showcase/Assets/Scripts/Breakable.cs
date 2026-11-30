using UnityEngine;

// DLC: Crates That Break Apart. A hard enough hit swaps the crate for its four pieces.
// Each piece is drawn on the crate's full canvas, so all four together look like the crate.
public class Breakable : MonoBehaviour
{
    public GameObject[] piecePrefabs;
    public AudioClip breakSound;
    public float breakSpeed = 8f;

    bool broken = false;
    float armTime;

    void Start()
    {
        armTime = Time.time + 0.5f;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Rigidbody2D other = collision.rigidbody;
        float otherMass = other != null ? other.mass : 1f;

        // A heavy thing moving fast breaks a crate; a light bump does not.
        if (Time.time > armTime && collision.relativeVelocity.magnitude * Mathf.Min(otherMass, 3f) > breakSpeed * 2f)
        {
            Break(-collision.relativeVelocity);
        }
    }

    public void Break(Vector2 push)
    {
        if (broken)
        {
            return;
        }
        broken = true;

        Crate crate = GetComponent<Crate>();
        if (crate != null)
        {
            crate.Score();
        }

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        Vector2 velocity = body != null ? body.linearVelocity : Vector2.zero;

        foreach (GameObject prefab in piecePrefabs)
        {
            GameObject piece = Instantiate(prefab, transform.position, transform.rotation);
            Rigidbody2D pieceBody = piece.GetComponent<Rigidbody2D>();
            Vector2 outward = Random.insideUnitCircle * 3f + push.normalized * 2f + Vector2.up * 2f;
            pieceBody.linearVelocity = velocity + outward;
            pieceBody.angularVelocity = Random.Range(-360f, 360f);
        }

        if (breakSound != null)
        {
            AudioSource.PlayClipAtPoint(breakSound, Camera.main.transform.position, 0.6f);
        }

        Destroy(gameObject);
    }
}
