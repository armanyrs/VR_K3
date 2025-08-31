using UnityEngine;

public class ParticleCollisionHandler : MonoBehaviour
{
    public FireManager fireManager; // Referensi ke manajer utama
    public float damagePerParticle = 1f; // "Kekuatan" setiap partikel busa

    void OnParticleCollision(GameObject other)
    {
        // Jika partikel busa menabrak objek api
        if (other.CompareTag("Api")) // Pastikan objek api diberi Tag "Api"
        {
            if (fireManager != null)
            {
                fireManager.DamageFire(damagePerParticle);
            }
        }
    }
}