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
Wizard w2 = new Wizard("Sage", 25);

Console.WriteLine("Permainnan dimulai.......\n");
Console.WriteLine("Statistik Awal");
w1.status();
w2.status();

string pilihan;

while (true)
{
    Console.WriteLine($"1. {w1.Nama} menyerang {w2.Nama}");
    Console.WriteLine($"2. {w2.Nama} menyerang {w1.Nama}");
    Console.WriteLine($"3. {w1.Nama} menyembuhkan diri");
    Console.WriteLine($"4. {w2.Nama} menyembuhkan diri");

    Console.WriteLine("\nPilihanmu (1/2/3/4): ");
    pilihan = Console.ReadLine();

    if (pilihan == "1") w1.serang(w2);
    else if (pilihan == "2") w2.serang(w1);
    else if (pilihan == "3") w1.heal();
    else if (pilihan == "4") w2.heal();
    else Console.WriteLine("Pilihan tidak valid. Silakan coba lagi.\n");

    if (w1.Energy <= 0 || w2.Energy <= 0)
    {
        if (w1.Energy > w2.Energy)
        {
            Console.WriteLine($"{w2.Nama} Berhasil dikalahkan!");
            Console.WriteLine($"{w1.Nama} menang!");
        }
        else
        {
            Console.WriteLine($"{w1.Nama} Berhasil dikalahkan!");
            Console.WriteLine($"{w2.Nama} menang!");
        }
        break;
    }
}

//w1.serang(w2);
//w2.heal();
//w2.serang(w1);
//w1.serang(w2);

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
        Console.WriteLine("\n" + Nama + " menyerang " + musuh.Nama);
        Console.WriteLine(musuh.Nama + " sisa energi: " + musuh.Energy + "\n");
    }

    public void heal()
    {
        if (Energy >= 100)
        {
            Console.WriteLine(Nama + " sudah memiliki energi penuh.\n");
        }
        else
        {
            if (Energy > 95)
            {
                Energy = 100;
            }
            else
            {
                Energy += 5;
            }
            Console.WriteLine(Nama + " menyembuhkan diri. Energi sekarang: \n" + Energy);
        }
    }
}