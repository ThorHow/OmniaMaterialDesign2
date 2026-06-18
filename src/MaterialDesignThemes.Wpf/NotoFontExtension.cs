using System.Windows.Media;

namespace OMNIA_MaterialDesignThemes2.Wpf;

[MarkupExtensionReturnType(typeof(FontFamily))]
public class NotoFontExtension : MarkupExtension
{
    private static readonly Lazy<FontFamily> _noto
        = new Lazy<FontFamily>(() =>
            new FontFamily(new Uri("pack://application:,,,/OMNIA_MaterialDesignThemes2.Wpf;component/Resources/Noto/"), "./#Noto"));

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return _noto.Value;
    }
}
