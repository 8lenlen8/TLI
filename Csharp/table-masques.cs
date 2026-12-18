using System;

public class Program
{
    // puissance de 2
    public static int puissance2(int n)
    {
        int boite = 1;
        for(int i =0; i < n; i++)
        {
            boite = boite*2;
        }
        return boite;
    }
    // valeur octet
    public static int ValeurOctet(int bits)
    {
        return 256 - puissance2(8 - bits);
    }
    // bits dans octet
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
    // nombre hotes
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
        // for exterieur de 1 à 30
        for (int prefixe = 1; prefixe <= 30; prefixe++)
        {
            string masque = "";
            // for interieur calcul masque
            for (int i = 0; i <= 3; i++)
            {
                int bdo = BitsDansOctet(prefixe, i);
                int vo = ValeurOctet(bdo);
                if (i != 0)
                {
                    masque += $".{vo}";
                }
                else
                {
                    masque = $"{vo}";
                }
            }
            Console.WriteLine($"/{prefixe} : {masque} : {NombreHotes(prefixe)} hôtes");
        }
	}
}
