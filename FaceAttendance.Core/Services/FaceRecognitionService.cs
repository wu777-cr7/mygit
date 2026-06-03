using System.Runtime.InteropServices;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Face;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using FaceAttendance.Data.Models;

namespace FaceAttendance.Core.Services;

public class FaceRecognitionService : IDisposable
{
    private readonly CascadeClassifier _faceCascade;
    private LBPHFaceRecognizer? _recognizer;
    private bool _trained;

    public FaceRecognitionService()
    {
        var cascadePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "haarcascade_frontalface_default.xml");
        if (!File.Exists(cascadePath))
        {
            var opencvPath = FindCascadeFile();
            cascadePath = opencvPath ?? throw new FileNotFoundException("找不到 haarcascade_frontalface_default.xml");
        }
        _faceCascade = new CascadeClassifier(cascadePath);
    }

    private static string? FindCascadeFile()
    {
        var searchPaths = new List<string>();

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            var nugetRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages");
            searchPaths.Add(Path.Combine(nugetRoot, "emgu.cv.runtime.windows"));
        }

        searchPaths.Add(AppDomain.CurrentDomain.BaseDirectory);
        searchPaths.Add(Directory.GetCurrentDirectory());

        foreach (var basePath in searchPaths)
        {
            if (!Directory.Exists(basePath))
            {
                var matchingDirs = Directory.GetDirectories(Path.GetDirectoryName(basePath) ?? "", Path.GetFileName(basePath) + "*");
                foreach (var dir in matchingDirs)
                {
                    var result = SearchInDir(dir);
                    if (result != null) return result;
                }
            }
            else
            {
                var result = SearchInDir(basePath);
                if (result != null) return result;
            }
        }
        return null;
    }

    private static string? SearchInDir(string basePath)
    {
        foreach (var file in Directory.GetFiles(basePath, "haarcascade_frontalface_default.xml", SearchOption.AllDirectories))
            return file;
        return null;
    }

    public Mat? DetectFace(Mat image)
    {
        return DetectFace(image, out _);
    }

    public Mat? DetectFace(Mat image, out System.Drawing.Rectangle faceRect)
    {
        faceRect = default;
        using var gray = new Mat();
        CvInvoke.CvtColor(image, gray, ColorConversion.Bgr2Gray);
        CvInvoke.EqualizeHist(gray, gray);

        var faces = _faceCascade.DetectMultiScale(gray, 1.2, 4, new System.Drawing.Size(60, 60));
        if (faces.Length == 0) return null;

        var largest = faces.OrderByDescending(r => r.Width * r.Height).First();
        faceRect = largest;
        return new Mat(image, largest);
    }

    public void Train(IEnumerable<Employee> employees)
    {
        var faceImages = new List<Mat>();
        var labels = new List<int>();

        foreach (var emp in employees)
        {
            if (emp.FaceEncoding != null && emp.FaceEncoding.Length > 0)
            {
                // FaceEncoding stores JPEG-encoded bytes of the preprocessed face
                var mat = new Mat();
                CvInvoke.Imdecode(emp.FaceEncoding, ImreadModes.Grayscale, mat);
                if (!mat.IsEmpty)
                {
                    faceImages.Add(mat);
                    labels.Add(emp.Id);
                }
            }
        }

        if (faceImages.Count == 0) return;

        using var imagesVector = new VectorOfMat(faceImages.ToArray());
        using var labelsVector = new VectorOfInt(labels.ToArray());

        _recognizer?.Dispose();
        _recognizer = new LBPHFaceRecognizer(1, 8, 8, 8, 100);
        _recognizer.Train(imagesVector, labelsVector);
        _trained = true;

        foreach (var img in faceImages)
            img.Dispose();
    }

    public int Predict(Mat faceImage)
    {
        if (!_trained || _recognizer == null) return -1;

        using var gray = new Mat();
        if (faceImage.NumberOfChannels == 3)
            CvInvoke.CvtColor(faceImage, gray, ColorConversion.Bgr2Gray);
        else
            faceImage.CopyTo(gray);

        CvInvoke.Resize(gray, gray, new System.Drawing.Size(100, 100));
        CvInvoke.EqualizeHist(gray, gray);

        var result = _recognizer.Predict(gray);
        return result.Label;
    }

    public byte[] EncodeFace(Mat faceImage)
    {
        using var gray = new Mat();
        CvInvoke.CvtColor(faceImage, gray, ColorConversion.Bgr2Gray);
        CvInvoke.Resize(gray, gray, new System.Drawing.Size(100, 100));
        CvInvoke.EqualizeHist(gray, gray);

        // Encode as JPEG so Train can decode it back consistently
        using var buf = new VectorOfByte();
        CvInvoke.Imencode(".jpg", gray, buf);
        return buf.ToArray();
    }

    public void Dispose()
    {
        _faceCascade?.Dispose();
        _recognizer?.Dispose();
        GC.SuppressFinalize(this);
    }
}
