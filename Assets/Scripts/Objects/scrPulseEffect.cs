using UnityEngine;

public class scrPulseEffect : MonoBehaviour
{
    public float pulseSpeed = 2f; // Velocidad del pulso
    public float pulseAmount = 0.2f; // Cuánto crece y disminuye
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        float scaleFactor = 1 + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = originalScale * scaleFactor;
    }
}
