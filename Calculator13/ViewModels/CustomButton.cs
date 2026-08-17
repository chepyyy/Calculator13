using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Calculator13.ViewModels;


public class CustomButton : Button
{
    public static readonly StyledProperty<double> StartAngleProperty = AvaloniaProperty.Register<CustomButton, double>(nameof(StartAngle));
    public static readonly StyledProperty<double> EndAngleProperty = AvaloniaProperty.Register<CustomButton, double>(nameof(EndAngle));
    public static readonly StyledProperty<double> InterRadiusProperty = AvaloniaProperty.Register<CustomButton, double>(nameof(InterRadius));
    public static readonly StyledProperty<double> OuterRadiusProperty = AvaloniaProperty.Register<CustomButton, double>(nameof(OuterRadius));
    public static readonly StyledProperty<IBrush> BackgroundColorProperty = AvaloniaProperty.Register<CustomButton, IBrush>(nameof(BackgroundColor));

    public double StartAngle { get => GetValue(StartAngleProperty); set => SetValue(StartAngleProperty, value); }
    public double EndAngle { get => GetValue(EndAngleProperty); set => SetValue(EndAngleProperty, value); }
    public double InterRadius { get => GetValue(InterRadiusProperty); set => SetValue(InterRadiusProperty, value); }
    public double OuterRadius { get => GetValue(OuterRadiusProperty); set => SetValue(OuterRadiusProperty, value); }
    public IBrush BackgroundColor { get => GetValue(BackgroundColorProperty); set => SetValue(BackgroundColorProperty, value); }
    public String? Text { get; set; }

    private StreamGeometry? streamGeometry;
    private StreamGeometryContext? streamGeometryContext;
    static CustomButton()
    {
        AffectsRender<CustomButton>(InterRadiusProperty, OuterRadiusProperty, StartAngleProperty, EndAngleProperty, BackgroundColorProperty);
    }

    public sealed override void Render(DrawingContext context)
    {
        Point Center = new Point(Bounds.Center.X, Bounds.Center.Y);
        FormattedText Buttontext = new FormattedText(Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Arial"), 48, Brushes.Black);

        double startToRad = (StartAngle + 2) * Math.PI / 180;
        double endToRad = (EndAngle - 2) * Math.PI / 180;

        Point p1 = new Point(Center.X + OuterRadius * 0.95 * Math.Cos(startToRad), Center.Y + OuterRadius * 0.95 * Math.Sin(startToRad));
        Point p2 = new Point(Center.X + OuterRadius * 0.95 * Math.Cos(endToRad), Center.Y + OuterRadius * 0.95 * Math.Sin(endToRad));
        Point p3 = new Point(Center.X + InterRadius * 1.05 * Math.Cos(endToRad), Center.Y + InterRadius * 1.05 * Math.Sin(endToRad));
        Point p4 = new Point(Center.X + InterRadius * 1.05 * Math.Cos(startToRad), Center.Y + InterRadius * 1.05 * Math.Sin(startToRad));

        streamGeometry = new StreamGeometry();
        streamGeometryContext = streamGeometry.Open();

        streamGeometryContext.BeginFigure(p1, true);
        streamGeometryContext.ArcTo(p2, new Size(OuterRadius, OuterRadius), 0, false, SweepDirection.Clockwise);
        streamGeometryContext.LineTo(p3);
        streamGeometryContext.ArcTo(p4, new Size(InterRadius, InterRadius), 0, false, SweepDirection.CounterClockwise);
        streamGeometryContext.EndFigure(true);
        context.DrawGeometry(BackgroundColor, new ImmutablePen(Brushes.Black, 2), streamGeometry);

        double midRadius = (OuterRadius * 0.95 + InterRadius * 1.05) / 2;
        double midAngleToRad = ((StartAngle + 2 + EndAngle - 2) / 2) * Math.PI / 180;
        Point textCenterPoint = new Point(Center.X + midRadius * Math.Cos(midAngleToRad), Center.Y + midRadius * Math.Sin(midAngleToRad));
        context.DrawText(Buttontext, new Point(textCenterPoint.X - Buttontext.Width / 2, textCenterPoint.Y - Buttontext.Height / 2));

    }

}