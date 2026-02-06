//class Wizard
//{
//    public string Nama;
//    public int Energy = 100;
//    public int Damage;

//    public Wizard(string nama, int damage)
//    {
//        Nama = nama;
//        Damage = damage;
//    }

//    public void serang(Wizard musuh)
//    {
//        musuh.Energy -= Damage;
//        Console.WriteLine(Nama + " menyerang " + musuh.Nama);
//        Console.WriteLine(musuh.Nama + " sisa energi: " + musuh.Energy);
//        Console.WriteLine();
//    }

//    public void status()
//    {
//        Console.WriteLine(Nama + " - Energy: " + Energy);
//    }

//    static void Main(string[] scenario)
//    {
//        Wizard w1 = new Wizard("Api", 20);
//        Wizard w2 = new Wizard("Es", 25);

//        w1.status();
//        w2.status();

//        w1.serang(w2);
//        w2.serang(w1);
//        w1.serang(w2);

//        w1.status();
//        w2.status();

//        Console.ReadLine();
//    }
//}

Wizard w1 = new Wizard("Reyna", 20);
Wizard w2 = new Wizard("Jett", 25);

Console.WriteLine("Permainnan dimulai.......\n");
Console.WriteLine("Statistik Awal");
w1.status();
w2.status();

w1.serang(w2);
w2.serang(w1);
w1.serang(w2);

Console.WriteLine("Permainnan selesai.......\n");
w1.status();
w2.status();

public class Wizard
{
    public string Nama;
    public int Energy = 100;
    public int Damage;

    public Wizard(string nama, int damage)
    {
        Nama = nama;
        Damage = damage;
    }

    public void status()
    {
        Console.WriteLine($"Nama: {Nama}");
        Console.WriteLine($"Energy: {Energy}\n");
    }

    public void serang(Wizard musuh)
    {
        musuh.Energy -= Damage;
        Console.WriteLine(Nama + " menyerang " + musuh.Nama);
        Console.WriteLine(musuh.Nama + " sisa energi: \n" + musuh.Energy);
    }
}
