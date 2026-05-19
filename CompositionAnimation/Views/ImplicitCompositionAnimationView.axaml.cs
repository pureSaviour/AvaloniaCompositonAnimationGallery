using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Rendering.Composition;
using Avalonia.Rendering.Composition.Animations;

namespace CompositionAnimation.Views;

public partial class ImplicitCompositionAnimationView : UserControl
{
    public ImplicitCompositionAnimationView()
    {
        InitializeComponent();
    }
    
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        EnsureImplicitAnimations();
        foreach (var item in ListBox.Items)
        {
            var container = ListBox.ContainerFromItem(item);
            if (container is ListBoxItem listBoxItem)
                AttachImplicitAnimation(listBoxItem);
        }
    }

    private void AttachImplicitAnimation(ListBoxItem listBoxItem)
    {
        var compositionVisual = ElementComposition.GetElementVisual(listBoxItem);
        compositionVisual!.ImplicitAnimations = _implicitAnimations;
    }

    private ImplicitAnimationCollection? _implicitAnimations;
 
    private void EnsureImplicitAnimations()
    {
        var compositor = ElementComposition.GetElementVisual(this)!.Compositor;
 
        var offsetAnimation = compositor.CreateVector3KeyFrameAnimation();
        offsetAnimation.Target = "Offset";
        offsetAnimation.InsertExpressionKeyFrame(1.0f, "this.FinalValue"); // 将动画最终值设定为更改的目标值
        offsetAnimation.Duration = TimeSpan.FromMilliseconds(400);
 
        var rotationAnimation = compositor.CreateScalarKeyFrameAnimation();
        rotationAnimation.Target = "RotationAngle";
        rotationAnimation.InsertKeyFrame(.5f, 0.160f);
        rotationAnimation.InsertKeyFrame(1f, 0f);
        rotationAnimation.Duration = TimeSpan.FromMilliseconds(400);
 
        var animationGroup = compositor.CreateAnimationGroup();
        animationGroup.Add(offsetAnimation);
        animationGroup.Add(rotationAnimation);
 
        _implicitAnimations = compositor.CreateImplicitAnimationCollection();
        _implicitAnimations["Offset"] = animationGroup; // 在 Offset 变化时自动触发此隐式动画组
        
    }

    private void ListBox_OnContainerPrepared(object? sender, ContainerPreparedEventArgs e)
    {
        if (e.Container is ListBoxItem container)
        {
            Console.WriteLine("Container prepared for item: " + container.Content);
            AttachImplicitAnimation(container);
        }
        
    }
}