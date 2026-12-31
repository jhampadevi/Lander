using System.Collections;
using UnityEngine;

public class FuelPickup : MonoBehaviour
{
    [SerializeField] private float fuelAmount = 35f;
    [SerializeField] private float collectAnimationDuration = 0.35f;

    private bool hasBeenCollected;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasBeenCollected || !other.TryGetComponent(out Lander lander))
        {
            return;
        }

        hasBeenCollected = true;
        lander.AddFuel(fuelAmount);

        LanderAudio landerAudio = lander.GetComponent<LanderAudio>();
        if (landerAudio != null)
        {
            landerAudio.PlayFuelPickupSound();
        }

        StartCoroutine(PlayCollectAnimation());
    }

    private IEnumerator PlayCollectAnimation()
    {
        Vector3 startingScale = transform.localScale;
        Color startingColor = spriteRenderer != null ? spriteRenderer.color : Color.white;
        float elapsedTime = 0f;

        while (elapsedTime < collectAnimationDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / collectAnimationDuration);

            // Shrink the pickup while making its sprite transparent.
            transform.localScale = Vector3.Lerp(startingScale, Vector3.zero, progress);

            if (spriteRenderer != null)
            {
                Color color = startingColor;
                color.a = Mathf.Lerp(startingColor.a, 0f, progress);
                spriteRenderer.color = color;
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}
