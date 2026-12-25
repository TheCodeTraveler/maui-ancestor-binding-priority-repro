using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Repro;

public sealed record Track(string Title);

public sealed class PlayerViewModel : INotifyPropertyChanged
{
	double volume = 10;
	Track? selectedTrack;

	public event PropertyChangedEventHandler? PropertyChanged;

	public IReadOnlyList<Track> Tracks { get; } = new[] { new Track("One"), new Track("Two") };

	public Color RowColor { get; } = Colors.Red;

	public double Volume
	{
		get => volume;
		set
		{
			volume = value;
			OnPropertyChanged();
		}
	}

	public Track? SelectedTrack
	{
		get => selectedTrack;
		set
		{
			selectedTrack = value;
			OnPropertyChanged();
		}
	}

	void OnPropertyChanged([CallerMemberName] string? propertyName = null) => PropertyChanged?.Invoke(this, new(propertyName));
}
