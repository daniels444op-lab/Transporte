#nullable disable
using TransporteRD.Core;
using TransporteRD.Infrastructure;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TransporteRD.Application
{
    public class RouteService
    {
        private readonly IRepository<Route> _routeRepository;

        public RouteService(IRepository<Route> routeRepository) => _routeRepository = routeRepository;

        public void RegisterRoute(Route route) => _routeRepository.Add(route);

        public void RegisterRouteWithTimeSlot(Route route, TimeSlot timeSlot)
        {
            route.TimeSlot = timeSlot;
            route.AssignmentDate = System.DateTime.Today;
            _routeRepository.Add(route);
        }

        public void AddPassenger(Route route, Passenger passenger)
        {
            if (route.Passengers.Count < route.Vehicle.Capacity)
            {
                route.Passengers.Add(passenger);
                _routeRepository.Update(route);
            }
            else throw new System.Exception("Ruta completa. No se pueden agregar más pasajeros.");
        }

        public void AddMultiplePassengers(Route route, int passengerCount)
        {
            int availableSeats = route.Vehicle.Capacity - route.Passengers.Count;
            
            if (passengerCount <= availableSeats)
            {
                for (int i = 0; i < passengerCount; i++)
                    route.Passengers.Add(new Passenger { Name = $"Pasajero_{route.Name}_{i+1}" });
                
                _routeRepository.Update(route);
            }
            else throw new System.Exception($"Solo hay {availableSeats} asientos disponibles. No se pueden agregar {passengerCount} pasajeros.");
        }

        public decimal CalculateDailyEarnings(Route route) => route.Passengers.Count * route.Fare;

        public string CheckRouteProfitability(Route route) => 
            (double)route.Passengers.Count / route.Vehicle.Capacity < 0.5 
            ? $"Advertencia: La ruta {route.Name} está poco rentable hoy." 
            : string.Empty;

        public IEnumerable<Route> GetAllRoutes() => _routeRepository.GetAll();

        // ========== MÉTODOS DE HORARIOS ==========

        public IEnumerable<Route> GetRoutesByTimeSlot(TimeSlot timeSlot) => 
            _routeRepository.GetAll().Where(r => r.TimeSlot == timeSlot && r.AssignmentDate.Date == System.DateTime.Today);

        public Dictionary<TimeSlot, List<Route>> GetRoutesGroupedByTimeSlot() => 
            _routeRepository.GetAll().Where(r => r.AssignmentDate.Date == System.DateTime.Today)
                .GroupBy(r => r.TimeSlot).ToDictionary(g => g.Key, g => g.ToList());

        public (int totalPassengers, decimal totalRevenue, int overcrowdedRoutes) GetTimeSlotStatistics(TimeSlot timeSlot)
        {
            var routes = GetRoutesByTimeSlot(timeSlot).ToList();
            return (routes.Sum(r => r.Passengers.Count), 
                    routes.Sum(r => r.CalculateEarningsForTimeSlot()), 
                    routes.Count(r => r.IsOvercrowded()));
        }

        public string GenerateTimeSlotReport()
        {
            var report = new StringBuilder();
            report.AppendLine("=== REPORTE POR TURNOS ===")
                  .AppendLine($"Fecha: {System.DateTime.Today:dd/MM/yyyy}")
                  .AppendLine();

            foreach (TimeSlot timeSlot in System.Enum.GetValues(typeof(TimeSlot)))
            {
                var routes = GetRoutesByTimeSlot(timeSlot).ToList();
                var stats = GetTimeSlotStatistics(timeSlot);
                
                report.AppendLine($"{timeSlot.GetDisplayName()}:")
                      .AppendLine($"  Rutas activas: {routes.Count}")
                      .AppendLine($"  Total pasajeros: {stats.totalPassengers}")
                      .AppendLine($"  Ganancias: {stats.totalRevenue:C}")
                      .AppendLine($"  Rutas sobrecupadas: {stats.overcrowdedRoutes}");
                
                if (routes.Count > 0) 
                    report.AppendLine($"  Ocupación promedio: {routes.Average(r => r.GetOccupancyRate()):F1}%");
                
                report.AppendLine();
            }

            return report.ToString();
        }

        public IEnumerable<Route> GetOvercrowdedRoutes() => _routeRepository.GetAll().Where(r => r.IsOvercrowded());

        public IEnumerable<Route> GetLowProfitabilityRoutes() => _routeRepository.GetAll().Where(r => r.GetOccupancyRate() < 50);

        public void ClearAllRoutes()
        {
            var allRoutes = _routeRepository.GetAll().ToList();
            foreach (var route in allRoutes) _routeRepository.Delete(route);
        }
    }
}