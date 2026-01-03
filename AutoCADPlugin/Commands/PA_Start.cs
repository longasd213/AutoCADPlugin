using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.Windows;
using System.Windows.Forms.Integration;
using AutoCADPlugin.Views;

namespace AutoCADPlugin.Commands
{
    public class PA_Start
    {
       // static PaletteSet _palette;

        [CommandMethod("PA_START")]
        public void ShowPalette()   
        {

            new ShowPaletteAction().Execute();

            
        }
    }
}
