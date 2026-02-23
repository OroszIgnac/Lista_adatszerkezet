namespace Lista_adatszerkezet
{
	internal class Program
	{
		static List<int> lista = new List<int>();
		static List<string> sutik = new List<string> { "csokis muffin", "epertorta", "duppla csokis browni", "francia krémes", "almás muffin", "étcsoki" };
		static Random random = new Random();
		static void Feltolt(int elemekSzama)
		{
			for (int i = 0; i < elemekSzama; i++)
			{
				lista.Add(random.Next(-20, 20));
				lista.Add(i);
				Console.WriteLine($"Az index: {i} - capacitás: {lista.Capacity}");
			}
			Console.WriteLine($"Az elemek száma a listában: {lista.Count}");

			for (int i = 0; i < lista.Count; i++)
			{
				Console.Write(lista[i] + " ");
			}
			Console.WriteLine();
			Console.WriteLine($"A lista első eleme: {lista[0]}");
			Console.WriteLine($"A lista utolsó eleme: {lista[lista.Count - 1]}");
			Console.WriteLine($"A lista legnagyobb eleme: {lista.Max()}");
			Console.WriteLine($"A lista legkisebb eleme: {lista.Min()}");
		}
		static void NegativSzamok()
		{
			int db = 0;
			Console.Write($"A negatív számoj: ");
			foreach (int item in lista)
			{
				if (item < 0)
				{
					db++;
					Console.Write(item + " ");
				}
			}
			Console.WriteLine($"\nA negatív számokból összesen: {db} db van");
			Console.WriteLine($"A pozitív számok száma: {lista.Count(x => x > 0)} db van");
		}
		static void Atlag()
		{
			double ossz = lista.Sum();
			int db = lista.Count;
			double atlag = ossz / db;
			Console.WriteLine($"Az átlag: {Math.Round(atlag, 2)}");
		}

		static void SutikElhelyezés()
		{
			sutik.Add("csokitorta");
			foreach (var item in sutik)
			{
				Console.WriteLine(item);
			}
		}
		static void Csokissutik()
		{
			Console.WriteLine("---------------------------------------------");
			int db = 0;
			foreach (var item in sutik)
			{
				if (item.Contains("csoki"))
				{
					Console.WriteLine(item);
					db++;
				}
			}
			Console.WriteLine($"{db} db csokis süti van");
		}

		static void Leghosszabb()
		{
			string leghosszabb = sutik[0];
			foreach (var item in sutik)
			{
				if (leghosszabb.Length < item.Length)
				{
					leghosszabb = item;
				}
			}
			Console.WriteLine($"A leghosszabb nevű süti: {leghosszabb}");
			Console.WriteLine($"A max függvénnyel: {sutik.Max()}");
		}

		static void ACM()
		{
			string keresett = "acm";
			foreach (var item in sutik)
			{
				if (keresett.Contains(item[0]))
				{
					Console.WriteLine(item);
				}
				if (item.StartsWith("a") || item.StartsWith("c") || item.StartsWith("m"))
				{
					Console.WriteLine(item);
				}
			}
		}
		static void MagasHangrendu()
		{
			Console.WriteLine("-----------------------------------------------------------");
			string keresett = "eéiíüűöő";
			foreach (var item in sutik)
			{
				//if (keresett.Contains(item[0]))
				//{
				//	Console.WriteLine(item);
				//}
				if (item.Contains("e") || item.Contains("é") || item.Contains("i") || item.Contains("í"))
				{
					Console.WriteLine(item);
				}
			}
		}

		static void Forditott()
		{
			Console.WriteLine("-------------------------------------------------------");
			List<string> vissza = new List<string>();
			foreach (var item in sutik)
			{
				string seged = "";
				for (int i = item.Length-1; i >=0; i--)
				{
					seged += item[i];
				}
				vissza.Add(seged);
			}
			foreach (var item in vissza)
			{
				Console.WriteLine(item);
			}
		}
		


		static void Main(string[] args)
		{
			//Feltolt(15);
			//NegativSzamok();
			//Atlag();
			SutikElhelyezés();
			Csokissutik();
			Leghosszabb();
			sutik.Sort();
			foreach (var item in sutik)
			{
				Console.WriteLine(item);
			}
			ACM();
			MagasHangrendu();
			Forditott();
		}
	}
}
