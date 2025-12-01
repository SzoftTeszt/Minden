

//int i = 5;
int a = 5;
int b = 6;
string s = "Almafa";
string s2 = new string("Almafa");
Console.WriteLine(s);

Console.WriteLine("a + b = " + (a + b));

Console.WriteLine("Hello, World!");

//int szam = int.Parse(Console.ReadLine());

Console.Write("Adj meg egy számot:");
string szoveg = Console.ReadLine();
int eSzam = Convert.ToInt32(szoveg);
Console.WriteLine(eSzam++);
Console.WriteLine(++eSzam);

if (eSzam >= 10)
    Console.WriteLine("Nagyobb mint 10 (Vagy egyenlő)");
else 
       
    Console.WriteLine("Kisebb mint 10");

//while (eSzam > 0)
//{
//    Console.WriteLine(eSzam--);
//}

do
{
    Console.WriteLine("Hátultesztelős ciklus: "+eSzam--);
} while (eSzam>0);

int i = 1;
for (; ;)
{
    Console.Write((i++)+", ");
    if (i > 10) break;
}
Console.WriteLine();
string szoveg2 = "Almafa";

foreach (char item in szoveg2)
{
    Console.Write(item + ",");
}
Console.WriteLine();
for (int j = 0; j < szoveg2.Length; j++)
{
    Console.Write(szoveg2[j]+";");
}