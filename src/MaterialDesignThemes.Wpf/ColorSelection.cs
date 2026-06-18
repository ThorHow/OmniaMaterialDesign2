namespace OMNIA_MaterialDesignThemes2.Wpf;

[Flags]
public enum ColorSelection
{
    None = 0,
    Primary = 1,
    Secondary = 2,
    All = Primary | Secondary
}
