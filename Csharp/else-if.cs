using System;
					
public class Program
{
	public static void Main()
	{
		int temperature = 12;
			
		if (temperature <= 0)
		{
			Console.WriteLine("Il gèle");
		}
		else if (temperature < 15)
		{
			Console.WriteLine("Il fait froid");
		}
		else if (temperature < 25)
		{
			Console.WriteLine("Il fait bon");
		}
		else
		{
			Console.WriteLine("Il fait chaud");
		}
	}
}

// tésté avec 12, -3, 20, 30
