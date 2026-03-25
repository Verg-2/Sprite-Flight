using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    /* ÝÞTE HATAYA SEBEP OLAN SATIR BURASI. 
       Eðer bu satýr yoksa veya küçük harfle yazýldýysa o hatayý alýrsýn. */
    public static CameraShake Instance { get; private set; }

    Vector3 originalPosition;

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        originalPosition = transform.localPosition;
    }

    public void Shake(float duration = 0.5f, float magnitude = 0.3f)
    {
        StartCoroutine(PerformShake(duration, magnitude));
    }

    IEnumerator PerformShake(float duration, float magnitude)
    {
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            Vector3 randomOffset = Random.insideUnitSphere * magnitude;
            randomOffset.z = 0;
            transform.localPosition = originalPosition + randomOffset;
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPosition;
    }
}