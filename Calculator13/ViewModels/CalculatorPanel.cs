using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calculator13.ViewModels;

public class CalculatorPanel : Panel
{
    public double radiusOffset { get; set; }
    public int InterChildCount;
    public int OuterChildCount;
    protected override Size MeasureOverride(Size availableSize)
    {
        foreach (var child in Children)
        {
            child.Measure(availableSize);
        }
        return availableSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double centerX = finalSize.Width / 2;
        double centerY = finalSize.Height / 2;
        double radius = Math.Min(centerX, centerY);

        double centerEnd = radius * 0.33;
        double interStart = radius * 0.33;
        double interEnd = radius * 0.66;

        double outerStart = radius * 0.66;
        double outerEnd = radius;
        int outerIdx = 0;
        int interIdx = 0;
        foreach (var child in Children)
        {
            child.Arrange(new Rect(new Point(0, 0), finalSize));

            if (child is CustomButton button)
            {
                if (button.Tag?.ToString() == "Outer" && OuterChildCount > 0)
                {
                    double step = 360.0 / OuterChildCount;
                    button.StartAngle = -90 - (step / 2) + (outerIdx * step);
                    button.EndAngle = -90 - (step / 2) + ((outerIdx + 1) * step);
                    button.InterRadius = outerStart;
                    button.OuterRadius = outerEnd;
                    outerIdx++;
                }
                else if (button.Tag?.ToString() == "Inter" && InterChildCount > 0)
                {
                    double step = 360.0 / InterChildCount;
                    button.StartAngle = -90 + (interIdx * step);
                    button.EndAngle = -90 + ((interIdx + 1) * step);
                    button.InterRadius = interStart;
                    button.OuterRadius = interEnd;
                    interIdx++;
                }

            }
            else if (child is CenterButton buttonCenter)
            {
                buttonCenter.Radius = centerEnd;
            }
        }   
        return finalSize;
    }
}