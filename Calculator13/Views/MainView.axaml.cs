
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Calculator13.ViewModels;
namespace Calculator13.Views;

public partial class MainView : UserControl
{


    public MainView()
    {
        string[] OuterButtonNames = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "A", "B", "C"];
        string[] InterButtonNames = [ "+", "-", "\U00000078", "÷", "<-","CL"];

        InitializeComponent();

        var CenterButton = new CenterButton { Text = "=", Tag = "Center" };
        CenterButton.CommandParameter=("=", 6);
        CenterButton.Bind(Button.CommandProperty, new Binding("OperationButtonClickCommand"));
        ButtonPanel.Children.Add(CenterButton);

        foreach (var buttonName in OuterButtonNames)
        {
            var button = new CustomButton
            {
                Text = buttonName,
                Tag = "Outer"
            };
            button.CommandParameter = buttonName;
            button.Bind(Button.CommandProperty, new Binding("NumberButtonClickCommand"));
            ButtonPanel.Children.Add(button);
            ButtonPanel.OuterChildCount++;
        }


        for (int i = 0; i < InterButtonNames.Count(); i++)
        {
            var button = new CustomButton
            {
                Text = InterButtonNames[i],
                Tag = "Inter"
            };
            button.CommandParameter = (InterButtonNames[i], i);
            button.Bind(Button.CommandProperty, new Binding("OperationButtonClickCommand"));
            ButtonPanel.Children.Add(button);
            ButtonPanel.InterChildCount++;
        }
    }

    
}