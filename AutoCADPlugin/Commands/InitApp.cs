using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;

namespace AutoCADPlugin.Entry
{
    public class PluginEntry : IExtensionApplication
    {
        public void Initialize()
        {
            Application.DocumentManager.DocumentActivated += OnDocumentActivated;
        }

        private void OnDocumentActivated(object sender, DocumentCollectionEventArgs e)
        {
            Application.DocumentManager.DocumentActivated -= OnDocumentActivated;

            Ribbon.RibbonBuilder.CreateRibbon();
        }

        public void Terminate() { }
    }
}
