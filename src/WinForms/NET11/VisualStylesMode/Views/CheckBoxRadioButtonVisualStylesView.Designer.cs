// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace VisualStylesModeDemo.Views;

partial class CheckBoxRadioButtonVisualStylesView
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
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

    #region Component Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        _rootTableLayoutPanel = new TableLayoutPanel();
        _introLabel = new Label();
        _matrixTableLayoutPanel = new TableLayoutPanel();
        _cornerHeaderLabel = new Label();
        _normalHeaderLabel = new Label();
        _toggleSwitchHeaderLabel = new Label();
        _standardHeaderLabel = new Label();
        _popupHeaderLabel = new Label();
        _flatHeaderLabel = new Label();
        _systemHeaderLabel = new Label();
        _checkNet11HeaderLabel = new Label();
        _checkClassicHeaderLabel = new Label();
        _radioNet11HeaderLabel = new Label();
        _radioClassicHeaderLabel = new Label();
        _checkNet11Normal = new CheckBox();
        _checkNet11Toggle = new CheckBox();
        _checkNet11Standard = new CheckBox();
        _checkNet11Popup = new CheckBox();
        _checkNet11Flat = new CheckBox();
        _checkNet11System = new CheckBox();
        _checkClassicNormal = new CheckBox();
        _checkClassicToggle = new CheckBox();
        _checkClassicStandard = new CheckBox();
        _checkClassicPopup = new CheckBox();
        _checkClassicFlat = new CheckBox();
        _checkClassicSystem = new CheckBox();
        _radioNet11Normal = new RadioButton();
        _radioNet11Toggle = new RadioButton();
        _radioNet11Standard = new RadioButton();
        _radioNet11Popup = new RadioButton();
        _radioNet11Flat = new RadioButton();
        _radioNet11System = new RadioButton();
        _radioClassicNormal = new RadioButton();
        _radioClassicToggle = new RadioButton();
        _radioClassicStandard = new RadioButton();
        _radioClassicPopup = new RadioButton();
        _radioClassicFlat = new RadioButton();
        _radioClassicSystem = new RadioButton();
        _rootTableLayoutPanel.SuspendLayout();
        _matrixTableLayoutPanel.SuspendLayout();
        SuspendLayout();
        // 
        // _rootTableLayoutPanel
        // 
        _rootTableLayoutPanel.AutoSize = true;
        _rootTableLayoutPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _rootTableLayoutPanel.ColumnCount = 1;
        _rootTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _rootTableLayoutPanel.Controls.Add(_introLabel, 0, 0);
        _rootTableLayoutPanel.Controls.Add(_matrixTableLayoutPanel, 0, 1);
        _rootTableLayoutPanel.Dock = DockStyle.Top;
        _rootTableLayoutPanel.Location = new Point(0, 0);
        _rootTableLayoutPanel.Name = "_rootTableLayoutPanel";
        _rootTableLayoutPanel.RowCount = 2;
        _rootTableLayoutPanel.RowStyles.Add(new RowStyle());
        _rootTableLayoutPanel.RowStyles.Add(new RowStyle());
        _rootTableLayoutPanel.Size = new Size(1000, 400);
        _rootTableLayoutPanel.TabIndex = 0;
        // 
        // _introLabel
        // 
        _introLabel.AutoSize = true;
        _introLabel.Margin = new Padding(3, 6, 3, 12);
        _introLabel.Name = "_introLabel";
        _introLabel.Size = new Size(400, 30);
        _introLabel.TabIndex = 0;
        _introLabel.Text = "Enable Edit mode, then double-click a control to select it. Hold Ctrl to add or remove controls.";
        // 
        // _matrixTableLayoutPanel
        // 
        _matrixTableLayoutPanel.AutoSize = true;
        _matrixTableLayoutPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _matrixTableLayoutPanel.ColumnCount = 7;
        _matrixTableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
        _matrixTableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
        _matrixTableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
        _matrixTableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
        _matrixTableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
        _matrixTableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
        _matrixTableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
        _matrixTableLayoutPanel.RowCount = 5;
        _matrixTableLayoutPanel.RowStyles.Add(new RowStyle());
        _matrixTableLayoutPanel.RowStyles.Add(new RowStyle());
        _matrixTableLayoutPanel.RowStyles.Add(new RowStyle());
        _matrixTableLayoutPanel.RowStyles.Add(new RowStyle());
        _matrixTableLayoutPanel.RowStyles.Add(new RowStyle());
        _matrixTableLayoutPanel.Location = new Point(3, 51);
        _matrixTableLayoutPanel.Name = "_matrixTableLayoutPanel";
        _matrixTableLayoutPanel.Size = new Size(900, 340);
        _matrixTableLayoutPanel.TabIndex = 1;
        // 
        // Header labels
        // 
        _cornerHeaderLabel.AutoSize = true;
        _cornerHeaderLabel.Anchor = AnchorStyles.Left;
        _cornerHeaderLabel.Margin = new Padding(6, 3, 12, 3);
        _cornerHeaderLabel.Name = "_cornerHeaderLabel";
        _cornerHeaderLabel.Size = new Size(100, 20);
        _cornerHeaderLabel.TabIndex = 0;
        _cornerHeaderLabel.Text = "Control / Style";
        _normalHeaderLabel.AutoSize = true;
        _normalHeaderLabel.Anchor = AnchorStyles.Left;
        _normalHeaderLabel.Margin = new Padding(6, 3, 12, 3);
        _normalHeaderLabel.Name = "_normalHeaderLabel";
        _normalHeaderLabel.Size = new Size(50, 20);
        _normalHeaderLabel.TabIndex = 1;
        _normalHeaderLabel.Text = "Normal";
        _toggleSwitchHeaderLabel.AutoSize = true;
        _toggleSwitchHeaderLabel.Anchor = AnchorStyles.Left;
        _toggleSwitchHeaderLabel.Margin = new Padding(6, 3, 12, 3);
        _toggleSwitchHeaderLabel.Name = "_toggleSwitchHeaderLabel";
        _toggleSwitchHeaderLabel.Size = new Size(80, 20);
        _toggleSwitchHeaderLabel.TabIndex = 2;
        _toggleSwitchHeaderLabel.Text = "ToggleSwitch";
        _standardHeaderLabel.AutoSize = true;
        _standardHeaderLabel.Anchor = AnchorStyles.Left;
        _standardHeaderLabel.Margin = new Padding(6, 3, 12, 3);
        _standardHeaderLabel.Name = "_standardHeaderLabel";
        _standardHeaderLabel.Size = new Size(105, 20);
        _standardHeaderLabel.TabIndex = 3;
        _standardHeaderLabel.Text = "Button · Standard";
        _popupHeaderLabel.AutoSize = true;
        _popupHeaderLabel.Anchor = AnchorStyles.Left;
        _popupHeaderLabel.Margin = new Padding(6, 3, 12, 3);
        _popupHeaderLabel.Name = "_popupHeaderLabel";
        _popupHeaderLabel.Size = new Size(90, 20);
        _popupHeaderLabel.TabIndex = 4;
        _popupHeaderLabel.Text = "Button · Popup";
        _flatHeaderLabel.AutoSize = true;
        _flatHeaderLabel.Anchor = AnchorStyles.Left;
        _flatHeaderLabel.Margin = new Padding(6, 3, 12, 3);
        _flatHeaderLabel.Name = "_flatHeaderLabel";
        _flatHeaderLabel.Size = new Size(75, 20);
        _flatHeaderLabel.TabIndex = 5;
        _flatHeaderLabel.Text = "Button · Flat";
        _systemHeaderLabel.AutoSize = true;
        _systemHeaderLabel.Anchor = AnchorStyles.Left;
        _systemHeaderLabel.Margin = new Padding(6, 3, 12, 3);
        _systemHeaderLabel.Name = "_systemHeaderLabel";
        _systemHeaderLabel.Size = new Size(90, 20);
        _systemHeaderLabel.TabIndex = 6;
        _systemHeaderLabel.Text = "Button · System";
        _checkNet11HeaderLabel.AutoSize = true;
        _checkNet11HeaderLabel.Anchor = AnchorStyles.Left;
        _checkNet11HeaderLabel.Margin = new Padding(6, 3, 12, 3);
        _checkNet11HeaderLabel.Name = "_checkNet11HeaderLabel";
        _checkNet11HeaderLabel.Size = new Size(120, 20);
        _checkNet11HeaderLabel.TabIndex = 7;
        _checkNet11HeaderLabel.Text = "CheckBox · Net11";
        _checkClassicHeaderLabel.AutoSize = true;
        _checkClassicHeaderLabel.Anchor = AnchorStyles.Left;
        _checkClassicHeaderLabel.Margin = new Padding(6, 3, 12, 3);
        _checkClassicHeaderLabel.Name = "_checkClassicHeaderLabel";
        _checkClassicHeaderLabel.Size = new Size(135, 20);
        _checkClassicHeaderLabel.TabIndex = 8;
        _checkClassicHeaderLabel.Text = "CheckBox · Classic";
        _radioNet11HeaderLabel.AutoSize = true;
        _radioNet11HeaderLabel.Anchor = AnchorStyles.Left;
        _radioNet11HeaderLabel.Margin = new Padding(6, 3, 12, 3);
        _radioNet11HeaderLabel.Name = "_radioNet11HeaderLabel";
        _radioNet11HeaderLabel.Size = new Size(130, 20);
        _radioNet11HeaderLabel.TabIndex = 9;
        _radioNet11HeaderLabel.Text = "RadioButton · Net11";
        _radioClassicHeaderLabel.AutoSize = true;
        _radioClassicHeaderLabel.Anchor = AnchorStyles.Left;
        _radioClassicHeaderLabel.Margin = new Padding(6, 3, 12, 3);
        _radioClassicHeaderLabel.Name = "_radioClassicHeaderLabel";
        _radioClassicHeaderLabel.Size = new Size(145, 20);
        _radioClassicHeaderLabel.TabIndex = 10;
        _radioClassicHeaderLabel.Text = "RadioButton · Classic";
        // 
        // CheckBox scenario controls
        // 
        _checkNet11Normal.Anchor = AnchorStyles.Left;
        _checkNet11Normal.Appearance = Appearance.Normal;
        _checkNet11Normal.AutoSize = true;
        _checkNet11Normal.Checked = true;
        _checkNet11Normal.FlatStyle = FlatStyle.Standard;
        _checkNet11Normal.Margin = new Padding(4);
        _checkNet11Normal.Name = "_checkNet11Normal";
        _checkNet11Normal.Text = "Normal";
        _checkNet11Normal.VisualStylesMode = VisualStylesMode.Net11;
        _checkNet11Toggle.Anchor = AnchorStyles.Left;
        _checkNet11Toggle.Appearance = Appearance.ToggleSwitch;
        _checkNet11Toggle.AutoSize = true;
        _checkNet11Toggle.Checked = true;
        _checkNet11Toggle.FlatStyle = FlatStyle.Standard;
        _checkNet11Toggle.Margin = new Padding(4);
        _checkNet11Toggle.Name = "_checkNet11Toggle";
        _checkNet11Toggle.Text = "Toggle";
        _checkNet11Toggle.VisualStylesMode = VisualStylesMode.Net11;
        _checkNet11Standard.Anchor = AnchorStyles.Left;
        _checkNet11Standard.Appearance = Appearance.Button;
        _checkNet11Standard.AutoSize = true;
        _checkNet11Standard.Checked = true;
        _checkNet11Standard.FlatStyle = FlatStyle.Standard;
        _checkNet11Standard.Margin = new Padding(4);
        _checkNet11Standard.Name = "_checkNet11Standard";
        _checkNet11Standard.Text = "Standard";
        _checkNet11Standard.VisualStylesMode = VisualStylesMode.Net11;
        _checkNet11Popup.Anchor = AnchorStyles.Left;
        _checkNet11Popup.Appearance = Appearance.Button;
        _checkNet11Popup.AutoSize = true;
        _checkNet11Popup.Checked = true;
        _checkNet11Popup.FlatStyle = FlatStyle.Popup;
        _checkNet11Popup.Margin = new Padding(4);
        _checkNet11Popup.Name = "_checkNet11Popup";
        _checkNet11Popup.Text = "Popup";
        _checkNet11Popup.VisualStylesMode = VisualStylesMode.Net11;
        _checkNet11Flat.Anchor = AnchorStyles.Left;
        _checkNet11Flat.Appearance = Appearance.Button;
        _checkNet11Flat.AutoSize = true;
        _checkNet11Flat.Checked = true;
        _checkNet11Flat.FlatStyle = FlatStyle.Flat;
        _checkNet11Flat.Margin = new Padding(4);
        _checkNet11Flat.Name = "_checkNet11Flat";
        _checkNet11Flat.Text = "Flat";
        _checkNet11Flat.VisualStylesMode = VisualStylesMode.Net11;
        _checkNet11System.Anchor = AnchorStyles.Left;
        _checkNet11System.Appearance = Appearance.Button;
        _checkNet11System.AutoSize = true;
        _checkNet11System.Checked = true;
        _checkNet11System.FlatStyle = FlatStyle.System;
        _checkNet11System.Margin = new Padding(4);
        _checkNet11System.Name = "_checkNet11System";
        _checkNet11System.Text = "System";
        _checkNet11System.VisualStylesMode = VisualStylesMode.Net11;
        _checkClassicNormal.Anchor = AnchorStyles.Left;
        _checkClassicNormal.Appearance = Appearance.Normal;
        _checkClassicNormal.AutoSize = true;
        _checkClassicNormal.Checked = true;
        _checkClassicNormal.FlatStyle = FlatStyle.Standard;
        _checkClassicNormal.Margin = new Padding(4);
        _checkClassicNormal.Name = "_checkClassicNormal";
        _checkClassicNormal.Text = "Normal";
        _checkClassicNormal.VisualStylesMode = VisualStylesMode.Classic;
        _checkClassicToggle.Anchor = AnchorStyles.Left;
        _checkClassicToggle.Appearance = Appearance.ToggleSwitch;
        _checkClassicToggle.AutoSize = true;
        _checkClassicToggle.Checked = true;
        _checkClassicToggle.FlatStyle = FlatStyle.Standard;
        _checkClassicToggle.Margin = new Padding(4);
        _checkClassicToggle.Name = "_checkClassicToggle";
        _checkClassicToggle.Text = "Toggle";
        _checkClassicToggle.VisualStylesMode = VisualStylesMode.Classic;
        _checkClassicStandard.Anchor = AnchorStyles.Left;
        _checkClassicStandard.Appearance = Appearance.Button;
        _checkClassicStandard.AutoSize = true;
        _checkClassicStandard.Checked = true;
        _checkClassicStandard.FlatStyle = FlatStyle.Standard;
        _checkClassicStandard.Margin = new Padding(4);
        _checkClassicStandard.Name = "_checkClassicStandard";
        _checkClassicStandard.Text = "Standard";
        _checkClassicStandard.VisualStylesMode = VisualStylesMode.Classic;
        _checkClassicPopup.Anchor = AnchorStyles.Left;
        _checkClassicPopup.Appearance = Appearance.Button;
        _checkClassicPopup.AutoSize = true;
        _checkClassicPopup.Checked = true;
        _checkClassicPopup.FlatStyle = FlatStyle.Popup;
        _checkClassicPopup.Margin = new Padding(4);
        _checkClassicPopup.Name = "_checkClassicPopup";
        _checkClassicPopup.Text = "Popup";
        _checkClassicPopup.VisualStylesMode = VisualStylesMode.Classic;
        _checkClassicFlat.Anchor = AnchorStyles.Left;
        _checkClassicFlat.Appearance = Appearance.Button;
        _checkClassicFlat.AutoSize = true;
        _checkClassicFlat.Checked = true;
        _checkClassicFlat.FlatStyle = FlatStyle.Flat;
        _checkClassicFlat.Margin = new Padding(4);
        _checkClassicFlat.Name = "_checkClassicFlat";
        _checkClassicFlat.Text = "Flat";
        _checkClassicFlat.VisualStylesMode = VisualStylesMode.Classic;
        _checkClassicSystem.Anchor = AnchorStyles.Left;
        _checkClassicSystem.Appearance = Appearance.Button;
        _checkClassicSystem.AutoSize = true;
        _checkClassicSystem.Checked = true;
        _checkClassicSystem.FlatStyle = FlatStyle.System;
        _checkClassicSystem.Margin = new Padding(4);
        _checkClassicSystem.Name = "_checkClassicSystem";
        _checkClassicSystem.Text = "System";
        _checkClassicSystem.VisualStylesMode = VisualStylesMode.Classic;
        // 
        // RadioButton scenario controls
        // 
        _radioNet11Normal.Anchor = AnchorStyles.Left;
        _radioNet11Normal.Appearance = Appearance.Normal;
        _radioNet11Normal.AutoSize = true;
        _radioNet11Normal.Checked = true;
        _radioNet11Normal.FlatStyle = FlatStyle.Standard;
        _radioNet11Normal.Margin = new Padding(4);
        _radioNet11Normal.Name = "_radioNet11Normal";
        _radioNet11Normal.Text = "Normal";
        _radioNet11Normal.VisualStylesMode = VisualStylesMode.Net11;
        _radioNet11Toggle.Anchor = AnchorStyles.Left;
        _radioNet11Toggle.Appearance = Appearance.ToggleSwitch;
        _radioNet11Toggle.AutoSize = true;
        _radioNet11Toggle.Checked = true;
        _radioNet11Toggle.FlatStyle = FlatStyle.Standard;
        _radioNet11Toggle.Margin = new Padding(4);
        _radioNet11Toggle.Name = "_radioNet11Toggle";
        _radioNet11Toggle.Text = "Toggle";
        _radioNet11Toggle.VisualStylesMode = VisualStylesMode.Net11;
        _radioNet11Standard.Anchor = AnchorStyles.Left;
        _radioNet11Standard.Appearance = Appearance.Button;
        _radioNet11Standard.AutoSize = true;
        _radioNet11Standard.Checked = true;
        _radioNet11Standard.FlatStyle = FlatStyle.Standard;
        _radioNet11Standard.Margin = new Padding(4);
        _radioNet11Standard.Name = "_radioNet11Standard";
        _radioNet11Standard.Text = "Standard";
        _radioNet11Standard.VisualStylesMode = VisualStylesMode.Net11;
        _radioNet11Popup.Anchor = AnchorStyles.Left;
        _radioNet11Popup.Appearance = Appearance.Button;
        _radioNet11Popup.AutoSize = true;
        _radioNet11Popup.Checked = true;
        _radioNet11Popup.FlatStyle = FlatStyle.Popup;
        _radioNet11Popup.Margin = new Padding(4);
        _radioNet11Popup.Name = "_radioNet11Popup";
        _radioNet11Popup.Text = "Popup";
        _radioNet11Popup.VisualStylesMode = VisualStylesMode.Net11;
        _radioNet11Flat.Anchor = AnchorStyles.Left;
        _radioNet11Flat.Appearance = Appearance.Button;
        _radioNet11Flat.AutoSize = true;
        _radioNet11Flat.Checked = true;
        _radioNet11Flat.FlatStyle = FlatStyle.Flat;
        _radioNet11Flat.Margin = new Padding(4);
        _radioNet11Flat.Name = "_radioNet11Flat";
        _radioNet11Flat.Text = "Flat";
        _radioNet11Flat.VisualStylesMode = VisualStylesMode.Net11;
        _radioNet11System.Anchor = AnchorStyles.Left;
        _radioNet11System.Appearance = Appearance.Button;
        _radioNet11System.AutoSize = true;
        _radioNet11System.Checked = true;
        _radioNet11System.FlatStyle = FlatStyle.System;
        _radioNet11System.Margin = new Padding(4);
        _radioNet11System.Name = "_radioNet11System";
        _radioNet11System.Text = "System";
        _radioNet11System.VisualStylesMode = VisualStylesMode.Net11;
        _radioClassicNormal.Anchor = AnchorStyles.Left;
        _radioClassicNormal.Appearance = Appearance.Normal;
        _radioClassicNormal.AutoSize = true;
        _radioClassicNormal.Checked = true;
        _radioClassicNormal.FlatStyle = FlatStyle.Standard;
        _radioClassicNormal.Margin = new Padding(4);
        _radioClassicNormal.Name = "_radioClassicNormal";
        _radioClassicNormal.Text = "Normal";
        _radioClassicNormal.VisualStylesMode = VisualStylesMode.Classic;
        _radioClassicToggle.Anchor = AnchorStyles.Left;
        _radioClassicToggle.Appearance = Appearance.ToggleSwitch;
        _radioClassicToggle.AutoSize = true;
        _radioClassicToggle.Checked = true;
        _radioClassicToggle.FlatStyle = FlatStyle.Standard;
        _radioClassicToggle.Margin = new Padding(4);
        _radioClassicToggle.Name = "_radioClassicToggle";
        _radioClassicToggle.Text = "Toggle";
        _radioClassicToggle.VisualStylesMode = VisualStylesMode.Classic;
        _radioClassicStandard.Anchor = AnchorStyles.Left;
        _radioClassicStandard.Appearance = Appearance.Button;
        _radioClassicStandard.AutoSize = true;
        _radioClassicStandard.Checked = true;
        _radioClassicStandard.FlatStyle = FlatStyle.Standard;
        _radioClassicStandard.Margin = new Padding(4);
        _radioClassicStandard.Name = "_radioClassicStandard";
        _radioClassicStandard.Text = "Standard";
        _radioClassicStandard.VisualStylesMode = VisualStylesMode.Classic;
        _radioClassicPopup.Anchor = AnchorStyles.Left;
        _radioClassicPopup.Appearance = Appearance.Button;
        _radioClassicPopup.AutoSize = true;
        _radioClassicPopup.Checked = true;
        _radioClassicPopup.FlatStyle = FlatStyle.Popup;
        _radioClassicPopup.Margin = new Padding(4);
        _radioClassicPopup.Name = "_radioClassicPopup";
        _radioClassicPopup.Text = "Popup";
        _radioClassicPopup.VisualStylesMode = VisualStylesMode.Classic;
        _radioClassicFlat.Anchor = AnchorStyles.Left;
        _radioClassicFlat.Appearance = Appearance.Button;
        _radioClassicFlat.AutoSize = true;
        _radioClassicFlat.Checked = true;
        _radioClassicFlat.FlatStyle = FlatStyle.Flat;
        _radioClassicFlat.Margin = new Padding(4);
        _radioClassicFlat.Name = "_radioClassicFlat";
        _radioClassicFlat.Text = "Flat";
        _radioClassicFlat.VisualStylesMode = VisualStylesMode.Classic;
        _radioClassicSystem.Anchor = AnchorStyles.Left;
        _radioClassicSystem.Appearance = Appearance.Button;
        _radioClassicSystem.AutoSize = true;
        _radioClassicSystem.Checked = true;
        _radioClassicSystem.FlatStyle = FlatStyle.System;
        _radioClassicSystem.Margin = new Padding(4);
        _radioClassicSystem.Name = "_radioClassicSystem";
        _radioClassicSystem.Text = "System";
        _radioClassicSystem.VisualStylesMode = VisualStylesMode.Classic;
        // 
        // Add matrix cells
        // 
        _matrixTableLayoutPanel.Controls.Add(_cornerHeaderLabel, 0, 0);
        _matrixTableLayoutPanel.Controls.Add(_normalHeaderLabel, 1, 0);
        _matrixTableLayoutPanel.Controls.Add(_toggleSwitchHeaderLabel, 2, 0);
        _matrixTableLayoutPanel.Controls.Add(_standardHeaderLabel, 3, 0);
        _matrixTableLayoutPanel.Controls.Add(_popupHeaderLabel, 4, 0);
        _matrixTableLayoutPanel.Controls.Add(_flatHeaderLabel, 5, 0);
        _matrixTableLayoutPanel.Controls.Add(_systemHeaderLabel, 6, 0);
        _matrixTableLayoutPanel.Controls.Add(_checkNet11HeaderLabel, 0, 1);
        _matrixTableLayoutPanel.Controls.Add(_checkNet11Normal, 1, 1);
        _matrixTableLayoutPanel.Controls.Add(_checkNet11Toggle, 2, 1);
        _matrixTableLayoutPanel.Controls.Add(_checkNet11Standard, 3, 1);
        _matrixTableLayoutPanel.Controls.Add(_checkNet11Popup, 4, 1);
        _matrixTableLayoutPanel.Controls.Add(_checkNet11Flat, 5, 1);
        _matrixTableLayoutPanel.Controls.Add(_checkNet11System, 6, 1);
        _matrixTableLayoutPanel.Controls.Add(_checkClassicHeaderLabel, 0, 2);
        _matrixTableLayoutPanel.Controls.Add(_checkClassicNormal, 1, 2);
        _matrixTableLayoutPanel.Controls.Add(_checkClassicToggle, 2, 2);
        _matrixTableLayoutPanel.Controls.Add(_checkClassicStandard, 3, 2);
        _matrixTableLayoutPanel.Controls.Add(_checkClassicPopup, 4, 2);
        _matrixTableLayoutPanel.Controls.Add(_checkClassicFlat, 5, 2);
        _matrixTableLayoutPanel.Controls.Add(_checkClassicSystem, 6, 2);
        _matrixTableLayoutPanel.Controls.Add(_radioNet11HeaderLabel, 0, 3);
        _matrixTableLayoutPanel.Controls.Add(_radioNet11Normal, 1, 3);
        _matrixTableLayoutPanel.Controls.Add(_radioNet11Toggle, 2, 3);
        _matrixTableLayoutPanel.Controls.Add(_radioNet11Standard, 3, 3);
        _matrixTableLayoutPanel.Controls.Add(_radioNet11Popup, 4, 3);
        _matrixTableLayoutPanel.Controls.Add(_radioNet11Flat, 5, 3);
        _matrixTableLayoutPanel.Controls.Add(_radioNet11System, 6, 3);
        _matrixTableLayoutPanel.Controls.Add(_radioClassicHeaderLabel, 0, 4);
        _matrixTableLayoutPanel.Controls.Add(_radioClassicNormal, 1, 4);
        _matrixTableLayoutPanel.Controls.Add(_radioClassicToggle, 2, 4);
        _matrixTableLayoutPanel.Controls.Add(_radioClassicStandard, 3, 4);
        _matrixTableLayoutPanel.Controls.Add(_radioClassicPopup, 4, 4);
        _matrixTableLayoutPanel.Controls.Add(_radioClassicFlat, 5, 4);
        _matrixTableLayoutPanel.Controls.Add(_radioClassicSystem, 6, 4);
        // 
        // CheckBoxRadioButtonVisualStylesView
        // 
        AutoScaleMode = AutoScaleMode.Inherit;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Controls.Add(_rootTableLayoutPanel);
        Name = "CheckBoxRadioButtonVisualStylesView";
        Size = new Size(1000, 400);
        _matrixTableLayoutPanel.ResumeLayout(false);
        _matrixTableLayoutPanel.PerformLayout();
        _rootTableLayoutPanel.ResumeLayout(false);
        _rootTableLayoutPanel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel _rootTableLayoutPanel;
    private Label _introLabel;
    private TableLayoutPanel _matrixTableLayoutPanel;
    private Label _cornerHeaderLabel;
    private Label _normalHeaderLabel;
    private Label _toggleSwitchHeaderLabel;
    private Label _standardHeaderLabel;
    private Label _popupHeaderLabel;
    private Label _flatHeaderLabel;
    private Label _systemHeaderLabel;
    private Label _checkNet11HeaderLabel;
    private Label _checkClassicHeaderLabel;
    private Label _radioNet11HeaderLabel;
    private Label _radioClassicHeaderLabel;
    private CheckBox _checkNet11Normal;
    private CheckBox _checkNet11Toggle;
    private CheckBox _checkNet11Standard;
    private CheckBox _checkNet11Popup;
    private CheckBox _checkNet11Flat;
    private CheckBox _checkNet11System;
    private CheckBox _checkClassicNormal;
    private CheckBox _checkClassicToggle;
    private CheckBox _checkClassicStandard;
    private CheckBox _checkClassicPopup;
    private CheckBox _checkClassicFlat;
    private CheckBox _checkClassicSystem;
    private RadioButton _radioNet11Normal;
    private RadioButton _radioNet11Toggle;
    private RadioButton _radioNet11Standard;
    private RadioButton _radioNet11Popup;
    private RadioButton _radioNet11Flat;
    private RadioButton _radioNet11System;
    private RadioButton _radioClassicNormal;
    private RadioButton _radioClassicToggle;
    private RadioButton _radioClassicStandard;
    private RadioButton _radioClassicPopup;
    private RadioButton _radioClassicFlat;
    private RadioButton _radioClassicSystem;
}
