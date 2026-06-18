namespace OMNIA_MaterialDesignThemes2.Wpf.Transitions;

public interface ITransitionWipe
{
    void Wipe(TransitionerSlide fromSlide, TransitionerSlide toSlide, Point origin, IZIndexController zIndexController);
}
