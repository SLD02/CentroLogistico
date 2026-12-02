using System;
using System.IO;
using System.Text.Json;
using System.Xml.Serialization;

namespace CentroLogistico
{
    // 10 y 14. Una clase parcial puede dividirse en varios archivos.
    partial class Flota
    {
        private Vehiculo[] unidades = new Vehiculo[50];
        private int cantidad;
        public int Cantidad { get { return cantidad; } }
        public Vehiculo Obtener(int i) { return unidades[i]; }
        public bool Agregar(Vehiculo v)
        {
            if (cantidad == unidades.Length || Buscar(v.Codigo) != null) return false;
            unidades[cantidad] = v;
            cantidad++;
            return true;
        }
        public Vehiculo Buscar(string codigo)
        {
            for (int i = 0; i < cantidad; i++)
                if (string.Equals(unidades[i].Codigo, codigo.Trim(), StringComparison.OrdinalIgnoreCase)) return unidades[i];
            return null;
        }
        public void QuitarUltimo() { if (cantidad > 0) { cantidad--; unidades[cantidad] = null; } }
    }

    // 16. DTO: clase pública de datos que se puede serializar en JSON y XML.
    public class VehiculoDto
    {
        public string Codigo { get; set; }
        public string Tipo { get; set; }
        public double CapacidadKg { get; set; }
        public Zona Zona { get; set; }
        public Prioridad Prioridad { get; set; }
        public int Energia { get; set; }
    }

    static class Persistencia
    {
        public const string Archivo = "flota.json";
        public static VehiculoDto[] Convertir(Flota flota)
        {
            VehiculoDto[] datos = new VehiculoDto[flota.Cantidad];
            for (int i = 0; i < datos.Length; i++)
            {
                Vehiculo v = flota.Obtener(i);
                datos[i] = new VehiculoDto { Codigo = v.Codigo, Tipo = v.Tipo(), CapacidadKg = v.CapacidadKg,
                    Zona = v.Zona, Prioridad = v.Prioridad, Energia = v.Energia };
            }
            return datos;
        }
        public static void Guardar(Flota flota)
        {
            // Serialización: objetos -> texto JSON. Se usa un archivo temporal para no truncar el anterior si falla la escritura.
            string json = JsonSerializer.Serialize(Convertir(flota), new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Archivo + ".tmp", json);
            File.Move(Archivo + ".tmp", Archivo, true);
        }
        public static Flota Cargar()
        {
            Flota flota = new Flota();
            if (!File.Exists(Archivo)) { Guardar(flota); return flota; }
            // Deserialización: texto JSON -> arreglo de DTO.
            VehiculoDto[] datos = JsonSerializer.Deserialize<VehiculoDto[]>(File.ReadAllText(Archivo));
            if (datos == null || datos.Length > 50) throw new InvalidDataException("Archivo de flota inválido.");
            for (int i = 0; i < datos.Length; i++)
            {
                VehiculoDto d = datos[i];
                if (d == null || string.IsNullOrWhiteSpace(d.Codigo) || !(d.CapacidadKg > 0 && d.CapacidadKg <= 100000) ||
                    !Enum.IsDefined(typeof(Zona), d.Zona) || !Enum.IsDefined(typeof(Prioridad), d.Prioridad) || d.Energia < 0 || d.Energia > 100)
                    throw new InvalidDataException("Registro inválido en JSON.");
                Vehiculo v;
                switch (d.Tipo)
                {
                    case "Camion": v = new Camion(d.Codigo, d.CapacidadKg); break;
                    case "Motocicleta": v = new Motocicleta(d.Codigo, d.CapacidadKg); break;
                    case "Furgon": v = new Furgon(d.Codigo, d.CapacidadKg); break;
                    case "Anfibio": v = new Anfibio(d.Codigo, d.CapacidadKg); break;
                    default: throw new InvalidDataException("Tipo desconocido.");
                }
                v.Zona = d.Zona; v.Prioridad = d.Prioridad; v.RestaurarEnergia(d.Energia);
                if (!flota.Agregar(v)) throw new InvalidDataException("Código duplicado.");
            }
            return flota;
        }
        public static void ExportarXml(Flota flota, string ruta)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(VehiculoDto[]));
            using (StreamWriter escritor = new StreamWriter(ruta)) serializer.Serialize(escritor, Convertir(flota));
        }
        public static VehiculoDto[] LeerXml(string ruta)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(VehiculoDto[]));
            using (StreamReader lector = new StreamReader(ruta)) return (VehiculoDto[])serializer.Deserialize(lector);
        }
    }

    // 17. Genérico restringido: T debe ser Vehiculo o una clase hija.
    class Deposito<T> where T : Vehiculo
    {
        private T[] datos = new T[10];
        public int Cantidad { get; private set; }
        public bool Agregar(T v)
        {
            if (Cantidad == datos.Length) return false;
            datos[Cantidad++] = v; return true;
        }
        public T Obtener(int i) { return datos[i]; }
    }
    static class Genericos
    {
        public static void Intercambiar<T>(ref T a, ref T b)
        {
            T temporal = a; a = b; b = temporal;
        }
    }
}
