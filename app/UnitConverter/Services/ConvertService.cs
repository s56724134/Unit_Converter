using UnitConverter.Interfaces;
using UnitConverter.Models;

namespace UnitConverter.Services;

public class ConvertService : IConvert
{
    public ConvertLengthViewModel ConvertLength(ConvertLengthViewModel model)
    {
        // 統一轉換成「公尺」(m) 當作基準
        double valueInMeters = model.From.ToLower() switch
        {
            "mm" => model.Length / 1000,
            "cm" => model.Length / 100,
            "m" => model.Length,
            "km" => model.Length * 1000,
            "inch" => model.Length * 0.0254,
            "foot" => model.Length * 0.3048,
            "yard" => model.Length * 0.9144,
            "mile" => model.Length * 1609.34,
            _ => throw new ArgumentException("Unsupported unit")
        };

        // 再把「公尺」轉成目標單位
        model.Result = model.To.ToLower() switch
        {
            "mm" => valueInMeters * 1000,
            "cm" => valueInMeters * 100,
            "m" => valueInMeters,
            "km" => valueInMeters / 1000,
            "inch" => valueInMeters / 0.0254,
            "foot" => valueInMeters / 0.3048,
            "yard" => valueInMeters / 0.9144,
            "mile" => valueInMeters / 1609.34,
            _ => throw new ArgumentException("Unsupported unit")
        };

        return model;
    }
}

