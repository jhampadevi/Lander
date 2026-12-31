using UnityEngine;

// Keeps sound behavior separate from the lander's movement and collision code.
public class LanderAudio : MonoBehaviour
{
    [Header("Audio clips")]
    [SerializeField] private AudioClip thrusterClip;
    [SerializeField] private AudioClip crashClip;
    [SerializeField] private AudioClip landingClip;
    [SerializeField] private AudioClip fuelPickupClip;

    [Header("Audio sources")]
    [SerializeField] private AudioSource thrusterSource;
    [SerializeField] private AudioSource effectsSource;

    private Lander lander;
    private bool isThrusting;

    private void Awake()
    {
        lander = GetComponent<Lander>();

        // Reuse the Audio Sources on this object. Add a second one if needed
        // so the looping rocket sound does not interrupt short sound effects.
        AudioSource[] sources = GetComponents<AudioSource>();

        if (sources.Length == 0)
        {
            thrusterSource = gameObject.AddComponent<AudioSource>();
        }
        else
        {
            thrusterSource = sources[0];
        }

        if (sources.Length < 2)
        {
            effectsSource = gameObject.AddComponent<AudioSource>();
        }
        else
        {
            effectsSource = sources[1];
        }

        thrusterSource.clip = thrusterClip;
        thrusterSource.loop = true;
        thrusterSource.playOnAwake = false;
        thrusterSource.volume = 0.55f;

        effectsSource.loop = false;
        effectsSource.playOnAwake = false;
        effectsSource.volume = 0.8f;
    }

    private void OnEnable()
    {
        if (lander == null)
        {
            lander = GetComponent<Lander>();
        }

        if (lander != null)
        {
            lander.OnBeforeForce += HandleBeforeForce;
            lander.OnUpForce += HandleUpForce;
            lander.OnCrashed += PlayCrashSound;
            lander.OnLanded += PlayLandingSound;
        }
    }

    private void OnDisable()
    {
        if (lander != null)
        {
            lander.OnBeforeForce -= HandleBeforeForce;
            lander.OnUpForce -= HandleUpForce;
            lander.OnCrashed -= PlayCrashSound;
            lander.OnLanded -= PlayLandingSound;
        }

        if (thrusterSource != null && thrusterSource.isPlaying)
        {
            thrusterSource.Stop();
        }
    }

    private void Update()
    {
        if (thrusterSource == null || thrusterClip == null)
        {
            return;
        }

        if (isThrusting && !thrusterSource.isPlaying)
        {
            thrusterSource.Play();
        }
        else if (!isThrusting && thrusterSource.isPlaying)
        {
            thrusterSource.Stop();
        }
    }

    private void HandleBeforeForce(object sender, System.EventArgs eventArgs)
    {
        // Lander raises this before checking the keys each physics step.
        isThrusting = false;
    }

    private void HandleUpForce(object sender, System.EventArgs eventArgs)
    {
        isThrusting = true;
    }

    private void PlayCrashSound()
    {
        PlayEffect(crashClip);
    }

    private void PlayLandingSound()
    {
        PlayEffect(landingClip);
    }

    public void PlayFuelPickupSound()
    {
        PlayEffect(fuelPickupClip);
    }

    private void PlayEffect(AudioClip clip)
    {
        if (clip != null && effectsSource != null)
        {
            effectsSource.PlayOneShot(clip);
        }
    }
}
