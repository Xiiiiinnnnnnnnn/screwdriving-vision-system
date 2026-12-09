using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using MvCamCtrl.NET;
using System.Runtime.InteropServices;
using GxIAPINET;

namespace location
{
    public partial class Form1 : Form
    {
        private HObject ho_Image;
        private IImageData dahengImage;
        // Modbus TCP communication
        private ModbusHelper modbusHelper = new ModbusHelper();
        private ushort lastControlValue = 0;
        private System.Threading.Timer plcTimer;
        // Serialize PLC reads to prevent overlapping requests.
        private int plcReadBusy = 0;
        private bool isClosing = false;
        // Track whether communication with the PLC is interrupted.
        private bool isPLCDisconnected = false;
        // Automatic PLC reconnection timer
        private System.Threading.Timer plcReconnectTimer;
        // Track whether a PLC control word has been read successfully.
        private bool hasReadPLCCommand = false;
        // Prevent overlapping reconnection attempts.
        private int plcReconnectBusy = 0;
        // Track whether closing is deferred until automatic inspection finishes.
        private bool closePending = false;
        // Store the nine-point calibration matrices for the four camera positions.
        private HTuple[] hv_HomMat2D = new HTuple[4];
        // Store the active capture position. Zero means idle.
        private int currentPosition = 0;
        private bool[] isCalibrated = new bool[4];
        private HObject ho_Contours = null;
        private HObject ho_Cross = null;
        private HObject ho_FittedCircle=null;
 
        // Track whether screw detection has completed.
        private bool isDetectionCompleted = false;
        // Store the detected physical coordinates.
        private float detectedX = 0;
        private float detectedY = 0;

        // Track whether the current image was loaded from a local file.
        private bool HasImage = false;
        // Current image viewport
        private double row1 = 0;
        private double col1 = 0;
        private double row2 = 0;
        private double col2 = 0;
        // Mouse drag state
        private bool isDragging = false;

        // Position where the mouse button was pressed
        private double lastMouseX = 0;
        private double lastMouseY = 0;

        private UInt32 m_nBufSizeForDriver = 3072 * 2048 * 3;
        private byte[] m_pBufForDriver = new byte[3072 * 2048 * 3];
        private UInt32 m_nBufSizeForSaveImage = 3072 * 2048 * 3 * 3 + 2048;
        private byte[] m_pBufForSaveImage = new byte[3072 * 2048 * 3 * 3 + 2048];

        // Connect to the camera.
        private MyCamera.MV_CC_DEVICE_INFO_LIST m_pDeviceList;
        private MyCamera m_pMyCamera;

        private bool isCameraConnected = false;

        private string imagePath;
        // Daheng camera
        private IGXFactory gxFactory = IGXFactory.GetInstance();
        private IGXDevice gxDevice;
        private IGXStream gxStream;
        private bool isDahengSdkInitialized = false;
        public Form1()
        {
            InitializeComponent();
       
     
            // Connect to the PLC automatically.
            //string errorMessage;
            //modbusHelper.Connect(out errorMessage);
            //MessageBox.Show(errorMessage);

            m_pDeviceList = new MyCamera.MV_CC_DEVICE_INFO_LIST();
            ho_Image = new HObject();
            // Calculate the nine-point calibration matrix for position 1.
            hv_HomMat2D[0] = CalibrateNinePoints();
            isCalibrated[0] = true;
            // Calculate the nine-point calibration matrix for position 3.
            hv_HomMat2D[2] = CalibratePosition3();
            isCalibrated[2] = true;
        }

        private void EnumDahengCamera()
        {
            try
            {
                if (isCameraConnected)
                {
                    AddLog("相机已经连接，无需重复连接");
                    return;
                }
                // Initialize the Daheng SDK.
                if (!isDahengSdkInitialized)
                {
                    gxFactory.Init();
                    isDahengSdkInitialized = true;
                }

                // Create a list for discovered devices.
                List<IGXDeviceInfo> deviceInfoList = new List<IGXDeviceInfo>();

                // Enumerate cameras with a 2,000 ms timeout.
                gxFactory.UpdateDeviceList(2000, deviceInfoList);

                // Check whether a camera was found.
                if (deviceInfoList.Count == 0)
                {
                    isCameraConnected = false;

                    
                    AddLog("没有找到相机");
                    return;
                }

                // Display camera information.
                foreach (IGXDeviceInfo deviceInfo in deviceInfoList)
                {
                   
                    OpenDahengCamera(deviceInfo.GetSN());
                    break;
                }
            }
            catch (Exception ex)
            {
                AddLog("大恒相机枚举失败：" + ex.Message);
            }
        }

        private void OpenDahengCamera(string cameraSN)
        {
            try
            {
                gxDevice = gxFactory.OpenDeviceBySN(
                    cameraSN,
                    GX_ACCESS_MODE.GX_ACCESS_EXCLUSIVE
                );
                //SetDahengExposureAndGain();
                gxStream = gxDevice.OpenStream(0);

                gxStream.SetAcqusitionBufferNumber(5);
                IGXFeatureControl featureControl =
                gxDevice.GetRemoteFeatureControl();

                // Set continuous acquisition.
                featureControl.GetEnumFeature("AcquisitionMode")
                    .SetValue("Continuous");

                // Disable external triggering for continuous acquisition.
                featureControl.GetEnumFeature("TriggerMode")
                    .SetValue("Off");

                gxStream.StartGrab();

                gxDevice.GetRemoteFeatureControl()
                .GetCommandFeature("AcquisitionStart")
                .Execute();
                isCameraConnected = true;
                lblCameraStatus.Text = "相机：已连接";
                lblCameraStatus.ForeColor = Color.Green;
                AddLog("相机连接成功");
            }
            catch (Exception ex)
            {
                // Release resources allocated before the camera failed to open.
                ReleaseDahengCamera();

                isCameraConnected = false;

               
                AddLog("相机打开失败：" + ex.Message);
            }
        }

