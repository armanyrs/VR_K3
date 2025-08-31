using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DashboardController : MonoBehaviour
{
    [Header("Komponen UI")]
    public TMP_Text usernameDisplayText;
    public TMP_Text statusDisplayText;
    public Button logoutButton;
    public GameObject dashboardPanel;
    public GameObject loadingPanel; // Panel untuk menampilkan tulisan "Loading..."

    [Header("Pengaturan Scene")]
    public string namaSceneLogin = "SceneLogin"; // Pastikan nama scene login benar

    async void Start()
    {
        // Cek dulu apakah SupabaseManager ada
        if (SupabaseManager.Instance == null)
        {
            Debug.LogError("SupabaseManager tidak ditemukan! Kembali ke Scene Login.");
            SceneManager.LoadScene(namaSceneLogin);
            return;
        }

        // Cek apakah ada user yang sedang login
        if (SupabaseManager.Instance.Client.Auth.CurrentUser == null)
        {
            SceneManager.LoadScene(namaSceneLogin);
            return;
        }

        loadingPanel.SetActive(true);
        dashboardPanel.SetActive(false);

        // Ambil data dari database
        var hasilUji = await SupabaseManager.Instance.GetHasilUji();

        loadingPanel.SetActive(false);
        dashboardPanel.SetActive(true);

        if (hasilUji != null)
        {
            usernameDisplayText.text = hasilUji.NamaKaryawan;
            statusDisplayText.text = hasilUji.Status;
        }
        else
        {
            // Jika data tidak ditemukan (misal user baru)
            usernameDisplayText.text = "Data tidak ditemukan";
            statusDisplayText.text = "Belum Lulus error";
        }
    }

    public async void Logout()
    {
        await SupabaseManager.Instance.LogoutUser();
        SceneManager.LoadScene(namaSceneLogin);
    }
}