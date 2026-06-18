using System.Windows.Media.Animation;

namespace OMNIA_MaterialDesignThemes2.Wpf.Transitions;

public interface ITransitionEffect
{
    Timeline? Build<TSubject>(TSubject effectSubject) where TSubject : FrameworkElement, ITransitionEffectSubject;
}
