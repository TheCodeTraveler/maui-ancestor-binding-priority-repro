using System.Reflection;
using Microsoft.Maui.Dispatching;
using Repro;

DispatcherProvider.SetCurrent(new ConsoleDispatcherProvider());

var mauiVersion = typeof(ContentPage).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0];
Console.WriteLine($"MAUI {mauiVersion}, .NET {Environment.Version}");

var isBugShown = false;
var kinds = args.Length > 0 ? args : ["bug", "control", "workaround"];

DragSlider("bug", "Slider in a list row, compiled binding", static page => page.SliderInCompiledRow);
DragSlider("bug", "Slider in a list row, not compiled", static page => page.SliderInNotCompiledRow);
TapListItem("bug", "CollectionView.SelectedItem, ancestor source", static page => page.ListWithAncestorSource);
ReadVisualState("bug", "TextColor from a visual state in a list row", static page => page.LabelInVisualStateRow, Label.TextColorProperty);

DragSlider("control", "Slider outside the list, {Binding Volume}", static page => page.SliderOutsideRows);
TapListItem("control", "CollectionView.SelectedItem, {Binding SelectedTrack}", static page => page.ListWithInheritedContext);

DragSlider("workaround", "Slider in a list row, BindingContext.Volume of the page", static page => page.SliderInWorkaroundRow);
ReadVisualState("workaround", "BackgroundColor from a visual state, BindingContext.RowColor of the page", static page => page.SliderInWorkaroundRow, VisualElement.BackgroundColorProperty);

return isBugShown ? 1 : 0;

void DragSlider(string kind, string name, Func<PlayerPage, Slider> getSlider) => Run(kind, name, page =>
{
	var viewModel = (PlayerViewModel)page.BindingContext;
	var slider = getSlider(page);

	// SliderHandler sets the value this way when the user drags the thumb
	((ISlider)slider).Value = 40;
	var written = viewModel.Volume;

	viewModel.Volume = 70;

	return ($"drag to 40: view model {written} | view model sets 70: slider {slider.Value}", (written, slider.Value) is (40, 70));
});

void TapListItem(string kind, string name, Func<PlayerPage, CollectionView> getList) => Run(kind, name, page =>
{
	var viewModel = (PlayerViewModel)page.BindingContext;
	var list = getList(page);

	// The CollectionView handlers set the selection this way when the user taps an item
	list.SelectedItem = viewModel.Tracks[1];
	var written = viewModel.SelectedTrack?.Title;

	viewModel.SelectedTrack = null;
	var selected = (list.SelectedItem as Track)?.Title;

	return ($"tap Two: view model {written} | view model sets null: selected {selected ?? "null"}", (written, selected) is ("Two", null));
});

void ReadVisualState(string kind, string name, Func<PlayerPage, VisualElement> getElement, BindableProperty property) => Run(kind, name, page =>
{
	var expected = ((PlayerViewModel)page.BindingContext).RowColor;
	var actual = (Color?)getElement(page).GetValue(property);

	return ($"view model {expected.ToHex()} | shown {actual?.ToHex() ?? "null"}", Equals(expected, actual));
});

void Run(string kind, string name, Func<PlayerPage, (string Result, bool IsExpected)> getResult)
{
	if (!kinds.Contains(kind))
		return;

	var page = new PlayerPage { BindingContext = new PlayerViewModel() };
	var (result, isExpected) = getResult(page);
	isBugShown |= !isExpected;
	Console.WriteLine($"{kind}: {name} | {result} | {(isExpected ? "ok" : "WRONG")}");
}
