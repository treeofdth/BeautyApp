using System;
using System.IO;
using System.Windows.Media;

namespace BeautyApp.Models
{
    public partial class Product
    {
        public string FullImagePath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(MainImagePath))
                    return "/Resources/picture.png";

                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, MainImagePath.TrimStart('\\', '/'));
                return File.Exists(path) ? path : "/Resources/picture.png";
            }
        }

        public string StatusText => IsActive ? string.Empty : "Не активен";

        public SolidColorBrush CardBackground => IsActive
            ? Brushes.White
            : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E1E4FF"));
    }
}