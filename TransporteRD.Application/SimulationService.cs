using System;
using System.Collections.Generic;
using System.Linq;
using TransporteRD.Core;

namespace TransporteRD.Application
{
    public class SimulationService
    {
        private readonly RouteService _routeService;
        private readonly Random _random = new();

        public SimulationService(RouteService routeService) => _routeService = routeService;

        public void SimulateDay(IEnumerable<Route> routes)
        {
            Console.WriteLine("Simulando operaciones del día...");
            
            foreach (var route in routes)
            {
                route.Passengers.Clear();
                int passengerCount = _random.Next(0, route.Vehicle.Capacity + 5);
                
                for (int i = 0; i < passengerCount; i++)
                    route.Passengers.Add(new Passenger { Name = $"Pasajero_Simulado_{i+1}" });
                
                Console.WriteLine($"  {route.Name}: {passengerCount}/{route.Vehicle.Capacity} pasajeros");
            }
        }
    }
}