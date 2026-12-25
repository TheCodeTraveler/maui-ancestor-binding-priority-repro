namespace Repro;

public partial class PlayerPage : ContentPage
{
	public PlayerPage() => InitializeComponent();

	public Slider SliderOutsideRows => PageSlider;
	public Slider SliderInCompiledRow => (Slider)((Grid)CompiledRows.Children[0]).Children[0];
	public Slider SliderInNotCompiledRow => (Slider)((Grid)NotCompiledRows.Children[0]).Children[0];
	public Slider SliderInWorkaroundRow => (Slider)((Grid)WorkaroundRows.Children[0]).Children[0];
	public CollectionView ListWithInheritedContext => PageList;
	public CollectionView ListWithAncestorSource => AncestorList;
	public Label LabelInVisualStateRow => (Label)((Grid)VisualStateRows.Children[0]).Children[0];
}
