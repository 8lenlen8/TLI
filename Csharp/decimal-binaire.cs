using System;
					
public class Program
{
    public static int Puissance2(int n)
    {
        int boite = 1;
        for (int i = 0; i < n; i++)
        {
            boite = boite * 2;
        }
        return boite;
    }
	public static void Main()
	{
		Console.WriteLine("entrez un nombre");
        string text = Console.ReadLine();
        int nombre = int.Parse(text);
    // trop petit |ou| trop grand
        if (nombre < 0 || nombre > 255)
        {
            Console.WriteLine("Nombre invalide");
        }
        else
        {
            string binaire = "";
          //  départ condition pas 
            for( int i = 0; i < 8; i++)
            {
                int poids = Puissance2(7 - i);
              // ce poids rentre dans ce qui resste
                if (poids <= nombre)
                {
                    binaire = binaire + "1";
                    nombre = nombre - poids;
                }
                else
                {
                    binaire = binaire + "0";
                }
            }
            Console.WriteLine($"{binaire}");
        }
	}
}
