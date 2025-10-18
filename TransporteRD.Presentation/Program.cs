
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TransporteRD.Application;
using TransporteRD.Core;
using TransporteRD.Infrastructure;

namespace TransporteRD.Presentation
{
    class Program
    {
        static void Main()
        {
            var routeRepository = new FileRepository<Route>("routes.json");
            var routeService = new RouteService(routeRepository);
            var simulationService = new SimulationService(routeService);

            Console.OutputEncoding = Encoding.UTF8;

            var menuOptions = new List<string>
            {
                "Registrar Ruta",
                "Registrar Conductor", 
                "Agregar Pasajeros a Ruta",
                "Simular Operaciones del Día",
                "Mostrar Reporte Diario",
                "⏰ Ver Estadísticas por Turno",
                "Limpiar Todas las Rutas",
                "Salir"
            };

            while (true)
            {
                var selection = ShowMenu("--- TransporteRD ---", menuOptions);
                switch (selection)
                {
                    case 0: RegisterRoute(routeService); break;
                    case 1: RegisterDriver(); break;
                    case 2: AddPassenger(routeService); break;
                    case 3: SimulateDay(simulationService, routeService); break;
                    case 4: ShowDailyReport(routeService); break;
                    case 5: ShowTimeSlotStatistics(routeService); break;
                    case 6: ClearAllRoutes(routeService); break;
                    case 7: Console.WriteLine("Saliendo del programa."); return;
                }
                Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                Console.ReadKey();
            }
        }

