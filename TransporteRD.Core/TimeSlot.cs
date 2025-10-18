using System;

namespace TransporteRD.Core
{
    public enum TimeSlot
    {
        Manana = 1,     // 6:00 AM - 12:00 PM
        Tarde = 2,      // 12:00 PM - 6:00 PM  
        Noche = 3       // 6:00 PM - 6:00 AM
    }

    public static class TimeSlotExtensions
    {
        public static string GetDisplayName(this TimeSlot timeSlot)
        {
            return timeSlot switch
            {
                TimeSlot.Manana => "Mañana (6:00-12:00)",
                TimeSlot.Tarde => "Tarde (12:00-18:00)",
                TimeSlot.Noche => "Noche (18:00-6:00)",
                _ => "Desconocido"
            };
        }

        public static TimeSlot GetCurrentTimeSlot()
        {
            var hour = DateTime.Now.Hour;
            if (hour >= 6 && hour < 12)
                return TimeSlot.Manana;
            else if (hour >= 12 && hour < 18)
                return TimeSlot.Tarde;
            else
                return TimeSlot.Noche;
        }
    }
}