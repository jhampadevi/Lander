using UnityEngine;

public class LanderVisuals : MonoBehaviour
{
    [SerializeField] private ParticleSystem leftThrusterParticleSystem;
    [SerializeField] private ParticleSystem rightThrusterParticleSystem;
    [SerializeField] private ParticleSystem middleThrusterParticleSystem;

    private Lander lander;

    private void Awake()
    {
        lander = GetComponent<Lander>();

        lander.OnBeforeForce += Lander_OnBeforeForce;
        lander.OnUpForce += Lander_OnUpForce;
        lander.OnLeftForce += Lander_OnLeftForce;
        lander.OnRightForce += Lander_OnRightForce;

        PrepareThruster(leftThrusterParticleSystem);
        PrepareThruster(rightThrusterParticleSystem);
        PrepareThruster(middleThrusterParticleSystem);
    }

    private void PrepareThruster(ParticleSystem particleSystem)
    {
        if (particleSystem == null) return;

        var main = particleSystem.main;
        main.playOnAwake = false;
        main.loop = true;
        particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        SetEnableThrusterParticleSystem(particleSystem, false);
        particleSystem.Play();
    }

    private void Lander_OnBeforeForce(object sender, System.EventArgs e)
    {
        // Start each physics step with all thrusters off.
        SetEnableThrusterParticleSystem(leftThrusterParticleSystem, false);
        SetEnableThrusterParticleSystem(rightThrusterParticleSystem, false);
        SetEnableThrusterParticleSystem(middleThrusterParticleSystem, false);
    }

    private void Lander_OnUpForce(object sender, System.EventArgs e)
    {
        SetEnableThrusterParticleSystem(leftThrusterParticleSystem, true);
        SetEnableThrusterParticleSystem(rightThrusterParticleSystem, true);
        SetEnableThrusterParticleSystem(middleThrusterParticleSystem, true);
    }

    private void Lander_OnLeftForce(object sender, System.EventArgs e)
    {
        SetEnableThrusterParticleSystem(leftThrusterParticleSystem, true);
    }

    private void Lander_OnRightForce(object sender, System.EventArgs e)
    {
        SetEnableThrusterParticleSystem(rightThrusterParticleSystem, true);
    }

    private void SetEnableThrusterParticleSystem(ParticleSystem particleSystem, bool enabled)
    {
        if (particleSystem == null) return;

        var emission = particleSystem.emission;
        emission.enabled = enabled;
    }

    private void OnDestroy()
    {
        if (lander == null) return;

        lander.OnBeforeForce -= Lander_OnBeforeForce;
        lander.OnUpForce -= Lander_OnUpForce;
        lander.OnLeftForce -= Lander_OnLeftForce;
        lander.OnRightForce -= Lander_OnRightForce;
    }
}
