// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace VisualStylesModeDemo.Views;

/// <summary>
///  Visual matrix for <see cref="CheckBox"/> and <see cref="RadioButton"/> rendering. It crosses the
///  new .NET 11 per-control <see cref="Control.VisualStylesMode"/> (Net11 vs Classic) against every
///  <see cref="Appearance"/> mode (Normal, ToggleSwitch, and Button) - and, for the Button appearance,
///  against all four <see cref="FlatStyle"/> variants.
/// </summary>
/// <remarks>
///  The Designer declares the four control/VisualStylesMode rows, six appearance/flat-style columns,
///  and their 24 controls so the matrix can be opened and round-tripped in the WinForms Designer.
/// </remarks>
public partial class CheckBoxRadioButtonVisualStylesView : UserControl, IScenarioView
{
    private readonly List<Label> _boldHeaderLabels = [];

    public CheckBoxRadioButtonVisualStylesView()
    {
        InitializeComponent();
        _boldHeaderLabels.Add(_cornerHeaderLabel);
        _boldHeaderLabels.Add(_normalHeaderLabel);
        _boldHeaderLabels.Add(_toggleSwitchHeaderLabel);
        _boldHeaderLabels.Add(_standardHeaderLabel);
        _boldHeaderLabels.Add(_popupHeaderLabel);
        _boldHeaderLabels.Add(_flatHeaderLabel);
        _boldHeaderLabels.Add(_systemHeaderLabel);
        UpdateHeaderFonts();
    }

    public string DisplayName => "CheckBox / RadioButton Visual Styles";

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);

        if (_boldHeaderLabels is not null)
        {
            UpdateHeaderFonts();
        }
    }

    private void UpdateHeaderFonts()
    {
        foreach (Label label in _boldHeaderLabels)
        {
            label.Font = new Font(Font, FontStyle.Bold);
        }
    }
}
