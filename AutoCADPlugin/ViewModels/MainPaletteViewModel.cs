using AutoCADPlugin.Infrastructure;
using AutoCADPlugin.Commands;
using System.Windows.Input;

namespace AutoCADPlugin.ViewModels
{
    public class MainPaletteViewModel
    {
        public ICommand DrawCircle { get; }
        public ICommand DrawSquare { get; }
        public ICommand DrawTriangle { get; }
        public ICommand DrawTriangle3Pts { get; }
        public ICommand DrawDoor { get; }

        public MainPaletteViewModel()
        {
            DrawCircle = new RelayCommand(() => DrawCircleService.Execute());
            DrawSquare = new RelayCommand(() => DrawSquareService.Execute());
            DrawTriangle = new RelayCommand(() => DrawTriangleService.Execute());
            DrawTriangle3Pts = new RelayCommand(() => DrawTriangle3PtsService.Execute());
            DrawDoor = new RelayCommand(() => DrawDoorService.Execute());
        }
    }
}
