/*
 * File:        OrreryForm.Designer.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Provides the designer-generated user interface for the orrery (planetary machine) form.
 * Remarks:     This file contains the Windows Forms designer-generated code for the OrreryForm. Do not modify this file manually.
 *
 * Author:      Michael Johne
 * Company:     Mijo Software
 *
 * Copyright (c) 2026 Michael Johne
 *
 * Licensed under the GNU General Public License v3.0.
 * See LICENSE file in the project root for license information.
 */

using Krypton.Toolkit;

using Planetoid_DB.Helpers;
using Planetoid_DB.Resources;

using System.ComponentModel;

namespace Planetoid_DB.Forms;

/// <summary>Provides the designer-generated user interface for the orrery (planetary machine) form.</summary>
/// <remarks>The form contains a <see cref="System.Windows.Forms.Panel"/> that hosts the OpenGL rendering surface, a toolbar with animation controls, and a <see cref="KryptonStatusStrip"/> with an informational status label below.</remarks>
partial class OrreryForm
{
	/// <summary>Required designer variable.</summary>
	/// <remarks>This field stores the components used by the form.</remarks>
	private IContainer components = null;

	/// <summary>Releases all resources used by the <see cref="OrreryForm"/>.</summary>
	/// <param name="disposing">True if managed resources should be disposed; otherwise false.</param>
	/// <remarks>This method is called by the runtime to release resources used by the form.</remarks>
	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			components?.Dispose();
			animationTimer?.Dispose();
			overlayFont?.Dispose();
		}
		base.Dispose(disposing: disposing);
	}

	/// <summary>Initializes the components of the <see cref="OrreryForm"/>.</summary>
	/// <remarks>This method sets up the controls and their properties for the orrery form.</remarks>
	private void InitializeComponent()
	{
		components = new Container();
		ComponentResourceManager resources = new ComponentResourceManager(typeof(OrreryForm));
		toolStripContainer = new ToolStripContainer();
		statusStrip = new KryptonStatusStrip();
		labelInformation = new ToolStripStatusLabel();
		panelMain = new KryptonPanel();
		panelGl = new KryptonPanel();
		toolStripControls = new KryptonToolStrip();
		buttonPlayPause = new ToolStripButton();
		buttonReset = new ToolStripButton();
		separatorRange = new ToolStripSeparator();
		labelStart = new ToolStripLabel();
		numericStartIndex = new ToolStripNumericUpDown();
		labelEnd = new ToolStripLabel();
		numericEndIndex = new ToolStripNumericUpDown();
		separatorTime = new ToolStripSeparator();
		labelSpeed = new ToolStripLabel();
		trackBarSpeed = new TrackBar();
		hostTrackBarSpeed = new ToolStripControlHost(trackBarSpeed);
		labelDateTime = new ToolStripLabel();
		dateTimePicker = new DateTimePicker();
		hostDateTimePicker = new ToolStripControlHost(dateTimePicker);
		kryptonManager = new KryptonManager(components);
		toolStripContainer.BottomToolStripPanel.SuspendLayout();
		toolStripContainer.ContentPanel.SuspendLayout();
		toolStripContainer.TopToolStripPanel.SuspendLayout();
		toolStripContainer.SuspendLayout();
		statusStrip.SuspendLayout();
		((ISupportInitialize)panelMain).BeginInit();
		panelMain.SuspendLayout();
		toolStripControls.SuspendLayout();
		((ISupportInitialize)trackBarSpeed).BeginInit();
		SuspendLayout();
		//
		// toolStripContainer
		//
		toolStripContainer.AccessibleDescription = "Container to arrange the toolbars";
		toolStripContainer.AccessibleName = "Toolbar toolStripContainer";
		toolStripContainer.AccessibleRole = AccessibleRole.Grouping;
		//
		// toolStripContainer.BottomToolStripPanel
		//
		toolStripContainer.BottomToolStripPanel.Controls.Add(statusStrip);
		//
		// toolStripContainer.ContentPanel
		//
		toolStripContainer.ContentPanel.Controls.Add(panelMain);
		toolStripContainer.ContentPanel.Size = new Size(980, 578);
		toolStripContainer.Dock = DockStyle.Fill;
		toolStripContainer.Location = new Point(0, 0);
		toolStripContainer.Name = "toolStripContainer";
		toolStripContainer.Size = new Size(980, 650);
		toolStripContainer.TabIndex = 0;
		toolStripContainer.Text = "toolStripContainer";
		//
		// toolStripContainer.TopToolStripPanel
		//
		toolStripContainer.TopToolStripPanel.Controls.Add(toolStripControls);
		//
		// statusStrip
		//
		statusStrip.AccessibleDescription = "Shows information for the orrery";
		statusStrip.AccessibleName = "Status bar with orrery information";
		statusStrip.AccessibleRole = AccessibleRole.StatusBar;
		statusStrip.AllowClickThrough = true;
		statusStrip.AllowItemReorder = true;
		statusStrip.Dock = DockStyle.None;
		statusStrip.Font = new Font("Segoe UI", 9F);
		statusStrip.Items.AddRange(new ToolStripItem[] { labelInformation });
		statusStrip.Location = new Point(0, 0);
		statusStrip.Name = "statusStrip";
		statusStrip.ProgressBars = null;
		statusStrip.RenderMode = ToolStripRenderMode.ManagerRenderMode;
		statusStrip.ShowItemToolTips = true;
		statusStrip.Size = new Size(980, 22);
		statusStrip.TabIndex = 0;
		statusStrip.TabStop = true;
		statusStrip.Text = "Status bar";
		statusStrip.Enter += Control_Enter;
		statusStrip.Leave += Control_Leave;
		statusStrip.MouseEnter += Control_Enter;
		statusStrip.MouseLeave += Control_Leave;
		//
		// labelInformation
		//
		labelInformation.AccessibleDescription = "Shows information for the orrery";
		labelInformation.AccessibleName = "Orrery information";
		labelInformation.AccessibleRole = AccessibleRole.StaticText;
		labelInformation.AutoToolTip = true;
		labelInformation.Image = FatcowIcons16px.fatcow_lightbulb_16px;
		labelInformation.Name = "labelInformation";
		labelInformation.Size = new Size(144, 17);
		labelInformation.Text = "some information here";
		labelInformation.ToolTipText = "Shows information for the orrery";
		labelInformation.MouseEnter += Control_Enter;
		labelInformation.MouseLeave += Control_Leave;
		//
		// panelMain
		//
		panelMain.AccessibleDescription = "Contains the orrery visualization";
		panelMain.AccessibleName = "Main panel";
		panelMain.AccessibleRole = AccessibleRole.Pane;
		panelMain.Controls.Add(panelGl);
		panelMain.Dock = DockStyle.Fill;
		panelMain.Location = new Point(0, 0);
		panelMain.Name = "panelMain";
		panelMain.PanelBackStyle = PaletteBackStyle.FormMain;
		panelMain.Size = new Size(980, 578);
		panelMain.TabIndex = 0;
		panelMain.TabStop = true;
		panelMain.Text = "Main panel";
		panelMain.Enter += Control_Enter;
		panelMain.Leave += Control_Leave;
		panelMain.MouseEnter += Control_Enter;
		panelMain.MouseLeave += Control_Leave;
		//
		// panelGl
		//
		panelGl.AccessibleDescription = "OpenGL rendering surface for the orrery visualization";
		panelGl.AccessibleName = "Orrery rendering surface";
		panelGl.AccessibleRole = AccessibleRole.Client;
		panelGl.BackColor = Color.Black;
		panelGl.Dock = DockStyle.Fill;
		panelGl.Location = new Point(0, 0);
		panelGl.Name = "panelGl";
		panelGl.Size = new Size(980, 578);
		panelGl.TabIndex = 0;
		panelGl.Enter += Control_Enter;
		panelGl.Leave += Control_Leave;
		panelGl.MouseEnter += Control_Enter;
		panelGl.MouseLeave += Control_Leave;
		//
		// toolStripControls
		//
		toolStripControls.AccessibleDescription = "Animation and range controls for the orrery";
		toolStripControls.AccessibleName = "Orrery controls";
		toolStripControls.AccessibleRole = AccessibleRole.ToolBar;
		toolStripControls.Dock = DockStyle.None;
		toolStripControls.Font = new Font("Segoe UI", 9F);
		toolStripControls.Items.AddRange(new ToolStripItem[] { buttonPlayPause, buttonReset, separatorRange, labelStart, numericStartIndex, labelEnd, numericEndIndex, separatorTime, labelSpeed, hostTrackBarSpeed, labelDateTime, hostDateTimePicker });
		toolStripControls.Location = new Point(0, 0);
		toolStripControls.Name = "toolStripControls";
		toolStripControls.Size = new Size(980, 48);
		toolStripControls.Stretch = true;
		toolStripControls.TabIndex = 0;
		toolStripControls.Enter += Control_Enter;
		toolStripControls.Leave += Control_Leave;
		toolStripControls.MouseEnter += Control_Enter;
		toolStripControls.MouseLeave += Control_Leave;
		//
		// buttonPlayPause
		//
		buttonPlayPause.AccessibleDescription = "Starts or pauses the orrery animation";
		buttonPlayPause.AccessibleName = "Play or pause";
		buttonPlayPause.AccessibleRole = AccessibleRole.PushButton;
		buttonPlayPause.Image = FatcowIcons16px.fatcow_control_play_blue_16px;
		buttonPlayPause.Name = "buttonPlayPause";
		buttonPlayPause.Size = new Size(51, 45);
		buttonPlayPause.Text = "&Play";
		buttonPlayPause.Click += ButtonPlayPause_Click;
		buttonPlayPause.MouseEnter += Control_Enter;
		buttonPlayPause.MouseLeave += Control_Leave;
		//
		// buttonReset
		//
		buttonReset.AccessibleDescription = "Resets the orrery time to now";
		buttonReset.AccessibleName = "Reset time";
		buttonReset.AccessibleRole = AccessibleRole.PushButton;
		buttonReset.Image = FatcowIcons16px.fatcow_cancel_16px;
		buttonReset.Name = "buttonReset";
		buttonReset.Size = new Size(55, 45);
		buttonReset.Text = "&Reset";
		buttonReset.Click += ButtonReset_Click;
		buttonReset.MouseEnter += Control_Enter;
		buttonReset.MouseLeave += Control_Leave;
		//
		// separatorRange
		//
		separatorRange.Name = "separatorRange";
		separatorRange.Size = new Size(6, 48);
		separatorRange.MouseEnter += Control_Enter;
		separatorRange.MouseLeave += Control_Leave;
		//
		// labelStart
		//
		labelStart.Name = "labelStart";
		labelStart.Size = new Size(33, 45);
		labelStart.Text = "Start";
		labelStart.MouseEnter += Control_Enter;
		labelStart.MouseLeave += Control_Leave;
		//
		// numericStartIndex
		//
		numericStartIndex.AccessibleDescription = "First planetoid index to include in the orrery";
		numericStartIndex.AccessibleName = "Start index";
		numericStartIndex.AccessibleRole = AccessibleRole.SpinButton;
		numericStartIndex.Name = "numericStartIndex";
		numericStartIndex.Size = new Size(80, 22);
		numericStartIndex.Text = "1";
		numericStartIndex.Enter += Control_Enter;
		numericStartIndex.Leave += Control_Leave;
		numericStartIndex.MouseEnter += Control_Enter;
		numericStartIndex.MouseLeave += Control_Leave;
		//
		// labelEnd
		//
		labelEnd.Name = "labelEnd";
		labelEnd.Size = new Size(27, 45);
		labelEnd.Text = "End";
		labelEnd.MouseEnter += Control_Enter;
		labelEnd.MouseLeave += Control_Leave;
		//
		// numericEndIndex
		//
		numericEndIndex.AccessibleDescription = "Last planetoid index to include in the orrery";
		numericEndIndex.AccessibleName = "End index";
		numericEndIndex.AccessibleRole = AccessibleRole.SpinButton;
		numericEndIndex.Name = "numericEndIndex";
		numericEndIndex.Size = new Size(80, 22);
		numericEndIndex.Text = "1";
		numericEndIndex.Enter += Control_Enter;
		numericEndIndex.Leave += Control_Leave;
		numericEndIndex.MouseEnter += Control_Enter;
		numericEndIndex.MouseLeave += Control_Leave;
		//
		// separatorTime
		//
		separatorTime.Name = "separatorTime";
		separatorTime.Size = new Size(6, 48);
		separatorTime.MouseEnter += Control_Enter;
		separatorTime.MouseLeave += Control_Leave;
		//
		// labelSpeed
		//
		labelSpeed.Name = "labelSpeed";
		labelSpeed.Size = new Size(39, 45);
		labelSpeed.Text = "Speed";
		labelSpeed.MouseEnter += Control_Enter;
		labelSpeed.MouseLeave += Control_Leave;
		//
		// trackBarSpeed
		//
		trackBarSpeed.AccessibleDescription = "Controls the speed and direction of time flow";
		trackBarSpeed.AccessibleName = "Time speed";
		trackBarSpeed.AccessibleRole = AccessibleRole.Slider;
		trackBarSpeed.LargeChange = 10;
		trackBarSpeed.Maximum = 100;
		trackBarSpeed.Minimum = -100;
		trackBarSpeed.Name = "trackBarSpeed";
		trackBarSpeed.Size = new Size(180, 45);
		trackBarSpeed.TabIndex = 0;
		trackBarSpeed.TickFrequency = 10;
		trackBarSpeed.Value = 0;
		trackBarSpeed.ValueChanged += TrackBarSpeed_ValueChanged;
		trackBarSpeed.Enter += Control_Enter;
		trackBarSpeed.Leave += Control_Leave;
		trackBarSpeed.MouseEnter += Control_Enter;
		trackBarSpeed.MouseLeave += Control_Leave;
		//
		// hostTrackBarSpeed
		//
		hostTrackBarSpeed.Name = "hostTrackBarSpeed";
		hostTrackBarSpeed.Size = new Size(180, 45);
		hostTrackBarSpeed.Enter += Control_Enter;
		hostTrackBarSpeed.Leave += Control_Leave;
		hostTrackBarSpeed.MouseEnter += Control_Enter;
		hostTrackBarSpeed.MouseLeave += Control_Leave;
		//
		// labelDateTime
		//
		labelDateTime.Name = "labelDateTime";
		labelDateTime.Size = new Size(30, 45);
		labelDateTime.Text = "Time";
		labelDateTime.MouseEnter += Control_Enter;
		labelDateTime.MouseLeave += Control_Leave;
		//
		// dateTimePicker
		//
		dateTimePicker.AccessibleDescription = "Sets the date and time of the orrery";
		dateTimePicker.AccessibleName = "Orrery date and time";
		dateTimePicker.AccessibleRole = AccessibleRole.DropList;
		dateTimePicker.CustomFormat = "yyyy-MM-dd HH:mm:ss";
		dateTimePicker.Format = DateTimePickerFormat.Custom;
		dateTimePicker.Name = "dateTimePicker";
		dateTimePicker.ShowUpDown = true;
		dateTimePicker.Size = new Size(160, 23);
		dateTimePicker.TabIndex = 0;
		dateTimePicker.ValueChanged += DateTimePicker_ValueChanged;
		dateTimePicker.Enter += Control_Enter;
		dateTimePicker.Leave += Control_Leave;
		dateTimePicker.MouseEnter += Control_Enter;
		dateTimePicker.MouseLeave += Control_Leave;
		//
		// hostDateTimePicker
		//
		hostDateTimePicker.Name = "hostDateTimePicker";
		hostDateTimePicker.Size = new Size(160, 23);
		hostDateTimePicker.Enter += Control_Enter;
		hostDateTimePicker.Leave += Control_Leave;
		hostDateTimePicker.MouseEnter += Control_Enter;
		hostDateTimePicker.MouseLeave += Control_Leave;
		//
		// kryptonManager
		//
		kryptonManager.GlobalPaletteMode = PaletteMode.Global;
		//
		// OrreryForm
		//
		AccessibleDescription = "Displays an animated orrery of all planetoids and the eight solar system planets around the Sun";
		AccessibleName = "Orrery form";
		AccessibleRole = AccessibleRole.Dialog;
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		AutoScroll = true;
		ClientSize = new Size(980, 650);
		Controls.Add(toolStripContainer);
		FormBorderStyle = FormBorderStyle.SizableToolWindow;
		Icon = (Icon)resources.GetObject("$this.Icon");
		MaximizeBox = false;
		MinimizeBox = false;
		Name = "OrreryForm";
		SizeGripStyle = SizeGripStyle.Hide;
		StartPosition = FormStartPosition.CenterScreen;
		Text = "Orrery";
		Load += OrreryForm_Load;
		Enter += Control_Enter;
		Leave += Control_Leave;
		MouseEnter += Control_Enter;
		MouseLeave += Control_Leave;
		FormClosing += OrreryForm_FormClosing;
		toolStripContainer.BottomToolStripPanel.ResumeLayout(false);
		toolStripContainer.BottomToolStripPanel.PerformLayout();
		toolStripContainer.ContentPanel.ResumeLayout(false);
		toolStripContainer.TopToolStripPanel.ResumeLayout(false);
		toolStripContainer.TopToolStripPanel.PerformLayout();
		toolStripContainer.ResumeLayout(false);
		toolStripContainer.PerformLayout();
		statusStrip.ResumeLayout(false);
		statusStrip.PerformLayout();
		((ISupportInitialize)panelMain).EndInit();
		panelMain.ResumeLayout(false);
		toolStripControls.ResumeLayout(false);
		toolStripControls.PerformLayout();
		((ISupportInitialize)trackBarSpeed).EndInit();
		ResumeLayout(false);
	}

	/// <summary>Gets or sets the date and time picker control.</summary>
	private DateTimePicker dateTimePicker;

	/// <summary>Manages the Krypton visual theme settings for the form.</summary>
	private KryptonManager kryptonManager;

	/// <summary>The main Krypton panel for the form.</summary>
	private KryptonPanel panelMain;

	/// <summary>Gets or sets the Krypton panel used to host the OpenGL view.</summary>
	private KryptonPanel panelGl;

	/// <summary>Gets or sets the status strip displayed in the form.</summary>
	private KryptonStatusStrip statusStrip;

	/// <summary>The tool strip that contains controls for manipulating the orrery view.</summary>
	private KryptonToolStrip toolStripControls;

	/// <summary>Represents the track bar used to control playback speed.</summary>
	private TrackBar trackBarSpeed;

	/// <summary>Gets or sets the toolbar button that toggles playback between play and pause.</summary>
	private ToolStripButton buttonPlayPause;

	/// <summary>Represents the button that resets the Orrery view.</summary>
	private ToolStripButton buttonReset;

	/// <summary>Contains the tool strip elements and their docked hosting areas for the form.</summary>
	private ToolStripContainer toolStripContainer;

	/// <summary>Hosts a track bar control for adjusting playback speed.</summary>
	private ToolStripControlHost hostTrackBarSpeed;

	/// <summary>Hosts the date and time picker control within a tool strip.</summary>
	private ToolStripControlHost hostDateTimePicker;

	/// <summary>Gets or sets the label that identifies the starting position.</summary>
	private ToolStripLabel labelStart;

	/// <summary>Gets or sets the label that identifies the end point.</summary>
	private ToolStripLabel labelEnd;

	/// <summary>Displays the current simulation speed.</summary>
	private ToolStripLabel labelSpeed;

	/// <summary>Displays the current date and time in the tool strip.</summary>
	private ToolStripLabel labelDateTime;

	/// <summary>Gets or sets the numeric control for the starting index.</summary>
	private ToolStripNumericUpDown numericStartIndex;

	/// <summary>Gets or sets the numeric up-down control used to specify the end index.</summary>
	private ToolStripNumericUpDown numericEndIndex;

	/// <summary>Displays informational text in the status bar.</summary>
	private ToolStripStatusLabel labelInformation;

	/// <summary>A separator used to visually divide the range controls in the tool strip.</summary>
	private ToolStripSeparator separatorRange;

	/// <summary>Separates time-related tool strip items.</summary>
	private ToolStripSeparator separatorTime;
}
