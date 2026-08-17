using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Calculator13.ViewModels;


public class CenterButton : Button
{

    public static readonly StyledProperty<double> RadiusProperty = AvaloniaProperty.Register<CenterButton, double>(nameof(Radius));
    public static readonly StyledProperty<IBrush> BackgroundColorProperty = AvaloniaProperty.Register<CenterButton, IBrush>(nameof(BackgroundColor));

    public double Radius { get => GetValue(RadiusProperty); set => SetValue(RadiusProperty, value); }
    public IBrush BackgroundColor { get => GetValue(BackgroundColorProperty); set => SetValue(BackgroundColorProperty, value); }
    public String? Text { get; set; }
    static CenterButton()
    {
        AffectsRender<CenterButton>(RadiusProperty, BackgroundColorProperty);
    }
    
    public sealed override void Render(DrawingContext context)
    {
        Point Center = new Point(Bounds.Center.X, Bounds.Center.Y);
        FormattedText Buttontext = new FormattedText(Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 96, Brushes.Black);

        context.DrawEllipse(BackgroundColor, new ImmutablePen(Brushes.Black, 2), Center, Radius*0.95, Radius*0.95);
        context.DrawText(Buttontext, new Point(Center.X- (Buttontext.Width / 2), Center.Y- (Buttontext.Height / 2)));
        
    }

}