using System;

namespace CentroLogistico
{
    // 8. ENUMS: representan un conjunto limitado de opciones.
    public enum Zona { Urbana, Regional, Nacional }
    public enum Prioridad { Baja = 1, Media = 5, Alta = 10 }

    // 9. STRUCT: se copia por valor, no por referencia.
    public struct PuntoRuta
    {
        public double X, Y;
        public PuntoRuta(double x, double y) { X = x; Y = y; }
        public double Distancia(PuntoRuta otro)
        {
            double dx = X - otro.X, dy = Y - otro.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }
        public override string ToString() { return "(" + X + ", " + Y + ")"; }
    }

    // 6. Clase estática: no requiere crear objetos.
    static class Pantalla
    {
        private static string prefijo;
        static Pantalla() { prefijo = "[LOGÍSTICA] "; }
        public static void Aviso(string texto) { Console.WriteLine(prefijo + texto); }
        public static void Titulo(string texto) { Console.WriteLine("\n=== " + texto + " ==="); }
    }

    // 7. Dos interfaces pueden tener métodos con el mismo nombre.
    public interface ITerrestre { void Despachar(); }
    public interface IAcuatico { void Despachar(); }

    // 1, 4, 5. Clase abstracta, encapsulamiento y constructores.
    public abstract class Vehiculo
    {
        private string codigo = "";
        protected int energia; // Las clases hijas pueden acceder a este atributo.
        public string Codigo
        {
            get { return codigo; }
            set { if (!string.IsNullOrWhiteSpace(value)) codigo = value.Trim().ToUpperInvariant(); }
        }
        public double CapacidadKg { get; set; }
        public Zona Zona { get; set; }
        public Prioridad Prioridad { get; set; }
        public int Energia { get { return energia; } }

        // Sobrecarga y encadenamiento de constructores con this.
        protected Vehiculo() : this("SIN-CODIGO", 0) { }
        protected Vehiculo(string codigo, double capacidad)
        {
            Codigo = codigo;
            CapacidadKg = capacidad;
            Zona = CentroLogistico.Zona.Urbana;
            Prioridad = CentroLogistico.Prioridad.Media;
            energia = 100;
        }
        // Constructor de copia: crea un objeto independiente.
        protected Vehiculo(Vehiculo otro) : this(otro.Codigo, otro.CapacidadKg)
        {
            Zona = otro.Zona; Prioridad = otro.Prioridad; energia = otro.energia;
        }
        public abstract string Tipo();
        public virtual void Desplazar() { energia = Math.Max(0, energia - 5); }
        public void Describir() { Console.WriteLine(Codigo + ": " + CapacidadKg + " kg"); }
        public void RestaurarEnergia(int valor) { energia = Math.Max(0, Math.Min(100, valor)); }
    }

    public class Camion : Vehiculo
    {
        public Camion(string codigo, double capacidad) : base(codigo, capacidad) { }
        public Camion(Camion otro) : base(otro) { }
        public override string Tipo() { return "Camion"; }
        public override void Desplazar() { base.Desplazar(); Console.WriteLine("Camión en ruta."); }
        public void Cargar() { energia = Math.Max(0, energia - 10); }
    }

    // sealed impide que otras clases hereden de Motocicleta.
    public sealed class Motocicleta : Vehiculo
    {
        public Motocicleta(string codigo, double capacidad) : base(codigo, capacidad) { }
        public override string Tipo() { return "Motocicleta"; }
        // new oculta el método de la clase padre; no es override.
        public new void Describir() { Console.WriteLine(Codigo + ": entrega de última milla."); }
    }

    public class Furgon : Vehiculo
    {
        public Furgon(string codigo, double capacidad) : base(codigo, capacidad) { }
        public override string Tipo() { return "Furgon"; }
    }

    public class Anfibio : Vehiculo, ITerrestre, IAcuatico
    {
        public Anfibio(string codigo, double capacidad) : base(codigo, capacidad) { }
        public override string Tipo() { return "Anfibio"; }
        // Implementación explícita: diferencia ambos métodos Despachar.
        void ITerrestre.Despachar() { Console.WriteLine(Codigo + " sale por carretera."); }
        void IAcuatico.Despachar() { Console.WriteLine(Codigo + " sale por agua."); }
    }

    // 1, 3, 4 y 11. Propiedades, sobrecarga, constructores y finalizador.
    class Operador
    {
        private string nombre = "Anónimo";
        private string turno = "Mañana";
        public string Nombre { get { return nombre; } set { nombre = value.Trim(); } }
        public string GetTurno() { return turno; }
        public void SetTurno(string valor)
        {
            if (valor == "Mañana" || valor == "Tarde" || valor == "Noche") turno = valor;
        }
        public Operador() { }
        public Operador(string nombre) { Nombre = nombre; }
        public void Preparar(double kilos) { Console.WriteLine(Nombre + " prepara " + kilos + " kg."); }
        public void Preparar(Vehiculo v, double kilos) { Console.WriteLine(Nombre + " prepara " + kilos + " kg para " + v.Codigo); }
        public void Preparar(string documento) { Console.WriteLine(Nombre + " prepara " + documento); }
        // Finalizador solo didáctico. Su ejecución depende del recolector de basura.
        ~Operador() { Console.WriteLine("Finalizador de operador: " + nombre); }
    }
}
