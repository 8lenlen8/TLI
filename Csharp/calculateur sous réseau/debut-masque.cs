using System;
					
public class Program
{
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
			Console.WriteLine($"octet {numero} : {resultat} bits");
		}
	}
}
