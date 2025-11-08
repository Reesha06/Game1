using System;
class Program
{
    static void Main()
    {
        string nameA = "HERO";
        int hpA = 100;

        string nameB = "VILLAN";
        int hpB = 100;


// kör så länge båda har mer än 0 HP
        while (hpA > 0 && hpB > 0)  
        {
            Console.WriteLine("\n---- ===== Ny Runda ===== -----");
            Console.WriteLine($"{nameA} :{hpA}  {nameB} :{hpB} ");

            int HEROdemage = Random.Shared.Next(20);  
            hpB = hpB - HEROdemage;
            hpB = Math.Max(0, hpB);   // Se till att HP inte går under 0
            Console.WriteLine($"{nameA} gör {HEROdemage} skada på {nameB}");



            int VILLANdemage = Random.Shared.Next(20);
            hpA -= VILLANdemage;
            hpA = Math.Max(0, hpA);
            Console.WriteLine($"{nameB} gör {VILLANdemage} skada på {nameA}");
            Console.WriteLine("Tryck enter för att fortsätta spelen");
            Console.ReadLine();
        }


        Console.WriteLine("----- ===== Striden är slut===== -----");
        if (hpA <= 0 && hpB <= 0)
        {
            Console.WriteLine("OAVGJORDA");
        }
        else if (hpA <= 0)
        {
            Console.WriteLine("VILLAN VAN! Gratttttisssss");
        }

        else
        {
            
            Console.WriteLine("HERO VANN! Gratttttisssss");
        }

        Console.WriteLine("Tryck på valfri knapp för att avsluta.");
            Console.ReadKey();
        
    }




}
