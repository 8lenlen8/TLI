using System;
					
public class Program
{
	public static void Main()
	{
		int prix = 20;
        int quantite = 3;
        int total = prix * quantite;
        Console.WriteLine($"Le total est {total} euros");
		if (total >= 50)
		{
			Console.WriteLine("Livraison gratuite");
		}
		else
		{
			Console.WriteLine("Livraison payante");
		}
	}
}