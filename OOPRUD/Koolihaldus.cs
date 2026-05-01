using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OOP_Rud
{
    public class Koolihaldus
    {
        private List<Isik> inimesed = new List<Isik>();

        // Olemasolev
        public void LisaInimene(Isik isik)
        {
            inimesed.Add(isik);
        }

        // Olemasolev — List
        public void LisaInimene(List<Isik> uuedInimesed)
        {
            inimesed.AddRange(uuedInimesed);
            Console.WriteLine($"Lisati {uuedInimesed.Count} inimest.");
        }

        // Harjutus 6 — massiiv
        public void LisaInimene(Isik[] massiiv)
        {
            inimesed.AddRange(massiiv);
            Console.WriteLine($"Lisati {massiiv.Length} inimest massiivist.");
        }

        // Harjutus 7 — salvesta faili
        public void SalvestaFaili(string failinimi)
        {
            StreamWriter writer = new StreamWriter(failinimi);

            foreach (var isik in inimesed)
            {
                writer.WriteLine(isik.Nimi + " - " + isik.Sünniaasta);
            }

            writer.Close();
            Console.WriteLine("Salvestatud!");
        }

        public void KuvaKõik()
        {
            Console.WriteLine("\n--- KOOLI NIMEKIRI ---");
            foreach (var isik in inimesed)
            {
                isik.Kirjelda();
            }
        }

        // Harjutus 9
        public void KuvaAinultÕpilased()
        {
            Console.WriteLine("\n--- AINULT ÕPILASED ---");

            foreach (var isik in inimesed)
            {
                if (isik is Õpilane)
                {
                    isik.Kirjelda();
                }
            }
        }

        public void Otsi(string otsitavNimi)
        {
            Console.WriteLine($"\nOtsime nime: {otsitavNimi}");
            foreach (var isik in inimesed)
            {
                if (isik.Nimi.Contains(otsitavNimi))
                    isik.Kirjelda();
            }
        }

        public void Otsi(int sünniaasta)
        {
            Console.WriteLine($"\n--- OTSINGU TULEMUSED (Sünniaasta: {sünniaasta}) ---");
            bool leitud = false;

            foreach (var isik in inimesed)
            {
                if (isik.Sünniaasta == sünniaasta)
                {
                    isik.Kirjelda();
                    leitud = true;
                }
            }

            if (!leitud)
            {
                Console.WriteLine($"Aastal {sünniaasta} sündinud isikuid nimekirjas ei ole.");
            }
        }
    }
}