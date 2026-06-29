using UnityEngine;

/// <summary>
/// Data container — pasang di tiap objek interaktif, isi via Inspector.
/// </summary>
public class ARObjectInfo : MonoBehaviour
{
    [Header("Info Pop-up")]
    public string objectName  = "Nama Objek";
    [TextArea(3, 6)]
    public string description = "Deskripsi singkat objek ini.";

    [Header("Tipe Animasi")]
    public bool   useLegacyAnimation = false;  // true khusus Buku (.glb)
    public string legacyClipName     = "Action.001";

    [Header("Float Settings")]
    public float floatHeight   = 0.12f;   // jarak naik ke kamera (world units)
    public float floatDuration = 0.35f;   // durasi naik / turun (detik)

    [Header("Paper Children (tampil saat aktif, sembunyi saat idle)")]
    public string[] paperChildNames = new string[0];
}