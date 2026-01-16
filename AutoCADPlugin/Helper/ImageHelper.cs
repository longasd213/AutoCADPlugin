using System;
using System.Reflection;
using System.Windows.Media.Imaging;

namespace AutoCADPlugin.Helpers
{
    public static class ImageHelper
    {
        public static BitmapImage Load(string relativePath)
        {
            var assemblyName = Assembly.GetExecutingAssembly().GetName().Name;

            var uri = new Uri(
                $"pack://application:,,,/{assemblyName};component/{relativePath}",
                UriKind.Absolute
            );

            var img = new BitmapImage();
            img.BeginInit();
            img.UriSource = uri;
            img.CacheOption = BitmapCacheOption.OnLoad;
            img.EndInit();
            img.Freeze(); 

            return img;
        }
    }
}
