using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class FireManager : MonoBehaviour
{
    [Header("Referensi Api")]
    public ParticleSystem fireParticleSystem;
    public float fireHealth = 100f; // "Nyawa" dari api

    [Header("Referensi Fire Extinguisher")]
    public ParticleSystem foamParticleSystem; // Partikel busa

    [Header("UI & Skenario")]
    public Button tombolUlangi;

    private float initialFireHealth;
    private bool isExtinguished = false;

    void Start()
    {
        // Simpan "nyawa" awal api
        initialFireHealth = fireHealth;

        // Sembunyikan tombol ulangi di awal
        if (tombolUlangi != null) tombolUlangi.gameObject.SetActive(false);

    }

    // Fungsi ini dipanggil saat trigger controller ditekan sambil memegang nozzle
    public void StartSprayingFoam(ActivateEventArgs args)
    {
        if (foamParticleSystem != null)
        {
            foamParticleSystem.Play();
        }
    }

    // Fungsi ini dipanggil saat trigger controller dilepas
    public void StopSprayingFoam(DeactivateEventArgs args)
    {
        if (foamParticleSystem != null)
        {
            foamParticleSystem.Stop();
        }
    }

    // Fungsi ini harus dipanggil oleh partikel busa saat bersentuhan dengan api
    public void DamageFire(float damage)
    {
        if (isExtinguished) return;

        fireHealth -= damage;

        // Atur ukuran api berdasarkan sisa "nyawanya"
        var main = fireParticleSystem.main;
        main.startSize = (fireHealth / initialFireHealth) * 2f; // Asumsi ukuran awal 2

        if (fireHealth <= 0)
        {
            ExtinguishFire();
        }
    }

    void ExtinguishFire()
    {
        isExtinguished = true;
        fireParticleSystem.Stop();
        if (tombolUlangi != null) tombolUlangi.gameObject.SetActive(true);
        Debug.Log("Api berhasil dipadamkan!");
    }

    // Fungsi ini untuk dipanggil oleh tombol UI "Ulangi"
    public void ResetFire()
    {
        isExtinguished = false;
        fireHealth = initialFireHealth;
        var main = fireParticleSystem.main;
        main.startSize = 2f; // Kembalikan ke ukuran awal
        fireParticleSystem.Play();
        if (tombolUlangi != null) tombolUlangi.gameObject.SetActive(false);
    }
}