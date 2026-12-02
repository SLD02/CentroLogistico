using System;
using System.IO;
namespace CentroLogistico
{
    class Program
    {
        static void Main()
        {
            Flota flota;
            try { flota = Persistencia.Cargar(); }
            catch (Exception e) { Console.WriteLine("No se pudo cargar el JSON. No se sobrescribirán los datos: " + e.Message); return; }
            int opcion;
            // Capítulo 1: menú con ciclo do-while, switch y validación.
            do
            {
                Console.WriteLine("\n===== CENTRO LOGÍSTICO =====");
                Console.WriteLine("1. Registrar vehículo\n2. Listar flota\n3. Buscar por código\n4. Ordenar por capacidad\n5. Cotizar transporte\n6. Exportar y leer XML\n7. Demostración de los 17 conceptos\n8. Salir");
                try { opcion = LeerEntero("Opción: ", 1, 8); }
                catch (EndOfStreamException) { return; }
                try
                {
                    switch (opcion)
                    {
                        case 1: Registrar(flota); break;
                        case 2: flota.Listar(); break;
                        case 3:
                            Vehiculo encontrado = flota.Buscar(LeerTexto("Código: "));
                            if (encontrado == null) Console.WriteLine("No encontrado.");
                            else Console.WriteLine(encontrado.Codigo + " | " + encontrado.Tipo() + " | " + encontrado.CapacidadKg + " kg | " + encontrado.Zona + " | " + encontrado.Prioridad);
                            break;
                        case 4:
                            Vehiculo[] ordenados = flota.OrdenarPorCapacidad();
                            for (int i = 0; i < ordenados.Length; i++) ordenados[i].Describir();
                            break;
                        case 5: Cotizar(); break;
                        case 6:
                            Persistencia.ExportarXml(flota, "flota.xml");
                            VehiculoDto[] xml = Persistencia.LeerXml("flota.xml");
                            Console.WriteLine("XML exportado y leído: " + xml.Length + " vehículos.");
                            break;
                        case 7: Demostrar(); break;
                        case 8: Console.WriteLine("Hasta luego."); break;
                    }
                }
                catch (EndOfStreamException) { return; }
                catch (Exception e) { Console.WriteLine("No se completó la operación: " + e.Message); }
            } while (opcion != 8);
        }
        // Capítulos 1 y 2: funciones, cadenas y validación de entradas.
        static string LeerTexto(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string texto = Console.ReadLine();
                if (texto == null) throw new EndOfStreamException("Entrada cerrada.");
                texto = texto.Trim();
                if (texto.Length > 0) return texto;
                Console.WriteLine("No puede quedar vacío.");
            }
        }
        static int LeerEntero(string mensaje, int min, int max)
        {
            int valor;
            do { if (int.TryParse(LeerTexto(mensaje), out valor) && valor >= min && valor <= max) return valor; Console.WriteLine("Elija un valor válido."); } while (true);
        }
        static decimal LeerDecimal(string mensaje, decimal max)
        {
            decimal valor;
            do { if (decimal.TryParse(LeerTexto(mensaje), out valor) && valor > 0 && valor <= max) return valor; Console.WriteLine("Ingrese un número positivo dentro del rango."); } while (true);
        }
        static void Registrar(Flota flota)
        {
            if (flota.Cantidad == 50) { Console.WriteLine("Flota llena."); return; }
            string codigo = LeerTexto("Código: ");
            if (flota.Buscar(codigo) != null) { Console.WriteLine("Código duplicado."); return; }
            int tipo = LeerEntero("1. Camión  2. Moto  3. Furgón  4. Anfibio: ", 1, 4);
            double kg = (double)LeerDecimal("Capacidad en kg (máximo 100000): ", 100000);
            CreadorVehiculo creador;
            switch (tipo)
            {
                case 1: creador = new CreadorCamion(); break;
                case 2: creador = new CreadorMoto(); break;
                case 3: creador = new CreadorFurgon(); break;
                default: creador = new CreadorAnfibio(); break;
            }
            Vehiculo v = creador.Crear(codigo, kg);
            v.Zona = (Zona)LeerEntero("Zona (0 Urbana, 1 Regional, 2 Nacional): ", 0, 2);
            int prioridad = LeerEntero("Prioridad (1 Baja, 2 Media, 3 Alta): ", 1, 3);
            v.Prioridad = prioridad == 1 ? Prioridad.Baja : prioridad == 2 ? Prioridad.Media : Prioridad.Alta;
            if (!flota.Agregar(v)) return;
            try { Persistencia.Guardar(flota); }
            catch { flota.QuitarUltimo(); throw; }
            Bitacora.Instancia.Registrar("Registrado " + v.Codigo);
            Console.WriteLine("Vehículo registrado y guardado en JSON.");
        }
        static void Cotizar()
        {
            decimal kg = LeerDecimal("Peso en kg: ", 100000);
            decimal precio = LeerDecimal("Tarifa base RD$ por kg: ", 100000);
            int opcion = LeerEntero("1. Normal  2. Express (+25%)  3. Corporativa (-10%): ", 1, 3);
            ITarifa tarifa;
            if (opcion == 1) tarifa = new TarifaNormal();
            else if (opcion == 2) tarifa = new TarifaExpress();
            else tarifa = new TarifaCorporativa();
            Console.WriteLine("Cotización: RD$" + new Cotizador(tarifa).Cotizar(kg, precio).ToString("N2"));
        }
        static double Duplicar(double v) { return v * 2; }
        static double AplicarRecargo(double v) { return v * 1.25; }
        static void Avisar(string m) { Pantalla.Aviso(m); }
        static void RegistrarAviso(string m) { Bitacora.Instancia.Registrar(m); }
        static void CrearTemporal() { Operador temporal = new Operador("Temporal"); Console.WriteLine(temporal.Nombre); }

