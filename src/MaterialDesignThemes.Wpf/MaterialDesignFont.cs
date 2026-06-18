using System.Windows.Media;

namespace OMNIA_MaterialDesignThemes2.Wpf;

[MarkupExtensionReturnType(typeof(FontFamily))]
public class MaterialDesignFontExtension : MarkupExtension
{
    private static readonly Lazy<FontFamily> _roboto
        = new Lazy<FontFamily>(() =>
            new FontFamily(new Uri("pack://application:,,,/OMNIA_MaterialDesignThemes2.Wpf;component/Resources/Roboto/"), "./#Roboto"));

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return _roboto.Value;
    }
}
