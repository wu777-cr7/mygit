using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Emgu.CV;
using Emgu.CV.CvEnum;
using FaceAttendance.App.Helpers;
using System.Windows;
using System.Windows.Media.Imaging;

namespace FaceAttendance.App.ViewModels;

public partial class CheckInViewModel : ObservableObject
{
    [ObservableProperty]
    private BitmapImage? _cameraImage;

    [ObservableProperty]
    private string _statusMessage = "准备就绪";

    [ObservableProperty]
    private string _lastRecord = string.Empty;

    [ObservableProperty]
    private string _recognitionLabel = string.Empty;

    [ObservableProperty]
    private string _recognitionColor = "Transparent";

    [ObservableProperty]
    private bool _isCameraOn;

    private CancellationTokenSource? _cts;
    private DateTime _lastRecognizeTime = DateTime.MinValue;
    private int _lastRecognizedId = -1;
    private int _stableCount;
    private int _stableId;

    [RelayCommand]
    private void StartCamera()
    {
        if (AppServices.Camera.Start(0))
        {
            IsCameraOn = true;
            StatusMessage = "摄像头已开启，请正对摄像头...";
            RecognitionLabel = string.Empty;
            RecognitionColor = "Transparent";
            _cts = new CancellationTokenSource();
            _ = CaptureLoop(_cts.Token);
        }
        else
        {
            StatusMessage = "摄像头打开失败！";
        }
    }

    private async Task CaptureLoop(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var frame = AppServices.Camera.CaptureFrame();
            if (frame != null)
            {
                CvInvoke.Flip(frame, frame, FlipType.Horizontal);

                var detected = AppServices.FaceRecognition.DetectFace(frame, out var faceRect);
                if (detected != null)
                {
                    var employeeId = AppServices.FaceRecognition.Predict(detected);

                    if (employeeId > 0)
                    {
                        if (employeeId == _stableId)
                            _stableCount++;
                        else
                        {
                            _stableId = employeeId;
                            _stableCount = 1;
                        }

                        if (_stableCount >= 2 && (DateTime.Now - _lastRecognizeTime).TotalSeconds > 5)
                        {
                            _lastRecognizeTime = DateTime.Now;
                            _lastRecognizedId = employeeId;
                            RecordAttendance(employeeId);
                        }

                        CvInvoke.Rectangle(frame, faceRect,
                            new Emgu.CV.Structure.MCvScalar(0, 255, 0), 2);

                        var name = AppServices.EmployeeRepo.GetById(employeeId)?.Name ?? "牛马";
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            RecognitionLabel = $"正在识别牛马：{name}";
                            RecognitionColor = "#4CAF50";
                        });
                    }
                    else
                    {
                        _stableCount = 0;
                        _stableId = -1;
                        CvInvoke.Rectangle(frame, faceRect,
                            new Emgu.CV.Structure.MCvScalar(255, 80, 80), 2);

                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            RecognitionLabel = "正在识别牛马：未录入";
                            RecognitionColor = "#F44336";
                        });
                    }

                    detected.Dispose();
                }
                else
                {
                    _stableCount = 0;
                    _stableId = -1;
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        RecognitionLabel = string.Empty;
                        RecognitionColor = "Transparent";
                    });
                }

                var bitmap = ImageHelper.MatToBitmapImage(frame);
                Application.Current.Dispatcher.Invoke(() => CameraImage = bitmap);
                frame.Dispose();
            }
            await Task.Delay(100);
        }
    }

    private void RecordAttendance(int employeeId)
    {
        var existing = AppServices.AttendanceRepo.GetLatestByEmployee(employeeId);
        var now = DateTime.Now;

        if (existing != null)
        {
            var lastTime = DateTime.Parse(existing.Timestamp);
            if ((now - lastTime).TotalMinutes < 5)
                return;
        }

        AppServices.AttendanceSvc.Record(employeeId);
        var emp = AppServices.EmployeeRepo.GetById(employeeId);
        var type = existing == null || existing.Type == "CheckOut" ? "签到" : "签退";

        Application.Current.Dispatcher.Invoke(() =>
        {
            LastRecord = $"{now:HH:mm:ss}  {emp?.Name} - {type}";
            StatusMessage = $"{emp?.Name} {type}成功！";
            MessageBox.Show($"{emp?.Name} {type}成功！", "提示",
                MessageBoxButton.OK, MessageBoxImage.Information);
            StopCamera();
        });
    }

    [RelayCommand]
    private void StopCamera()
    {
        _cts?.Cancel();
        AppServices.Camera.Stop();
        IsCameraOn = false;
        RecognitionLabel = string.Empty;
        RecognitionColor = "Transparent";
    }
}
