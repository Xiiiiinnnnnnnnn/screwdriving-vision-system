namespace location
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Release the resources in use.
        /// </summary>
        /// <param name="disposing">True to dispose of managed resources. Otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// Method required by the Windows Forms Designer.
        /// Edit through the designer to preserve its generated code.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_Test = new System.Windows.Forms.Button();
            this.btn_photo = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btn_selectImage = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.hWindowControl1 = new HalconDotNet.HWindowControl();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblCameraStatus = new System.Windows.Forms.Label();
            this.lblPLCStatus = new System.Windows.Forms.Label();
            this.lblRunStatus = new System.Windows.Forms.Label();
            this.lblPosition = new System.Windows.Forms.Label();
            this.lblDetectionStatus = new System.Windows.Forms.Label();
            this.lblX = new System.Windows.Forms.Label();
            this.lblY = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.grpDeviceStatus = new System.Windows.Forms.GroupBox();
            this.grpDetectionInfo = new System.Windows.Forms.GroupBox();
            this.panel1.SuspendLayout();
            this.grpDeviceStatus.SuspendLayout();
            this.grpDetectionInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Test
            // 
            this.btn_Test.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btn_Test.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Test.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Test.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Test.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_Test.Location = new System.Drawing.Point(1067, 530);
            this.btn_Test.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_Test.Name = "btn_Test";
            this.btn_Test.Size = new System.Drawing.Size(176, 55);
            this.btn_Test.TabIndex = 1;
            this.btn_Test.Text = "测试";
            this.btn_Test.UseVisualStyleBackColor = false;
            this.btn_Test.Click += new System.EventHandler(this.btn_Test_Click);
            // 
            // btn_photo
            // 
            this.btn_photo.BackColor = System.Drawing.Color.RoyalBlue;
            this.btn_photo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_photo.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_photo.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_photo.Location = new System.Drawing.Point(3, 28);
            this.btn_photo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_photo.Name = "btn_photo";
            this.btn_photo.Size = new System.Drawing.Size(204, 95);
            this.btn_photo.TabIndex = 2;
            this.btn_photo.Text = "拍照";
            this.btn_photo.UseVisualStyleBackColor = false;
            this.btn_photo.Click += new System.EventHandler(this.btn_photo_Click);
            // 
            // txtResult
            // 
            this.txtResult.BackColor = System.Drawing.Color.Gainsboro;
            this.txtResult.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.txtResult.Location = new System.Drawing.Point(4, 628);
            this.txtResult.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResult.Size = new System.Drawing.Size(1239, 172);
            this.txtResult.TabIndex = 3;
            this.txtResult.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(105)))), ((int)(((byte)(170)))));
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStart.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnStart.Location = new System.Drawing.Point(912, 95);
            this.btnStart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(315, 75);
            this.btnStart.TabIndex = 4;
            this.btnStart.Text = "启动自动检测";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btn_selectImage
            // 
            this.btn_selectImage.BackColor = System.Drawing.Color.Ivory;
            this.btn_selectImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_selectImage.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_selectImage.Location = new System.Drawing.Point(877, 530);
            this.btn_selectImage.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_selectImage.Name = "btn_selectImage";
            this.btn_selectImage.Size = new System.Drawing.Size(181, 55);
            this.btn_selectImage.TabIndex = 5;
            this.btn_selectImage.Text = "📂 浏览图片";
            this.btn_selectImage.UseVisualStyleBackColor = false;
            this.btn_selectImage.Click += new System.EventHandler(this.btn_selectImage_Click);
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(215, 28);
            this.btn1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(33, 29);
            this.btn1.TabIndex = 6;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.btn1_Click_2);
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(265, 28);
            this.btn2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(31, 29);
            this.btn2.TabIndex = 7;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.btn2_Click_3);
            // 
            // btn3
            // 
            this.btn3.Location = new System.Drawing.Point(215, 94);
            this.btn3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(33, 29);
            this.btn3.TabIndex = 8;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.btn3_Click);
            // 
            // btn4
            // 
            this.btn4.Location = new System.Drawing.Point(265, 94);
            this.btn4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(31, 29);
            this.btn4.TabIndex = 9;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.btn4_Click);
            // 
            // hWindowControl1
            // 
            this.hWindowControl1.BackColor = System.Drawing.Color.Black;
            this.hWindowControl1.BorderColor = System.Drawing.Color.Black;
            this.hWindowControl1.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWindowControl1.Location = new System.Drawing.Point(13, 16);
            this.hWindowControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hWindowControl1.Name = "hWindowControl1";
            this.hWindowControl1.Size = new System.Drawing.Size(861, 604);
            this.hWindowControl1.TabIndex = 0;
            this.hWindowControl1.WindowSize = new System.Drawing.Size(861, 604);
            this.hWindowControl1.HMouseMove += new HalconDotNet.HMouseEventHandler(this.hWindowControl1_HMouseMove);
            this.hWindowControl1.HMouseDown += new HalconDotNet.HMouseEventHandler(this.hWindowControl1_HMouseDown);
            this.hWindowControl1.HMouseUp += new HalconDotNet.HMouseEventHandler(this.hWindowControl1_HMouseUp);
            this.hWindowControl1.HMouseWheel += new HalconDotNet.HMouseEventHandler(this.hWindowControl1_HMouseWheel);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn4);
            this.panel1.Controls.Add(this.btn3);
            this.panel1.Controls.Add(this.btn2);
            this.panel1.Controls.Add(this.btn1);
            this.panel1.Controls.Add(this.btn_photo);
            this.panel1.Location = new System.Drawing.Point(919, 652);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(319, 130);
            this.panel1.TabIndex = 10;
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(59)))), ((int)(((byte)(59)))));
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStop.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnStop.Location = new System.Drawing.Point(911, 205);
            this.btnStop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(316, 71);
            this.btnStop.TabIndex = 11;
            this.btnStop.Text = "停止自动检测";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // lblCameraStatus
            // 
            this.lblCameraStatus.AutoSize = true;
            this.lblCameraStatus.Location = new System.Drawing.Point(8, 74);
            this.lblCameraStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCameraStatus.Name = "lblCameraStatus";
            this.lblCameraStatus.Size = new System.Drawing.Size(98, 18);
            this.lblCameraStatus.TabIndex = 12;
            this.lblCameraStatus.Text = "\t相机：未连接";
            // 
            // lblPLCStatus
            // 
            this.lblPLCStatus.AutoSize = true;
            this.lblPLCStatus.Location = new System.Drawing.Point(9, 114);
            this.lblPLCStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPLCStatus.Name = "lblPLCStatus";
            this.lblPLCStatus.Size = new System.Drawing.Size(97, 18);
            this.lblPLCStatus.TabIndex = 13;
            this.lblPLCStatus.Text = "\tPLC：未连接";
            // 
            // lblRunStatus
            // 
            this.lblRunStatus.AutoSize = true;
            this.lblRunStatus.Location = new System.Drawing.Point(8, 34);
            this.lblRunStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRunStatus.Name = "lblRunStatus";
            this.lblRunStatus.Size = new System.Drawing.Size(98, 18);
            this.lblRunStatus.TabIndex = 14;
            this.lblRunStatus.Text = "\t系统：未启动";
            // 
            // lblPosition
            // 
            this.lblPosition.AutoSize = true;
            this.lblPosition.Location = new System.Drawing.Point(8, 34);
            this.lblPosition.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(98, 18);
            this.lblPosition.TabIndex = 15;
            this.lblPosition.Text = "\t当前点位：无";
            // 
            // lblDetectionStatus
            // 
            this.lblDetectionStatus.AutoSize = true;
            this.lblDetectionStatus.Location = new System.Drawing.Point(8, 62);
            this.lblDetectionStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDetectionStatus.Name = "lblDetectionStatus";
            this.lblDetectionStatus.Size = new System.Drawing.Size(128, 18);
            this.lblDetectionStatus.TabIndex = 16;
            this.lblDetectionStatus.Text = "检测状态：未开始";
            // 
            // lblX
            // 
            this.lblX.AutoSize = true;
            this.lblX.Location = new System.Drawing.Point(8, 96);
            this.lblX.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblX.Name = "lblX";
            this.lblX.Size = new System.Drawing.Size(77, 18);
            this.lblX.TabIndex = 17;
            this.lblX.Text = "\tX 坐标：--";
            // 
            // lblY
            // 
            this.lblY.AutoSize = true;
            this.lblY.Location = new System.Drawing.Point(7, 125);
            this.lblY.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblY.Name = "lblY";
            this.lblY.Size = new System.Drawing.Size(76, 18);
            this.lblY.TabIndex = 18;
            this.lblY.Text = "\tY 坐标：--";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(937, 16);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 15);
            this.label8.TabIndex = 19;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(1108, 261);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(0, 15);
            this.label10.TabIndex = 21;
            // 
            // grpDeviceStatus
            // 
            this.grpDeviceStatus.BackColor = System.Drawing.Color.Transparent;
            this.grpDeviceStatus.Controls.Add(this.lblRunStatus);
            this.grpDeviceStatus.Controls.Add(this.lblPLCStatus);
            this.grpDeviceStatus.Controls.Add(this.lblCameraStatus);
            this.grpDeviceStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDeviceStatus.ForeColor = System.Drawing.Color.DimGray;
            this.grpDeviceStatus.Location = new System.Drawing.Point(883, 315);
            this.grpDeviceStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpDeviceStatus.Name = "grpDeviceStatus";
            this.grpDeviceStatus.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpDeviceStatus.Size = new System.Drawing.Size(173, 156);
            this.grpDeviceStatus.TabIndex = 22;
            this.grpDeviceStatus.TabStop = false;
            this.grpDeviceStatus.Text = "设备状态";
            // 
            // grpDetectionInfo
            // 
            this.grpDetectionInfo.BackColor = System.Drawing.Color.Transparent;
            this.grpDetectionInfo.Controls.Add(this.lblPosition);
            this.grpDetectionInfo.Controls.Add(this.lblY);
            this.grpDetectionInfo.Controls.Add(this.lblX);
            this.grpDetectionInfo.Controls.Add(this.lblDetectionStatus);
            this.grpDetectionInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDetectionInfo.ForeColor = System.Drawing.Color.DimGray;
            this.grpDetectionInfo.Location = new System.Drawing.Point(1067, 315);
            this.grpDetectionInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpDetectionInfo.Name = "grpDetectionInfo";
            this.grpDetectionInfo.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpDetectionInfo.Size = new System.Drawing.Size(179, 156);
            this.grpDetectionInfo.TabIndex = 23;
            this.grpDetectionInfo.TabStop = false;
            this.grpDetectionInfo.Text = "检测信息";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1253, 798);
            this.Controls.Add(this.grpDetectionInfo);
            this.Controls.Add(this.grpDeviceStatus);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btn_Test);
            this.Controls.Add(this.btn_selectImage);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.hWindowControl1);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "螺丝视觉检测系统";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.grpDeviceStatus.ResumeLayout(false);
            this.grpDeviceStatus.PerformLayout();
            this.grpDetectionInfo.ResumeLayout(false);
            this.grpDetectionInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btn_Test;
        private System.Windows.Forms.Button btn_photo;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btn_selectImage;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private HalconDotNet.HWindowControl hWindowControl1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblCameraStatus;
        private System.Windows.Forms.Label lblPLCStatus;
        private System.Windows.Forms.Label lblRunStatus;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.Label lblDetectionStatus;
        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.Label lblY;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.GroupBox grpDeviceStatus;
        private System.Windows.Forms.GroupBox grpDetectionInfo;
    }
}

