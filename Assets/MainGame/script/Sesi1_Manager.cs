using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Sesi1_Manager : MonoBehaviour
{
    // --- Variabel Sesi 1 (Tidak Diubah) ---
    [Header("Sesi 1: APD")]
    public Toggle toggleTopi, toggleMasker, toggleSarungTangan, toggleSepatu;
    public Toggle tombolNext;
    public GameObject[] objekUntukSesi1;
    public float jedaKunciDetik = 1.0f;
    private bool topiTerpasang, maskerTerpasang, sarungTanganKiriTerpasang, sarungTanganKananTerpasang, sepatuKiriTerpasang, sepatuKananTerpasang;

    // --- Variabel Sesi 2 (Diperbarui) ---
    [Header("Sesi 2: Mesin")]
    public GameObject[] objekUntukSesi2;
    public Toggle[] tugasToggles; // Array untuk semua toggle tugas
    public TextMeshProUGUI deskripsiTugasText;
    public string[] daftarDeskripsiTugas; // Harus sesuai jumlahnya dengan tugasToggles + 1 deskripsi awal
    public GameObject tombolStartMesin1; // Tombol fisik 3D pertama
    public GameObject tombolStartMesin2; // Tombol fisik 3D kedua
    public Button tombolFinish; // Tombol Finish yang muncul di akhir

    [Header("UI Kelulusan")]
    public GameObject panelLulus;
    public Button tombolKonfirmasiLulus; // Tombol di dalam panel lulus

    [Header("Pengaturan Scene")]
    public string namaSceneDashboard = "Dashboard";

    void Start()
    {
        // Inisialisasi Sesi 1
        toggleTopi.isOn = false; toggleMasker.isOn = false; toggleSarungTangan.isOn = false; toggleSepatu.isOn = false;
        tombolNext.isOn = false; tombolNext.interactable = false;
        tombolNext.GetComponent<Image>().color = Color.gray;

        // Inisialisasi Sesi 2
        foreach (GameObject obj in objekUntukSesi2) { obj.SetActive(false); }
        tombolFinish.gameObject.SetActive(false);
        panelLulus.SetActive(false); // Pastikan panel lulus dan tombol di dalamnya mati
        tombolKonfirmasiLulus.gameObject.SetActive(false);
        if (daftarDeskripsiTugas.Length > 0) deskripsiTugasText.text = daftarDeskripsiTugas[0];
        foreach (var toggle in tugasToggles) { toggle.isOn = false; }
    }

    // --- Fungsi Sesi 1 (Tidak Diubah) ---
    public void KunciObjekSaatTerpasang(SelectEnterEventArgs args) { StartCoroutine(KunciDenganJeda(args.interactableObject)); }
    private IEnumerator KunciDenganJeda(IXRSelectInteractable obj) { yield return new WaitForSeconds(jedaKunciDetik); if (obj != null && obj.transform != null) { var grabInteractable = obj.transform.GetComponent<XRGrabInteractable>(); if (grabInteractable != null) { grabInteractable.enabled = false; } } }
    public void TopiTerpasang() { if (topiTerpasang) return; topiTerpasang = true; toggleTopi.isOn = true; CekSemuaAPD(); }
    public void MaskerTerpasang() { if (maskerTerpasang) return; maskerTerpasang = true; toggleMasker.isOn = true; CekSemuaAPD(); }
    public void SarungTanganKiriTerpasang() { if (sarungTanganKiriTerpasang) return; sarungTanganKiriTerpasang = true; if (sarungTanganKananTerpasang) toggleSarungTangan.isOn = true; CekSemuaAPD(); }
    public void SarungTanganKananTerpasang() { if (sarungTanganKananTerpasang) return; sarungTanganKananTerpasang = true; if (sarungTanganKiriTerpasang) toggleSarungTangan.isOn = true; CekSemuaAPD(); }
    public void SepatuKiriTerpasang() { if (sepatuKiriTerpasang) return; sepatuKiriTerpasang = true; if (sepatuKananTerpasang) toggleSepatu.isOn = true; CekSemuaAPD(); }
    public void SepatuKananTerpasang() { if (sepatuKananTerpasang) return; sepatuKananTerpasang = true; if (sepatuKiriTerpasang) toggleSepatu.isOn = true; CekSemuaAPD(); }
    private void CekSemuaAPD() { if (topiTerpasang && maskerTerpasang && sarungTanganKiriTerpasang && sarungTanganKananTerpasang && sepatuKiriTerpasang && sepatuKananTerpasang) { tombolNext.interactable = true; tombolNext.GetComponent<Image>().color = Color.blue; } }
    public void LanjutkanKeSesi2() { if (tombolNext.interactable) { foreach (GameObject obj in objekUntukSesi1) { obj.SetActive(false); } foreach (GameObject obj in objekUntukSesi2) { obj.SetActive(true); } } }

    // --- FUNGSI-FUNGSI BARU UNTUK SESI 2 (DIPERBARUI) ---

    // Dipanggil oleh tombol fisik 3D pertama
    public void TekanTombolStart1()
    {
        tombolStartMesin1.GetComponent<XRBaseInteractable>().enabled = false;
        SelesaikanTugas(0); // Menyelesaikan tugas di indeks 0
    }

    // Dipanggil oleh tombol fisik 3D kedua
    public void TekanTombolStart2()
    {
        tombolStartMesin2.GetComponent<XRBaseInteractable>().enabled = false;
        SelesaikanTugas(1); // Menyelesaikan tugas di indeks 1
    }

    // Fungsi generik untuk menyelesaikan tugas berdasarkan indeksnya
    private void SelesaikanTugas(int tugasIndex)
    {
        if (tugasIndex < tugasToggles.Length)
        {
            tugasToggles[tugasIndex].isOn = true;
            deskripsiTugasText.text = daftarDeskripsiTugas[tugasIndex + 1];
            CekSemuaTugasSelesai(); // Cek apakah semua tugas sudah selesai
        }
    }

    // Fungsi baru untuk mengecek semua toggle tugas
    private void CekSemuaTugasSelesai()
    {
        foreach (var toggle in tugasToggles)
        {
            if (!toggle.isOn)
            {
                return; // Jika ada satu saja yang belum selesai, hentikan fungsi
            }
        }

        // Jika loop selesai (artinya semua toggle.isOn == true)
        Debug.Log("Semua tugas mesin selesai! Tombol Finish muncul.");
        tombolFinish.gameObject.SetActive(true);
    }

    // Dipanggil oleh tombol "Finish"
    public void TampilkanPanelLulus()
    {
        panelLulus.SetActive(true);
        tombolKonfirmasiLulus.gameObject.SetActive(true);
    }

    // Dipanggil oleh tombol "Confirm" di panel lulus
    public async void SelesaikanDanKembaliKeDashboard()
    {
        // UPDATE STATUS DI SUPABASE
        if (SupabaseManager.Instance != null)
        {
            await SupabaseManager.Instance.UpdateStatusLulus();
        }
        else
        {
            Debug.LogError("SupabaseManager tidak ditemukan!");
        }

        // Langsung pindah scene ke Dashboard
        SceneManager.LoadScene(namaSceneDashboard);
    }
}