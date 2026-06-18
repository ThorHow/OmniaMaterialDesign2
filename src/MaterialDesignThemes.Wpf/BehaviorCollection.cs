using Microsoft.Xaml.Behaviors;

namespace OMNIA_MaterialDesignThemes2.Wpf;

public class BehaviorCollection : FreezableCollection<Behavior>
{
    protected override Freezable CreateInstanceCore() => new BehaviorCollection();
}
