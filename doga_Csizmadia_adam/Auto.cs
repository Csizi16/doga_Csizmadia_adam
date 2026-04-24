using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace doga_Csizmadia_adam
{
    internal class Auto
    {
        public Auto(string marka, string tipus, int gyartasi_ev, double uzemanyagfogyasztas, int megtettkilometer_szam)
        {
            Marka = marka;
            Tipus = tipus;
            Gyartasi_ev = gyartasi_ev;
            Uzemanyagfogyasztas = uzemanyagfogyasztas;
            Megtettkilometer_szam = megtettkilometer_szam;
        }

        public string Marka { get; set; }
        public string Tipus { get; set; }
        public int Gyartasi_ev { get; set; }
        public double Uzemanyagfogyasztas { get; set; }
        public int Megtettkilometer_szam { get; set; }

        public int eletkor()
        {
            return DateTime.Now.Year - Gyartasi_ev;
        }

        public double uzemanyag_felhasznalas()
        {
            return (Megtettkilometer_szam/100)* Uzemanyagfogyasztas;
        }

        public double atlagfogyasztas_kmre()
        {
            return Uzemanyagfogyasztas / 100;
        }

        public void osszes_adat()
        {
            Console.WriteLine("\nAutó adatai:");
            Console.WriteLine($"\nMárka: {Marka}");
            Console.WriteLine($"Tipus: {Tipus}");
            Console.WriteLine($"Gyártási év: {Gyartasi_ev}");
            Console.WriteLine($"Életkor {(eletkor())} év");
            Console.WriteLine($"Fogyasztás: {Uzemanyagfogyasztas} L/100km");
            Console.WriteLine($"Megtett kilométer: {Megtettkilometer_szam}");
            Console.WriteLine($"Összesen felhasznált üzemanyag: {uzemanyag_felhasznalas()} Liter");
            Console.WriteLine($"Átlagos fogyasztás 1km-re: {atlagfogyasztas_kmre():F4} Liter/km");
        }
    }
    
    
    
   

    
    

}
