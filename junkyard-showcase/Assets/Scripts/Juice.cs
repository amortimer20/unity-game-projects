using UnityEngine;

// DLC: Slow Motion on Impact, plus screen shake. Sits on the Main Camera.
public class Juice : MonoBehaviour
{
    public static Juice instance;

    Vector3 restPosition;
    float slowUntil = 0f;
    float shakeUntil = 0f;
    float shakeAmount = 0f;

    void Awake()
    {
        instance = this;
        restPosition = transform.position;
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    public void SlowMotion(float scale, float seconds)
    {
        Time.timeScale = scale;
        Time.fixedDeltaTime = 0.02f * scale;
        slowUntil = Time.unscaledTime + seconds;
    }

    public void Shake(float amount, float seconds)
    {
        shakeAmount = Mathf.Max(shakeAmount, amount);
        shakeUntil = Time.unscaledTime + seconds;
    }

    void Update()
    {
        if (slowUntil > 0f && Time.unscaledTime > slowUntil)
        {
            slowUntil = 0f;
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
        }

        if (Time.unscaledTime < shakeUntil)
        {
            Vector2 offset = Random.insideUnitCircle * shakeAmount;
            transform.position = restPosition + new Vector3(offset.x, offset.y, 0f);
        }
        else
        {
            shakeAmount = 0f;
            transform.position = restPosition;
        }
    }
}
