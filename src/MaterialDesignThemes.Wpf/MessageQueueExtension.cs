namespace OMNIA_MaterialDesignThemes2.Wpf;

/// <summary>
/// Provides shorthand to initialise a new <see cref="SnackbarMessageQueue"/> for a <see cref="Snackbar"/>.
/// </summary>
[MarkupExtensionReturnType(typeof(SnackbarMessageQueue))]
public class MessageQueueExtension : MarkupExtension
{
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        return new SnackbarMessageQueue();
    }
}
