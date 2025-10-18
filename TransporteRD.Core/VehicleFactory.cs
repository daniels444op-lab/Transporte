
namespace TransporteRD.Core
{
    public class VehicleFactory
    {
        public static Vehicle CreateVehicle(string type)
        {
            switch (type.ToLower())
            {
                case "guagua":
                    return new Guagua();
                case "carro publico":
                    return new CarroPublico();
                case "motoconcho":
                    return new Motoconcho();
                default:
                    throw new System.ArgumentException("Invalid vehicle type");
            }
        }
    }
}
