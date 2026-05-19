using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CompositionAnimation.ViewModels;

public partial class FillRectViewModel : ViewModelBase
{
    [ObservableProperty] private ISolidColorBrush _brush;
    [ObservableProperty] private ISolidColorBrush _oppositeBrush;
    [ObservableProperty] private string _colorStr;

    public FillRectViewModel(Color color)
    {
        _brush = new SolidColorBrush(color);
        _oppositeBrush = new SolidColorBrush(Color.FromArgb(color.A, (byte)(255 - color.R), (byte)(255 - color.G), (byte)(255 - color.B)));
        _colorStr = $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";
    }
}