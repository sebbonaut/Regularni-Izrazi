using System.Text.RegularExpressions;

Regex reg = new Regex("dan");
Console.WriteLine(reg.IsMatch("Dobar dan"));
Console.WriteLine(reg.IsMatch("Dobar dn"));

Console.WriteLine(reg.IsMatch("Dobar dan",6));
Console.WriteLine(reg.IsMatch("Dobar dan",7));

Console.WriteLine(Regex.IsMatch("Hello world",
    "llo"));

string novi = reg.Replace("Dobar dan danas",
    "cappuccino", 1);
Console.WriteLine(novi);

string[] dijelovi = Regex.Split("ovo je; neki; tekst", "; ");
Console.WriteLine("Ispis dobivenih dijelova:");
foreach(var dio in dijelovi)
{
    Console.WriteLine('\t' + dio);
}

// username od točno 6 slova, samo prvo veliko
string obrazac = @"^[A-Z][a-z]{5}$";
Regex r = new Regex(obrazac);
while (true)
{
    Console.Write("Unesite username od tocno 6 slova: ");
    if (r.IsMatch(Console.ReadLine()!))
        break;
    else
        Console.WriteLine("Nije ok - pokusajte ponovo!");
}