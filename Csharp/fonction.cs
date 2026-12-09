using System;

public class Program
	{
	//fonction
	public static void AfficherTemperature(int temperature)
		{
			if (temperature <= 0)
			{
				Console.WriteLine($"{temperature} degrés, il gèle");
			}
			else if (temperature < 15)
			{
				Console.WriteLine($"{temperature} degrés, il fait froid");
			}
			else  if (temperature < 25)
			{
				Console.WriteLine($"{temperature} degrés, il fait bon");
			}
			else
			{
				Console.WriteLine($"{temperature} degrés, il fait chaud");
			}
		}
	
	public static void Main()
		{
			// boucle
			for ( int i = -5; i <= 30; i = i + 5 )
			{
				AfficherTemperature(i);
			}
		}
	}
