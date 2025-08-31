using UnityEngine;
using UnityEngine.SceneManagement; // Wajib ada untuk mengelola scene

public class SceneLoader : MonoBehaviour
{
    // Fungsi ini akan kita panggil dari tombol di UI
    // 'sceneName' adalah nama file scene yang ingin kita tuju
    public void LoadScene(string sceneName)
    {
        // Cek dulu apakah nama scene-nya tidak kosong
        if (!string.IsNullOrEmpty(sceneName))
        {
            // Memuat scene berdasarkan nama yang diberikan
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("Nama Scene tidak boleh kosong!");
        }
    }
}