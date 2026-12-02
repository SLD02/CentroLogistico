using System;
namespace CentroLogistico
{
    // 12. FACTORY METHOD: delega la creación del vehículo a una fábrica concreta.
    abstract class CreadorVehiculo { public abstract Vehiculo Crear(string codigo, double kg); }
    class CreadorCamion : CreadorVehiculo { public override Vehiculo Crear(string codigo, double kg) { return new Camion(codigo, kg); } }
    class CreadorMoto : CreadorVehiculo { public override Vehiculo Crear(string codigo, double kg) { return new Motocicleta(codigo, kg); } }
    class CreadorFurgon : CreadorVehiculo { public override Vehiculo Crear(string codigo, double kg) { return new Furgon(codigo, kg); } }
    class CreadorAnfibio : CreadorVehiculo { public override Vehiculo Crear(string codigo, double kg) { return new Anfibio(codigo, kg); } }

    // ABSTRACT FACTORY: crea familias de elementos compatibles para un despacho.
    interface IEmbalaje { string Material(); }
    interface IDocumento { string Nombre(); }
    class Caja : IEmbalaje { public string Material() { return "Caja de cartón"; } }
    class Contenedor : IEmbalaje { public string Material() { return "Contenedor sellado"; } }
    class GuiaLocal : IDocumento { public string Nombre() { return "Guía local"; } }
    class Manifiesto : IDocumento { public string Nombre() { return "Manifiesto de carga"; } }
    interface IFabricaDespacho { IEmbalaje CrearEmbalaje(); IDocumento CrearDocumento(); }
    class FabricaLocal : IFabricaDespacho
    {
        public IEmbalaje CrearEmbalaje() { return new Caja(); }
        public IDocumento CrearDocumento() { return new GuiaLocal(); }
    }
    class FabricaNacional : IFabricaDespacho
    {
        public IEmbalaje CrearEmbalaje() { return new Contenedor(); }
        public IDocumento CrearDocumento() { return new Manifiesto(); }
    }

    // SINGLETON: una sola bitácora compartida por toda la aplicación de consola.
    sealed class Bitacora
    {
        private static Bitacora instancia;
        private int eventos;
        private string ultimo = "";
        private Bitacora() { }
        public static Bitacora Instancia
        {
            get { if (instancia == null) instancia = new Bitacora(); return instancia; }
        }
        public void Registrar(string texto) { eventos++; ultimo = texto; }
        public void Mostrar() { Console.WriteLine("Eventos de esta sesión: " + eventos + ". Último: " + ultimo); }
    }

    // BUILDER: construye una orden de envío paso por paso.
    class OrdenEnvio
    {
        public string Destino { get; set; }
        public double Peso { get; set; }
        public Prioridad Prioridad { get; set; }
    }
    class OrdenBuilder
    {
        private OrdenEnvio orden = new OrdenEnvio();
        public OrdenBuilder ConDestino(string destino) { orden.Destino = destino; return this; }
        public OrdenBuilder ConPeso(double peso) { orden.Peso = peso; return this; }
        public OrdenBuilder ConPrioridad(Prioridad p) { orden.Prioridad = p; return this; }
        public OrdenEnvio Construir()
        {
            if (string.IsNullOrWhiteSpace(orden.Destino) || !(orden.Peso > 0)) throw new InvalidOperationException("Orden incompleta.");
            OrdenEnvio resultado = orden; orden = new OrdenEnvio(); return resultado;
        }
    }

    // ADAPTER: convierte una medición en libras a kilogramos.
    class BalanzaLibras { public double LeerLibras() { return 220.462; } }
    interface IBalanzaKg { double LeerKg(); }
    class AdaptadorBalanza : IBalanzaKg
    {
        private BalanzaLibras balanza;
        public AdaptadorBalanza(BalanzaLibras balanza) { this.balanza = balanza; }
        public double LeerKg() { return balanza.LeerLibras() * 0.45359237; }
    }

    // COMPOSITE: permite representar vehículos individuales y grupos de vehículos.
    interface IUnidadLogistica { double Capacidad(); void Mostrar(int nivel); }
    class UnidadIndividual : IUnidadLogistica
    {
        private Vehiculo vehiculo;
        public UnidadIndividual(Vehiculo v) { vehiculo = v; }
        public double Capacidad() { return vehiculo.CapacidadKg; }
        public void Mostrar(int nivel) { Console.WriteLine(new string(' ', nivel * 2) + vehiculo.Codigo + " - " + Capacidad() + " kg"); }
    }
    class Sucursal : IUnidadLogistica
    {
        private string nombre;
        private IUnidadLogistica[] hijos = new IUnidadLogistica[10];
        private int cantidad;
        public Sucursal(string nombre) { this.nombre = nombre; }
        public bool Agregar(IUnidadLogistica hijo)
        {
            if (cantidad == hijos.Length) return false;
            hijos[cantidad++] = hijo; return true;
        }
        public double Capacidad()
        {
            double total = 0;
            for (int i = 0; i < cantidad; i++) total += hijos[i].Capacidad();
            return total;
        }
        public void Mostrar(int nivel)
        {
            Console.WriteLine(new string(' ', nivel * 2) + nombre + " (" + Capacidad() + " kg)");
            for (int i = 0; i < cantidad; i++) hijos[i].Mostrar(nivel + 1);
        }
    }

    // FACADE: una sola llamada coordina varias operaciones.
    class CentroFacade
    {
        private Flota flota;
        private IBalanzaKg balanza;
        public CentroFacade(Flota flota, IBalanzaKg balanza) { this.flota = flota; this.balanza = balanza; }
        public void PrepararJornada()
        {
            Console.WriteLine("Peso de prueba: " + balanza.LeerKg().ToString("F2") + " kg");
            flota.Listar();
            Bitacora.Instancia.Registrar("Jornada preparada");
        }
    }

    // MVC: el modelo contiene datos, la vista los muestra y el controlador los modifica.
    class ModeloEnvio { public string Codigo = ""; public int Avance; }
    class VistaEnvio { public void Mostrar(ModeloEnvio m) { Console.WriteLine(m.Codigo + ": " + m.Avance + "% entregado"); } }
    class ControladorEnvio
    {
        private ModeloEnvio modelo; private VistaEnvio vista;
        public ControladorEnvio(ModeloEnvio modelo, VistaEnvio vista) { this.modelo = modelo; this.vista = vista; }
        public void Avanzar(int puntos) { modelo.Avance = Math.Min(100, modelo.Avance + puntos); vista.Mostrar(modelo); }
    }

    // 13. SOLID: la tarifa es una abstracción. Se pueden agregar nuevas estrategias sin modificar Cotizador (OCP, DIP).
    interface ITarifa { decimal Calcular(decimal baseEnvio); }
    class TarifaNormal : ITarifa { public decimal Calcular(decimal b) { return b; } }
    class TarifaExpress : ITarifa { public decimal Calcular(decimal b) { return b * 1.25m; } }
    class TarifaCorporativa : ITarifa { public decimal Calcular(decimal b) { return b * 0.90m; } }
    class Cotizador
    {
        private ITarifa tarifa;
        public Cotizador(ITarifa tarifa) { this.tarifa = tarifa; }
        public decimal Cotizar(decimal kilos, decimal precioKg) { return tarifa.Calcular(kilos * precioKg); }
    }

    // 15. Delegados: almacenan una referencia a un método compatible.
    delegate double Calculo(double valor);
    delegate void Notificador(string mensaje);
}
