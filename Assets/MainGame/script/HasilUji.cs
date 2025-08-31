using Postgrest.Models;
using Postgrest.Attributes;
using Newtonsoft.Json; // <-- TAMBAHKAN INI

public class HasilUji : BaseModel
{
    // Atribut JsonProperty memberitahu deserializer nama field di JSON
    [JsonProperty("user_id")]
    [Column("user_id")]
    public string UserId { get; set; }

    [JsonProperty("nama_karyawan")]
    [Column("nama_karyawan")]
    public string NamaKaryawan { get; set; }

    [JsonProperty("status")]
    [Column("status")]
    public string Status { get; set; }
}