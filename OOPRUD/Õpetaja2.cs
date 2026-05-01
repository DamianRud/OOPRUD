using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Rud
{
    public class Õpetaja2 : Isik
    {

        public override void Kirjelda()
        {
            Console.WriteLine($"Õpetaja: {Nimi}, Palk: {CalculatorPalk()}");
        }

        public string Nimi { get; set; }
        public double Palk { get; set; }

        public Õpetaja2(string nimi, double palk)
        {
            Nimi = nimi;
            Palk = palk;
        }

        public virtual double CalculatorPalk()
        {
            return Palk;
        }
    }
}