        // Demostración independiente: no modifica el JSON de la flota real.
        static void Demostrar()
        {
            Pantalla.Titulo("1. Clases y encapsulamiento");
            Operador ana = new Operador { Nombre = "  Ana  " };
            ana.SetTurno("Tarde"); ana.SetTurno("Inválido");
            Console.WriteLine(ana.Nombre + " - " + ana.GetTurno());
            Pantalla.Titulo("2. Referencias");
            Operador alias = ana; alias.Nombre = "Ana María"; Console.WriteLine(ana.Nombre);
            Pantalla.Titulo("3. Sobrecarga");
            Camion camion = new Camion("DEMO-01", 3500);
            ana.Preparar(40.5); ana.Preparar(camion, 100); ana.Preparar("guía de envío");
            Pantalla.Titulo("4. Constructores");
            Camion copia = new Camion(camion); copia.Codigo = "DEMO-02";
            Console.WriteLine(camion.Codigo + " / " + copia.Codigo);
            Pantalla.Titulo("5. Herencia y polimorfismo");
            Motocicleta moto = new Motocicleta("DEMO-03", 40);
            Furgon furgon = new Furgon("DEMO-04", 900);
            Vehiculo[] vehiculos = { camion, moto, furgon };
            for (int i = 0; i < vehiculos.Length; i++) { vehiculos[i].Desplazar(); Console.WriteLine(vehiculos[i].Tipo() + ": " + vehiculos[i].Energia); }
            camion.Cargar(); moto.Describir(); ((Vehiculo)moto).Describir();
            Pantalla.Titulo("6. Estáticos"); Pantalla.Aviso("Utilidad compartida"); Pantalla.Aviso("Segundo uso");
            Pantalla.Titulo("7. Interfaces");
            Anfibio anfibio = new Anfibio("DEMO-05", 800);
            ((ITerrestre)anfibio).Despachar(); ((IAcuatico)anfibio).Despachar();
            Pantalla.Titulo("8. Enumeraciones");
            camion.Zona = Zona.Nacional; camion.Prioridad = Prioridad.Alta;
            Console.WriteLine(camion.Zona + " - " + camion.Prioridad + " (" + (int)camion.Prioridad + ")");
            Pantalla.Titulo("9. Structs");
            PuntoRuta origen = new PuntoRuta(0, 0), destino = new PuntoRuta(3, 4);
            PuntoRuta copiaPunto = destino; copiaPunto.X = 10;
            Console.WriteLine(destino + " / " + copiaPunto + "; distancia: " + origen.Distancia(destino));
            Pantalla.Titulo("10. Clases parciales");
            Flota demo = new Flota(); demo.Agregar(camion); demo.Agregar(moto); demo.Agregar(furgon); demo.Agregar(anfibio); demo.Listar();
            Pantalla.Titulo("11. Finalizador (solo demostración)");
            CrearTemporal(); GC.Collect(); GC.WaitForPendingFinalizers();
            Pantalla.Titulo("12. Patrones de diseño");
            CreadorVehiculo creador = new CreadorFurgon(); Console.WriteLine("Factory Method: " + creador.Crear("FAB-01", 900).Tipo());
            IFabricaDespacho fabrica = new FabricaLocal(); Console.WriteLine("Abstract Factory: " + fabrica.CrearEmbalaje().Material() + ", " + fabrica.CrearDocumento().Nombre());
            fabrica = new FabricaNacional(); Console.WriteLine(fabrica.CrearEmbalaje().Material() + ", " + fabrica.CrearDocumento().Nombre());
            Bitacora a = Bitacora.Instancia, b = Bitacora.Instancia; Console.WriteLine("Singleton: " + (a == b));
            OrdenEnvio orden = new OrdenBuilder().ConDestino("Santiago").ConPeso(120).ConPrioridad(Prioridad.Alta).Construir();
            Console.WriteLine("Builder: " + orden.Destino + " | " + orden.Peso + " kg | " + orden.Prioridad);
            IBalanzaKg balanza = new AdaptadorBalanza(new BalanzaLibras()); Console.WriteLine("Adapter: " + balanza.LeerKg().ToString("F2") + " kg");
            Sucursal central = new Sucursal("Centro logístico"), regional = new Sucursal("Sucursal regional");
            regional.Agregar(new UnidadIndividual(moto)); central.Agregar(regional); central.Agregar(new UnidadIndividual(camion)); central.Mostrar(0);
            Console.WriteLine("Facade:"); new CentroFacade(demo, balanza).PrepararJornada();
            Console.WriteLine("MVC:"); ControladorEnvio controlador = new ControladorEnvio(new ModeloEnvio { Codigo = "ENV-01", Avance = 30 }, new VistaEnvio()); controlador.Avanzar(45); controlador.Avanzar(40);
            Pantalla.Titulo("13. SOLID y Strategy");
            Console.WriteLine("Normal: " + new Cotizador(new TarifaNormal()).Cotizar(10, 50));
            Console.WriteLine("Express: " + new Cotizador(new TarifaExpress()).Cotizar(10, 50));
            Console.WriteLine("Corporativa: " + new Cotizador(new TarifaCorporativa()).Cotizar(10, 50));
            Pantalla.Titulo("14. Arreglos y burbuja");
            Vehiculo[] ordenados = demo.OrdenarPorCapacidad(); for (int i = 0; i < ordenados.Length; i++) ordenados[i].Describir();
            Pantalla.Titulo("15. Delegados");
            Calculo calculo = Duplicar; Console.WriteLine(calculo(100)); calculo = AplicarRecargo; Console.WriteLine(calculo(100));
            Notificador notificar = Avisar; notificar += RegistrarAviso; notificar("Despacho de prueba listo"); Bitacora.Instancia.Mostrar();
            Pantalla.Titulo("16. JSON y XML");
            // Usamos archivos de demostración separados, sin alterar los registros reales.
            string ruta = "demo-flota.json";
            string json = System.Text.Json.JsonSerializer.Serialize(Persistencia.Convertir(demo));
            File.WriteAllText(ruta, json);
            VehiculoDto[] recuperados = System.Text.Json.JsonSerializer.Deserialize<VehiculoDto[]>(File.ReadAllText(ruta));
            Console.WriteLine("JSON leído: " + recuperados.Length);
            Persistencia.ExportarXml(demo, "demo-flota.xml"); Console.WriteLine("XML leído: " + Persistencia.LeerXml("demo-flota.xml").Length);
            Pantalla.Titulo("17. Genéricos");
            Deposito<Camion> deposito = new Deposito<Camion>(); deposito.Agregar(camion); deposito.Agregar(copia); Console.WriteLine(deposito.Cantidad + " camiones; primero: " + deposito.Obtener(0).Codigo);
            int x = 10, y = 20; Genericos.Intercambiar(ref x, ref y); Console.WriteLine(x + " / " + y);
            string s1 = "Origen", s2 = "Destino"; Genericos.Intercambiar(ref s1, ref s2); Console.WriteLine(s1 + " / " + s2);
        }
    }
}
