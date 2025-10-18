using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TransporteRD.Core;

namespace TransporteRD.Application
{
    public class StatisticsService
    {
        private readonly RouteService _routeService;

        public StatisticsService(RouteService routeService)
        {
            _routeService = routeService;
        }

        public class TimeSlotStats
        {
            public TimeSlot TimeSlot { get; set; }
            public int TotalPassengers { get; set; }
            public decimal TotalRevenue { get; set; }
            public int TotalRoutes { get; set; }
            public int OvercrowdedRoutes { get; set; }
            public double AverageOccupancyRate { get; set; }
        }

        public List<TimeSlotStats> GetTimeSlotStatistics()
        {
            var statistics = new List<TimeSlotStats>();
            var groupedRoutes = _routeService.GetRoutesGroupedByTimeSlot();

            foreach (TimeSlot timeSlot in Enum.GetValues(typeof(TimeSlot)))
            {
                var routes = groupedRoutes.ContainsKey(timeSlot) ? groupedRoutes[timeSlot] : new List<Route>();
                var stats = _routeService.GetTimeSlotStatistics(timeSlot);
                
                var averageOccupancy = routes.Any() ? 
                    routes.Average(r => r.GetOccupancyRate()) : 0;

                statistics.Add(new TimeSlotStats
                {
                    TimeSlot = timeSlot,
                    TotalPassengers = stats.totalPassengers,
                    TotalRevenue = stats.totalRevenue,
                    TotalRoutes = routes.Count,
                    OvercrowdedRoutes = stats.overcrowdedRoutes,
                    AverageOccupancyRate = averageOccupancy
                });
            }

            return statistics;
        }

        public string GenerateTextBarChart(int maxBarWidth = 50)
        {
            var statistics = GetTimeSlotStatistics();
            var chart = new StringBuilder();

            chart.AppendLine("📊 ESTADÍSTICAS POR TURNO CON BARRAS 📊");
            chart.AppendLine("========================================");
            chart.AppendLine();

            foreach (var stats in statistics)
            {
                var timeSlotName = stats.TimeSlot.GetDisplayName();
                var barWidth = (int)(stats.AverageOccupancyRate / 100 * maxBarWidth);
                var bar = new string('█', barWidth) + new string('░', maxBarWidth - barWidth);
                
                chart.AppendLine($"{timeSlotName}:");
                chart.AppendLine($"  📊 Ocupación promedio: {bar} {stats.AverageOccupancyRate:F1}%");
                chart.AppendLine($"  👥 Total pasajeros: {stats.TotalPassengers}");
                chart.AppendLine($"  💰 Ganancias: {stats.TotalRevenue:C}");
                chart.AppendLine($"  🚌 Rutas activas: {stats.TotalRoutes}");
                chart.AppendLine($"  ⚠️  Rutas sobrecupadas: {stats.OvercrowdedRoutes}");
                chart.AppendLine();
            }

            return chart.ToString();
        }
    }
}