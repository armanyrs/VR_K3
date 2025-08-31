using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AuthUIManager : MonoBehaviour
{
    [Header("Panel")]
    public GameObject loginPanel;
    public GameObject registerPanel;
    public GameObject loadingPanel;

    [Header("Input Fields Register")]
    public TMP_InputField namaRegisterField;
    public TMP_InputField emailRegisterField;
    public TMP_InputField passwordRegisterField;

    [Header("Input Fields Login")]
    public TMP_InputField emailLoginField;
    public TMP_InputField passwordLoginField;

    [Header("Tombol")]
    public Button registerButton;
    public Button loginButton;

    [Header("UI Feedback")]
    public TMP_Text feedbackText;

    [Header("Pengaturan Scene")]
    public string namaSceneDashboard = "Dashboard"; // Pastikan nama scene dashboard benar

    void Start()
    {
        // Tampilkan panel login di awal
        ShowLoginPanel();
        loadingPanel.SetActive(false);
        feedbackText.text = "";
    }

    public void ShowLoginPanel()
    {
        loginPanel.SetActive(true);
        registerPanel.SetActive(false);
    }

    public void ShowRegisterPanel()
    {
        loginPanel.SetActive(false);
        registerPanel.SetActive(true);
    }

    public async void OnRegisterButtonClicked()
    {
        SetLoading(true);
        feedbackText.text = "";

        string nama = namaRegisterField.text;
        string email = emailRegisterField.text;
        string password = passwordRegisterField.text;

        string errorMessage = await SupabaseManager.Instance.RegisterUser(email, password, nama);

        SetLoading(false);
        if (errorMessage == null)
        {
            feedbackText.text = "Registrasi berhasil! Silakan login.";
            ShowLoginPanel();
        }
        else
        {
            feedbackText.text = "Error: " + errorMessage;
        }
    }

    public async void OnLoginButtonClicked()
    {
        SetLoading(true);
        feedbackText.text = "";

        string email = emailLoginField.text;
        string password = passwordLoginField.text;

        string errorMessage = await SupabaseManager.Instance.LoginUser(email, password);

        SetLoading(false);
        if (errorMessage == null)
        {
            // Pindah ke scene Dashboard setelah login berhasil
            SceneManager.LoadScene(namaSceneDashboard);
        }
        else
        {
            feedbackText.text = "Error: " + errorMessage;
        }
    }

    private void SetLoading(bool isLoading)
    {
        loadingPanel.SetActive(isLoading);
        loginButton.interactable = !isLoading;
        registerButton.interactable = !isLoading;
    }
}