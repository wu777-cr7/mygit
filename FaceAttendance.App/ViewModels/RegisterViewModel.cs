using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Emgu.CV;
using Emgu.CV.CvEnum;
using FaceAttendance.App.Helpers;
using FaceAttendance.Data.Models;
using System.Windows;
using System.Windows.Media.Imaging;

namespace FaceAttendance.App.ViewModels;

public partial class RegisterViewModel : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _department = string.Empty;

    [ObservableProperty]
    private BitmapImage? _cameraImage;

    [ObservableProperty]
    private string _statusMessage = "准备就绪";

    [ObservableProperty]
    private bool _isCameraOn;

    private CancellationTokenSource? _cts;

    [RelayCommand]
    private void StartCamera()
    {
        if (AppServices.Camera.Start(0))
        {
            IsCameraOn = true;
            StatusMessage = "摄像头已开启，请正对摄像头";
            _cts = new CancellationTokenSource();
            _ = CaptureLoop(_cts.Token);
        }
        else
        {
            StatusMessage = "摄像头打开失败！请检查摄像头";
        }
    }

    private async Task CaptureLoop(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var frame = AppServices.Camera.CaptureFrame();
            if (frame != null)
            {
                // Flip horizontally for mirror effect
                CvInvoke.Flip(frame, frame, FlipType.Horizontal);

                var detected = AppServices.FaceRecognition.DetectFace(frame, out var faceRect);
                if (detected != null)
                {
                    CvInvoke.Rectangle(frame, faceRect,
                        new Emgu.CV.Structure.MCvScalar(0, 255, 0), 2);
                    detected.Dispose();
                }

                var bitmap = ImageHelper.MatToBitmapImage(frame);
                await Application.Current.Dispatcher.InvokeAsync(() => CameraImage = bitmap);
                frame.Dispose();
            }
            await Task.Delay(33);
        }
    }

    [RelayCommand]
    private void CaptureAndRegister()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            StatusMessage = "请输入姓名！";
            return;
        }
        if (string.IsNullOrWhiteSpace(Department))
        {
            StatusMessage = "请输入部门！";
            return;
        }
        if (!IsCameraOn)
        {
            StatusMessage = "请先开启摄像头！";
            return;
        }

        var frame = AppServices.Camera.CaptureFrame();
        if (frame == null)
        {
            StatusMessage = "无法捕获画面";
            return;
        }

        // Flip to match what user sees
        CvInvoke.Flip(frame, frame, FlipType.Horizontal);

        using var face = AppServices.FaceRecognition.DetectFace(frame);
        if (face == null)
        {
            StatusMessage = "未检测到人脸，请正对摄像头并保持光线充足";
            frame.Dispose();
            return;
        }

        var encoding = AppServices.FaceRecognition.EncodeFace(face);
        var imageBytes = ImageHelper.MatToBytes(face);

        var employee = new Employee
        {
            Name = Name.Trim(),
            Department = Department.Trim(),
            FaceEncoding = encoding,
            FaceImage = imageBytes,
            CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };

        AppServices.EmployeeRepo.Add(employee);
        AppServices.RefreshFaceRecognition();

        frame.Dispose();
        Name = string.Empty;
        Department = string.Empty;
        StatusMessage = $"注册成功！{employee.Name} 已录入";
    }

    [RelayCommand]
    private void StopCamera()
    {
        _cts?.Cancel();
        AppServices.Camera.Stop();
        IsCameraOn = false;
        CameraImage = null;
    }
}
