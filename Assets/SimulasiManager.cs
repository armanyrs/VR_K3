using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Content.Interaction;

public class SimulasiManager : MonoBehaviour
{
    // --- Variabel Sesi 1: APD ---
    [Header("SESI 1: KELENGKAPAN APD")]
    public Toggle toggleTopi, toggleMasker, toggleSarungTangan, toggleSepatu;
    public Toggle tombolNextAPD;
    public GameObject[] objekUntukSesi1;
    public float jedaKunciDetik = 1.0f;
    private bool topiTerpasang, maskerTerpasang, sarungTanganKiriTerpasang, sarungTanganKananTerpasang, sepatuKiriTerpasang, sepatuKananTerpasang;

    // --- Variabel Sesi 2: Mesin Pasteurisasi ---
    [Header("SESI 2: REFERENSI UMUM")]
    public GameObject[] objekUntukSesi2;
    public Toggle[] tugasToggles; // Array untuk semua toggle tugas di UI
    public TextMeshProUGUI deskripsiTugasText;
    public string[] daftarDeskripsiTugas;
    public AudioSource audioSourceMesinLoop; // AudioSource untuk suara mesin yang berulang

    [Header("Langkah 1: Menyalakan Mesin")]
    public GameObject tombolOnHijau;
    public GameObject tombolOffMerah;

    [Header("Langkah 2: Aliran Susu ke Tabung Pemanas")]
    public XRKnob keranSusuKePemanas;
    public Material materialPipa1; // Material dengan liquid shader
    public float kecepatanAliranPipa1 = 0.2f; // Seberapa cepat pipa terisi (0.0 - 1.0)

    [Header("Langkah 3: Pemanasan Susu")]
    public GameObject tombolPemanasHitam;
    public Animator speedometerAnimator; // Animator untuk speedometer
    public AudioSource audioSourceHeater;

    [Header("Langkah 4: Pompa ke Tabung Pendingin")]
    public GameObject tombolPompaDiPanel;
    public Material materialPipa2; // Material dengan liquid shader
    public float kecepatanAliranPipa2 = 0.2f;
    public AudioSource audioSourcePompa;

    [Header("Langkah 5: Pendinginan & Pengisian")]
    public XRKnob knobPengaturSuhu;
    public float suhuTargetPendinginan = 4f; // Suhu target dalam derajat Celsius
    public XRKnob keranKeluarSusu;
    public ParticleSystem partikelSusuKeluar;
    public AudioSource audioSourceSteam;

    [Header("UI & KELULUSAN")]
    public Button tombolFinish;
    public GameObject panelLulus;
    public Button tombolKonfirmasiLulus;
    public string namaSceneDashboard = "Dashboard";

    private bool mesinMenyala = false;

    // --- Inisialisasi ---
    void Start()
    {
        // Inisialisasi Sesi 1
        tombolNextAPD.interactable = false;
        // ... (inisialisasi lain sesi 1) ...

        // Inisialisasi Sesi 2
        foreach (GameObject obj in objekUntukSesi2) { obj.SetActive(false); }
        if (materialPipa1 != null) materialPipa1.SetFloat("_Fill", 0);
        if (materialPipa2 != null) materialPipa2.SetFloat("_Fill", 0);
        tombolFinish.gameObject.SetActive(false);
        panelLulus.SetActive(false);
        tombolKonfirmasiLulus.gameObject.SetActive(false);
        // ... (inisialisasi lain sesi 2) ...
    }

