# .NET MAUI: a two-way binding to an ancestor's BindingContext becomes one-way after the first edit

Issue: [dotnet/maui#42458](https://github.com/dotnet/maui/issues/42458)

A `Slider` in a list row binds to the page's view model. After the user drags it, it no longer shows the view model's changes:

```xml
<Slider Value="{Binding Volume, Source={RelativeSource AncestorType={x:Type local:PlayerViewModel}}}" />
```

Needs only the .NET SDK 11.0.100 or a later 11.0.1xx ([global.json](global.json)): no workload, device or emulator. Uses Microsoft.Maui.Controls 11.0.20. The bindings are in [PlayerPage.xaml](PlayerPage.xaml), the steps in [Program.cs](Program.cs).

```sh
dotnet run -c Release
```

```text
MAUI 11.0.20, .NET 11.0.0
bug: Slider in a list row, compiled binding | drag to 40: view model 40 | view model sets 70: slider 40 | WRONG
bug: Slider in a list row, not compiled | drag to 40: view model 40 | view model sets 70: slider 40 | WRONG
bug: CollectionView.SelectedItem, ancestor source | tap Two: view model Two | view model sets null: selected Two | WRONG
bug: TextColor from a visual state in a list row | view model #FF0000 | shown null | WRONG
control: Slider outside the list, {Binding Volume} | drag to 40: view model 40 | view model sets 70: slider 70 | ok
control: CollectionView.SelectedItem, {Binding SelectedTrack} | tap Two: view model Two | view model sets null: selected null | ok
workaround: Slider in a list row, BindingContext.Volume of the page | drag to 40: view model 40 | view model sets 70: slider 70 | ok
workaround: BackgroundColor from a visual state, BindingContext.RowColor of the page | view model #FF0000 | shown #FF0000 | ok
```

- **Exit code:** 1 when a control doesn't show the view model's value, 0 when all do.
- **The steps are the handlers' own:** `SliderHandler` sets `Slider.Value` when the user drags the thumb, and the `CollectionView` handlers set `SelectedItem` when the user taps an item.
- **Workaround:** bind to the page and go through its `BindingContext` in the path: `{Binding BindingContext.Volume, Source={RelativeSource AncestorType={x:Type ContentPage}}}`.
- **The version that worked:** `dotnet run -c Release -p:MauiVersion=8.0.0-preview.6.8686` shows every value and returns 0. 8.0.3, the first stable .NET MAUI 8, doesn't.
- **.NET MAUI 8 to 10:** one of the four `bug` lines is right there, the `CollectionView`, because XAML doesn't compile a binding with a `Source` by default. With `-p:MauiVersion=10.0.130 -p:MauiEnableXamlCBindingWithSourceCompilation=true` that line is wrong too.
- **Possible fix:** [fix.patch](fix.patch), against dotnet/maui [11.0.20](https://github.com/dotnet/maui/tree/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806), with tests. On `main` the two source changes apply as they are, and the tests need to be added by hand.

The [workflow](.github/workflows/repro.yml) runs on Linux and Windows. It is green only when the four `bug` lines are wrong and everything else is right.
