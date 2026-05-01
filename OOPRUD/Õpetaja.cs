using OOP_Rud;

public class Õpetaja : Isik, ITööline
{
    public string Aine { get; set; }
    public int Tunnitasu { get; set; }
    public int Tunnidkuus { get; set; }
    public TööTüüp VäljamakseTüüp { get; set; }

    public Õpetaja() : base("Tundmatu")
    {
    }

    // Olemasolev
    public Õpetaja(string nimi, string aine, double tunnitasu) : base(nimi)
    {
        Aine = aine;
        Tunnitasu = (int)tunnitasu;
    }

    // Uus — Harjutus 5 jaoks ja Program.cs ridade 98, 116, 122 jaoks
    public Õpetaja(string nimi, int sünniaasta) : base(nimi)
    {
        Sünniaasta = sünniaasta;
    }

    public void Õpeta()
    {
        Console.WriteLine($"{Nimi} õpetab ainet: {Aine}.");
    }

    public double ArvutaPalk()
    {
        return Tunnitasu * Tunnidkuus;
    }

    public override void Kirjelda()
    {
        Console.WriteLine($"Mina olen õpetaja {Nimi} ja õpetan {Aine}.");
    }
}