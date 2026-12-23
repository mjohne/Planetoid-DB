/*
 * File:        PrintDataSheetForm.Designer.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Represents a dialog form that enables users to print a data sheet containing selected orbital elements.
 * Remarks:     This file contains the Windows Forms designer-generated code for the PrintDataSheetForm. Do not modify this file manually.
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

using Planetoid_DB.Resources;

using System.ComponentModel;

namespace Planetoid_DB.Forms;

/// <summary>Represents a dialog form that enables users to print a data sheet containing selected orbital elements.</summary>
/// <remarks>This form provides options for users to choose which orbital elements to include in the printed data sheet. It includes controls for printing, print preview, print setup, and marking or unmarking all elements. The form is intended to be used as a modal dialog and does not appear in the taskbar.</remarks>
	partial class PrintDataSheetForm
	{
		/// <summary>Required designer variable.</summary>
	/// <remarks>This field stores the components used by the form.</remarks>
		private IContainer components = null;

		/// <summary>Clean up any resources being used.</summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
	/// <remarks>This method disposes of the resources used by the form.</remarks>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing: disposing);
		}

	#region Windows Form Designer generated code

	/// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
	/// <remarks>This method initializes the components of the form.</remarks>
	private void InitializeComponent()
	{
		components = new Container();
		ComponentResourceManager resources = new ComponentResourceManager(typeof(PrintDataSheetForm));
		checkedListBoxOrbitalElements = new KryptonCheckedListBox();
		panelMain = new KryptonPanel();
		statusStrip = new KryptonStatusStrip();
		contextMenuShowControlsInStatusBar = new ContextMenuStrip(components);
		menuItemShowInformationLabel = new ToolStripMenuItem();
		labelInformation = new ToolStripStatusLabel();
		progressBarPrinting = new ToolStripProgressBar();
		kryptonManager = new KryptonManager(components);
		toolStripContainer = new ToolStripContainer();
		toolStripIcons = new KryptonToolStrip();
		buttonPrint = new ToolStripButton();
		buttonCancelPrint = new ToolStripButton();
		separator1 = new ToolStripSeparator();
		buttonPrintPreview = new ToolStripButton();
		buttonPrintSetup = new ToolStripButton();
		separator2 = new ToolStripSeparator();
		buttonMarkAll = new ToolStripButton();
		buttonUnmarkAll = new ToolStripButton();
		((ISupportInitialize)panelMain).BeginInit();
		panelMain.SuspendLayout();
		statusStrip.SuspendLayout();
		contextMenuShowControlsInStatusBar.SuspendLayout();
		toolStripContainer.BottomToolStripPanel.SuspendLayout();
		toolStripContainer.ContentPanel.SuspendLayout();
		toolStripContainer.TopToolStripPanel.SuspendLayout();
		toolStripContainer.SuspendLayout();
		toolStripIcons.SuspendLayout();
		SuspendLayout();
		// 
		// checkedListBoxOrbitalElements
		// 
		checkedListBoxOrbitalElements.AccessibleDescription = "Checks some orbital elements to print on a data sheet";
		checkedListBoxOrbitalElements.AccessibleName = "Check orbital elements";
		checkedListBoxOrbitalElements.AccessibleRole = AccessibleRole.List;
		checkedListBoxOrbitalElements.BackStyle = PaletteBackStyle.InputControlRibbon;
		checkedListBoxOrbitalElements.CheckOnClick = true;
		checkedListBoxOrbitalElements.Dock = DockStyle.Fill;
		checkedListBoxOrbitalElements.FormattingEnabled = true;
		checkedListBoxOrbitalElements.HorizontalScrollbar = true;
		checkedListBoxOrbitalElements.Items.AddRange(new object[] { "Index No.", "Readable designation", "Epoch (in packed form, .0 TT)", "Mean anomaly at the epoch (degrees)", "Argument of perihelion, J2000.0 (degrees)", "Longitude of the ascending node, J2000.0", "Inclination to the ecliptic, J2000.0 (degrees)", "Orbital eccentricity", "Mean daily motion (degrees per day)", "Semimajor axis (AU)", "Absolute magnitude, H (mag)", "Slope parameter, G", "Reference", "Number of oppositions", "Number of observations", "Observation span", "r.m.s. residual (arcseconds)", "Computer name", "4-hexdigit flags", "Date of last observation (YYYMMDD)", "Linear eccentricity (AU)", "Semi-minor axis (AU)", "Major axis (AU)", "Minor axis (AU)", "Eccentric anomaly (degrees)", "True anomaly (degrees)", "Perihelion distance (AU)", "Aphelion distance (AU)", "Longitude of Descending node (degrees)", "Argument of aphelion (degrees)", "Focal parameter (AU)", "Semi-latus rectum (AU)", "Latus rectum (AU)", "Orbital period (years)", "Orbital area (AU²)", "Orbital perimeter (AU)", "Semi-mean axis (AU)", "Mean axis (AU)", "Standard gravitational parameter (AU³/a²)" });
		checkedListBoxOrbitalElements.Location = new Point(0, 0);
		checkedListBoxOrbitalElements.Name = "checkedListBoxOrbitalElements";
		checkedListBoxOrbitalElements.Size = new Size(313, 308);
		checkedListBoxOrbitalElements.TabIndex = 0;
		checkedListBoxOrbitalElements.ToolTipValues.Description = "Checks some orbital elements to print on a data sheet.";
		checkedListBoxOrbitalElements.ToolTipValues.EnableToolTips = true;
		checkedListBoxOrbitalElements.ToolTipValues.Heading = "Check orbital elements";
		checkedListBoxOrbitalElements.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		checkedListBoxOrbitalElements.Enter += Control_Enter;
		checkedListBoxOrbitalElements.Leave += Control_Leave;
		checkedListBoxOrbitalElements.MouseEnter += Control_Enter;
		checkedListBoxOrbitalElements.MouseLeave += Control_Leave;
		// 
		// panelMain
		// 
		panelMain.AccessibleDescription = "Groups the data";
		panelMain.AccessibleName = "Panel";
		panelMain.AccessibleRole = AccessibleRole.Pane;
		panelMain.AutoScroll = true;
		panelMain.Controls.Add(checkedListBoxOrbitalElements);
		panelMain.Dock = DockStyle.Fill;
		panelMain.Location = new Point(0, 0);
		panelMain.Name = "panelMain";
		panelMain.PanelBackStyle = PaletteBackStyle.FormMain;
		panelMain.Size = new Size(313, 308);
		panelMain.TabIndex = 0;
		panelMain.TabStop = true;
		panelMain.Enter += Control_Enter;
		panelMain.Leave += Control_Leave;
		panelMain.MouseEnter += Control_Enter;
		panelMain.MouseLeave += Control_Leave;
		// 
		// statusStrip
		// 
		statusStrip.AccessibleDescription = "Shows some information";
		statusStrip.AccessibleName = "Status bar with some information";
		statusStrip.AccessibleRole = AccessibleRole.StatusBar;
		statusStrip.AllowClickThrough = true;
		statusStrip.AllowItemReorder = true;
		statusStrip.ContextMenuStrip = contextMenuShowControlsInStatusBar;
		statusStrip.Dock = DockStyle.None;
		statusStrip.Font = new Font("Segoe UI", 9F);
		statusStrip.Items.AddRange(new ToolStripItem[] { labelInformation, progressBarPrinting });
		statusStrip.Location = new Point(0, 0);
		statusStrip.Name = "statusStrip";
		statusStrip.Padding = new Padding(1, 0, 16, 0);
		statusStrip.RenderMode = ToolStripRenderMode.ManagerRenderMode;
		statusStrip.ShowItemToolTips = true;
		statusStrip.Size = new Size(313, 22);
		statusStrip.TabIndex = 3;
		statusStrip.TabStop = true;
		statusStrip.Text = "Status bar";
		statusStrip.Enter += Control_Enter;
		statusStrip.Leave += Control_Leave;
		statusStrip.MouseEnter += Control_Enter;
		statusStrip.MouseLeave += Control_Leave;
		// 
		// contextMenuShowControlsInStatusBar
		// 
		contextMenuShowControlsInStatusBar.AccessibleDescription = "Shows the context menu for the visibility of controls in the status bar";
		contextMenuShowControlsInStatusBar.AccessibleName = "Context menu for the visibility of controls in the status bar";
		contextMenuShowControlsInStatusBar.AccessibleRole = AccessibleRole.MenuPopup;
		contextMenuShowControlsInStatusBar.AllowClickThrough = true;
		contextMenuShowControlsInStatusBar.Font = new Font("Segoe UI", 9F);
		contextMenuShowControlsInStatusBar.Items.AddRange(new ToolStripItem[] { menuItemShowInformationLabel });
		contextMenuShowControlsInStatusBar.Name = "contextMenuStrip";
		contextMenuShowControlsInStatusBar.Size = new Size(198, 26);
		contextMenuShowControlsInStatusBar.TabStop = true;
		contextMenuShowControlsInStatusBar.Text = "Show controls in status bar";
		contextMenuShowControlsInStatusBar.MouseEnter += Control_Enter;
		contextMenuShowControlsInStatusBar.MouseLeave += Control_Leave;
		// 
		// menuItemShowInformationLabel
		// 
		menuItemShowInformationLabel.AccessibleDescription = "Determines whether the information label is visible or hidden";
		menuItemShowInformationLabel.AccessibleName = "Information label";
		menuItemShowInformationLabel.AccessibleRole = AccessibleRole.MenuItem;
		menuItemShowInformationLabel.AutoToolTip = true;
		menuItemShowInformationLabel.Checked = true;
		menuItemShowInformationLabel.CheckOnClick = true;
		menuItemShowInformationLabel.CheckState = CheckState.Checked;
		menuItemShowInformationLabel.Name = "menuItemShowInformationLabel";
		menuItemShowInformationLabel.ShortcutKeyDisplayString = "";
		menuItemShowInformationLabel.Size = new Size(197, 22);
		menuItemShowInformationLabel.Text = "Show &information label";
		menuItemShowInformationLabel.Click += ShowInformationLabel_Click;
		menuItemShowInformationLabel.MouseEnter += Control_Enter;
		menuItemShowInformationLabel.MouseLeave += Control_Leave;
		// 
		// labelInformation
		// 
		labelInformation.AccessibleDescription = "Shows some information";
		labelInformation.AccessibleName = "Some information";
		labelInformation.AccessibleRole = AccessibleRole.StaticText;
		labelInformation.AutoToolTip = true;
		labelInformation.Image = FatcowIcons16px.fatcow_lightbulb_16px;
		labelInformation.Name = "labelInformation";
		labelInformation.Size = new Size(144, 17);
		labelInformation.Text = "some information here";
		labelInformation.MouseEnter += Control_Enter;
		labelInformation.MouseLeave += Control_Leave;
		// 
		// progressBarPrinting
		// 
		progressBarPrinting.AccessibleDescription = "Shows the progress bar of the printing progress";
		progressBarPrinting.AccessibleName = "Printing progress";
		progressBarPrinting.AccessibleRole = AccessibleRole.ProgressBar;
		progressBarPrinting.AutoToolTip = true;
		progressBarPrinting.Name = "progressBarPrinting";
		progressBarPrinting.Size = new Size(150, 16);
		progressBarPrinting.Style = ProgressBarStyle.Continuous;
		progressBarPrinting.ToolTipText = "Printing progress";
		progressBarPrinting.Enter += Control_Enter;
		progressBarPrinting.Leave += Control_Leave;
		progressBarPrinting.MouseEnter += Control_Enter;
		progressBarPrinting.MouseLeave += Control_Leave;
		// 
		// kryptonManager
		// 
		kryptonManager.GlobalPaletteMode = PaletteMode.Global;
		// 
		// toolStripContainer
		// 
		toolStripContainer.AccessibleDescription = "Container to arrange the toolbars";
		toolStripContainer.AccessibleName = "Container to arrange the toolbars";
		toolStripContainer.AccessibleRole = AccessibleRole.Grouping;
		toolStripContainer.Enter += Control_Enter;
		toolStripContainer.Leave += Control_Leave;
		toolStripContainer.MouseEnter += Control_Enter;
		toolStripContainer.MouseLeave += Control_Leave;
		// 
		// toolStripContainer.BottomToolStripPanel
		// 
		toolStripContainer.BottomToolStripPanel.AccessibleDescription = "Just a panel";
		toolStripContainer.BottomToolStripPanel.AccessibleName = "Bottom panel";
		toolStripContainer.BottomToolStripPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.BottomToolStripPanel.Controls.Add(statusStrip);
		// 
		// toolStripContainer.ContentPanel
		// 
		toolStripContainer.ContentPanel.AccessibleDescription = "Just a panel";
		toolStripContainer.ContentPanel.AccessibleName = "Content panel";
		toolStripContainer.ContentPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.ContentPanel.Controls.Add(panelMain);
		toolStripContainer.ContentPanel.Size = new Size(313, 308);
		toolStripContainer.Dock = DockStyle.Fill;
		// 
		// toolStripContainer.LeftToolStripPanel
		// 
		toolStripContainer.LeftToolStripPanel.AccessibleDescription = "Just a panel";
		toolStripContainer.LeftToolStripPanel.AccessibleName = "Left panel";
		toolStripContainer.LeftToolStripPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.Location = new Point(0, 0);
		toolStripContainer.Name = "toolStripContainer";
		// 
		// toolStripContainer.RightToolStripPanel
		// 
		toolStripContainer.RightToolStripPanel.AccessibleDescription = "Just a panel";
		toolStripContainer.RightToolStripPanel.AccessibleName = "Right panel";
		toolStripContainer.RightToolStripPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.Size = new Size(313, 355);
		toolStripContainer.TabIndex = 2;
		toolStripContainer.Text = "toolStripContainer";
		// 
		// toolStripContainer.TopToolStripPanel
		// 
		toolStripContainer.TopToolStripPanel.AccessibleDescription = "Just a panel";
		toolStripContainer.TopToolStripPanel.AccessibleName = "Top panel";
		toolStripContainer.TopToolStripPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.TopToolStripPanel.Controls.Add(toolStripIcons);
		// 
		// toolStripIcons
		// 
		toolStripIcons.AccessibleDescription = "Toolbar of printing values of orbital elements";
		toolStripIcons.AccessibleName = "Toolbar of printing values of orbital elements";
		toolStripIcons.AccessibleRole = AccessibleRole.ToolBar;
		toolStripIcons.AllowClickThrough = true;
		toolStripIcons.AllowItemReorder = true;
		toolStripIcons.Dock = DockStyle.None;
		toolStripIcons.Font = new Font("Segoe UI", 9F);
		toolStripIcons.Items.AddRange(new ToolStripItem[] { buttonPrint, buttonCancelPrint, separator1, buttonPrintPreview, buttonPrintSetup, separator2, buttonMarkAll, buttonUnmarkAll });
		toolStripIcons.Location = new Point(0, 0);
		toolStripIcons.Name = "toolStripIcons";
		toolStripIcons.Size = new Size(313, 25);
		toolStripIcons.Stretch = true;
		toolStripIcons.TabIndex = 0;
		toolStripIcons.TabStop = true;
		toolStripIcons.Text = "Toolbar of printing values of orbital elements";
		toolStripIcons.Enter += Control_Enter;
		toolStripIcons.Leave += Control_Leave;
		toolStripIcons.MouseEnter += Control_Enter;
		toolStripIcons.MouseLeave += Control_Leave;
		// 
		// buttonPrint
		// 
		buttonPrint.AccessibleDescription = "Prints a data sheet with some orbit elements";
		buttonPrint.AccessibleName = "Print data sheet";
		buttonPrint.AccessibleRole = AccessibleRole.PushButton;
		buttonPrint.Image = FatcowIcons16px.fatcow_printer_16px;
		buttonPrint.ImageTransparentColor = Color.Magenta;
		buttonPrint.Name = "buttonPrint";
		buttonPrint.Size = new Size(52, 22);
		buttonPrint.Text = "&Print";
		buttonPrint.Click += PrintDataSheet_Click;
		buttonPrint.MouseEnter += Control_Enter;
		buttonPrint.MouseLeave += Control_Leave;
		// 
		// buttonCancelPrint
		// 
		buttonCancelPrint.AccessibleDescription = "Cancels the printing";
		buttonCancelPrint.AccessibleName = "Cancel print";
		buttonCancelPrint.AccessibleRole = AccessibleRole.Text;
		buttonCancelPrint.Image = FatcowIcons16px.fatcow_cancel_16px;
		buttonCancelPrint.ImageTransparentColor = Color.Magenta;
		buttonCancelPrint.Name = "buttonCancelPrint";
		buttonCancelPrint.Size = new Size(91, 22);
		buttonCancelPrint.Text = "&Cancel print";
		buttonCancelPrint.Click += CancelPrint_Click;
		buttonCancelPrint.MouseEnter += Control_Enter;
		buttonCancelPrint.MouseLeave += Control_Leave;
		// 
		// separator1
		// 
		separator1.AccessibleDescription = "Just a separator";
		separator1.AccessibleName = "Just a separator";
		separator1.AccessibleRole = AccessibleRole.Separator;
		separator1.Name = "separator1";
		separator1.Size = new Size(6, 25);
		separator1.MouseEnter += Control_Enter;
		separator1.MouseLeave += Control_Leave;
		// 
		// buttonPrintPreview
		// 
		buttonPrintPreview.AccessibleDescription = "Shows the print preview";
		buttonPrintPreview.AccessibleName = "Print preview";
		buttonPrintPreview.AccessibleRole = AccessibleRole.PushButton;
		buttonPrintPreview.Image = FatcowIcons16px.fatcow_page_white_magnify_16px;
		buttonPrintPreview.ImageTransparentColor = Color.Magenta;
		buttonPrintPreview.Name = "buttonPrintPreview";
		buttonPrintPreview.Size = new Size(68, 22);
		buttonPrintPreview.Text = "Pre&view";
		buttonPrintPreview.Click += PrintPreview_Click;
		buttonPrintPreview.MouseEnter += Control_Enter;
		buttonPrintPreview.MouseLeave += Control_Leave;
		// 
		// buttonPrintSetup
		// 
		buttonPrintSetup.AccessibleDescription = "Shows the printer setup";
		buttonPrintSetup.AccessibleName = "Printer setup";
		buttonPrintSetup.AccessibleRole = AccessibleRole.PushButton;
		buttonPrintSetup.Image = FatcowIcons16px.fatcow_wrench_orange_16px;
		buttonPrintSetup.ImageTransparentColor = Color.Magenta;
		buttonPrintSetup.Name = "buttonPrintSetup";
		buttonPrintSetup.Size = new Size(57, 22);
		buttonPrintSetup.Text = "&Setup";
		buttonPrintSetup.Click += PageSetup_Click;
		buttonPrintSetup.MouseEnter += Control_Enter;
		buttonPrintSetup.MouseLeave += Control_Leave;
		// 
		// separator2
		// 
		separator2.AccessibleDescription = "Just a separator";
		separator2.AccessibleName = "Just a separator";
		separator2.AccessibleRole = AccessibleRole.Separator;
		separator2.Name = "separator2";
		separator2.Size = new Size(6, 25);
		separator2.MouseEnter += Control_Enter;
		separator2.MouseLeave += Control_Leave;
		// 
		// buttonMarkAll
		// 
		buttonMarkAll.AccessibleDescription = "Marks all orbital elements in the list";
		buttonMarkAll.AccessibleName = "Mark all orbital elements";
		buttonMarkAll.AccessibleRole = AccessibleRole.PushButton;
		buttonMarkAll.Image = FatcowIcons16px.fatcow_check_box_16px;
		buttonMarkAll.ImageTransparentColor = Color.Magenta;
		buttonMarkAll.Name = "buttonMarkAll";
		buttonMarkAll.Size = new Size(69, 22);
		buttonMarkAll.Text = "&Mark all";
		buttonMarkAll.Click += MarkAll_Click;
		buttonMarkAll.MouseEnter += Control_Enter;
		buttonMarkAll.MouseLeave += Control_Leave;
		// 
		// buttonUnmarkAll
		// 
		buttonUnmarkAll.AccessibleDescription = "Unmarks all orbital elements in the list";
		buttonUnmarkAll.AccessibleName = "Unmark all orbital elements";
		buttonUnmarkAll.AccessibleRole = AccessibleRole.PushButton;
		buttonUnmarkAll.Image = FatcowIcons16px.fatcow_check_box_uncheck_16px;
		buttonUnmarkAll.ImageTransparentColor = Color.Magenta;
		buttonUnmarkAll.Name = "buttonUnmarkAll";
		buttonUnmarkAll.Size = new Size(84, 22);
		buttonUnmarkAll.Text = "&Unmark all";
		buttonUnmarkAll.Click += UnmarkAll_Click;
		buttonUnmarkAll.MouseEnter += Control_Enter;
		buttonUnmarkAll.MouseLeave += Control_Leave;
		// 
		// PrintDataSheetForm
		// 
		AccessibleDescription = "Prints a data sheet with some orbit elements";
		AccessibleName = "Print data sheet";
		AccessibleRole = AccessibleRole.Dialog;
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		AutoScroll = true;
		ClientSize = new Size(313, 355);
		Controls.Add(toolStripContainer);
		Icon = (Icon)resources.GetObject("$this.Icon");
		Margin = new Padding(4, 3, 4, 3);
		Name = "PrintDataSheetForm";
		SizeGripStyle = SizeGripStyle.Hide;
		StartPosition = FormStartPosition.CenterScreen;
		Text = "Print data sheet";
		FormClosing += PrintDataSheetForm_FormClosing;
		Load += PrintDataSheetForm_Load;
		Enter += Control_Enter;
		Leave += Control_Leave;
		MouseEnter += Control_Enter;
		MouseLeave += Control_Leave;
		((ISupportInitialize)panelMain).EndInit();
		panelMain.ResumeLayout(false);
		statusStrip.ResumeLayout(false);
		statusStrip.PerformLayout();
		contextMenuShowControlsInStatusBar.ResumeLayout(false);
		toolStripContainer.BottomToolStripPanel.ResumeLayout(false);
		toolStripContainer.BottomToolStripPanel.PerformLayout();
		toolStripContainer.ContentPanel.ResumeLayout(false);
		toolStripContainer.TopToolStripPanel.ResumeLayout(false);
		toolStripContainer.TopToolStripPanel.PerformLayout();
		toolStripContainer.ResumeLayout(false);
		toolStripContainer.PerformLayout();
		toolStripIcons.ResumeLayout(false);
		toolStripIcons.PerformLayout();
		ResumeLayout(false);
	}

	#endregion

	/// <summary>Gets or sets the context menu that controls which elements are shown in the status bar.</summary>
	/// <remarks>This field is used to represent the context menu that allows users to show or hide specific controls in the status bar.</remarks>
	private ContextMenuStrip contextMenuShowControlsInStatusBar;

	/// <summary>Contains the orbital elements available for selection.</summary>
	private KryptonCheckedListBox checkedListBoxOrbitalElements;

	/// <summary>Manages Krypton theme and visual style settings for the form.</summary>
	/// <remarks>This field is used to represent the KryptonManager component that manages the visual style and theme of the form.</remarks>
	private KryptonManager kryptonManager;

	/// <summary>Gets or sets the main panel of the form.</summary>
	private KryptonPanel panelMain;

	/// <summary>The status strip displayed at the bottom of the form.</summary>
	/// <remarks>This field is used to represent the status strip that displays information and status messages at the bottom of the form.</remarks>
	private KryptonStatusStrip statusStrip;

	/// <summary>Gets or sets the tool strip that contains the application icons.</summary>
	private KryptonToolStrip toolStripIcons;

	/// <summary>Represents the button that prints the data sheet.</summary>
	private ToolStripButton buttonPrint;

	/// <summary>Represents the tool strip button used to mark all items.</summary>
	private ToolStripButton buttonMarkAll;

	/// <summary>Represents the button that unmarks all items.</summary>
	private ToolStripButton buttonUnmarkAll;

	/// <summary>Gets or sets the tool strip button used to preview printing.</summary>
	private ToolStripButton buttonPrintPreview;

	/// <summary>The tool strip button that opens the print setup dialog.</summary>
	private ToolStripButton buttonPrintSetup;

	/// <summary>Represents the button used to cancel a print operation.</summary>
	private ToolStripButton buttonCancelPrint;

	/// <summary>Gets or sets the container that provides tool strip layout and hosting.</summary>
	/// <remarks>This field is used to represent the container that hosts the tool strip and manages its layout.</remarks>
	private ToolStripContainer toolStripContainer;

	/// <summary>Gets or sets the menu item that toggles the visibility of the information label.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to toggle the visibility of the information label.</remarks>
	private ToolStripMenuItem menuItemShowInformationLabel;

	/// <summary>Represents the progress bar displayed while printing a data sheet.</summary>
	private ToolStripProgressBar progressBarPrinting;

	/// <summary>Gets or sets the status label that displays informational text.</summary>
	/// <remarks>This field is used to represent the status label that displays informational text.</remarks>
	private ToolStripStatusLabel labelInformation;

	/// <summary>Separates groups of items in a tool strip.</summary>
	private ToolStripSeparator separator1;

	/// <summary>Separates groups of items in a tool strip.</summary>
	private ToolStripSeparator separator2;
}
