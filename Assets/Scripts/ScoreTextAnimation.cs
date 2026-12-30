using UnityEngine;

public class ScoreTextAnimation : MonoBehaviour
{
    [SerializeField] private float bobHeight = 0.08f;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float pulseAmount = 0.04f;

    private Vector3 startPosition;
    private Vector3 startScale;

    private void Awake()
    {
        startPosition = transform.localPosition;
        startScale = transform.localScale;
    }

    private void Update()
    {
        // halka tala maathi
        float wave = Mathf.Sin(Time.time * bobSpeed);
        transform.localPosition = startPosition + Vector3.up * wave * bobHeight;

        // grow and shrink type shii
        transform.localScale = startScale * (1f + wave * pulseAmount);
    }
}
