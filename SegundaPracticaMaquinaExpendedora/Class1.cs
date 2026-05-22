using System;
using System.Collections.Generic;
using System.Text;

namespace SegundaPracticaMaquinaExpendedora
{
	internal class Producto
	{
			/*
			JUSTIFICACIÓN:

			Se utilizó el tipo de dato double para el precio, ya que permite manejar valores decimales.
			Se utilizó int para el stock porque representa cantidades enteras de productos.

			Se aplicó encapsulamiento declarando los atributos como privados, evitando que el
			programa principal "Main"" modifique directamente el inventario. En su lugar, se usan
			métodos como Comprar y Abastecer, los cuales validan las operaciones antes de modificar
			el stock, asegurando un comportamiento correcto y seguro del objeto.
			*/	
		// Atributos 
		private string nombre;
		private double precio;
		private int stock;

		// Constructor
		public Producto(string nombre, double precio, int stock)
		{
			this.nombre = nombre;
			this.precio = precio;
			this.stock = stock;
		}

		// Metodo para mostrar la info producto
		public void Mostrar()
		{
			Console.WriteLine(nombre + " - Precio: $" + precio + " - Stock: " + stock);
		}

		// Metodo para procesar la compra
		public void Comprar(int cantidad)
		{
			// validar que si lo que ingreso sea positiva
			if (cantidad <= 0)
			{
				Console.WriteLine("Cantidad inválida.");
			}
			// Validar si hay suficiente stock
			else if (cantidad <= stock)
			{
				double total = cantidad * precio;

				// Reducir el stock
				stock = stock - cantidad;

				Console.WriteLine("Compra realizada. Total a pagar: $" + total);
			}
			else
			{
				// Si no hay suficiente producto
				Console.WriteLine("No hay suficiente inventario.");
			}
		}

		// Metodo para abastecer el producto
		public void Abastecer(int cantidad)
		{
			// Validar que la cantidad sea positiva
			if (cantidad > 0)
			{
				// Aumentar el stock
				stock = stock + cantidad;

				Console.WriteLine("Producto abastecido.");
			}
			else
			{
				// Mensaje por si pone cantidad negativa o cero
				Console.WriteLine("Cantidad inválida.");
			}
		}

		
	}
}
