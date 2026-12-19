using System;

class Program
{
    static int[] nilaiMahasiswa = { 85, 90, 78, 88, 95 };

    static void tampilNilai()
    {
        Console.WriteLine("Daftar Nilai Mahasiswa:");

        foreach (int nilai in nilaiMahasiswa)
        {
            Console.WriteLine(nilai);
        }
    }

    static double hitungRataRata(int[] nilai)
    {
        double total = 0;

        foreach (int angka in nilai)
        {
            total += angka;
        }

        return total / nilai.Length;
    }

    static void Main(string[] args)
    {
        try
        {
            tampilNilai();

            double rataRata = hitungRataRata(nilaiMahasiswa);

            Console.WriteLine();
            Console.WriteLine("Rata-rata Nilai: " +
                rataRata.ToString("0.0"));
        }
        catch (Exception)
        {
            Console.WriteLine("Terjadi kesalahan pada program!");
        }
    }
}
