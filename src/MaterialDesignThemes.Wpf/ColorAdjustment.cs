namespace OMNIA_MaterialDesignThemes2.Wpf;

public class ColorAdjustment : MarkupExtension
{
    public float DesiredContrastRatio { get; set; } = 4.5f;

    public Contrast Contrast { get; set; } = Contrast.Medium;

    public ColorSelection Colors { get; set; } = ColorSelection.All;

    public override object ProvideValue(IServiceProvider serviceProvider) => this;
}
