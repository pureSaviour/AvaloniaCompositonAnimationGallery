using System;
using System.Diagnostics;
using Avalonia.Collections;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CompositionAnimation.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase? _currentViewModel;

    [RelayCommand]
    private void ChangeVmTo(string vmName)
    {
        if (string.IsNullOrEmpty(vmName))
        {
            Debug.WriteLine("No vm selected");
            return;
        }
            
        vmName = vmName.Trim();
        if (vmName == "ImplicitAnimation")
        {
            CurrentViewModel = new ImplicitCompositionAnimationViewModel();
        }
    }
}