    // --- Fungsi Sesi 1 (Tidak Perlu Diubah) ---
    // ... (Semua fungsi KunciObjek, Terpasang, CekSemuaAPD ada di sini) ...
    public void KunciObjekSaatTerpasang(SelectEnterEventArgs args) { StartCoroutine(KunciDenganJeda(args.interactableObject)); }
    private IEnumerator KunciDenganJeda(IXRSelectInteractable obj) { yield return new WaitForSeconds(jedaKunciDetik); if (obj != null && obj.transform != null) { var grabInteractable = obj.transform.GetComponent<XRGrabInteractable>(); if (grabInteractable != null) { grabInteractable.enabled = false; } } }
    public void TopiTerpasang() { if (topiTerpasang) return; topiTerpasang = true; toggleTopi.isOn = true; CekSemuaAPD(); }
    public void MaskerTerpasang() { if (maskerTerpasang) return; maskerTerpasang = true; toggleMasker.isOn = true; CekSemuaAPD(); }
    public void SarungTanganKiriTerpasang() { if (sarungTanganKiriTerpasang) return; sarungTanganKiriTerpasang = true; if (sarungTanganKananTerpasang) toggleSarungTangan.isOn = true; CekSemuaAPD(); }
    public void SarungTanganKananTerpasang() { if (sarungTanganKananTerpasang) return; sarungTanganKananTerpasang = true; if (sarungTanganKiriTerpasang) toggleSarungTangan.isOn = true; CekSemuaAPD(); }
    public void SepatuKiriTerpasang() { if (sepatuKiriTerpasang) return; sepatuKiriTerpasang = true; if (sepatuKananTerpasang) toggleSepatu.isOn = true; CekSemuaAPD(); }
    public void SepatuKananTerpasang() { if (sepatuKananTerpasang) return; sepatuKananTerpasang = true; if (sepatuKiriTerpasang) toggleSepatu.isOn = true; CekSemuaAPD(); }
    private void CekSemuaAPD() { if (topiTerpasang && maskerTerpasang && sarungTanganKiriTerpasang && sarungTanganKananTerpasang && sepatuKiriTerpasang && sepatuKananTerpasang) { tombolNextAPD.interactable = true; tombolNextAPD.GetComponent<Image>().color = Color.blue; } }

    public void LanjutkanKeSesi2() { if (tombolNextAPD.interactable) { foreach (GameObject obj in objekUntukSesi1) { obj.SetActive(false); } foreach (GameObject obj in objekUntukSesi2) { obj.SetActive(true); } SelesaikanTugas(0); } }

    // --- FUNGSI-FUNGSI BARU UNTUK SESI 2 ---

    private void SelesaikanTugas(int tugasIndex)
    {
        if (tugasIndex < tugasToggles.Length)
        {
            tugasToggles[tugasIndex].isOn = true;
            if (tugasIndex + 1 < daftarDeskripsiTugas.Length)
                deskripsiTugasText.text = daftarDeskripsiTugas[tugasIndex + 1];
        }

        // Cek apakah semua tugas selesai
        bool semuaSelesai = true;
        foreach (var toggle in tugasToggles) { if (!toggle.isOn) semuaSelesai = false; }
        if (semuaSelesai) { tombolFinish.gameObject.SetActive(true); deskripsiTugasText.text = "Selamat! Semua proses selesai."; }
    }

    // Langkah 1: Dipanggil oleh tombol On Hijau
    public void NyalakanMesin()
    {
        if (mesinMenyala) return;
        mesinMenyala = true;
        tombolOnHijau.GetComponent<XRBaseInteractable>().enabled = false;
        audioSourceMesinLoop.loop = true;
        audioSourceMesinLoop.Play();
        SelesaikanTugas(1);
    }

    // Dipanggil oleh tombol Off Merah
    public void MatikanMesin()
    {
        if (!mesinMenyala) return; // Jangan lakukan apa-apa jika mesin sudah mati

        mesinMenyala = false;

        // Matikan komponen interaksi kedua tombol agar tidak bisa ditekan lagi
        tombolOnHijau.GetComponent<XRBaseInteractable>().enabled = false;
        tombolOffMerah.GetComponent<XRBaseInteractable>().enabled = false;

        // Hentikan suara mesin yang berulang
        if (audioSourceMesinLoop.isPlaying)
        {
            audioSourceMesinLoop.Stop();
        }

        Debug.Log("Mesin berhasil dimatikan.");
        // Kamu bisa menambahkan logika lain di sini jika perlu,
        // misalnya menghentikan semua proses atau menampilkan pesan.
    }

