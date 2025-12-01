Random rnd = new Random();

//for (int i = 0; i < 20; i++)
//    Console.Write(rnd.Next(1,3)+",");

int kitalalando = rnd.Next(1, 21);
Console.WriteLine("Kitalálandó: "+kitalalando);

int tipp, tippekSzama=0;
do
{
    Console.Write("Ad meg a tipped: ");
    tipp= Convert.ToInt32(Console.ReadLine());
    kitalalando++;

    if (tipp > kitalalando)
    { Console.WriteLine("A túl nagy!"); }
    else if (tipp < kitalalando)
        Console.WriteLine("Túl kicsi!");
}
while ( (tipp!=kitalalando) && (tippekSzama<=3));
if (tipp == kitalalando) Console.WriteLine("Penge vagy!");
else Console.WriteLine("Ez most nem jött össze");
