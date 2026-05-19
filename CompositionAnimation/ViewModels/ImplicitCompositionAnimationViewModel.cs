using System;
using Avalonia.Collections;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CompositionAnimation.ViewModels;

public partial class ImplicitCompositionAnimationViewModel : ViewModelBase
{
    [ObservableProperty] private AvaloniaList<FillRectViewModel> _brushes;

    public ImplicitCompositionAnimationViewModel()
    {
        Brushes = [];
        var random = new Random();
        for (var i = 0; i < 50; i++)
        {
            var color = Color.FromArgb(255, (byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256));
            Brushes.Add(new FillRectViewModel(color));
        }
    }
}