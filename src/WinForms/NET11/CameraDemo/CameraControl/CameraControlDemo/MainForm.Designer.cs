namespace CameraControlDemo
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            _controlBar = new ToolStrip();
            _keepAspectRatioButton = new ToolStripButton();
            _refreshButton = new ToolStripButton();
            _fullScreenButton = new ToolStripButton();
            _originalSizeButton = new ToolStripButton();
            _snapshotButton = new ToolStripButton();
            _cameraLabel = new ToolStripLabel();
            _cameraComboBox = new ToolStripComboBox();
            _formatLabel = new ToolStripLabel();
            _formatComboBox = new ToolStripComboBox();
            _cameraView = new CameraView();
            _kioskModeComponent = new KioskModeManager(components);
            _iconFactory = new CameraControlDemo.Components.IconFactoryComponent(components);
            _settingsTimer = new System.Windows.Forms.Timer(components);
            _previewTimer = new System.Windows.Forms.Timer(components);
            _controlBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_kioskModeComponent).BeginInit();
            SuspendLayout();
            // 
            // _controlBar
            // 
            _controlBar.AccessibleName = "Camera controls";
            _controlBar.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _controlBar.GripStyle = ToolStripGripStyle.Hidden;
            _controlBar.ImageScalingSize = new Size(36, 36);
            _controlBar.Items.AddRange(new ToolStripItem[] { _keepAspectRatioButton, _originalSizeButton, _snapshotButton, _refreshButton, _fullScreenButton, _cameraLabel, _cameraComboBox, _formatLabel, _formatComboBox });
            _controlBar.Location = new Point(0, 0);
            _controlBar.Name = "_controlBar";
            _controlBar.Padding = new Padding(9);
            _controlBar.Size = new Size(1507, 71);
            _controlBar.TabIndex = 0;
            _controlBar.TabStop = true;
            //
            // _keepAspectRatioButton
            //
            _keepAspectRatioButton.AccessibleName = "Keep aspect ratio";
            _keepAspectRatioButton.AutoSize = false;
            _keepAspectRatioButton.Checked = true;
            _keepAspectRatioButton.CheckOnClick = true;
            _keepAspectRatioButton.CheckState = CheckState.Checked;
            _keepAspectRatioButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            _keepAspectRatioButton.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _keepAspectRatioButton.Margin = new Padding(5);
            _keepAspectRatioButton.Name = "_keepAspectRatioButton";
            _keepAspectRatioButton.Size = new Size(52, 40);
            _keepAspectRatioButton.Text = "Keep aspect ratio";
            _keepAspectRatioButton.ToolTipText = "Lock the window's video area to the camera aspect ratio";
            _keepAspectRatioButton.CheckedChanged += KeepAspectRatioButton_CheckedChanged;
            //
            // _refreshButton
            //
            _refreshButton.AccessibleName = "Refresh cameras";
            _refreshButton.AutoSize = false;
            _refreshButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            _refreshButton.Margin = new Padding(5);
            _refreshButton.Name = "_refreshButton";
            _refreshButton.Size = new Size(52, 40);
            _refreshButton.Text = "Refresh cameras";
            _refreshButton.ToolTipText = "Refresh cameras";
            _refreshButton.Click += RefreshButton_Click;
            //
            // _fullScreenButton
            //
            _fullScreenButton.AccessibleName = "Toggle fullscreen";
            _fullScreenButton.AutoSize = false;
            _fullScreenButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            _fullScreenButton.Margin = new Padding(5);
            _fullScreenButton.Name = "_fullScreenButton";
            _fullScreenButton.Size = new Size(52, 40);
            _fullScreenButton.Text = "Toggle fullscreen";
            _fullScreenButton.ToolTipText = "Toggle fullscreen (F11)";
            _fullScreenButton.Click += FullScreenButton_Click;
            //
            // _originalSizeButton
            //
            _originalSizeButton.AccessibleName = "Original size";
            _originalSizeButton.AutoSize = false;
            _originalSizeButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            _originalSizeButton.Enabled = false;
            _originalSizeButton.Margin = new Padding(5);
            _originalSizeButton.Name = "_originalSizeButton";
            _originalSizeButton.Size = new Size(52, 40);
            _originalSizeButton.Text = "Original size";
            _originalSizeButton.ToolTipText = "Size the window for one display pixel per camera pixel";
            _originalSizeButton.Click += OriginalSizeButton_Click;
            //
            // _snapshotButton
            //
            _snapshotButton.AccessibleName = "Save snapshot";
            _snapshotButton.AutoSize = false;
            _snapshotButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            _snapshotButton.Enabled = false;
            _snapshotButton.Margin = new Padding(5);
            _snapshotButton.Name = "_snapshotButton";
            _snapshotButton.Size = new Size(52, 40);
            _snapshotButton.Text = "Save snapshot";
            _snapshotButton.ToolTipText = "Save an original-resolution camera frame as PNG";
            _snapshotButton.Click += SnapshotButton_Click;
            // 
            // _cameraLabel
            // 
            _cameraLabel.Name = "_cameraLabel";
            _cameraLabel.Size = new Size(126, 47);
            _cameraLabel.Text = "&Camera:";
            // 
            // _cameraComboBox
            // 
            _cameraComboBox.AccessibleName = "Camera";
            _cameraComboBox.AutoSize = false;
            _cameraComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _cameraComboBox.Name = "_cameraComboBox";
            _cameraComboBox.Size = new Size(595, 45);
            _cameraComboBox.SelectedIndexChanged += CameraComboBox_SelectedIndexChanged;
            // 
            // _formatLabel
            // 
            _formatLabel.Margin = new Padding(12, 1, 0, 2);
            _formatLabel.Name = "_formatLabel";
            _formatLabel.Size = new Size(165, 50);
            _formatLabel.Text = "&Resolution:";
            // 
            // _formatComboBox
            // 
            _formatComboBox.AccessibleName = "Capture resolution and frame rate";
            _formatComboBox.AutoSize = false;
            _formatComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _formatComboBox.Name = "_formatComboBox";
            _formatComboBox.Size = new Size(488, 45);
            _formatComboBox.SelectedIndexChanged += FormatComboBox_SelectedIndexChanged;
            // 
            // _cameraView
            // 
            _cameraView.BackColor = Color.Black;
            _cameraView.Dock = DockStyle.Fill;
            _cameraView.ForeColor = Color.Gainsboro;
            _cameraView.Location = new Point(0, 71);
            _cameraView.Margin = new Padding(6);
            _cameraView.Name = "_cameraView";
            _cameraView.Size = new Size(1507, 833);
            _cameraView.TabIndex = 1;
            _cameraView.TabStop = false;
            // 
            // kioskModeComponent1
            // 
            _kioskModeComponent.ContainerControl = this;
            _kioskModeComponent.FullScreenChanged += KioskMode_FullScreenChanged;
            //
            // _settingsTimer
            //
            _settingsTimer.Interval = 500;
            _settingsTimer.Tick += SettingsTimer_Tick;
            //
            // _previewTimer
            //
            _previewTimer.Interval = 200;
            _previewTimer.Tick += PreviewTimer_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1507, 904);
            Controls.Add(_cameraView);
            Controls.Add(_controlBar);
            KeyPreview = true;
            Margin = new Padding(6);
            MinimumSize = new Size(160, 120);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Camera Control Demo";
            Disposed += MainForm_Disposed;
            _controlBar.ResumeLayout(false);
            _controlBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_kioskModeComponent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip _controlBar;
        private ToolStripLabel _cameraLabel;
        private ToolStripComboBox _cameraComboBox;
        private ToolStripLabel _formatLabel;
        private ToolStripComboBox _formatComboBox;
        private ToolStripButton _keepAspectRatioButton;
        private ToolStripButton _refreshButton;
        private ToolStripButton _fullScreenButton;
        private CameraView _cameraView;
        private KioskModeManager _kioskModeComponent;
        private Components.IconFactoryComponent _iconFactory;
        private ToolStripButton _originalSizeButton;
        private ToolStripButton _snapshotButton;
        private System.Windows.Forms.Timer _settingsTimer;
        private System.Windows.Forms.Timer _previewTimer;
    }
}
