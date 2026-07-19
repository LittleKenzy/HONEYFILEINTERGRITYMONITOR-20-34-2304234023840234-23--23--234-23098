using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

class RansomwareTrap
{
    static string honeyFilePath = @"C:\TestCyberSec\000_rahasia_negara.txt";
    static string hashLama = "";

    static void Main()
    {
        Console.Title = "🪤 RANSOMWARE HONEY-POT TRAP";
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("==========================================================");
        Console.WriteLine("🪤             ANTI-RANSOMWARE HONEY-POT                 🪤");
        Console.WriteLine("==========================================================");
        Console.ResetColor();

        //siapkan folder dn file umpan jika blm ad
        if (!Directory.Exists(@"C:\TestCyberSec")) Directory.CreateDirectory(@"C:\TestCyberSec");
        if(!File.Exists(honeyFilePath)) File.WriteAllText(honeyFilePath, "DATA_UMPAN_SENSITIF_NEGARA_A1");

        //hitung sidik jari (hash) awal file umpan
        hashLama = HitungMD5(honeyFilePath);
        Console.WriteLine($"[INFO] File umpan aktif: {Path.GetFileName(honeyFilePath)}");
        Console.WriteLine("Radar siaga. Menunggu aktivitas enkripsi mencurigakan...\n");

        while (true)
        {
            if (File.Exists(honeyFilePath))
            {
                string hashBaru = HitungMD5(honeyFilePath);

                //jika isi file umpan berubah atau diacak ransomware
                if (hashLama != hashBaru)
                {
                    PicuAlarmDarat();
                    break;
                }
            }
            else
            {
                //jika file umpan tiba tiba dihapus / diubah namanya oleh malware 
                PicuAlarmDarat();
                break;
            }
            Thread.Sleep(500);
        }
        Console.ReadLine();
    }

    static void PicuAlarmDarat()
    {
        Console.Beep(1200, 800);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("==========================================================");
        Console.WriteLine("[🚨 EMERGENCY] RANSOMWARE ACTIVITY DETECTED ATTEMPT!");
        Console.WriteLine("[🚨 ALERT] File umpan dimodifikasi/diacak secara paksa!");
        Console.WriteLine("[ACTION] ISOLASI SISTEM! Mematikan paksa jaringan lokal...");
        Console.WriteLine("==========================================================");
        Console.ResetColor();
    }

    static string HitungMD5(string path)
    {
        using MD5 md5 = MD5.Create();
        using FileStream stream = File.OpenRead(path);
        byte[] hash = md5.ComputeHash(stream);
        return BitConverter.ToString(hash).Replace("-", "").ToLower();
    }
}