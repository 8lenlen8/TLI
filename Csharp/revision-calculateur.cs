using System;

public class Program
{
	//puissance2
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
	//nb hôtes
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
	//main
    public static void Main()
    {
        Console.WriteLine("entrez une adresse ip et son CIDR, ex : 192.168.1.130/26");
		//lécture du clavier
        string texte = Console.ReadLine();
		//découpage / et .
        string[] morceaux = texte.Split('/');
        string[] adresse = morceaux[0].Split('.');
		//conversion du prefixe
        int prefixe = int.Parse(morceaux[1]);
		if ( prefixe < 1 || prefixe > 30)
		{
			Console.WriteLine("Préfixe invalide.");
		}
		else
		{
		string broadcast = "";
		string reseau = "";
		string masque = "";
		//affichage
		for ( int i = 0; i < 4; i = i + 1 )
		{
			int valeur = int.Parse(adresse[i]);
			int nombre = BitsDansOctet(prefixe, i);
			int valeuroctet = ValeurOctet(nombre);
			int octetreseau = valeur & valeuroctet;
			int octetbroadcast = octetreseau + 255 - valeuroctet;
			if (i != 0)
			{
				reseau = $"{reseau}.{octetreseau}";
			}
			else
			{
				reseau = $"{octetreseau}";
			}
			if (i != 0)
			{
				broadcast = $"{broadcast}.{octetbroadcast}";
			}
			else
			{
				broadcast = $"{octetbroadcast}";
			}
			if (i != 0)
			{
				masque = $"{masque}.{valeuroctet}";
			}
			else
			{
				masque = $"{valeuroctet}";
			}
		}
		Console.WriteLine($"adresse réseau : {reseau}");
		Console.WriteLine($"adresse broadcast : {broadcast}");
		Console.WriteLine($"masque : {masque}");
		Console.WriteLine($"nombre d'hôtes : {NombreHotes(prefixe)}");
		}
    }
}