    // Langkah 2: Dipanggil oleh event OnValueUpdated dari Keran Susu
    public void AturAliranSusuPipa1(float nilaiPutaran)
    {
        if (!mesinMenyala) return;
        materialPipa1.SetFloat("_Fill", nilaiPutaran);
        if (nilaiPutaran >= 1.0f)
        {
            keranSusuKePemanas.enabled = false; // Kunci keran setelah penuh
            SelesaikanTugas(2);
        }
    }

    // Langkah 3: Dipanggil oleh Tombol Pemanas Hitam
    public void MulaiPemanasan()
    {
        tombolPemanasHitam.GetComponent<XRBaseInteractable>().enabled = false;
        StartCoroutine(ProsesPemanasanSusu());
    }

    private IEnumerator ProsesPemanasanSusu()
    {
        speedometerAnimator.SetTrigger("Naik"); // Asumsi ada trigger "Naik" di animator
        audioSourceHeater.Play();
        yield return new WaitForSeconds(7f);
        speedometerAnimator.SetTrigger("Turun"); // Asumsi ada trigger "Turun"
        SelesaikanTugas(3);
    }

    // Langkah 4: Dipanggil oleh Tombol Pompa di Panel
    public void AktifkanPompa()
    {
        tombolPompaDiPanel.GetComponent<XRBaseInteractable>().enabled = false;
        audioSourcePompa.Play();
        StartCoroutine(ProsesAliranPipa2());
    }

    private IEnumerator ProsesAliranPipa2()
    {
        float fill = 0;
        while (fill < 1.0f)
        {
            fill += Time.deltaTime * kecepatanAliranPipa2;
            materialPipa2.SetFloat("_Fill", fill);
            yield return null;
        }
        SelesaikanTugas(4);
    }

    // Langkah 5a: Dipanggil oleh event OnValueUpdated dari Knob Suhu
    public void AturSuhuPendinginan(float nilaiPutaran)
    {
        float suhu = Mathf.Lerp(25f, 0f, nilaiPutaran); // Contoh rentang suhu 25 ke 0
        deskripsiTugasText.text = "Atur Suhu Pendinginan: " + suhu.ToString("F1") + " °C";
        if (Mathf.Abs(suhu - suhuTargetPendinginan) < 0.5f) // Cek jika sudah dekat target
        {
            knobPengaturSuhu.enabled = false;
            deskripsiTugasText.text = "Suhu Pendinginan Tercapai!";
            SelesaikanTugas(5);
        }
    }

    // Langkah 5b: Dipanggil oleh event OnValueUpdated dari Keran Keluar
    public void AturAliranSusuKeluar(float nilaiPutaran)
    {
        if (nilaiPutaran > 0.1f && !partikelSusuKeluar.isPlaying)
        {
            partikelSusuKeluar.Play();
            audioSourceSteam.Play();
        }
        else if (nilaiPutaran <= 0.1f && partikelSusuKeluar.isPlaying)
        {
            partikelSusuKeluar.Stop();
            audioSourceSteam.Stop();
        }

        if (nilaiPutaran >= 1.0f)
        {
            keranKeluarSusu.enabled = false;
            SelesaikanTugas(6);
        }
    }

    // --- Fungsi Kelulusan ---
    public void TampilkanPanelLulus() { panelLulus.SetActive(true); tombolKonfirmasiLulus.gameObject.SetActive(true); }
    public async void SelesaikanDanKembaliKeDashboard() { if (SupabaseManager.Instance != null) { await SupabaseManager.Instance.UpdateStatusLulus(); } SceneManager.LoadScene(namaSceneDashboard); }
}