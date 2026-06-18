namespace OMNIA_MaterialDesignThemes2.Wpf.Transitions;

public interface IZIndexController
{
    void Stack(params TransitionerSlide[] highestToLowest);
}
