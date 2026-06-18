using System.Windows.Media;

namespace OMNIA_MaterialDesignColors;

public interface ISwatch
{
    string Name { get; }
    IDictionary<MaterialDesignColor, Color> Lookup { get; }
}
