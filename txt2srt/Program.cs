
using txt2srt;
using System.Text;

const string SrcPath = "..\\..\\..\\data\\feliratok.txt";

List<IdozitettFelirat> ilista = [];

using StreamReader sr = new StreamReader(SrcPath, Encoding.UTF8);
while (!sr.EndOfStream)
{
    string? idozites = sr.ReadLine();
    string? felirat = sr.ReadLine();
    ilista.Add(new IdozitettFelirat(idozites, felirat));
}

Console.WriteLine($"5. feladat - Feliratok száma: {ilista.Count}");

int max = 0;

for (int i = 0; i < ilista.Count; i++)
{
    if (ilista[max].SzavakSzama() < ilista[i].SzavakSzama())
    {
        max = i;
    }
}
Console.WriteLine($"7. feladat - Legtöbb szóból álló felirat\n{ilista[max].Felirat}");


using StreamWriter sw = new StreamWriter("felirat.srt");

for (int i = 0; i < ilista.Count; i++)
{
    sw.WriteLine(i + 1);
    sw.WriteLine(ilista[i].SrtIdozites());
    sw.WriteLine(ilista[i].Felirat);
    sw.WriteLine();
}
