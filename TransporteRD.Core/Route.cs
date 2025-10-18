
using System;
using System.Collections.Generic;

namespace TransporteRD.Core
{
    public class Route
    {
        public string Name { get; set; } = string.Empty;
        public decimal Fare { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public Driver Driver { get; set; } = null!;
        public List<Passenger> Passengers { get; set; } = new List<Passenger>();

        // PROPIEDADES PARA HORARIOS
        public TimeSlot TimeSlot { get; set; } = TimeSlot.Manana;
        public DateTime AssignmentDate { get; set; } = DateTime.Today;
        public bool IsCompleted { get; set; }

        public Route()
        {
            // Constructor necesario para inicialización
        }

        public decimal CalculateEarningsForTimeSlot()
        {
            return Fare * Passengers.Count;
        }

        public bool IsOvercrowded()
        {
            return Vehicle != null && Passengers.Count > Vehicle.Capacity;
        }

        public double GetOccupancyRate()
        {
            if (Vehicle == null || Vehicle.Capacity == 0) return 0;
            return (double)Passengers.Count / Vehicle.Capacity * 100;
        }

        public bool TryAddPassenger(Passenger passenger)
        {
            if (Vehicle == null || Passengers.Count >= Vehicle.Capacity) 
                return false;
            
            Passengers.Add(passenger);
            return true;
        }

        public string GetTimeSlotInfo()
        {
            return TimeSlot.GetDisplayName();
        }
    }
}