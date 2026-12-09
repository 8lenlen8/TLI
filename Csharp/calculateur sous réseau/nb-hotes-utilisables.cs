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
        //affichage nb hotes utilisables
        for (int prefixe = 24; prefixe <= 30; prefixe = prefixe + 1)
        {
            Console.WriteLine($"/{prefixe} : {NombreHotes(prefixe)} hôtes");
        }
    }
}