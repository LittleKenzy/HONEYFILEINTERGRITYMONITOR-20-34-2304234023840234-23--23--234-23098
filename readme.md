# 🪤 Ransomware Honey-File Trap & Integrity Monitor

Aplikasi detektor ancaman *ransomware* berbasis C# (Console Application) yang memanfaatkan teknik pertahanan **Honey-Pot (File Umpan)**. Proyek ini mensimulasikan taktik perlindungan aset data secara proaktif sebelum serangan enkripsi massal malware merusak dokumen asli di komputer.

## 💡 Cara Kerja (Honey-File Technique)
Malware jenis ransomware umumnya memindai direktori dan mengenkripsi file berdasarkan urutan abjad (alfabetis). Proyek ini memanfaatkan karakteristik tersebut dengan taktik berikut:
1. Sistem menanam file umpan rahasia dengan nama awalan alfabet teratas (`000_rahasia_negara.txt`) di folder observasi.
2. Sistem merekam sidik jari digital awal file tersebut menggunakan algoritma kriptografi **MD5**.
3. Radar memantau file umpan secara super ketat setiap 0.5 detik.
4. Jika ransomware menyerang folder tersebut, file umpan ini akan terenkripsi/berubah duluan. Detektor akan langsung mengenali perubahan nilai *hash* MD5-nya dan memicu sakelar darurat (*Kill-Switch*) untuk mengisolasi sistem sebelum file berharga lainnya ikut terinfeksi.

## 🚀 Fitur Utama
- **Exif/File Integrity Monitoring**: Memantau konsistensi isi file umpan secara *realtime* dengan presisi tinggi.
- **Automated Ransomware Mitigation**: Bertindak sebagai garis depan pertahanan (*early warning system*) sebelum malware menyebar ke seluruh disk.
- **Emergency Kill-Switch**: Simulasi isolasi jaringan lokal instant dan bunyi alarm pertahanan menggunakan instruksi internal OS.

## 📸 Tampilan Output Program

### 1. Kondisi Siaga (Radar Aktif)
```text
==========================================================
🪤             ANTI-RANSOMWARE HONEY-POT                 🪤
==========================================================
[INFO] File umpan aktif: 000_rahasia_negara.txt
Radar siaga. Menunggu aktivitas enkripsi mencurigakan...
```

### 2. Kondisi Darurat (Serangan Terdeteksi)
```text
==========================================================
[🚨 EMERGENCY] RANSOMWARE ACTIVITY DETECTED ATTEMPT!
[🚨 ALERT] File umpan dimodifikasi/diacak secara paksa!
[ACTION] ISOLASI SISTEM! Mematikan paksa jaringan lokal...
==========================================================
```

## 📸 Bukti Eksekusi Proyek

Berikut adalah tampilan visual terminal saat sistem mendeteksi adanya aktivitas enkripsi mencurigakan pada file umpan:

![Output Ransomware Trap](images/output.png)

## 🛠️ Cara Menguji Fitur Pertahanan
Untuk menguji apakah radar detektor bekerja secara nyata, ikuti langkah berikut:
1. Jalankan program ini lewat Visual Studio (`dotnet run`).
2. Buka **File Explorer** komputer kamu dan masuk ke direktori folder: `C:\TestCyberSec`.
3. Cari file umpan bernama `000_rahasia_negara.txt` lalu buka menggunakan aplikasi Notepad biasa.
4. Ubah atau tambahkan teks apa saja di dalamnya, kemudian tekan **Save (Simpan)**.
5. Terminal C# kamu akan langsung mendeteksi perubahan tersebut dalam hitungan milidetik, membunyikan alarm *Beep*, dan menampilkan indikator status darurat berwarna merah.

## ⚖️ Lisensi
Proyek ini dibuat murni untuk tujuan edukasi, riset arsitektur malware, dan pemahaman strategi pertahanan siber (*Defensive Cyber Security*). Bebas digunakan dan dimodifikasi untuk kebutuhan portofolio personal.
