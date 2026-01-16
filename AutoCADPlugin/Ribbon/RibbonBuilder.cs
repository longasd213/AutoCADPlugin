using AutoCADPlugin.Helpers;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.Windows;
using System.ComponentModel;
using System.Resources;
using System.Windows.Input;
namespace AutoCADPlugin.Ribbon
{
    public static class RibbonBuilder
    {
        public static void CreateRibbon()
        {
            var ribbon = ComponentManager.Ribbon;
            if (ribbon == null) return;

            // tránh tạo trùng
            foreach (RibbonTab t in ribbon.Tabs)
                if (t.Id == "MY_TAB") return;

            var tab = new RibbonTab
            {
                Title = "My Tools",
                Id = "MY_TAB"
            };

            var panelSource = new RibbonPanelSource
            {
                Title = "Draw"
            };

            var panel = new RibbonPanel
            {
                Source = panelSource
            };

            var btn = new RibbonButton
            {
                Text = "Start",
                ShowText = true,
                Size = RibbonItemSize.Large,
                LargeImage = ImageHelper.Load("Resources/spider32.png"),
                Image = ImageHelper.Load("Resources/spider.png"),
                CommandHandler = new RibbonCommandHandler("PA_START")
              
            };

            panelSource.Items.Add(btn);
            tab.Panels.Add(panel);

            ribbon.Tabs.Add(tab);
            ribbon.ActiveTab = tab;
        }
    }
}