        private static void RegisterRoute(RouteService routeService)
        {
            Console.Clear();
            Console.WriteLine("--- Registrar Ruta ---");
            
            Console.Write("Nombre de la ruta: ");
            var name = Console.ReadLine();

            Console.Write("Tarifa: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal fare) || fare <= 0)
            {
                Console.WriteLine("Tarifa inválida.");
                return;
            }

            var vehicleOptions = new List<string> { "Guagua", "Carro Publico", "Motoconcho" };
            var vehicleSelection = ShowMenu("Seleccione el tipo de vehículo:", vehicleOptions);
            var vehicle = VehicleFactory.CreateVehicle(vehicleOptions[vehicleSelection]);

            // SELECCIÓN DE TURNO
            var timeSlotOptions = new List<string> 
            { 
                "Mañana (6:00-12:00)", 
                "Tarde (12:00-18:00)", 
                "Noche (18:00-6:00)" 
            };
            var timeSlotSelection = ShowMenu("Seleccione el turno:", timeSlotOptions);
            var timeSlot = (TimeSlot)(timeSlotSelection + 1);

            var route = new Route { Name = name, Fare = fare, Vehicle = vehicle, TimeSlot = timeSlot };
            routeService.RegisterRoute(route);
            Console.WriteLine($"\nRuta registrada exitosamente para el turno {timeSlot.GetDisplayName()}.");
        }

        private static void ShowTimeSlotStatistics(RouteService routeService)
        {
            Console.Clear();
            Console.WriteLine("--- Estadísticas por Turno ---\n");
            
            try
            {
                var report = routeService.GenerateTimeSlotReport();
                Console.WriteLine(report);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private static void AddPassenger(RouteService routeService)
        {
            Console.Clear();
            var routes = routeService.GetAllRoutes().ToList();
            if (routes.Count == 0)
            {
                Console.WriteLine("No hay rutas registradas.");
                return;
            }

            var routeOptions = routes.Select(r => $"{r.Name} ({r.TimeSlot.GetDisplayName()}) - {r.Passengers.Count}/{r.Vehicle.Capacity}").ToList();
            var routeIndex = ShowMenu("--- Agregar Pasajeros - Seleccione una ruta ---", routeOptions);
            var route = routes[routeIndex];

            var addOptions = new List<string> { "Agregar un pasajero (con nombre)", "Agregar múltiples pasajeros (automático)" };
            var addSelection = ShowMenu($"Ruta: {route.Name} - Turno: {route.TimeSlot.GetDisplayName()} - Disponibles: {route.Vehicle.Capacity - route.Passengers.Count}", addOptions);

            if (addSelection == 0) AddSinglePassenger(routeService, route);
            else AddMultiplePassengers(routeService, route);
        }

        private static void AddSinglePassenger(RouteService routeService, Route route)
        {
            Console.Write("\nNombre del pasajero: ");
            var passengerName = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(passengerName))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }
            
            try
            {
                routeService.AddPassenger(route, new Passenger { Name = passengerName });
                Console.WriteLine($"\n✅ Pasajero '{passengerName}' agregado exitosamente.");
                Console.WriteLine($"📊 Ocupación actual: {route.Passengers.Count}/{route.Vehicle.Capacity}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error: {ex.Message}");
            }
        }

        private static void AddMultiplePassengers(RouteService routeService, Route route)
        {
            int disponibles = route.Vehicle.Capacity - route.Passengers.Count;
            Console.Write($"\n¿Cuántos pasajeros quiere agregar? (Disponibles: {disponibles}): ");
            
            if (int.TryParse(Console.ReadLine(), out int passengerCount) && passengerCount > 0)
            {
                try
                {
                    routeService.AddMultiplePassengers(route, passengerCount);
                    Console.WriteLine($"\n✅ Se agregaron {passengerCount} pasajeros exitosamente!");
                    Console.WriteLine($"📊 Ocupación actual: {route.Passengers.Count}/{route.Vehicle.Capacity}");
                    if (route.Passengers.Count == route.Vehicle.Capacity)
                        Console.WriteLine("🚨 ¡Ruta COMPLETA! No hay más asientos disponibles.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n❌ Error: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("\n❌ Número inválido. Debe ser un número positivo.");
            }
        }

        private static void ClearAllRoutes(RouteService routeService)
        {
            Console.Clear();
            Console.WriteLine("--- Limpiar Todas las Rutas ---\n");
            
            var routes = routeService.GetAllRoutes().ToList();
            if (routes.Count == 0)
            {
                Console.WriteLine("No hay rutas registradas.");
                return;
            }
            
            Console.WriteLine($"Hay {routes.Count} rutas registradas:");
            routes.ForEach(route => Console.WriteLine($"  - {route.Name} ({route.TimeSlot.GetDisplayName()})"));
            
            Console.Write($"\n¿Está seguro que quiere borrar TODAS las rutas? (s/n): ");
            var confirm = Console.ReadLine()?.ToLower();
            
            if (confirm == "s" || confirm == "si")
            {
                routeService.ClearAllRoutes();
                Console.WriteLine($"\n¡Se borraron {routes.Count} rutas correctamente!");
            }
            else
            {
                Console.WriteLine("\nOperación cancelada.");
            }
        }

        private static int ShowMenu(string title, List<string> options)
        {
            int selectedIndex = 0;
            ConsoleKey key;

            do
            {
                Console.Clear();
                Console.WriteLine(title + "\n");

                for (int i = 0; i < options.Count; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.Gray;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.Write(">>");
                    }
                    else Console.Write("   ");
                    
                    Console.WriteLine(options[i]);
                    Console.ResetColor();
                }

                key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow) selectedIndex = selectedIndex == 0 ? options.Count - 1 : selectedIndex - 1;
                else if (key == ConsoleKey.DownArrow) selectedIndex = selectedIndex == options.Count - 1 ? 0 : selectedIndex + 1;

            } while (key != ConsoleKey.Enter);

            return selectedIndex;
        }

        private static void RegisterDriver()
        {
            Console.Clear();
            Console.WriteLine("--- Registrar Conductor ---");
            
            Console.Write("Nombre del conductor: ");
            var name = Console.ReadLine();

            Console.Write("Número de licencia: ");
            var license = Console.ReadLine();

            var vehicleOptions = new List<string> { "Guagua", "Carro Publico", "Motoconcho" };
            var vehicleSelection = ShowMenu("Seleccione el tipo de vehículo que conduce:", vehicleOptions);
            _ = VehicleFactory.CreateVehicle(vehicleOptions[vehicleSelection]);

            Console.WriteLine("\nConductor registrado exitosamente.");
        }

        private static void SimulateDay(SimulationService simulationService, RouteService routeService)
        {
            Console.Clear();
            Console.WriteLine("--- Simulación del Día ---");
            
            var routes = routeService.GetAllRoutes();
            if (!routes.Any())
            {
                Console.WriteLine("No hay rutas para simular.");
                return;
            }
            
            simulationService.SimulateDay(routes);
            Console.WriteLine("\nSimulación completada.");
        }

        private static void ShowDailyReport(RouteService routeService)
        {
            Console.Clear();
            Console.WriteLine("--- Reporte Diario ---");
            var routes = routeService.GetAllRoutes();

            if (!routes.Any())
            {
                Console.WriteLine("No hay rutas para mostrar.");
                return;
            }

            foreach (var route in routes)
            {
                var earnings = routeService.CalculateDailyEarnings(route);
                var profitability = routeService.CheckRouteProfitability(route);

                Console.WriteLine($"Ruta: {route.Name}");
                Console.WriteLine($"  Turno: {route.TimeSlot.GetDisplayName()}");
                Console.WriteLine($"  Vehículo: {route.Vehicle.Name} (Capacidad: {route.Vehicle.Capacity})");
                Console.WriteLine($"  Pasajeros: {route.Passengers.Count}");
                Console.WriteLine($"  Ganancias: {earnings:C}");

                if (!string.IsNullOrEmpty(profitability))
                    Console.WriteLine($"  Estado: {profitability}");

                var percentage = route.Vehicle.Capacity > 0 ? (double)route.Passengers.Count / route.Vehicle.Capacity : 0;
                var filled = (int)(percentage * 20);
                var bar = $"[{new string('█', filled)}{new string('░', 20 - filled)}] {percentage:P0}";
                Console.WriteLine($"  Ocupación: {bar}\n");
            }

            var reportPath = "reporte_diario.txt";
            File.WriteAllText(reportPath, GenerateReportContent(routes, routeService));
            Console.WriteLine($"--- Reporte exportado a {reportPath} ---");
        }

        private static string GenerateReportContent(IEnumerable<Route> routes, RouteService routeService)
        {
            var report = new StringBuilder();
            report.AppendLine("--- Reporte Diario de TransporteRD ---")
                  .AppendLine($"Fecha: {DateTime.Now}\n");
            
            foreach (var route in routes)
            {
                report.AppendLine($"Ruta: {route.Name} - {route.TimeSlot.GetDisplayName()}")
                      .AppendLine($"  Ganancias: {routeService.CalculateDailyEarnings(route):C}")
                      .AppendLine($"  Pasajeros: {route.Passengers.Count}/{route.Vehicle.Capacity}\n");
            }
            
            return report.ToString();
        }
    }
}