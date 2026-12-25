namespace Repro;

public partial class PlayerPage : ContentPage
{
	public PlayerPage() => InitializeComponent();

	public Slider SliderOutsideRows => PageSlider;
	public Slider SliderInCompiledRow => (Slider)CompiledRows.Children[0];
	public Slider SliderInNotCompiledRow => (Slider)NotCompiledRows.Children[0];
	public Slider SliderInWorkaroundRow => (Slider)WorkaroundRows.Children[0];
	public CollectionView ListWithInheritedContext => PageList;
	public CollectionView ListWithAncestorSource => AncestorList;
	public Label LabelInVisualStateRow => (Label)VisualStateRows.Children[0];
}
