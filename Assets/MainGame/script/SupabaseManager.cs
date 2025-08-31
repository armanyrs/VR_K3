using UnityEngine;
using Supabase;
using System.Threading.Tasks;
using System.Collections.Generic;
using Postgrest.Models;
using Postgrest.Attributes;
using Supabase.Gotrue;

public class SupabaseManager : MonoBehaviour
{
    public static SupabaseManager Instance { get; private set; }

    [Header("Pengaturan Supabase")]
    [SerializeField] private string supabaseUrl = "URL_SUPABASE_ANDA";
    [SerializeField] private string supabaseAnonKey = "ANON_KEY_ANDA";

    public Supabase.Client Client { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        var options = new Supabase.SupabaseOptions
        {
            AutoRefreshToken = true,
            AutoConnectRealtime = true
        };

        Client = new Supabase.Client(supabaseUrl, supabaseAnonKey, options);
    }

    // Fungsi untuk mendaftarkan user baru. Pembuatan data di 'hasil_uji' diurus oleh Trigger di Supabase.
    public async Task<string> RegisterUser(string email, string password, string nama)
    {
        try
        {
            var options = new SignUpOptions
            {
                Data = new Dictionary<string, object> { { "display_name", nama } }
            };
            await Client.Auth.SignUp(email, password, options);
            return null; // Sukses
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error Register: " + ex.Message);
            return ex.Message;
        }
    }

    // Fungsi untuk login
    public async Task<string> LoginUser(string email, string password)
    {
        try
        {
            await Client.Auth.SignIn(email, password);
            return null;
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error Login: " + ex.Message);
            return ex.Message;
        }
    }

    // Fungsi untuk mengambil data hasil uji milik user yang sedang login
    public async Task<HasilUji> GetHasilUji()
    {
        if (Client.Auth.CurrentUser == null) return null;

        try
        {
            var response = await Client.Rpc("get_my_hasil_uji", null);
            if (!string.IsNullOrEmpty(response.Content) && response.Content != "[]")
            {
                var hasil = Newtonsoft.Json.JsonConvert.DeserializeObject<List<HasilUji>>(response.Content);
                if (hasil != null && hasil.Count > 0)
                {
                    return hasil[0];
                }
            }
            return null;
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Gagal memanggil RPC get_my_hasil_uji: " + ex.Message);
            return null;
        }
    }

    // Fungsi untuk mengupdate status menjadi "Lulus"
    public async Task UpdateStatusLulus()
    {
        if (Client.Auth.CurrentUser == null) return;

        try
        {
            await Client.Rpc("update_my_status_lulus", null);
            Debug.Log("Sukses memanggil RPC update_my_status_lulus.");
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Gagal memanggil RPC update_my_status_lulus: " + ex.Message);
        }
    }

    // Fungsi untuk logout
    public async Task LogoutUser()
    {
        await Client.Auth.SignOut();
    }
}