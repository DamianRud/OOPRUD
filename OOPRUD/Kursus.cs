using System;

namespace OOP_Rud
{
    public class Kursus
    {
        public string Nimi { get; set; }
        public Õpetaja VastutavÕpetaja { get; set; }

        public Kursus(string nimi, Õpetaja opetaja)
        {
            Nimi = nimi;
            VastutavÕpetaja = opetaja;
        }

        public void KuvaInfo()
        {
            Console.WriteLine($"Kursus: {Nimi}, Õpetaja: {VastutavÕpetaja.Nimi}");
        }
    }
}