        // Connect to the PLC.
        private void ConnectPLC()
        {
            string errorMessage;

            if (modbusHelper.Connect(out errorMessage))
            {
                // Update the PLC status.
                lblPLCStatus.Text = "PLC：已连接";
                lblPLCStatus.ForeColor = Color.Green;

                StartPLCTimer();
                lblRunStatus.Text = "系统：自动检测中";
                lblRunStatus.ForeColor = Color.Green;
                AddLog("PLC 连接成功");
            }
            else
            {
                // Update the PLC status.
                lblPLCStatus.Text = "PLC：未连接";
                lblPLCStatus.ForeColor = Color.Red;

                // Update the system status.
                lblRunStatus.Text = "系统：等待 PLC 重连";
                lblRunStatus.ForeColor = Color.Orange;

                AddLog("PLC 连接失败：" + errorMessage);
                AddLog("等待 PLC 自动重连");

                // Start automatic reconnection.
                StartPLCReconnectTimer();
            }
        }

        // Read the PLC control word.

        private void ReadPLCCommand()
        {
            try
            {
                ushort controlValue;
                string errorMessage;

                // 1. Read the PLC control word.
                if (!modbusHelper.TryReadControlWord(
                    out controlValue,
                    out errorMessage))
                {

                    StartPLCReconnectTimer();
                    this.BeginInvoke(new Action(() =>
                    {
                        try
                        {
                            // Skip UI updates while the form is closing.
                            if (isClosing)
                            {
                                return;
                            }

                            if (!isPLCDisconnected)
                            {
                                isPLCDisconnected = true;

                                AddLog("PLC 通信中断");
                            }
                        }
                        finally
                        {
                            // Release the lock for this read cycle.
                            System.Threading.Interlocked.Exchange(
                                ref plcReadBusy, 0
                            );

                            // Retry closing if the user previously requested it.
                            if (closePending && !isClosing)
                            {
                                try
                                {
                                    this.BeginInvoke(new Action(() =>
                                    {
                                        if (closePending && !isClosing)
                                        {
                                            closePending = false;
                                            this.Close();
                                        }
                                    }));
                                }
                                catch
                                {
                                    // Skip UI updates if the form handle is unavailable.
                                }
                            }
                        }
                    }));

                    return;
                }
    
                // Clear the disconnected flag when PLC communication resumes.
                if (isPLCDisconnected)
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        if (!isClosing)
                        {
                            isPLCDisconnected = false;
                            AddLog("PLC 通信恢复");
                        }
                    }));
                }
                // 2. Run the automatic inspection workflow on the UI thread.
                this.BeginInvoke(new Action(() =>
                {
                    try
                    {
                        // Skip automatic inspection while the form is closing.
                        if (isClosing)
                        {
                            return;
                        }

                        // Process a changed control word.
                        // Also process the first successful control-word read.
                        if (!hasReadPLCCommand || controlValue != lastControlValue)
                        {
                            lastControlValue = controlValue;
                            hasReadPLCCommand = true;

                            lastControlValue = controlValue;

                            // Control words 1-4 select the four inspection positions.
                            if (controlValue >= 1 && controlValue <= 4)
                            {
                                // Reset the previous inspection result.
                                isDetectionCompleted = false;
                                detectedX = 0;
                                detectedY = 0;

                                // Clear the previously displayed coordinates.
                                lblX.Text = "X 坐标：--";
                                lblY.Text = "Y 坐标：--";

                                currentPosition = controlValue;
                                lblPosition.Text = "当前点位：" + currentPosition;
                                lblPosition.ForeColor = Color.Blue;

                                AddLog("收到 PLC 检测指令，当前点位：" + currentPosition);
                                // Update the inspection status.
                                lblDetectionStatus.Text = "检测状态：准备拍照";
                                lblDetectionStatus.ForeColor = Color.Orange;

                                

                                // Check whether the camera is connected.
                                if (!isCameraConnected)
                                {
                                    AddLog("相机尚未连接，无法执行拍照");
                                    return;
                                }

                                // Select the calibration matrix for this position.
                                int matrixIndex =
                                    (currentPosition <= 2) ? 0 : 2;

                                if (!isCalibrated[matrixIndex])
                                {
                                    AddLog("当前点位的参考标定矩阵尚未完成");
                                    return;
                                }
                                // Clear the PLC status word before capturing an image.
                                if (!modbusHelper.WriteStatusWord(0, out errorMessage))
                                {
                                    AddLog("PLC 状态字清零失败：" + errorMessage);
                                    return;
                                }

                                AddLog("PLC 状态字已清零，准备拍照");

                                // 3. Capture an image automatically.
                                AddLog("开始拍照");

                                lblDetectionStatus.Text = "检测状态：拍照中";
                                lblDetectionStatus.ForeColor = Color.Orange;
                                if (!TakePhoto())
                                {
                                    // Image capture failed.
                                    lblDetectionStatus.Text = "检测状态：拍照失败";
                                    lblDetectionStatus.ForeColor = Color.Red;

                                    AddLog("拍照失败，停止本次检测");
                                    return;
                                }

                                // Start vision inspection after a successful capture.
                                lblDetectionStatus.Text = "检测状态：检测中";
                                lblDetectionStatus.ForeColor = Color.Orange;

                                // 4. Run automatic inspection.
                                AddLog("开始自动检测");

                                TestScrew();

                      

                                // 5. Write the coordinates after a successful detection.
                                if (isDetectionCompleted)
                                {
                                    // Round coordinates to two decimal places.
                                    float x = (float)Math.Round(detectedX, 2);
                                    float y = (float)Math.Round(detectedY, 2);

                                    // Update the inspection status.
                                    lblDetectionStatus.Text = "检测状态：检测成功";
                                    lblDetectionStatus.ForeColor = Color.Green;

                                    // Update the X and Y coordinates.
                                    lblX.Text = "X 坐标：" + x.ToString("F2");
                                    lblY.Text = "Y 坐标：" + y.ToString("F2");

                                    if (modbusHelper.WriteCoordinates(
                                        x,
                                        y,
                                        out errorMessage))
                                    {
                                        AddLog(
                                            "坐标写入 PLC 成功，X = " + x.ToString("F2") +
                                            "，Y = " + y.ToString("F2")
                                        );
                                        lblDetectionStatus.Text = "检测状态：坐标写入成功";
                                        lblDetectionStatus.ForeColor = Color.Green;

                                        // 6. Write the status word after the coordinate write succeeds.
                                        if (modbusHelper.WriteStatusWord(
                                            (ushort)controlValue,
                                            out errorMessage))
                                        {
                                            AddLog("点位 " + controlValue + " 检测完成，状态字写入成功");

                                            // Mark inspection as complete.
                                            lblDetectionStatus.Text = "检测状态：检测完成";
                                            lblDetectionStatus.ForeColor = Color.Green;
                                        }
                                        else
                                        {
                                            lblDetectionStatus.Text = "检测状态：完成信号发送失败";
                                            lblDetectionStatus.ForeColor = Color.Red;

                                            AddLog("PLC 完成状态字写入失败：" + errorMessage);
                                        }
                                    }
                                    else
                                    {
                                        lblDetectionStatus.Text = "检测状态：坐标写入失败";
                                        lblDetectionStatus.ForeColor = Color.Red;

                                        AddLog("坐标写入 PLC 失败：" + errorMessage);
                                    }
                                }
                                else
                                {
                                    // Update the inspection status.
                                    lblDetectionStatus.Text = "检测状态：检测失败";
                                    lblDetectionStatus.ForeColor = Color.Red;

                                    // Clear the invalid coordinates for this attempt.
                                    lblX.Text = "X 坐标：--";
                                    lblY.Text = "Y 坐标：--";

                                    AddLog("检测失败，未向 PLC 写入完成状态");
                                }

                            }

                            // Control word 0 puts the system in standby.
                            else if (controlValue == 0)
                            {
                                lblDetectionStatus.Text = "检测状态：不运行";
                                lblDetectionStatus.ForeColor = Color.DimGray;

                                AddLog("PLC 控制字为 0，系统进入待机状态");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        AddLog("PLC 自动检测流程异常：" + ex.Message);
                    }
                    finally
                    {
                        // Release the lock for this read cycle.
                        System.Threading.Interlocked.Exchange(
                            ref plcReadBusy, 0
                        );

                        // Retry closing if the user previously requested it.
                        if (closePending && !isClosing)
                        {
                            try
                            {
                                this.BeginInvoke(new Action(() =>
                                {
                                    if (closePending && !isClosing)
                                    {
                                        closePending = false;
                                        this.Close();
                                    }
                                }));
                            }
                            catch
                            {
                                // Skip UI updates if the form handle is unavailable.
                            }
                        }
                    }
                }));
            }
            catch
            {
                // Release the read lock when an exception occurs.
                System.Threading.Interlocked.Exchange(
                    ref plcReadBusy, 0
                );

                // Retry closing if the user previously requested it.
                if (closePending && !isClosing)
                {
                    try
                    {
                        this.BeginInvoke(new Action(() =>
                        {
                            if (closePending && !isClosing)
                            {
                                closePending = false;
                                this.Close();
                            }
                        }));
                    }
                    catch
                    {
                        // Skip UI updates if the form handle is unavailable.
                    }
                }
            }
        }
        private void SetDahengExposureAndGain()
        {
            // Get the camera parameter control interface.
            IGXFeatureControl featureControl =
                gxDevice.GetRemoteFeatureControl();

            // 1. Set continuous acquisition mode.
            IEnumFeature acquisitionMode =
                featureControl.GetEnumFeature("AcquisitionMode");

            acquisitionMode.SetValue("Continuous");


            // 2. Set exposure mode to Timed.
            if (featureControl.IsImplemented("ExposureMode") &&
                featureControl.IsWritable("ExposureMode"))
            {
                IEnumFeature exposureMode =
                    featureControl.GetEnumFeature("ExposureMode");

                if (exposureMode.GetEnumEntryList().Contains("Timed"))
                {
                    exposureMode.SetValue("Timed");
                }
                else
                {
                    throw new Exception("相机不支持 Timed 曝光模式！");
                }
            }

            // 3. Set the exposure time to 50,000 microseconds.
            IFloatFeature exposure =
                featureControl.GetFloatFeature("ExposureTime");

            double exposureValue = 50000.0;

            if (!featureControl.IsImplemented("ExposureTime") ||
                !featureControl.IsWritable("ExposureTime") ||
                exposureValue < exposure.GetMin() ||
                exposureValue > exposure.GetMax())
            {
                throw new Exception("曝光时间设置失败或超出允许范围！");
            }

            exposure.SetValue(exposureValue);


            // 4. Select the gain channel.
            IEnumFeature gainSelector =
                featureControl.GetEnumFeature("GainSelector");

            List<string> gainEntries =
                gainSelector.GetEnumEntryList();

            if (gainEntries.Contains("AnalogAll"))
            {
                gainSelector.SetValue("AnalogAll");
            }
            else if (gainEntries.Contains("All"))
            {
                gainSelector.SetValue("All");
            }
            else
            {
                throw new Exception("相机不支持 AnalogAll 或 All 增益通道！");
            }


            // 5. Disable automatic gain if the camera supports it.
            if (featureControl.IsImplemented("GainAuto") &&
                featureControl.IsWritable("GainAuto"))
            {
                IEnumFeature gainAuto =
                    featureControl.GetEnumFeature("GainAuto");

                if (gainAuto.GetEnumEntryList().Contains("Off"))
                {
                    gainAuto.SetValue("Off");
                }
            }


            // 6. Set gain to zero.
            IFloatFeature gain =
                featureControl.GetFloatFeature("Gain");

            double gainValue = 0.0;

            if (!featureControl.IsImplemented("Gain") ||
                !featureControl.IsWritable("Gain") ||
                gainValue < gain.GetMin() ||
                gainValue > gain.GetMax())
            {
                throw new Exception("增益设置失败或超出允许范围！");
            }

            gain.SetValue(gainValue);


            // 7. Set automatic white balance to Continuous.
            if (featureControl.IsImplemented("BalanceWhiteAuto") &&
                featureControl.IsWritable("BalanceWhiteAuto"))
            {
                IEnumFeature balanceWhiteAuto =
                    featureControl.GetEnumFeature("BalanceWhiteAuto");

                if (balanceWhiteAuto.GetEnumEntryList().Contains("Continuous"))
                {
                    balanceWhiteAuto.SetValue("Continuous");
                }
                else
                {
                    throw new Exception("相机不支持 Continuous 自动白平衡！");
                }
            }
            else
            {
                throw new Exception("相机不支持设置自动白平衡！");
            }
        }


        private bool TakePhoto()
        {
            // Mark the image invalid before capture begins.
            HasImage = false;
            isDetectionCompleted = false;

            try
            {
                // 1. Check the camera and data stream.
                if (gxDevice == null || gxStream == null)
                {
                    AddLog("请先连接相机");
                    return false;
                }

                // 2. Wait up to five seconds for an image.
                dahengImage = gxStream.GetImage(5000);

                if (dahengImage == null)
                {
                    AddLog("获取图像失败：没有收到图像数据");
                    return false;
                }

                // 3. Check the acquisition status.
                if (dahengImage.GetStatus() !=
                    GX_FRAME_STATUS_LIST.GX_FRAME_STATUS_SUCCESS)
                {
                    AddLog("获取图像失败：图像数据不完整");
                    return false;
                }

                // 4. Read the width, height, and pixel format.
                int width = checked((int)dahengImage.GetWidth());
                int height = checked((int)dahengImage.GetHeight());

                GX_PIXEL_FORMAT_ENTRY pixelFormat =
                    dahengImage.GetPixelFormat();

                // 5. Check the pixel format.
                if (pixelFormat !=
                    GX_PIXEL_FORMAT_ENTRY.GX_PIXEL_FORMAT_BAYER_RG8)
                {
                    AddLog("当前像素格式暂不支持：" + pixelFormat);
                    return false;
                }

                // 6. Convert BayerRG8 to RGB24.
                IntPtr pImage = dahengImage.ConvertToRGB24(
                    GX_VALID_BIT_LIST.GX_BIT_0_7,
                    GX_BAYER_CONVERT_TYPE_LIST.GX_RAW2RGB_NEIGHBOUR,
                    false
                );

                if (pImage == IntPtr.Zero)
                {
                    AddLog("RGB图像转换失败");
                    return false;
                }

                // 7. Release the previous HALCON image.
                if (ho_Image != null)
                {
                    ho_Image.Dispose();
                    ho_Image = null;
                }

                // 8. Convert the RGB24 image to a HALCON image.
                HOperatorSet.GenImageInterleaved(
                    out ho_Image,
                    pImage,
                    "rgb",
                    width,
                    height,
                    -1,
                    "byte",
                    width,
                    height,
                    0,
                    0,
                    -1,
                    0
                );

                // 9. Update the image viewport.
                row1 = 0;
                col1 = 0;
                row2 = height - 1;
                col2 = width - 1;

                HOperatorSet.SetPart(
                    hWindowControl1.HalconWindow,
                    0,
                    0,
                    height - 1,
                    width - 1
                );

                // 10. Display the image.
                HOperatorSet.DispObj(
                    ho_Image,
                    hWindowControl1.HalconWindow
                );

                HasImage = true;
                AddLog("拍照成功");
                return true;
            }
            catch (Exception ex)
            {
                HasImage = false;
                AddLog("相机拍照失败：" + ex.Message);
                return false;
            }
            finally
            {
                // Release the Daheng SDK image buffer.
                if (dahengImage != null)
                {
                    dahengImage.Destroy();
                    dahengImage = null;
                }
            }
        }


        // Release PLC resources when the form closes.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Stop automatic reconnection and wait for any in-flight attempt.
            StopPLCReconnectTimer();

            // Stop the PLC polling timer.
            StopPLCTimer();

            // Defer closing while automatic PLC inspection is still running.
            if (System.Threading.Interlocked.CompareExchange(
                ref plcReadBusy, 0, 0) != 0)
            {
                e.Cancel = true;
                closePending = true;
                return;
            }

            // Call the base class closing handler first.
            base.OnFormClosing(e);

            // Keep resources allocated if another handler cancels closing.
            if (e.Cancel)
            {
                return;
            }

            // Mark the form as closing.
            isClosing = true;
            closePending = false;

            // Disconnect the PLC.
            try
            {
                if (modbusHelper != null)
                {
                    modbusHelper.Disconnect();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "断开 PLC 失败：" + ex.Message
                );
            }

            // Release the camera.
            try
            {
                ReleaseDahengCamera();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "释放相机失败：" + ex.Message
                );
            }

            // Release HALCON image objects.
            try
            {
                if (ho_Image != null)
                {
                    ho_Image.Dispose();
                    ho_Image = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "释放 ho_Image 失败：" + ex.Message
                );
            }

            try
            {
                if (ho_Contours != null)
                {
                    ho_Contours.Dispose();
                    ho_Contours = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "释放 ho_Contours 失败：" + ex.Message
                );
            }

            try
            {
                if (ho_FittedCircle != null)
                {
                    ho_FittedCircle.Dispose();
                    ho_FittedCircle = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "释放 ho_FittedCircle 失败：" + ex.Message
                );
            }

            try
            {
                if (ho_Cross != null)
                {
                    ho_Cross.Dispose();
                    ho_Cross = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "释放 ho_Cross 失败：" + ex.Message
                );
            }

            // This HALCON version does not require calling Dispose() on HTuple.
            // The entries in hv_HomMat2D require no individual cleanup here.
        }
       
        // Start the PLC reconnection timer.
        private void StartPLCReconnectTimer()
        {
            if (plcReconnectTimer != null)
            {
                return;
            }

            // Retry every three seconds.
            plcReconnectTimer = new System.Threading.Timer(
                TryReconnectPLC,
                null,
                3000,
                3000
            );
        }
        // Try reconnecting to the PLC.
        private void TryReconnectPLC(object state)
        {
            // Allow only one reconnection attempt at a time.
            if (System.Threading.Interlocked.Exchange(
                ref plcReconnectBusy, 1) == 1)
            {
                return;
            }

            try
            {
                string errorMessage;

                if (modbusHelper.Connect(out errorMessage))
                {
                    // Read the current PLC control word as the new baseline.
                    ushort currentControlValue;

                    if (modbusHelper.TryReadControlWord(
                        out currentControlValue,
                        out errorMessage))
                    {
                        lastControlValue = currentControlValue;
                    }
                    else
                    {
                        // Disconnect and wait for the next retry if the control word cannot be read.
                        modbusHelper.Disconnect();
                        return;
                    }
                    // Resume PLC polling.
                    StartPLCTimer();
                    // Stop the reconnection timer after reconnecting.
                    if (plcReconnectTimer != null)
                    {
                        plcReconnectTimer.Dispose();
                        plcReconnectTimer = null;
                    }

                    // Report the connection result on the UI thread.
                    this.BeginInvoke(new Action(() =>
                    {
                        if (!isClosing)
                        {
                            // Update the PLC status.
                            lblPLCStatus.Text = "PLC：已连接";
                            lblPLCStatus.ForeColor = Color.Green;
                            lblRunStatus.Text = "系统：自动检测中";
                            lblRunStatus.ForeColor = Color.Green;
                            AddLog("PLC 重新连接成功，等待新的检测指令"); 
                        }
                    }));
                }
            }
            catch
            {
                // Wait for the next attempt after a failed reconnection.
            }
            finally
            {
                System.Threading.Interlocked.Exchange(
                    ref plcReconnectBusy, 0
                );
            }
        }
       
        // Add timestamps to operational log entries.
        private void AddLog(string message)
        {
            txtResult.AppendText(
                "[" + DateTime.Now.ToString("HH:mm:ss") + "] " +
                message + Environment.NewLine
            );

            // Scroll to the latest log entry.
            txtResult.SelectionStart = txtResult.Text.Length;
            txtResult.ScrollToCaret();
        }
        // Start polling the PLC control word every 500 ms.
        private void StartPLCTimer()
        {
            if (plcTimer != null)
            {
                return;
            }
            plcTimer = new System.Threading.Timer(
                state =>
                {
            // Skip this poll if the previous inspection cycle is still running.
            if (System.Threading.Interlocked.CompareExchange(ref plcReadBusy, 1, 0) != 0)
                    {
                        return;
                    }

                    try
                    {
                // Read the PLC and run the full automatic inspection cycle.
                ReadPLCCommand();
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            if (!this.IsDisposed && this.IsHandleCreated)
                            {
                                this.BeginInvoke(new Action(() =>
                                {
                                    AddLog("PLC 自动流程发生异常：" + ex.Message);
                                }));
                            }
                        }
                        catch
                        {
                    // UI updates may be unavailable while the form is closing.
                }
                        finally
                        {
                            // Release the read lock.
                            System.Threading.Interlocked.Exchange(
                                ref plcReadBusy, 0
                            );

                            // Retry closing if the user previously requested it.
                            if (closePending && !isClosing)
                            {
                                try
                                {
                                    this.BeginInvoke(new Action(() =>
                                    {
                                        if (closePending && !isClosing)
                                        {
                                            closePending = false;
                                            this.Close();
                                        }
                                    }));
                                }
                                catch
                                {
                                    // Skip UI updates if the form handle is unavailable.
                                }
                            }
                        }
                    }
                },
                null,
                0,
                500
            );
        }
        // Stop PLC polling.
        private void StopPLCTimer()
        {
            if (plcTimer != null)
            {
                using (var waitHandle = new System.Threading.ManualResetEvent(false))
                {
                    if (plcTimer.Dispose(waitHandle))
                    {
                        waitHandle.WaitOne();
                    }
                }

                plcTimer = null;
            }
        }
        // Stop the PLC reconnection timer.
        private void StopPLCReconnectTimer()
        {
            if (plcReconnectTimer != null)
            {
                using (var waitHandle =
                    new System.Threading.ManualResetEvent(false))
                {
                    if (plcReconnectTimer.Dispose(waitHandle))
                    {
                        waitHandle.WaitOne();
                    }
                }

                plcReconnectTimer = null;
            }
        }
        // Compute the projective transform from pixel to physical coordinates using nine calibration points.
        private HTuple CalibrateNinePoints()
        {
            HTuple hv_Px = null;
            HTuple hv_Py = null;
            HTuple hv_Qx = null;
            HTuple hv_Qy = null;
            HTuple hv_HomMat2D = null;
            HTuple hv_Covariance = null;

            HTuple hv_Empty1 = new HTuple();
            HTuple hv_Empty2 = new HTuple();
            HTuple hv_Empty3 = new HTuple();
            HTuple hv_Empty4 = new HTuple();
            HTuple hv_Empty5 = new HTuple();
            HTuple hv_Empty6 = new HTuple();

            // Pixel X coordinates (columns) for the nine calibration points
            hv_Px = new HTuple(
                1398.19, 1401.83, 1405.70,
                1409.46, 1413.14,
                1300.10, 1303.62, 1307.07, 1310.63
            );

            // Pixel Y coordinates (rows) for the nine calibration points
            hv_Py = new HTuple(
                287.463, 473.476, 658.894,
                846.652, 1037.30,
                289.090, 474.403, 660.737, 848.112
            );

            // Physical X coordinates in millimeters for the nine calibration points
            hv_Qx = new HTuple(
                258.24, 257.83, 257.55,
                257.55, 257.55,
                265.86, 265.51, 265.36, 265.36
            );

            // Physical Y coordinates in millimeters for the nine calibration points
            hv_Qy = new HTuple(
                -227.68, -212.86, -197.66,
                -183.12, -167.94,
                -227.46, -212.50, -197.99, -182.90
            );

            HOperatorSet.VectorToProjHomMat2d(
                hv_Px,
                hv_Py,
                hv_Qx,
                hv_Qy,
                "normalized_dlt",
                hv_Empty1,
                hv_Empty2,
                hv_Empty3,
                hv_Empty4,
                hv_Empty5,
                hv_Empty6,
                out hv_HomMat2D,
                out hv_Covariance
            );

            // Return the calibration matrix for the caller to store.
            return hv_HomMat2D;
        }
        // Nine-point calibration for the third capture position
        private HTuple CalibratePosition3()
        {
            HTuple hv_Px = null;
            HTuple hv_Py = null;
            HTuple hv_Qx = null;
            HTuple hv_Qy = null;
            HTuple hv_HomMat2D = null;
            HTuple hv_Covariance = null;

            HTuple hv_Empty1 = new HTuple();
            HTuple hv_Empty2 = new HTuple();
            HTuple hv_Empty3 = new HTuple();
            HTuple hv_Empty4 = new HTuple();
            HTuple hv_Empty5 = new HTuple();
            HTuple hv_Empty6 = new HTuple();

            // Pixel X coordinates (columns)
            hv_Px = new HTuple(
                457.5, 416.889, 376.296,
                378.808, 419.893, 460.607,
                462.291, 422.235, 381.5
            );

            // Pixel Y coordinates (rows)
            hv_Py = new HTuple(
                425.5, 426.667, 427.852,
                507.0, 505.857, 505.0,
                582.802, 583.694, 585.0
            );

            // Physical X coordinates in millimeters
            hv_Qx = new HTuple(
                272.16, 264.56, 256.84,
                256.9, 264.68, 272.16,
                272.16, 264.78, 257.1
            );

            // Physical Y coordinates in millimeters
            hv_Qy = new HTuple(
                -409.1, -409.68, -409.75,
                -424.3, -424.06, -423.81,
                -438.51, -439.45, -439.32
            );

            HOperatorSet.VectorToProjHomMat2d(
                hv_Px,
                hv_Py,
                hv_Qx,
                hv_Qy,
                "normalized_dlt",
                hv_Empty1,
                hv_Empty2,
                hv_Empty3,
                hv_Empty4,
                hv_Empty5,
                hv_Empty6,
                out hv_HomMat2D,
                out hv_Covariance
            );

            // Return the calibration matrix for the caller to store.
            return hv_HomMat2D;
        }


        // Transform pixel coordinates into global physical coordinates.
        private void PixelToPhysical(
        HTuple row,
        HTuple column,
        out HTuple xPhysical,
        out HTuple yPhysical)
        {
            HTuple xHom;
            HTuple yHom;
            HTuple wHom;

            xPhysical = null;
            yPhysical = null;

            if (currentPosition < 1 || currentPosition > 4)
            {
                throw new Exception("当前拍照点位无效！");
            }

            // Positions 1 and 2 use the matrix for position 1.
            // Positions 3 and 4 use the matrix for position 3.
            int matrixIndex = (currentPosition <= 2) ? 0 : 2;

            if (!isCalibrated[matrixIndex] ||
                hv_HomMat2D[matrixIndex] == null)
            {
                throw new Exception("参考标定矩阵尚未完成九点标定！");
            }

            HOperatorSet.ProjectiveTransPoint2d(
                hv_HomMat2D[matrixIndex],
                column,
                row,
                1,
                out xHom,
                out yHom,
                out wHom
            );

            xPhysical = xHom / wHom;
            yPhysical = yHom / wHom;

            // For position 2, use the matrix for position 1 and add the platform offset from 1 to 2.
            if (currentPosition == 2)
            {
                xPhysical = xPhysical - 6.54;
                yPhysical = yPhysical - 51.24;
            }

            // For position 4, use the matrix for position 3 and add the platform offset from 3 to 4.
            if (currentPosition == 4)
            {
                xPhysical = xPhysical - 0;
                yPhysical = yPhysical - 47.36;
            }
        }
        private void ReleaseCamera()
        {
            if (m_pMyCamera == null)
            {
                isCameraConnected = false;
                return;
            }

            try
            {
                if (isCameraConnected)
                {
                    m_pMyCamera.MV_CC_StopGrabbing_NET();
                }
            }
            catch
            {
            }

            try
            {
                m_pMyCamera.MV_CC_CloseDevice_NET();
            }
            catch
            {
            }

            try
            {
                m_pMyCamera.MV_CC_DestroyDevice_NET();
            }
            catch
            {
            }

            m_pMyCamera = null;
            isCameraConnected = false;
        }
        // Release Daheng camera resources.
        private void ReleaseDahengCamera()
        {
            // 1. Stop image acquisition.
            if (gxStream != null)
            {
                try
                {
                    gxStream.StopGrab();
                }
                catch
                {
                }

                // 2. Close the data stream.
                try
                {
                    gxStream.Close();
                }
                catch
                {
                }

                gxStream = null;
            }

            // 3. Close the camera device.
            if (gxDevice != null)
            {
                try
                {
                    gxDevice.Close();
                }
                catch
                {
                }

                gxDevice = null;
            }

            // 4. Release the Daheng SDK.
            if (isDahengSdkInitialized)
            {
                try
                {
                    gxFactory.Uninit();
                }
                catch
                {
                }

                isDahengSdkInitialized = false;
            }

            isCameraConnected = false;
        }
       
        private void TestScrew()
        {
            isDetectionCompleted = false;
            detectedX = 0;
            detectedY = 0;

            if (!HasImage || ho_Image == null || !ho_Image.IsInitialized())
            {
                AddLog("当前没有有效图像，无法进行检测");
                return;
            }

            // Release the previous detection result.
            if (ho_Contours != null)
            {
                ho_Contours.Dispose();
                ho_Contours = null;
            }

            if (ho_FittedCircle != null)
            {
                ho_FittedCircle.Dispose();
                ho_FittedCircle = null;
            }

            if (ho_Cross != null)
            {
                ho_Cross.Dispose();
                ho_Cross = null;
            }

            // Temporary HALCON objects
            HObject ho_GrayImage = null;
            HObject ho_Region = null;
            HObject ho_ConnectedRegions = null;
            HObject ho_SelectedRegions = null;
            HObject ho_FinalCircle = null;

            // Temporary detection result objects
            HObject tempContours = null;
            HObject tempFittedCircle = null;
            HObject tempCross = null;

            // Temporary HTuple objects
            HTuple hv_Channels = null;
            HTuple hv_Number = null;

            HTuple hv_RowFit = null;
            HTuple hv_ColumnFit = null;
            HTuple hv_RadiusFit = null;
            HTuple hv_StartPhi = null;
            HTuple hv_EndPhi = null;
            HTuple hv_PointOrder = null;

            HTuple hv_XPhysical = null;
            HTuple hv_YPhysical = null;

            try
            {
                // 1. Grayscale conversion
                HOperatorSet.CountChannels(ho_Image, out hv_Channels);

                if (hv_Channels.I == 3)
                {
                    HOperatorSet.Rgb1ToGray(ho_Image, out ho_GrayImage);
                }
                else
                {
                    HOperatorSet.CopyImage(ho_Image, out ho_GrayImage);
                }

                // 2. Threshold segmentation
                HOperatorSet.Threshold(ho_GrayImage, out ho_Region, 143, 255);
                // 3. Connected component segmentation
                HOperatorSet.Connection(ho_Region, out ho_ConnectedRegions);
                // 4. Filter by area
                HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "area", "and", 400, 800);
                // 5. Filter by circularity
                HOperatorSet.SelectShape(ho_SelectedRegions, out ho_FinalCircle, "circularity", "and", 0.8, 1.0);
                // 6. Count detection results
                HOperatorSet.CountObj(ho_FinalCircle, out hv_Number);
                if (hv_Number.I == 0)
                {
                    AddLog("没有找到符合条件的螺丝");
                    return;
                }
                // 7. Generate contours
                HOperatorSet.GenContourRegionXld(ho_FinalCircle, out tempContours, "border");
                // 8. Circle fitting
                HOperatorSet.FitCircleContourXld(tempContours, "algebraic", -1, 0, 0, 3, 2, out hv_RowFit, out hv_ColumnFit, out hv_RadiusFit, out hv_StartPhi, out hv_EndPhi, out hv_PointOrder);

                // 9. Generate fitted circle
                HOperatorSet.GenCircleContourXld(out tempFittedCircle, hv_RowFit, hv_ColumnFit, hv_RadiusFit, 0, 6.28318, "positive", 1);

                // 10. Generate center cross
                HOperatorSet.GenCrossContourXld(out tempCross, hv_RowFit, hv_ColumnFit, 6, 0.785398);

                // 11. Convert pixel coordinates to physical coordinates
                PixelToPhysical(hv_RowFit, hv_ColumnFit, out hv_XPhysical, out hv_YPhysical);

                float actualX = (float)hv_XPhysical.D;
                float actualY = (float)hv_YPhysical.D;

                detectedX = actualX;
                detectedY = actualY;

                // 12. Store the detection result objects.
                ho_Contours = tempContours;
                ho_FittedCircle = tempFittedCircle;
                ho_Cross = tempCross;

                // Transfer ownership to the fields so finally does not release the objects again.
                tempContours = null;
                tempFittedCircle = null;
                tempCross = null;

                AddLog(
                        "检测成功，X = " + hv_XPhysical.D.ToString("F2") +
                        "，Y = " + hv_YPhysical.D.ToString("F2")
                    );

                // 13. Display the detection results.
                DisplayImage();

                // Mark detection complete after the display succeeds.
                isDetectionCompleted = true;

        
            }
            catch (Exception ex)
            {
                isDetectionCompleted = false;
                detectedX = 0;
                detectedY = 0;

                AddLog("检测发生异常：" + ex.Message);

                // Clear any result fields populated before detection failed.
                if (ho_Contours != null)
                {
                    ho_Contours.Dispose();
                    ho_Contours = null;
                }

                if (ho_FittedCircle != null)
                {
                    ho_FittedCircle.Dispose();
                    ho_FittedCircle = null;
                }

                if (ho_Cross != null)
                {
                    ho_Cross.Dispose();
                    ho_Cross = null;
                }
            }
            finally
            {
                // Release temporary HALCON image objects.
                if (ho_GrayImage != null)
                    ho_GrayImage.Dispose();

                if (ho_Region != null)
                    ho_Region.Dispose();

                if (ho_ConnectedRegions != null)
                    ho_ConnectedRegions.Dispose();

                if (ho_SelectedRegions != null)
                    ho_SelectedRegions.Dispose();

                if (ho_FinalCircle != null)
                    ho_FinalCircle.Dispose();

                // Release result objects whose ownership has not been transferred.
                if (tempContours != null)
                    tempContours.Dispose();

                if (tempFittedCircle != null)
                    tempFittedCircle.Dispose();

                if (tempCross != null)
                    tempCross.Dispose();

                // HTuple does not require a Dispose() call.
                // The runtime manages hv_Channels, hv_Number, hv_RowFit, and similar tuples.
            }
        }

        // Redraw the image and screw detection results.
        private void DisplayImage()
        {
            // Clear the previous display.
            HOperatorSet.ClearWindow(
                hWindowControl1.HalconWindow
            );

            // Redraw the source image.
            HOperatorSet.DispObj(
                ho_Image,
                hWindowControl1.HalconWindow
            );

            // Overlay the results once detection is complete.
            if (isDetectionCompleted)
            {
                // Green screw outline
                HOperatorSet.SetColor(
                    hWindowControl1.HalconWindow,
                    "green"
                );
                HOperatorSet.SetLineWidth(
                    hWindowControl1.HalconWindow,
                    3
                );
                // Draw the outline.
                HOperatorSet.DispObj(
                    ho_FittedCircle,
                    hWindowControl1.HalconWindow
                );

                // Red center crosshair
                HOperatorSet.SetColor(
                    hWindowControl1.HalconWindow,
                    "red"
                );
                // Draw the crosshair.
                HOperatorSet.DispObj(
                    ho_Cross,
                    hWindowControl1.HalconWindow
                );
            }
        }
        private Boolean IsMonoData(MyCamera.MvGvspPixelType enGvspPixelType)
        {
            switch (enGvspPixelType)
            {
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono8:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono10:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono10_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono12:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono12_Packed:
                    return true;

                default:
                    return false;
            }
        }

        /************************************************************************
         *  @fn     IsColorData()
         *  @brief Determine whether the image data is in color.
         *  @param enGvspPixelType [in] Pixel format.
         *  @return 0 on success or -1 on error.
         ************************************************************************/
        private Boolean IsColorData(MyCamera.MvGvspPixelType enGvspPixelType)
        {
            switch (enGvspPixelType)
            {
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGR8:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerRG8:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGB8:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerBG8:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGR10:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerRG10:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGB10:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerBG10:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGR12:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerRG12:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGB12:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerBG12:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGR10_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerRG10_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGB10_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerBG10_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGR12_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerRG12_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerGB12_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerBG12_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_RGB8_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_YUV422_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_YUV422_YUYV_Packed:
                case MyCamera.MvGvspPixelType.PixelType_Gvsp_YCBCR411_8_CBYYCRYY:
                    return true;

                default:
                    return false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        // Test button
        private void btn_Test_Click(object sender, EventArgs e)
        {
            currentPosition = 1;

            if (!HasImage)
            {
                AddLog("请先选择一张图片");
                return;
            }

            if (currentPosition < 1 || currentPosition > 4)
            {
                AddLog("请先选择模拟点位");
                return;
            }

            // Select the reference calibration matrix for the current position.
            int calibrationIndex = (currentPosition <= 2) ? 0 : 2;

            if (!isCalibrated[calibrationIndex])
            {
                AddLog("当前点位尚未完成标定");
                return;
            }

            AddLog("开始检测，当前模拟点位：" + currentPosition);
            lblPosition.Text = "当前点位：" + currentPosition;
            lblPosition.ForeColor = Color.Blue;
            TestScrew();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        // Capture button
        private void btn_photo_Click(object sender, EventArgs e)
        {
            TakePhoto();
        }
        // Connect to the camera.
        private void btnStart_Click(object sender, EventArgs e)
        {
            // Update the system status.
            lblRunStatus.Text = "系统：启动中";
            lblRunStatus.ForeColor = Color.Orange;

            // Discover and connect to the Daheng camera.
            EnumDahengCamera();

            // Connect to the PLC after connecting to the camera.
            if (isCameraConnected)
            {
                ConnectPLC();
            }
            else
            {
                // Automatic inspection requires a successful camera connection.
                lblRunStatus.Text = "系统：启动失败";
                lblRunStatus.ForeColor = Color.Red;
            }
           
        }
        // 3. Select a local image.
        private void btn_selectImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "请选择图片";

            openFileDialog.Filter =
                "图像文件|*.bmp;*.jpg;*.jpeg;*.png;*.tif;*.tiff";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                imagePath = openFileDialog.FileName;
                HasImage = false;
                // Clear the previous image's detection status.
                isDetectionCompleted = false;

                // Release the detection outline for the previous image.
                if (ho_Contours != null)
                {
                    ho_Contours.Dispose();
                    ho_Contours = null;
                }

                if (ho_FittedCircle != null)
                {
                    ho_FittedCircle.Dispose();
                    ho_FittedCircle = null;
                }

                if (ho_Cross != null)
                {
                    ho_Cross.Dispose();
                    ho_Cross = null;
                }

                // Release the previous image.
                if (ho_Image != null)
                {
                    ho_Image.Dispose();
                    ho_Image = null;
                }

                // Read the new image.
                HOperatorSet.ReadImage(out ho_Image, imagePath);
                HasImage = true;
                // Read the native width and height.
                HTuple imageWidth, imageHeight;

                HOperatorSet.GetImageSize(
                    ho_Image,
                    out imageWidth,
                    out imageHeight
                );
                // Store the initial image viewport.
                row1 = 0;
                col1 = 0;
                row2 = imageHeight.D - 1;
                col2 = imageWidth.D - 1;

                // Fit the viewport to the full image.
                HOperatorSet.SetPart(
                    hWindowControl1.HalconWindow,
                    0,
                    0,
                    imageHeight - 1,
                    imageWidth - 1
                );

                // Display the image.
                HOperatorSet.DispObj(
                    ho_Image,
                    hWindowControl1.HalconWindow
                );

                AddLog("图片读取成功");
            }
        }
        // Mouse zooming and panning
        private void hWindowControl1_HMouseWheel(object sender, HMouseEventArgs e)
        {
   
            // Zoom factor
            double scale = 1.0;

            if (e.Delta > 0)
            {
                // Scroll up to zoom in.
                scale = 0.8;
            }
            else if (e.Delta < 0)
            {
                // Scroll down to zoom out.
                scale = 1.25;
            }

            // Find the center of the current image viewport.
            double centerRow = (row1 + row2) / 2.0;
            double centerCol = (col1 + col2) / 2.0;

            // Calculate the new image viewport.
            double halfHeight = (row2 - row1 + 1) * scale / 2.0;
            double halfWidth = (col2 - col1 + 1) * scale / 2.0;

            row1 = centerRow - halfHeight;
            row2 = centerRow + halfHeight;
            col1 = centerCol - halfWidth;
            col2 = centerCol + halfWidth;

            // Update the HALCON viewport.
            HOperatorSet.SetPart(
                hWindowControl1.HalconWindow,
                (int)row1,
                (int)col1,
                (int)row2,
                (int)col2
            );
            DisplayImage();

        }

        private void hWindowControl1_HMouseDown(object sender, HMouseEventArgs e)
        {
            // Handle only the left mouse button.
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;

                // Record the current pointer position.
                lastMouseX = e.X;
                lastMouseY = e.Y;

                // Switch to the hand cursor.
                hWindowControl1.Cursor = Cursors.Hand;
            }
        }

        private void hWindowControl1_HMouseMove(object sender, HMouseEventArgs e)
        {
            // Pan only while the left mouse button is held.
            if (!isDragging)
            {
                return;
            }

            // Calculate the pointer displacement.
            double moveX = e.X - lastMouseX;
            double moveY = e.Y - lastMouseY;

            // Update the image viewport.
            col1 -= moveX;
            col2 -= moveX;

            row1 -= moveY;
            row2 -= moveY;

            // Update the stored pointer position.
            lastMouseX = e.X;
            lastMouseY = e.Y;

            // Update the HALCON viewport.
            HOperatorSet.SetPart(
                hWindowControl1.HalconWindow,
                (int)row1,
                (int)col1,
                (int)row2,
                (int)col2
            );
            DisplayImage();

        }

        private void hWindowControl1_HMouseUp(object sender, HMouseEventArgs e)
        {
            // Stop dragging the image.
            isDragging = false;

            // Restore the default cursor.
            hWindowControl1.Cursor = Cursors.Default;
        }

        private void btn1_Click_2(object sender, EventArgs e)
        {
            currentPosition = 1;

            if (!HasImage)
            {
                AddLog("请先选择一张照片！");
                return;
            }

            AddLog("开始检测，当前模拟点位：1");
            lblPosition.Text = "当前点位：" + currentPosition;
            TestScrew();
     
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            currentPosition = 3;

            if (!HasImage)
            {
                AddLog("请先选择一张照片");
                return;
            }

            AddLog("开始检测，当前模拟点位：3");
            lblPosition.Text = "当前点位：" + currentPosition;
            TestScrew();
       
        }

        private void btn2_Click_3(object sender, EventArgs e)
        {
            currentPosition = 2;

            if (!HasImage)
            {
                AddLog("请先选择一张照片");
                return;
            }

            if (!isCalibrated[0])
            {
                AddLog("1# 参考标定矩阵尚未完成");
                return;
            }

            AddLog("开始检测，当前模拟点位：2");
            lblPosition.Text = "当前点位：" + currentPosition;
            TestScrew();
           
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            currentPosition = 4;

            if (!HasImage)
            {
                AddLog("请先选择一张照片");
                return;
            }

            if (!isCalibrated[2])
            {
                AddLog("3# 参考标定矩阵尚未完成");
                return;
            }

            AddLog("开始检测，当前模拟点位：4");
            lblPosition.Text = "当前点位：" + currentPosition;
            TestScrew();
            
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            // Stop automatic PLC polling.
            StopPLCTimer();

            // Stop automatic PLC reconnection.
            StopPLCReconnectTimer();

            // Reset the recorded control word.
            lastControlValue = 0;

            // Update the system status.
            lblRunStatus.Text = "系统：已停止";
            lblRunStatus.ForeColor = Color.DimGray;

            // Reset the inspection status.
            lblDetectionStatus.Text = "检测状态：已停止";
            lblDetectionStatus.ForeColor = Color.DimGray;


            AddLog("自动检测已停止");

        }
    }
}
