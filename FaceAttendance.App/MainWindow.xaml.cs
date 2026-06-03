using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using FaceAttendance.App.ViewModels;

namespace FaceAttendance.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        SetIcon();
        DataContext = new MainViewModel();
    }

    private void SetIcon()
    {
        try
        {
            var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png");
            if (File.Exists(logoPath))
            {
                var img = new BitmapImage();
                img.BeginInit();
                img.UriSource = new Uri(logoPath);
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.EndInit();
                Icon = img;
            }
        }
        catch
        {
            // Icon not critical
        }
    }
}
