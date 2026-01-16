using AutoCADPlugin.Views;
using Autodesk.AutoCAD.Windows;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;

public static class ShowPaletteAction
{
    private static PaletteSet _palette;

    public static PaletteSet Palette => _palette;

    public static void Execute()
    {
        // Nếu đã tồn tại → chỉ show lại
        if (_palette != null)
        {
            _palette.Visible = true;
            return;
        }

        _palette = new PaletteSet("Drawing Tools")
        {
            Size = new Size(350, 500),
            MinimumSize = new Size(300, 400),

            //  BẮT BUỘC có Style để dock đúng
            Style =
                PaletteSetStyles.ShowAutoHideButton |
                PaletteSetStyles.ShowCloseButton |
                PaletteSetStyles.ShowPropertiesMenu,

            //  Cho phép dock
            DockEnabled = DockSides.Left | DockSides.Right
        };

        var view = new MyPalette();

        var host = new ElementHost
        {
            Dock = DockStyle.Fill,
            Child = view
        };

        _palette.Add("Main", host);

        _palette.Visible = true;
    }
}
