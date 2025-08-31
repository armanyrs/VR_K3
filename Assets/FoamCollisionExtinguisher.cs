using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class FoamCollisionExtinguisher : MonoBehaviour
{
    public float extinguishPerParticle = 0.01f;  // Tune this
    private ParticleSystem _foam;
    private readonly List<ParticleCollisionEvent> _collisionEvents = new();

    void Awake()
    {
        _foam = GetComponent<ParticleSystem>();
    }

    void OnParticleCollision(GameObject other)
    {
        // We only care about the collider around the fire
        var fire = other.GetComponentInParent<FireController>();
        if (!fire) return;

        int numEvents = _foam.GetCollisionEvents(other, _collisionEvents);

        if (numEvents > 0)
        {
            fire.ApplyFoam(numEvents * extinguishPerParticle);
        }
    }
}