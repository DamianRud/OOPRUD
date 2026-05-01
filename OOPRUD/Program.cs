using OOP_Rud;
using OOPRUD;
using System.IO;
using System.Numerics;
using static OOP_Rud.Enum;
using static OOP_Rud.ITööline;

namespace OOP_Rud
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Isik inimene1 = new Isik();
            inimene1.Nimi = "Mati";
            inimene1.Sünniaasta = 2009;
            inimene1.Tervita();

            Õpetaja õpetaja1 = new Õpetaja();
            õpetaja1.Nimi = "Eve";
            õpetaja1.Sünniaasta = 1980;
            õpetaja1.Aine = "Matemaatika";
            õpetaja1.Õpeta();

            Console.WriteLine("---Õpilase andmed---");
            Õpilane õpilane1 = new Õpilane();
            õpilane1.Nimi = "Markus";
            õpilane1.Sünniaasta = 2008;
            õpilane1.Kool = "Kutseharridus";

            Console.WriteLine("=====DIREKTOR=====");
            Õpetaja2 opetaja = new Õpetaja2("Jaan Tamm", 1200.0);
            Direktor director = new Direktor("Mari Maasikas", 2000.0, 500.0);
            Console.WriteLine($"Õpetaja: {opetaja.Nimi} - Palk: {opetaja.CalculatorPalk()}");
            Console.WriteLine($"Direktor: {director.Nimi} - Palk: {director.CalculatorPalk()}");
            Console.ReadKey();

            Console.WriteLine("=====ÕPELASED======");
            Õpilane heaOpilane = new Õpilane();
            heaOpilane.Nimi = "Daniil";
            heaOpilane.KeskmineHinne = 4.0;
            heaOpilane.puudumised = 10;
            heaOpilane.KasOnsotsTõend = true;

            Õpilane pahaOpilane = new Õpilane();
            pahaOpilane.Nimi = "Artjom";
            pahaOpilane.KeskmineHinne = 3.8;
            pahaOpilane.puudumised = 35;
            pahaOpilane.KasOnsotsTõend = true;

            Console.WriteLine($"{heaOpilane.Nimi}  toetus: {heaOpilane.ArvutaPalk()} EUR");
            Console.WriteLine($"{pahaOpilane.Nimi} toetus: {pahaOpilane.ArvutaPalk()} EUR");
            Console.ReadKey();

            List<ITööline> palgasaajad = new List<ITööline>();

            Õpilane mati = new Õpilane();
            mati.Nimi = "Mati";
            mati.KeskmineHinne = 4.0;

            Õpilane kadi = new Õpilane { Nimi = "Kadi", Klass = 11, Kool = "Kutsehariduskeskus", KeskmineHinne = 4.0 };
            Õpilane jüri = new Õpilane { Nimi = "jüri", Klass = 12, Kool = "Kutsehariduskeskus", KeskmineHinne = 4.4 };
            Õpilane olga = new Õpilane("olga", "TTHK", 9, 2006);

            Õpetaja peeter = new Õpetaja { Nimi = "Peeter", Aine = "C#", Tunnitasu = 25, Tunnidkuus = 60 };
            Õpetaja Anna = new Õpetaja { Nimi = "Anna", Aine = "Python", Tunnitasu = 25, Tunnidkuus = 60 };

            palgasaajad.AddRange(new ITööline[] { mati, kadi, jüri, Anna, peeter });

            Random rnd = new Random();
            string[] nimed = { "Maria", "Kati", "Juhan", "Anna", "Siim" };
            for (int i = 0; i < nimed.Length; i++)
            {
                Õpilane õpilane = new Õpilane
                {
                    Nimi = nimed[rnd.Next(nimed.Length)],
                    Klass = rnd.Next(1, 13),
                    Kool = "THK",
                    KeskmineHinne = rnd.NextDouble() * 5,
                    puudumised = rnd.Next(0, 350),
                    KasOnsotsTõend = rnd.Next(0, 2) == 1
                };
                palgasaajad.Add(õpilane);
            }

            Console.WriteLine("--- Väljamaksed ---");
            foreach (ITööline tooline in palgasaajad)
            {
                Isik isik = tooline as Isik;
                Console.WriteLine($"{tooline.ArvutaPalk()} eurot. {isik?.Nimi}le");
            }
            Console.ReadLine();

            Üliõpilane üliõpilane = new Üliõpilane { Nimi = "Oleg", Eriala = "IT osakond", Staatus = Õppevorm.Päevane };

            {
                Koolihaldus kool = new Koolihaldus();
                kool.LisaInimene(new Õpetaja("Kati", 1980));
                kool.LisaInimene(new Õpilane("Mati", "THK", 10, 2005));
                kool.LisaInimene(new Õpilane("Mari", "THK", 9, 2005));
                kool.KuvaKõik();
                kool.Otsi("Ma");
                kool.Otsi(2005);
                Console.ReadLine();
            }

            Console.Write("Sisesta nimi: ");
            string nimi = Console.ReadLine();
            Console.Write("Sisesta aine: ");
            string aine = Console.ReadLine();
            Console.Write("Sisesta tunnitasu: ");
            double tunnitasu = double.Parse(Console.ReadLine());

            {
                Koolihaldus kool = new Koolihaldus();
                kool.LisaInimene(new Õpetaja("Kati", 1980));
                kool.LisaInimene(new Õpilane("Mati", "THK", 10, 2005));

                List<Isik> uuedInimesed = new List<Isik>
                {
                    new Õpilane("Karl", "THK", 11, 2004),
                    new Õpetaja("Eve", 1975)
                };
                kool.KuvaKõik();
            }

            {
                try
                {
                    Console.Write("Sisesta nimi: ");
                    string Nimi = Console.ReadLine();
                    Console.Write("Sisesta sünniaasta: ");
                    int aasta = int.Parse(Console.ReadLine());

                    Isik isik = new Isik
                    {
                        Nimi = nimi,
                        Sünniaasta = aasta
                    };
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Viga: " + ex.Message);
                }
                catch (Exception)
                {
                    Console.WriteLine("Midagi läks valesti andmete sisestamisel!");
                }

                Koolihaldus kool2 = new Koolihaldus();

                Üliõpilane üliõpilane2 = new Üliõpilane
                {
                    Nimi = "Mati",
                    Klass = 2,
                    Õppevorm = "päevane",
                    Eriala = "Programmeerimine"
                };

                Direktor direktor = new Direktor("Kask", 2000, 800);
                Õpetaja2 õpetaja = new Õpetaja2("Jaan", 1500);

                kool2.LisaInimene(üliõpilane2);
                kool2.LisaInimene(direktor);
                kool2.LisaInimene(õpetaja);

                Console.WriteLine("=== Kirjeldused ===");
                üliõpilane2.Kirjelda();
                direktor.Kirjelda();
                õpetaja.Kirjelda();

                Console.WriteLine("\n=== Otsing ===");
                kool2.Otsi("Mati");

                Console.WriteLine("\n=== Direktori palk ===");
                Console.WriteLine(direktor.CalculatorPalk());
            }

            // ======= HARJUTUS 5 =======
            Õpetaja uusÕpetaja = new Õpetaja("Mihkel", "Informaatika", 25.5);
            Console.WriteLine($"Uus õpetaja: {uusÕpetaja.Nimi}, aine: {uusÕpetaja.Aine}");

            // ======= HARJUTUS 6 =======
            Koolihaldus kool3 = new Koolihaldus();
            kool3.LisaInimene(new Isik[] {
                new Õpilane("Tiit", "THK", 10, 2005),
                new Õpetaja("Leena", "Eesti keel", 20.0)
            });
            kool3.KuvaKõik();

            // ======= HARJUTUS 7 =======
            kool3.SalvestaFaili("kooli_nimekiri.txt");

            // ======= HARJUTUS 8 =======
            try
            {
                Isik viganeIsik = new Isik();
                viganeIsik.Sünniaasta = 2099;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Viga: " + ex.Message);
            }

            // ======= HARJUTUS 9 =======
            kool3.LisaInimene(new Õpilane("Karl", "THK", 11, 2004));
            kool3.KuvaAinultÕpilased();

            // ======= HARJUTUS 10 =======
            Õpetaja kursusÕpetaja = new Õpetaja("Mihkel", "Informaatika", 25.5);
            Kursus uusKursus = new Kursus("C# Alused", kursusÕpetaja);
            uusKursus.KuvaInfo();

        } 
    } 
} 