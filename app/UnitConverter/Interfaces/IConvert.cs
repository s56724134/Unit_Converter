using UnitConverter.Models;

namespace UnitConverter.Interfaces;

public interface IConvert
{
    ConvertLengthViewModel ConvertLength(ConvertLengthViewModel model);
}