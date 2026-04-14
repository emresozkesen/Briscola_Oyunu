using System;
using System.Collections;

class Program
{
    static void Main()
    {
        BriscolaGame game = new BriscolaGame();
        game.StartGame();
    }
}

public class BriscolaGame
{
    public ArrayList kartlar;
    public ArrayList puanlar;
    public ArrayList oyuncular;
    public ArrayList oyuncuPuanlariListesi;
    public string kozKart;

    public BriscolaGame()
    {
        kartlar = new ArrayList();
        puanlar = new ArrayList();
        oyuncuPuanlariListesi = new ArrayList();

        
        for (int i = 0; i < 8; i++)
        {
            kartlar.Add("1");
            kartlar.Add("3");
            kartlar.Add("8");
            kartlar.Add("9");
            kartlar.Add("10");
            kartlar.Add("2");
            kartlar.Add("4");
            kartlar.Add("5");
            kartlar.Add("6");
            kartlar.Add("7");

            puanlar.Add(11);  // 1 (As)
            puanlar.Add(10);  // 3
            puanlar.Add(7);   // 8 (Kral)
            puanlar.Add(6);   // 9 (At)
            puanlar.Add(5);   // 10 (Vale)
            puanlar.Add(0);   // 2
            puanlar.Add(0);   // 4
            puanlar.Add(0);   // 5
            puanlar.Add(0);   // 6
            puanlar.Add(0);   // 7
        }

       
        Random rastgele = new Random();
        int kozIndex = rastgele.Next(0, kartlar.Count);
        kozKart = (string)kartlar[kozIndex];

        oyuncular = new ArrayList() { "Yunus", "Emre", "Serdar", "Songül", "Kaan", "Sabri" };

        
        foreach (var _ in oyuncular)
        {
            oyuncuPuanlariListesi.Add(0);
        }
    }

    Random rastgele = new Random();

    public void StartGame()
    {
        Console.WriteLine($" KOZ KART: {kozKart}\n");

        for (int tur = 1; tur <= 4; tur++)
        {
            Console.WriteLine($" {tur}. Tur Başlıyor!\n");

            for (int i = 0; i < oyuncular.Count; i++)
            {
                ArrayList oyuncuKartlari = new ArrayList();
                int oyuncuPuanlari = 0;
                bool kozOynadi = false;

                for (int j = 0; j < 3; j++)
                {
                    int randomIndex = rastgele.Next(0, kartlar.Count);
                    string secilenKart = (string)kartlar[randomIndex];
                    int kartPuan = (int)puanlar[randomIndex];

                    oyuncuKartlari.Add(secilenKart);
                    oyuncuPuanlari += kartPuan;

                    if (secilenKart == kozKart)
                    {
                        oyuncuPuanlari += 3; 
                        kozOynadi = true;
                    }

                    kartlar.RemoveAt(randomIndex);
                    puanlar.RemoveAt(randomIndex);
                }

               
                if (kozOynadi)
                { 
                    Console.WriteLine($" {oyuncular[i]}'ın Kartları: {string.Join(", ", oyuncuKartlari.ToArray())} - Puanı: {oyuncuPuanlari} (KOZ OYNADI! +3 EKSTRA PUAN)");
                }
                else
                {
                    Console.WriteLine($" {oyuncular[i]}'ın Kartları: {string.Join(", ", oyuncuKartlari.ToArray())} - Puanı: {oyuncuPuanlari}");
                }

                oyuncuPuanlariListesi[i] = (int)oyuncuPuanlariListesi[i] + oyuncuPuanlari;
            }

            Console.WriteLine("\n Tur Sonu Puan Durumu:");
            for (int i = 0; i < oyuncular.Count; i++)
            {
                Console.WriteLine($" {oyuncular[i]}: {oyuncuPuanlariListesi[i]} Puan");
            }

            Console.WriteLine("\n" + new string('-', 30) + "\n");
        }

        
        int maxPuan = -1;
        string kazanan = "";
        for (int i = 0; i < oyuncular.Count; i++)
        {
            if ((int)oyuncuPuanlariListesi[i] > maxPuan)
            {
                maxPuan = (int)oyuncuPuanlariListesi[i];
                kazanan = oyuncular[i].ToString();
            }
        }

        Console.WriteLine($" Oyun Sonucu: Kazanan {kazanan} - Puanı: {maxPuan}");
       
    }
}
















































































