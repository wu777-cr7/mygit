using System.IO;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Util;
using System.Windows.Media.Imaging;

namespace FaceAttendance.App.Helpers;

public static class ImageHelper
{
    public static BitmapImage MatToBitmapImage(Mat mat)
    {
        if (mat.IsEmpty) return new BitmapImage();

        var bytes = MatToBytes(mat);
        using var ms = new MemoryStream(bytes);

        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.StreamSource = ms;
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }

    public static byte[] MatToBytes(Mat mat)
    {
        using var buf = new VectorOfByte();
        CvInvoke.Imencode(".jpg", mat, buf);
        return buf.ToArray();
    }

    public static Mat BytesToMat(byte[] bytes)
    {
        using var buf = new VectorOfByte(bytes);
        var mat = new Mat();
        CvInvoke.Imdecode((IInputArray)buf, ImreadModes.AnyColor, mat);
        return mat;
    }

}
