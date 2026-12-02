using System;
namespace CentroLogistico
{
    partial class Flota
    {
        public void Listar()
        {
            if (cantidad == 0) Console.WriteLine("No hay vehículos registrados.");
            for (int i = 0; i < cantidad; i++)
            {
                Vehiculo v = unidades[i];
                Console.WriteLine(v.Codigo + " | " + v.Tipo() + " | " + v.CapacidadKg + " kg | " + v.Zona + " | " + v.Prioridad + " | Energía: " + v.Energia);
            }
        }
        // Arreglo estático y ordenamiento por burbuja.
        public Vehiculo[] OrdenarPorCapacidad()
        {
            Vehiculo[] copia = new Vehiculo[cantidad];
            for (int i = 0; i < cantidad; i++) copia[i] = unidades[i];
            for (int i = 0; i < copia.Length - 1; i++)
                for (int j = 0; j < copia.Length - 1 - i; j++)
                    if (copia[j].CapacidadKg > copia[j + 1].CapacidadKg)
                        Genericos.Intercambiar(ref copia[j], ref copia[j + 1]);
            return copia;
        }
    }
}
