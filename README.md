# AR Alat-Alat Tulis

Aplikasi **Augmented Reality** edukatif yang menampilkan model 3D alat-alat tulis (buku, pensil, pulpen, penghapus, tempat pensil) di atas marker gambar. Saat objek di-tap, objek membesar, naik mendekat ke kamera, memutar animasi, dan menampilkan kartu informasi. Dibangun dengan Unity + Vuforia. Proyek mata kuliah Augmented Reality.

## 📸 Tampilan Aplikasi

| Beranda | Panduan Cara Pakai | Image Target (Marker) |
|:---:|:---:|:---:|
| ![Beranda](docs/home.jpg) | ![Cara Pakai](docs/cara-pakai.jpg) | ![Image Target](docs/image-target.jpg) |

**Semua objek 3D muncul ketika marker di-scan kamera:**

![Objek 3D muncul](docs/objek-muncul.jpg)

### Interaksi objek — tap untuk memperbesar & memutar animasi

| Pensil | Pulpen | Penghapus | Tempat Pensil |
|:---:|:---:|:---:|:---:|
| ![Pensil](docs/animasi-pensil.jpg) | ![Pulpen](docs/animasi-pulpen.jpg) | ![Penghapus](docs/animasi-penghapus.jpg) | ![Tempat Pensil](docs/animasi-tempat-pensil.jpg) |

### Animasi buku — membuka halaman secara bertahap

| 1 | 2 | 3 | 4 | Halaman akhir |
|:---:|:---:|:---:|:---:|:---:|
| ![Buku 1](docs/buku-1.jpg) | ![Buku 2](docs/buku-2.jpg) | ![Buku 3](docs/buku-3.jpg) | ![Buku 4](docs/buku-4.jpg) | ![Buku 5](docs/buku-5.jpg) |

## Fitur Utama

- **Image target tracking** menggunakan Vuforia (marker `Alat_Alat_Tulis`).
- **Interaksi tap**: ketuk objek 3D untuk mengaktifkan — objek membesar 2.5x, naik, dan memutar animasi.
- **Dua sistem animasi**: Legacy Animation (untuk buku dengan halaman terbuka) dan Mecanim Animator (untuk pensil, pulpen, penghapus, tempat pensil).
- **Kartu informasi** (nama + deskripsi) muncul saat objek aktif, dengan tombol tutup.
- **Halaman beranda** dengan tombol Mulai dan panduan Cara Pakai.

## Teknologi

| Aspek | Detail |
|---|---|
| Engine | Unity 2022.3.62f3 (LTS) |
| Bahasa | C# |
| AR SDK | Vuforia Engine |
| Input | Unity New Input System (EnhancedTouch) |
| Target | Android / iOS (mobile AR) |

## Struktur Script

```
Assets/Scripts/
├── ARStateManager.cs    # Singleton; deteksi tap (mouse di editor, touch di device) via raycast
├── ARObjectInteraction → ObjectInteraction.cs  # Aktivasi objek: scale, float, animasi, visibilitas kertas
├── ARObjectInfo.cs      # Data objek (nama, deskripsi, parameter animasi) — diisi via Inspector
├── ARUIManager.cs       # Singleton; menampilkan/menyembunyikan kartu info
└── HomePageManager.cs   # Navigasi beranda & panel bantuan
```

Scene: `Assets/Scenes/HomePage.unity` (menu) dan `SampleScene.unity` (AR utama).

## Cara Menjalankan

1. Buka proyek dengan **Unity 2022.3.62f3** (LTS) melalui Unity Hub.
2. Pastikan paket **Vuforia Engine** terpasang (Package Manager) dan masukkan **Vuforia License Key** di konfigurasi Vuforia (`Window → Vuforia Configuration`).
3. Marker/database target sudah tersedia di `Assets/StreamingAssets/Vuforia/`.
4. Untuk uji di perangkat: `File → Build Settings → Android`, pasang Android Build Support + SDK/NDK, lalu Build & Run.
5. Arahkan kamera ke marker `Alat_Alat_Tulis` untuk memunculkan objek 3D, lalu ketuk objek untuk berinteraksi.

## Catatan Teknis

- `ARStateManager` mengabaikan tap yang mengenai elemen UI (cek `EventSystem`) agar tombol tidak ikut memicu raycast objek.
- Coroutine animasi dihentikan sebelum dimulai ulang (`StopCoroutine`) untuk mencegah konflik aktif/non-aktif.
- `ObjectInteraction` melakukan caching nama child "kertas" dan memberi peringatan di Console bila child tidak ditemukan, sehingga aman terhadap konfigurasi yang kurang lengkap.

## Kemungkinan Pengembangan

- Menambah lebih banyak objek 3D dan marker.
- Menambahkan narasi audio per objek.
- Mode multi-target (beberapa objek dikenali sekaligus).
