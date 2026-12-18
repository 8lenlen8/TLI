using System;
					
public class Program
{
    // puissance2
    public static int Puissance2(int n)
    {
        int boite = 1;
        for (int i = 0; i < n; i ++)
        {
            boite = boite * 2;
        }
        return boite;
    }
	public static void Main()
	{
        // réception du nombre binaire dans un string
		Console.WriteLine("Entrez un nombre binaire de 1 octet.");
        string binaire = Console.ReadLine();
        // si nombre de cractere de binaire n'est pas = ) 8
        if(binaire.Length != 8)
        {
            Console.WriteLine("il faut 8 chiffres.");
        }
        else
        {
            //boucle 8x conversion + si 1 on compte pour total
            int total = 0;
            for (int i = 0; i < 8; i ++)
            {
                int poids = Puissance2(7 - i);
                if (binaire[i] == '1')
                {
                    total = total + poids;
                }
            }
            Console.WriteLine($"{total}");
        }
	}
}
