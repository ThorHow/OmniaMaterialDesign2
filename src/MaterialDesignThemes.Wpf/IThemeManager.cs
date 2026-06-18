namespace OMNIA_MaterialDesignThemes2.Wpf;

public interface IThemeManager
{
    event EventHandler<ThemeChangedEventArgs>? ThemeChanged;
}
