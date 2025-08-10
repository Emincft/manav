using System;

class Manav
{
    static void Main()
    {
        string elma = "Elma";
        string armut = "Armut";
        string muz = "Muz";
        string kiraz = "Kiraz";

        int toptanciElma = 100;
        int toptanciArmut = 50;
        int toptanciMuz = 30;

        int satisElma = 0;
        int satisArmut = 0;
        int satisMuz = 0;

        int stokElma = 0;
        int stokArmut = 0;
        int stokMuz = 0;

        Console.WriteLine("=== Toptancı Konuşuyor ===");
        Console.WriteLine(elma + " kilo " + toptanciElma + " TL");
        Console.WriteLine(armut + " kilo " + toptanciArmut + " TL");
        Console.WriteLine(muz + " kilo " + toptanciMuz + " TL");
        Console.WriteLine(kiraz + " elimizde yok");

        Console.WriteLine("\n=== Senin Alışın ===");

        Console.WriteLine(elma + " için:");
        Console.Write("Satış fiyatı: ");
        satisElma = Convert.ToInt32(Console.ReadLine());
        Console.Write("Kaç kilo alacaksın? ");
        stokElma = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("\n" + armut + " için:");
        Console.Write("Satış fiyatı: ");
        satisArmut = Convert.ToInt32(Console.ReadLine());
        Console.Write("Kaç kilo alacaksın? ");
        stokArmut = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("\n" + muz + " için:");
        Console.Write("Satış fiyatı: ");
        satisMuz = Convert.ToInt32(Console.ReadLine());
        Console.Write("Kaç kilo alacaksın? ");
        stokMuz = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("\n=== Satış Başladı ===");

        while (true)
        {
            Console.WriteLine("\nÜrünler:");
            
            Console.WriteLine("1. " + elma + " - Toptancı: " + toptanciElma + " TL/kg - Satış: " + satisElma + " TL/kg - Stok: " + stokElma);
            
            Console.WriteLine("2. " + armut + " - Toptancı: " + toptanciArmut + " TL/kg - Satış: " + satisArmut + " TL/kg - Stok: " + stokArmut);
            
            Console.WriteLine("3. " + muz + " - Toptancı: " + toptanciMuz + " TL/kg - Satış: " + satisMuz + " TL/kg - Stok: " + stokMuz);
            
            Console.WriteLine("4. " + kiraz + " - Stok: 0 (Yok)");

            Console.Write("Seçim yap (çıkmak için q): ");
            string secim = Console.ReadLine();

            if (secim == "q")
            {
                Console.WriteLine("Program bitti.");
                break;
            }

            if (secim == "1")
            {
                Console.Write("Kaç kilo satılacak? ");
                int kilo = Convert.ToInt32(Console.ReadLine());

                if (kilo <= stokElma)
                {
                    stokElma -= kilo;
                    int kazanc = kilo * satisElma;
                    Console.WriteLine(kilo + " kilo " + elma + " satıldı! Kazanç: " + kazanc + " TL");
                }
                else
                {
                    Console.WriteLine("Yeterli stok yok!");
                }
            }
            else if (secim == "2")
            {
                Console.Write("Kaç kilo satılacak? ");
                int kilo = Convert.ToInt32(Console.ReadLine());

                if (kilo <= stokArmut)
                {
                    stokArmut -= kilo;
                    int kazanc = kilo * satisArmut;
                    Console.WriteLine(kilo + " kilo " + armut + " satıldı! Kazanç: " + kazanc + " TL");
                }
                else
                {
                    Console.WriteLine("Yeterli stok yok!");
                }
            }
            else if (secim == "3")
            {
                Console.Write("Kaç kilo satılacak? ");
                int kilo = Convert.ToInt32(Console.ReadLine());

                if (kilo <= stokMuz)
                {
                    stokMuz -= kilo;
                    int kazanc = kilo * satisMuz;
                    Console.WriteLine(kilo + " kilo " + muz + " satıldı! Kazanç: " + kazanc + " TL");
                }
                else
                {
                    Console.WriteLine("Yeterli stok yok!");
                }
            }
            else if (secim == "4")
            {
                Console.WriteLine("Kardeş elimizde kalmadı, haftaya gel.");
            }
            else
            {
                Console.WriteLine("Geçersiz seçim!");
            }
        }
    }
}
