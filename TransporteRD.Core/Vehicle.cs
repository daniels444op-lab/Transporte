
using System.Text.Json.Serialization;

namespace TransporteRD.Core
{
    [JsonDerivedType(typeof(Guagua), typeDiscriminator: "guagua")]
    [JsonDerivedType(typeof(CarroPublico), typeDiscriminator: "carro_publico")]
    [JsonDerivedType(typeof(Motoconcho), typeDiscriminator: "motoconcho")]
    public abstract class Vehicle
    {
        public string? Name { get; set; }
        public int Capacity { get; set; }
    }
}
