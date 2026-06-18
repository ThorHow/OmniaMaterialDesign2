namespace OMNIA_MaterialDesignThemes2.Wpf;

public class TimePickerTextBox : TextBox
{
    static TimePickerTextBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(TimePickerTextBox), new FrameworkPropertyMetadata(typeof(TimePickerTextBox)));
    }
}
