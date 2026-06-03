using Emgu.CV;
using Emgu.CV.Structure;

namespace FaceAttendance.Core.Services;

public class CameraService : IDisposable
{
    private VideoCapture? _capture;
    private int _cameraIndex;

    public bool IsRunning => _capture != null && _capture.IsOpened;

    public bool Start(int cameraIndex = 0)
    {
        Stop();
        _cameraIndex = cameraIndex;
        _capture = new VideoCapture(cameraIndex);
        if (!_capture.IsOpened) return false;
        _capture.Set(Emgu.CV.CvEnum.CapProp.FrameWidth, 640);
        _capture.Set(Emgu.CV.CvEnum.CapProp.FrameHeight, 480);
        return true;
    }

    public Mat? CaptureFrame()
    {
        if (_capture == null || !_capture.IsOpened) return null;
        var frame = new Mat();
        if (!_capture.Read(frame) || frame.IsEmpty)
        {
            frame.Dispose();
            return null;
        }
        return frame;
    }

    public void Stop()
    {
        _capture?.Dispose();
        _capture = null;
    }

    public void Dispose()
    {
        Stop();
        GC.SuppressFinalize(this);
    }
}
