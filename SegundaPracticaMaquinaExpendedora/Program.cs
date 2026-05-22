namespace SegundaPracticaMaquinaExpendedora
{
	internal class Program
	{
		static void Main(string[] args)
		{
			// Crear productos
			Producto[] productos = new Producto[4];
			//mostrar los productos con su precio y stock

			productos[0] = new Producto("Coca-Cola", 20, 10);
			productos[1] = new Producto("Sabritas", 18, 8);
			productos[2] = new Producto("Galletas", 15, 12);
			productos[3] = new Producto("Agua", 12, 15);

			int opcion = 0;

			do
			{
				// Menu
				Console.WriteLine("\n");
				Console.WriteLine("MAQUINA EXPENDEDORA ");
				Console.WriteLine("\nPRODUCTOS");

				for (int i = 0; i < 4; i++)
				{
					Console.Write(i + 1 + ". ");
					productos[i].Mostrar();
				}

				Console.WriteLine("\n1. Comprar");
				Console.WriteLine("2. Abastecer");
				Console.WriteLine("3. Salir");
				Console.Write("Opcion: ");

				opcion = int.Parse(Console.ReadLine());

				// Comprar
				if (opcion == 1)
				{
					Console.Write("Selecciona producto (1-4): ");
					int sel = int.Parse(Console.ReadLine()) - 1;

					Console.Write("Cantidad: ");
					int cant = int.Parse(Console.ReadLine());

					productos[sel].Comprar(cant);
				}
				// Abastecer
				else if (opcion == 2)
				{
					Console.Write("Selecciona producto (1-4): ");
					int sel = int.Parse(Console.ReadLine()) - 1;

					Console.Write("Cantidad a agregar: ");
					int cant = int.Parse(Console.ReadLine());

					productos[sel].Abastecer(cant);
				}

			} while (opcion != 3);
		}
	}
}
