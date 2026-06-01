using System;
using System.Collections.Generic;

namespace ManipulasiDataList
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Membuat List awal
            List<string> hewan = new List<string> { "ayam", "ikan", "kambing", "sapi", "kuda" };
            TampilkanList("List Awal", hewan);

            // 2. Ayam diubah menjadi Burung
            int indexAyam = hewan.IndexOf("ayam");
            if (indexAyam != -1) 
            {
                hewan[indexAyam] = "Burung";
            }
            TampilkanList("Setelah 'ayam' diubah menjadi 'Burung'", hewan);

            // 3. Kambing diubah jadi Domba
            int indexKambing = hewan.IndexOf("kambing");
            if (indexKambing != -1) 
            {
                hewan[indexKambing] = "Domba";
            }
            TampilkanList("Setelah 'kambing' diubah menjadi 'Domba'", hewan);

            // 4. Tambahkan data “Merak” dan “Kakaktua”
            // Menggunakan AddRange untuk menambahkan beberapa data sekaligus
            hewan.AddRange(new string[] { "Merak", "Kakaktua" });
            TampilkanList("Setelah ditambahkan 'Merak' dan 'Kakaktua'", hewan);

            // 5. Ubah data ikan menjadi urutan paling pertama
            int indexIkan = hewan.IndexOf("ikan");
            if (indexIkan != -1)
            {
                // Hapus ikan dari posisi lamanya terlebih dahulu
                hewan.RemoveAt(indexIkan);
                // Masukkan kembali ikan ke index 0 (paling pertama)
                hewan.Insert(0, "ikan");
            }
            TampilkanList("Setelah 'ikan' dipindah ke urutan paling pertama (Hasil Akhir)", hewan);
            
            Console.ReadLine(); // Menahan console agar tidak langsung tertutup
        }

        // Fungsi bantuan untuk mencetak List dengan format [ "item1" , "item2" ]
        static void TampilkanList(string pesan, List<string> list)
        {
            Console.WriteLine(pesan + " adalah:");
            Console.WriteLine($"[ \"{string.Join("\" , \"", list)}\" ]\n");
        }
    }
}