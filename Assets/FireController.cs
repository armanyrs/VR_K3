using UnityEngine;
using UnityEngine.InputSystem; // Needed only if you use the InputAction field

[RequireComponent(typeof(ParticleSystem))]
public class FireController : MonoBehaviour
{
    [Header("Fire Dynamics")]
    [Range(0f, 1f)] public float intensity = 1f;        // Smoothed visual intensity
    public float extinguishSpeed = 2f;                  // Speed moving toward targetIntensity
    public Gradient fireColorGradient;                  // Optional gradient based on intensity

    [Header("References")]
    public ParticleSystem fireSystem;                   // Auto-filled if null
    public Light fireLight;                             // Optional
    public AudioSource fireAudio;                       // Optional

    [Header("Reignite / Summon Settings")]
    public float reigniteSpeed = 1f;                    // Speed used after summon
    public bool resetImmediatelyIfOff = true;           // Restart emission instantly when summoning
    public float initialKickStart = 0.05f;              // Intensity set if fully off on summon

    [Header("Input (Optional)")]
    public InputAction summonAction;                    // Assign via Inspector or at runtime
    public bool autoEnableInput = true;                 // Automatically enable/disable the action
    public bool summonOnPerformed = true;               // If true, SummonFire when action performed

    private float targetIntensity = 1f;
    private float baseEmissionRate;
    private float baseStartSize;
    private Color baseStartColor;

    // Cached modules
    private ParticleSystem.MainModule _main;
    private ParticleSystem.EmissionModule _emission;

    // Track subscription
    private bool _subscribed;

    void Awake()
    {
        if (!fireSystem) fireSystem = GetComponent<ParticleSystem>();

        _main = fireSystem.main;
        _emission = fireSystem.emission;

        baseEmissionRate = _emission.rateOverTime.constant;
        baseStartSize = _main.startSize.constant;
        baseStartColor = _main.startColor.color;
    }

    void OnEnable()
    {
        HandleInputSubscription(true);
    }

    void OnDisable()
    {
        HandleInputSubscription(false);
    }

    private void HandleInputSubscription(bool enable)
    {
        if (summonAction == null) return;

        if (enable)
        {
            if (autoEnableInput) summonAction.Enable();
            if (!_subscribed && summonOnPerformed)
            {
                summonAction.performed += OnSummonPerformed;
                _subscribed = true;
            }
        }
        else
        {
            if (_subscribed)
            {
                summonAction.performed -= OnSummonPerformed;
                _subscribed = false;
            }
            if (autoEnableInput && summonAction.enabled)
                summonAction.Disable();
        }
    }

    private void OnSummonPerformed(InputAction.CallbackContext ctx)
    {
        SummonFire();
    }

    // Called externally by foam collision script
    public void ApplyFoam(float amount)
    {
        targetIntensity = Mathf.Clamp01(targetIntensity - amount);
    }

    void Update()
    {
        // Smooth intensity
        intensity = Mathf.MoveTowards(intensity, targetIntensity, extinguishSpeed * Time.deltaTime);

        // Update emission
        float newRate = baseEmissionRate * intensity;
        var rate = _emission.rateOverTime;
        rate.constant = newRate;
        _emission.rateOverTime = rate;

        // Update size
        var m = fireSystem.main;
        m.startSize = baseStartSize * Mathf.Lerp(0.2f, 1f, intensity);

        // Update color
        if (fireColorGradient != null && fireColorGradient.colorKeys.Length > 0)
        {
            m.startColor = new ParticleSystem.MinMaxGradient(fireColorGradient.Evaluate(intensity));
        }
        else
        {
            Color c = baseStartColor;
            c.a = Mathf.Lerp(0f, baseStartColor.a, intensity);
            m.startColor = new ParticleSystem.MinMaxGradient(c);
        }

        // Light
        if (fireLight)
        {
            fireLight.intensity = Mathf.Lerp(0f, 1.5f, intensity);
            fireLight.range = Mathf.Lerp(0f, 5f, intensity);
        }

        // Audio
        if (fireAudio)
        {
            fireAudio.volume = intensity;
            fireAudio.pitch = Mathf.Lerp(0.6f, 1f, intensity);
        }

        // Stop system fully when extinguished
        if (intensity <= 0f && fireSystem.isEmitting)
        {
            fireSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    // Public API: Summon / Reignite the fire (can be bound to UI button)
    public void SummonFire()
    {
        targetIntensity = 1f;
        extinguishSpeed = reigniteSpeed;

        if (!fireSystem.isEmitting)
        {
            fireSystem.Play(true);
            if (resetImmediatelyIfOff && intensity <= 0f)
            {
                intensity = initialKickStart; // small visual start
            }
        }
    }

    // Alias (if you prefer original name)
    [ContextMenu("Reignite Fire")]
    public void Reignite()
    {
        SummonFire();
    }
}