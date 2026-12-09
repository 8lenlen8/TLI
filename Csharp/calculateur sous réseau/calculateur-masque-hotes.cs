using System;
					
public class Program
{
	//puissance 2
	public static int Puissance2(int n)
	{
		int boite = 1;
		for (int i = 0; i < n; i++)
		{
			boite = boite * 2;
		}
		return boite;
	}
	//valeur octet
	public static int ValeurOctet(int bits)
	{
		return 256 - Puissance2(8 - bits);
	}
	//bits dans octet
	public static int BitsDansOctet(int prefixe, int numero)
	{
		int boite = prefixe - 8 * numero;
		if (boite < 0)
		{
			return 0;
		}
		if (boite > 8)
		{
			return 8;
		}
		else
		{
			return boite;
		}
	}
	public static void Main()
	{
		//boucle affichage
		for (int numero = 0; numero <= 3; numero++)
		{
			int resultat = BitsDansOctet(26, numero);
			int valeur = ValeurOctet(resultat);
			Console.WriteLine($"octet {numero} : {valeur}");
		}
	}
}
