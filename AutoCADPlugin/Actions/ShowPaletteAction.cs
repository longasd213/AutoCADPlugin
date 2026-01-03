using AutoCADPlugin.ViewModels;
using AutoCADPlugin.Views;
using Autodesk.AutoCAD.Windows;
using System.Windows.Forms;
using System.Windows.Forms.Integration;

public class ShowPaletteAction
{
    private static PaletteSet _palette;

    public void Execute()
    {

        if (_palette == null)
        {
            _palette = new PaletteSet("Drawing Tools")
            {
                Size = new System.Drawing.Size(300, 400)
            };

            var view = new MyPalette
            {
                DataContext = new MainPaletteViewModel()
            };

            var host = new ElementHost
            {
                Dock = DockStyle.Fill,
                Child = view
            };

            _palette.Add("Main", host);
        }

        _palette.Visible = true;
    }
}
