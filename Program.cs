int nilai;
string nama;

Console.WriteLine("aplikasi nilai siswa");

Console.WriteLine("nama siswa: ");
nama = Console.ReadLine();

Console.Write("nilai: ");
nilai = int.Parse(Console.ReadLine());

if (nilai >= 75)
{
    Console.WriteLine("selamat, lulus!");
}
else
{
    Console.WriteLine("maaf,belum lulus!");
}
