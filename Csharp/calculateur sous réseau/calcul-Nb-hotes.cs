using System;
					
public class Program
{
	//nombres hotes
	public static int NombreHotes(int prefixe)
    {
        int bm = 32 - prefixe;
        int resultat = 1;
        int compteur = 0;
        while (compteur < bm)
        {
            resultat = resultat * 2;
            compteur = compteur + 1;
        }
        return (resultat - 2);
    }
	public static void Main()
	{
		Console.WriteLine("Entre un préfixe (entre 1 et 30) :");
		string prefixe = Console.ReadLine();
		int prefixeint = int.Parse(prefixe);
		
		//vérifie le préfixe et affiche le nombre d'hôtes
		if (prefixeint < 1 || prefixeint > 30)
		{
			Console.WriteLine("Préfixe invalide");
		}
		else
		{
			Console.WriteLine($"/{prefixeint} : {NombreHotes(prefixeint)} hôtes");
		}
	}
}
