/*
 * File:        NeaListDownloadForm.Designer.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Downloads the NEA lists.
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

namespace Planetoid_DB.Forms;

/// <summary>Provides controls for downloading Near-Earth Asteroid (NEA) lists for dates from 15 days before through 15 days after today.</summary>
/// <remarks>Downloads are available in TXT, extended DAT.GZ, and extended JSON.GZ formats, including bulk downloads.</remarks>
partial class NeaListDownloadForm
{
	/// <summary>Required designer variable.</summary>
	private System.ComponentModel.IContainer components = null;

	/// <summary>Clean up any resources being used.</summary>
	/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
	protected override void Dispose(bool disposing)
	{
		if (disposing && (components != null))
		{
			components.Dispose();
		}
		base.Dispose(disposing: disposing);
	}

	#region Windows Form Designer generated code

	/// <summary>
	/// Required method for Designer support - do not modify
	/// the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent()
	{
		components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NeaListDownloadForm));
		toolStripContainer = new ToolStripContainer();
		statusStrip = new KryptonStatusStrip();
		contextMenuShowControlsInStatusBar = new ContextMenuStrip(components);
		menuItemShowInformationLabel = new ToolStripMenuItem();
		labelInformation = new ToolStripStatusLabel();
		tableLayoutPanel = new KryptonTableLayoutPanel();
		buttonDownloadNeaListTodayMinus15DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus15DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus15Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus14DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus14DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus14Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus13DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus13DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus13Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus12DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus12DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus12Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus11DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus11DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus11Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus10DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus10DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus10Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus09DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus09DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus09Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus08DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus08DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus08Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus07DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus07DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus07Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus06DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus06DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus06Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus05DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus05DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus05Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus04DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus04DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus04Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus03DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus03DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus03Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus02DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus02DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus02Days = new KryptonButton();
		buttonDownloadNeaListTodayMinus01DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayMinus01DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayMinus01Days = new KryptonButton();
		buttonDownloadNeaListTodayExtJson = new KryptonButton();
		buttonDownloadNeaListTodayExtDat = new KryptonButton();
		buttonDownloadNeaListToday = new KryptonButton();
		buttonDownloadNeaListTodayPlus01DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus01DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus01Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus02DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus02DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus02Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus03DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus03DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus03Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus04DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus04DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus04Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus05DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus05DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus05Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus06DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus06DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus06Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus07DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus07DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus07Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus08DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus08DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus08Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus09DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus09DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus09Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus10DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus10DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus10Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus11DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus11DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus11Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus12DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus12DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus12Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus13DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus13DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus13Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus14DaysExtJson = new KryptonButton();
		buttonDownloadNeaListTodayPlus14DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus14Days = new KryptonButton();
		buttonDownloadNeaListTodayPlus15DaysExtJson = new KryptonButton();
		labelNeaListTodayPlus15Days = new KryptonLabel();
		labelNeaListTodayPlus14Days = new KryptonLabel();
		labelNeaListTodayPlus13Days = new KryptonLabel();
		labelNeaListTodayPlus12Days = new KryptonLabel();
		labelNeaListTodayPlus11Days = new KryptonLabel();
		labelNeaListTodayPlus10Days = new KryptonLabel();
		labelNeaListTodayPlus09Days = new KryptonLabel();
		labelNeaListTodayPlus08Days = new KryptonLabel();
		labelNeaListTodayPlus07Days = new KryptonLabel();
		labelNeaListTodayPlus06Days = new KryptonLabel();
		labelNeaListTodayPlus05Days = new KryptonLabel();
		labelNeaListTodayPlus04Days = new KryptonLabel();
		labelNeaListTodayPlus03Days = new KryptonLabel();
		labelNeaListTodayPlus02Days = new KryptonLabel();
		labelNeaListTodayPlus01Days = new KryptonLabel();
		labelNeaListToday = new KryptonLabel();
		labelNeaListTodayMinus01Days = new KryptonLabel();
		labelNeaListTodayMinus02Days = new KryptonLabel();
		labelNeaListTodayMinus03Days = new KryptonLabel();
		labelNeaListTodayMinus04Days = new KryptonLabel();
		labelNeaListTodayMinus05Days = new KryptonLabel();
		labelNeaListTodayMinus06Days = new KryptonLabel();
		labelNeaListTodayMinus07Days = new KryptonLabel();
		labelNeaListTodayMinus08Days = new KryptonLabel();
		labelNeaListTodayMinus09Days = new KryptonLabel();
		labelNeaListTodayMinus10Days = new KryptonLabel();
		labelNeaListTodayMinus11Days = new KryptonLabel();
		labelNeaListTodayMinus12Days = new KryptonLabel();
		labelNeaListTodayMinus13Days = new KryptonLabel();
		labelNeaListTodayMinus14Days = new KryptonLabel();
		labelNeaListTodayMinus15Days = new KryptonLabel();
		buttonDownloadNeaListTodayPlus15DaysExtDat = new KryptonButton();
		buttonDownloadNeaListTodayPlus15Days = new KryptonButton();
		toolStrip = new KryptonToolStrip();
		dropDownButtonBulkDownloadNeaLists = new ToolStripDropDownButton();
		contextMenuStripBulkDownloads = new ContextMenuStrip(components);
		menuItemBulkDownloadsTxt = new ToolStripMenuItem();
		menuItemBulkDownloadsExtendedDatGz = new ToolStripMenuItem();
		menuItemBulkDownloadsExtendedJsonGz = new ToolStripMenuItem();
		kryptonManager = new KryptonManager(components);
		toolStripContainer.BottomToolStripPanel.SuspendLayout();
		toolStripContainer.ContentPanel.SuspendLayout();
		toolStripContainer.TopToolStripPanel.SuspendLayout();
		toolStripContainer.SuspendLayout();
		statusStrip.SuspendLayout();
		contextMenuShowControlsInStatusBar.SuspendLayout();
		tableLayoutPanel.SuspendLayout();
		toolStrip.SuspendLayout();
		contextMenuStripBulkDownloads.SuspendLayout();
		SuspendLayout();
		// 
		// toolStripContainer
		// 
		toolStripContainer.AccessibleDescription = "Groups the data";
		toolStripContainer.AccessibleName = "Panel";
		toolStripContainer.AccessibleRole = AccessibleRole.Grouping;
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
		toolStripContainer.ContentPanel.Controls.Add(tableLayoutPanel);
		toolStripContainer.ContentPanel.Margin = new Padding(4, 3, 4, 3);
		toolStripContainer.ContentPanel.Size = new Size(731, 810);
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
		toolStripContainer.Size = new Size(731, 857);
		toolStripContainer.TabIndex = 13;
		toolStripContainer.Text = "toolStripContainer";
		// 
		// toolStripContainer.TopToolStripPanel
		// 
		toolStripContainer.TopToolStripPanel.AccessibleDescription = "Just a panel";
		toolStripContainer.TopToolStripPanel.AccessibleName = "Top panel";
		toolStripContainer.TopToolStripPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.TopToolStripPanel.Controls.Add(toolStrip);
		toolStripContainer.Enter += Control_Enter;
		toolStripContainer.Leave += Control_Enter;
		toolStripContainer.MouseEnter += Control_Enter;
		toolStripContainer.MouseLeave += Control_Enter;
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
		statusStrip.Items.AddRange(new ToolStripItem[] { labelInformation });
		statusStrip.Location = new Point(0, 0);
		statusStrip.Name = "statusStrip";
		statusStrip.RenderMode = ToolStripRenderMode.ManagerRenderMode;
		statusStrip.ShowItemToolTips = true;
		statusStrip.Size = new Size(731, 22);
		statusStrip.TabIndex = 0;
		statusStrip.TabStop = true;
		statusStrip.Text = "Status bar";
		statusStrip.Enter += Control_Enter;
		statusStrip.Leave += Control_Enter;
		statusStrip.MouseEnter += Control_Enter;
		statusStrip.MouseLeave += Control_Enter;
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
		contextMenuShowControlsInStatusBar.Enter += Control_Enter;
		contextMenuShowControlsInStatusBar.Leave += Control_Leave;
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
		labelInformation.Image = Resources.FatcowIcons16px.fatcow_lightbulb_16px;
		labelInformation.Name = "labelInformation";
		labelInformation.Size = new Size(144, 17);
		labelInformation.Text = "some information here";
		labelInformation.MouseEnter += Control_Enter;
		labelInformation.MouseLeave += Control_Enter;
		// 
		// tableLayoutPanelEncounterVelocity
		// 
		tableLayoutPanel.AccessibleDescription = "Groups the download buttons";
		tableLayoutPanel.AccessibleName = "Table layout for download buttons";
		tableLayoutPanel.AccessibleRole = AccessibleRole.Grouping;
		tableLayoutPanel.AutoScroll = true;
		tableLayoutPanel.ColumnCount = 4;
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus15DaysExtJson, 3, 30);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus15DaysExtDat, 2, 30);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus15Days, 1, 30);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus14DaysExtJson, 3, 29);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus14DaysExtDat, 2, 29);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus14Days, 1, 29);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus13DaysExtJson, 3, 28);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus13DaysExtDat, 2, 28);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus13Days, 1, 28);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus12DaysExtJson, 3, 27);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus12DaysExtDat, 2, 27);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus12Days, 1, 27);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus11DaysExtJson, 3, 26);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus11DaysExtDat, 2, 26);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus11Days, 1, 26);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus10DaysExtJson, 3, 25);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus10DaysExtDat, 2, 25);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus10Days, 1, 25);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus09DaysExtJson, 3, 24);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus09DaysExtDat, 2, 24);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus09Days, 1, 24);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus08DaysExtJson, 3, 23);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus08DaysExtDat, 2, 23);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus08Days, 1, 23);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus07DaysExtJson, 3, 22);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus07DaysExtDat, 2, 22);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus07Days, 1, 22);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus06DaysExtJson, 3, 21);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus06DaysExtDat, 2, 21);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus06Days, 1, 21);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus05DaysExtJson, 3, 20);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus05DaysExtDat, 2, 20);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus05Days, 1, 20);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus04DaysExtJson, 3, 19);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus04DaysExtDat, 2, 19);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus04Days, 1, 19);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus03DaysExtJson, 3, 18);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus03DaysExtDat, 2, 18);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus03Days, 1, 18);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus02DaysExtJson, 3, 17);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus02DaysExtDat, 2, 17);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus02Days, 1, 17);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus01DaysExtJson, 3, 16);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus01DaysExtDat, 2, 16);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayMinus01Days, 1, 16);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayExtJson, 3, 15);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayExtDat, 2, 15);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListToday, 1, 15);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus01DaysExtJson, 3, 14);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus01DaysExtDat, 2, 14);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus01Days, 1, 14);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus02DaysExtJson, 3, 13);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus02DaysExtDat, 2, 13);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus02Days, 1, 13);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus03DaysExtJson, 3, 12);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus03DaysExtDat, 2, 12);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus03Days, 1, 12);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus04DaysExtJson, 3, 11);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus04DaysExtDat, 2, 11);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus04Days, 1, 11);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus05DaysExtJson, 3, 10);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus05DaysExtDat, 2, 10);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus05Days, 1, 10);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus06DaysExtJson, 3, 9);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus06DaysExtDat, 2, 9);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus06Days, 1, 9);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus07DaysExtJson, 3, 8);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus07DaysExtDat, 2, 8);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus07Days, 1, 8);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus08DaysExtJson, 3, 7);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus08DaysExtDat, 2, 7);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus08Days, 1, 7);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus09DaysExtJson, 3, 6);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus09DaysExtDat, 2, 6);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus09Days, 1, 6);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus10DaysExtJson, 3, 5);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus10DaysExtDat, 2, 5);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus10Days, 1, 5);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus11DaysExtJson, 3, 4);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus11DaysExtDat, 2, 4);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus11Days, 1, 4);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus12DaysExtJson, 3, 3);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus12DaysExtDat, 2, 3);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus12Days, 1, 3);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus13DaysExtJson, 3, 2);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus13DaysExtDat, 2, 2);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus13Days, 1, 2);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus14DaysExtJson, 3, 1);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus14DaysExtDat, 2, 1);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus14Days, 1, 1);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus15DaysExtJson, 3, 0);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus15Days, 0, 0);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus14Days, 0, 1);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus13Days, 0, 2);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus12Days, 0, 3);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus11Days, 0, 4);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus10Days, 0, 5);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus09Days, 0, 6);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus08Days, 0, 7);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus07Days, 0, 8);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus06Days, 0, 9);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus05Days, 0, 10);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus04Days, 0, 11);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus03Days, 0, 12);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus02Days, 0, 13);
		tableLayoutPanel.Controls.Add(labelNeaListTodayPlus01Days, 0, 14);
		tableLayoutPanel.Controls.Add(labelNeaListToday, 0, 15);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus01Days, 0, 16);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus02Days, 0, 17);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus03Days, 0, 18);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus04Days, 0, 19);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus05Days, 0, 20);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus06Days, 0, 21);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus07Days, 0, 22);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus08Days, 0, 23);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus09Days, 0, 24);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus10Days, 0, 25);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus11Days, 0, 26);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus12Days, 0, 27);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus13Days, 0, 28);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus14Days, 0, 29);
		tableLayoutPanel.Controls.Add(labelNeaListTodayMinus15Days, 0, 30);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus15DaysExtDat, 2, 0);
		tableLayoutPanel.Controls.Add(buttonDownloadNeaListTodayPlus15Days, 1, 0);
		tableLayoutPanel.Dock = DockStyle.Fill;
		tableLayoutPanel.Location = new Point(0, 0);
		tableLayoutPanel.Name = "tableLayoutPanelEncounterVelocity";
		tableLayoutPanel.RowCount = 31;
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.Size = new Size(731, 810);
		tableLayoutPanel.TabIndex = 0;
		tableLayoutPanel.TabStop = true;
		tableLayoutPanel.Enter += Control_Enter;
		tableLayoutPanel.Leave += Control_Enter;
		tableLayoutPanel.MouseEnter += Control_Enter;
		tableLayoutPanel.MouseLeave += Control_Enter;
		// 
		// buttonDownloadNeaListTodayMinus15DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus15DaysExtJson.AccessibleDescription = "Downloads NEAs today - 15 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus15DaysExtJson.AccessibleName = "NEAs today - 15 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus15DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus15DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus15DaysExtJson.Location = new Point(491, 780);
		buttonDownloadNeaListTodayMinus15DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus15DaysExtJson.Name = "buttonDownloadNeaListTodayMinus15DaysExtJson";
		buttonDownloadNeaListTodayMinus15DaysExtJson.Size = new Size(240, 30);
		buttonDownloadNeaListTodayMinus15DaysExtJson.TabIndex = 0;
		buttonDownloadNeaListTodayMinus15DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 15 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus15DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus15DaysExtJson.ToolTipValues.Heading = "NEAs today - 15 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus15DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus15DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus15DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus15DaysExtJson.Click += DownloadNeaListTodayMinus15DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus15DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus15DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus15DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus15DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus15DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus15DaysExtDat.AccessibleDescription = "Downloads NEAs today - 15 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus15DaysExtDat.AccessibleName = "NEAs today - 15 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus15DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus15DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus15DaysExtDat.Location = new Point(273, 780);
		buttonDownloadNeaListTodayMinus15DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus15DaysExtDat.Name = "buttonDownloadNeaListTodayMinus15DaysExtDat";
		buttonDownloadNeaListTodayMinus15DaysExtDat.Size = new Size(218, 30);
		buttonDownloadNeaListTodayMinus15DaysExtDat.TabIndex = 123;
		buttonDownloadNeaListTodayMinus15DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 15 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus15DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus15DaysExtDat.ToolTipValues.Heading = "NEAs today - 15 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus15DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus15DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus15DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus15DaysExtDat.Click += DownloadNeaListTodayMinus15DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus15DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus15DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus15DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus15DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus15Days
		// 
		buttonDownloadNeaListTodayMinus15Days.AccessibleDescription = "Downloads NEAs today - 15 days as .TXT file";
		buttonDownloadNeaListTodayMinus15Days.AccessibleName = "NEAs today - 15 days as .TXT file";
		buttonDownloadNeaListTodayMinus15Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus15Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus15Days.Location = new Point(130, 780);
		buttonDownloadNeaListTodayMinus15Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus15Days.Name = "buttonDownloadNeaListTodayMinus15Days";
		buttonDownloadNeaListTodayMinus15Days.Size = new Size(143, 30);
		buttonDownloadNeaListTodayMinus15Days.TabIndex = 122;
		buttonDownloadNeaListTodayMinus15Days.ToolTipValues.Description = "Downloads NEAs today - 15 days as .TXT file";
		buttonDownloadNeaListTodayMinus15Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus15Days.ToolTipValues.Heading = "NEAs today - 15 days as .TXT file";
		buttonDownloadNeaListTodayMinus15Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus15Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus15Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus15Days.Click += DownloadNeaListTodayMinus15Days_Click;
		buttonDownloadNeaListTodayMinus15Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus15Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus15Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus15Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus14DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus14DaysExtJson.AccessibleDescription = "Downloads NEAs today - 14 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus14DaysExtJson.AccessibleName = "NEAs today - 14 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus14DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus14DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus14DaysExtJson.Location = new Point(491, 754);
		buttonDownloadNeaListTodayMinus14DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus14DaysExtJson.Name = "buttonDownloadNeaListTodayMinus14DaysExtJson";
		buttonDownloadNeaListTodayMinus14DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus14DaysExtJson.TabIndex = 120;
		buttonDownloadNeaListTodayMinus14DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 14 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus14DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus14DaysExtJson.ToolTipValues.Heading = "NEAs today - 14 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus14DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus14DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus14DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus14DaysExtJson.Click += DownloadNeaListTodayMinus14DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus14DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus14DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus14DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus14DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus14DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus14DaysExtDat.AccessibleDescription = "Downloads NEAs today - 14 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus14DaysExtDat.AccessibleName = "NEAs today - 14 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus14DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus14DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus14DaysExtDat.Location = new Point(273, 754);
		buttonDownloadNeaListTodayMinus14DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus14DaysExtDat.Name = "buttonDownloadNeaListTodayMinus14DaysExtDat";
		buttonDownloadNeaListTodayMinus14DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus14DaysExtDat.TabIndex = 119;
		buttonDownloadNeaListTodayMinus14DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 14 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus14DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus14DaysExtDat.ToolTipValues.Heading = "NEAs today - 14 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus14DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus14DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus14DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus14DaysExtDat.Click += DownloadNeaListTodayMinus14DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus14DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus14DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus14DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus14DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus14Days
		// 
		buttonDownloadNeaListTodayMinus14Days.AccessibleDescription = "Downloads NEAs today - 14 days as .TXT file";
		buttonDownloadNeaListTodayMinus14Days.AccessibleName = "NEAs today - 14 days as .TXT file";
		buttonDownloadNeaListTodayMinus14Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus14Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus14Days.Location = new Point(130, 754);
		buttonDownloadNeaListTodayMinus14Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus14Days.Name = "buttonDownloadNeaListTodayMinus14Days";
		buttonDownloadNeaListTodayMinus14Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus14Days.TabIndex = 118;
		buttonDownloadNeaListTodayMinus14Days.ToolTipValues.Description = "Downloads NEAs today - 14 days as .TXT file";
		buttonDownloadNeaListTodayMinus14Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus14Days.ToolTipValues.Heading = "NEAs today - 14 days as .TXT file";
		buttonDownloadNeaListTodayMinus14Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus14Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus14Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus14Days.Click += DownloadNeaListTodayMinus14Days_Click;
		buttonDownloadNeaListTodayMinus14Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus14Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus14Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus14Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus13DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus13DaysExtJson.AccessibleDescription = "Downloads NEAs today - 13 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus13DaysExtJson.AccessibleName = "NEAs today - 13 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus13DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus13DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus13DaysExtJson.Location = new Point(491, 728);
		buttonDownloadNeaListTodayMinus13DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus13DaysExtJson.Name = "buttonDownloadNeaListTodayMinus13DaysExtJson";
		buttonDownloadNeaListTodayMinus13DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus13DaysExtJson.TabIndex = 116;
		buttonDownloadNeaListTodayMinus13DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 13 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus13DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus13DaysExtJson.ToolTipValues.Heading = "NEAs today - 13 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus13DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus13DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus13DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus13DaysExtJson.Click += DownloadNeaListTodayMinus13DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus13DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus13DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus13DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus13DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus13DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus13DaysExtDat.AccessibleDescription = "Downloads NEAs today - 13 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus13DaysExtDat.AccessibleName = "NEAs today - 13 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus13DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus13DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus13DaysExtDat.Location = new Point(273, 728);
		buttonDownloadNeaListTodayMinus13DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus13DaysExtDat.Name = "buttonDownloadNeaListTodayMinus13DaysExtDat";
		buttonDownloadNeaListTodayMinus13DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus13DaysExtDat.TabIndex = 115;
		buttonDownloadNeaListTodayMinus13DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 13 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus13DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus13DaysExtDat.ToolTipValues.Heading = "NEAs today - 13 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus13DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus13DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus13DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus13DaysExtDat.Click += DownloadNeaListTodayMinus13DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus13DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus13DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus13DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus13DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus13Days
		// 
		buttonDownloadNeaListTodayMinus13Days.AccessibleDescription = "Downloads NEAs today - 13 days as .TXT file";
		buttonDownloadNeaListTodayMinus13Days.AccessibleName = "NEAs today - 13 days as .TXT file";
		buttonDownloadNeaListTodayMinus13Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus13Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus13Days.Location = new Point(130, 728);
		buttonDownloadNeaListTodayMinus13Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus13Days.Name = "buttonDownloadNeaListTodayMinus13Days";
		buttonDownloadNeaListTodayMinus13Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus13Days.TabIndex = 114;
		buttonDownloadNeaListTodayMinus13Days.ToolTipValues.Description = "Downloads NEAs today - 13 days as .TXT file";
		buttonDownloadNeaListTodayMinus13Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus13Days.ToolTipValues.Heading = "NEAs today - 13 days as .TXT file";
		buttonDownloadNeaListTodayMinus13Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus13Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus13Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus13Days.Click += DownloadNeaListTodayMinus13Days_Click;
		buttonDownloadNeaListTodayMinus13Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus13Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus13Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus13Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus12DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus12DaysExtJson.AccessibleDescription = "Downloads NEAs today - 12 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus12DaysExtJson.AccessibleName = "NEAs today - 12 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus12DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus12DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus12DaysExtJson.Location = new Point(491, 702);
		buttonDownloadNeaListTodayMinus12DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus12DaysExtJson.Name = "buttonDownloadNeaListTodayMinus12DaysExtJson";
		buttonDownloadNeaListTodayMinus12DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus12DaysExtJson.TabIndex = 112;
		buttonDownloadNeaListTodayMinus12DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 12 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus12DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus12DaysExtJson.ToolTipValues.Heading = "NEAs today - 12 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus12DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus12DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus12DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus12DaysExtJson.Click += DownloadNeaListTodayMinus12DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus12DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus12DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus12DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus12DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus12DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus12DaysExtDat.AccessibleDescription = "Downloads NEAs today - 12 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus12DaysExtDat.AccessibleName = "NEAs today - 12 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus12DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus12DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus12DaysExtDat.Location = new Point(273, 702);
		buttonDownloadNeaListTodayMinus12DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus12DaysExtDat.Name = "buttonDownloadNeaListTodayMinus12DaysExtDat";
		buttonDownloadNeaListTodayMinus12DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus12DaysExtDat.TabIndex = 111;
		buttonDownloadNeaListTodayMinus12DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 12 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus12DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus12DaysExtDat.ToolTipValues.Heading = "NEAs today - 12 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus12DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus12DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus12DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus12DaysExtDat.Click += DownloadNeaListTodayMinus12DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus12DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus12DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus12DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus12DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus12Days
		// 
		buttonDownloadNeaListTodayMinus12Days.AccessibleDescription = "Downloads NEAs today - 12 days as .TXT file";
		buttonDownloadNeaListTodayMinus12Days.AccessibleName = "NEAs today - 12 days as .TXT file";
		buttonDownloadNeaListTodayMinus12Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus12Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus12Days.Location = new Point(130, 702);
		buttonDownloadNeaListTodayMinus12Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus12Days.Name = "buttonDownloadNeaListTodayMinus12Days";
		buttonDownloadNeaListTodayMinus12Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus12Days.TabIndex = 110;
		buttonDownloadNeaListTodayMinus12Days.ToolTipValues.Description = "Downloads NEAs today - 12 days as .TXT file";
		buttonDownloadNeaListTodayMinus12Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus12Days.ToolTipValues.Heading = "NEAs today - 12 days as .TXT file";
		buttonDownloadNeaListTodayMinus12Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus12Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus12Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus12Days.Click += DownloadNeaListTodayMinus12Days_Click;
		buttonDownloadNeaListTodayMinus12Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus12Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus12Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus12Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus11DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus11DaysExtJson.AccessibleDescription = "Downloads NEAs today - 11 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus11DaysExtJson.AccessibleName = "NEAs today - 11 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus11DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus11DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus11DaysExtJson.Location = new Point(491, 676);
		buttonDownloadNeaListTodayMinus11DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus11DaysExtJson.Name = "buttonDownloadNeaListTodayMinus11DaysExtJson";
		buttonDownloadNeaListTodayMinus11DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus11DaysExtJson.TabIndex = 108;
		buttonDownloadNeaListTodayMinus11DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 11 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus11DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus11DaysExtJson.ToolTipValues.Heading = "NEAs today - 11 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus11DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus11DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus11DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus11DaysExtJson.Click += DownloadNeaListTodayMinus11DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus11DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus11DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus11DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus11DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus11DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus11DaysExtDat.AccessibleDescription = "Downloads NEAs today - 11 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus11DaysExtDat.AccessibleName = "NEAs today - 11 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus11DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus11DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus11DaysExtDat.Location = new Point(273, 676);
		buttonDownloadNeaListTodayMinus11DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus11DaysExtDat.Name = "buttonDownloadNeaListTodayMinus11DaysExtDat";
		buttonDownloadNeaListTodayMinus11DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus11DaysExtDat.TabIndex = 107;
		buttonDownloadNeaListTodayMinus11DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 11 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus11DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus11DaysExtDat.ToolTipValues.Heading = "NEAs today - 11 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus11DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus11DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus11DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus11DaysExtDat.Click += DownloadNeaListTodayMinus11DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus11DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus11DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus11DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus11DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus11Days
		// 
		buttonDownloadNeaListTodayMinus11Days.AccessibleDescription = "Downloads NEAs today - 11 days as .TXT file";
		buttonDownloadNeaListTodayMinus11Days.AccessibleName = "NEAs today - 11 days as .TXT file";
		buttonDownloadNeaListTodayMinus11Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus11Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus11Days.Location = new Point(130, 676);
		buttonDownloadNeaListTodayMinus11Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus11Days.Name = "buttonDownloadNeaListTodayMinus11Days";
		buttonDownloadNeaListTodayMinus11Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus11Days.TabIndex = 106;
		buttonDownloadNeaListTodayMinus11Days.ToolTipValues.Description = "Downloads NEAs today - 11 days as .TXT file";
		buttonDownloadNeaListTodayMinus11Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus11Days.ToolTipValues.Heading = "NEAs today - 11 days as .TXT file";
		buttonDownloadNeaListTodayMinus11Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus11Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus11Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus11Days.Click += DownloadNeaListTodayMinus11Days_Click;
		buttonDownloadNeaListTodayMinus11Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus11Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus11Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus11Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus10DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus10DaysExtJson.AccessibleDescription = "Downloads NEAs today - 10 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus10DaysExtJson.AccessibleName = "NEAs today - 10 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus10DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus10DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus10DaysExtJson.Location = new Point(491, 650);
		buttonDownloadNeaListTodayMinus10DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus10DaysExtJson.Name = "buttonDownloadNeaListTodayMinus10DaysExtJson";
		buttonDownloadNeaListTodayMinus10DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus10DaysExtJson.TabIndex = 103;
		buttonDownloadNeaListTodayMinus10DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 10 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus10DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus10DaysExtJson.ToolTipValues.Heading = "NEAs today - 10 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus10DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus10DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus10DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus10DaysExtJson.Click += DownloadNeaListTodayMinus10DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus10DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus10DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus10DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus10DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus10DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus10DaysExtDat.AccessibleDescription = "Downloads NEAs today - 10 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus10DaysExtDat.AccessibleName = "NEAs today - 10 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus10DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus10DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus10DaysExtDat.Location = new Point(273, 650);
		buttonDownloadNeaListTodayMinus10DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus10DaysExtDat.Name = "buttonDownloadNeaListTodayMinus10DaysExtDat";
		buttonDownloadNeaListTodayMinus10DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus10DaysExtDat.TabIndex = 102;
		buttonDownloadNeaListTodayMinus10DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 10 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus10DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus10DaysExtDat.ToolTipValues.Heading = "NEAs today - 10 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus10DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus10DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus10DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus10DaysExtDat.Click += DownloadNeaListTodayMinus10DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus10DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus10DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus10DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus10DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus10Days
		// 
		buttonDownloadNeaListTodayMinus10Days.AccessibleDescription = "Downloads NEAs today - 10 days as .TXT file";
		buttonDownloadNeaListTodayMinus10Days.AccessibleName = "NEAs today - 10 days as .TXT file";
		buttonDownloadNeaListTodayMinus10Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus10Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus10Days.Location = new Point(130, 650);
		buttonDownloadNeaListTodayMinus10Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus10Days.Name = "buttonDownloadNeaListTodayMinus10Days";
		buttonDownloadNeaListTodayMinus10Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus10Days.TabIndex = 101;
		buttonDownloadNeaListTodayMinus10Days.ToolTipValues.Description = "Downloads NEAs today - 10 days as .TXT file";
		buttonDownloadNeaListTodayMinus10Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus10Days.ToolTipValues.Heading = "NEAs today - 10 days as .TXT file";
		buttonDownloadNeaListTodayMinus10Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus10Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus10Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus10Days.Click += DownloadNeaListTodayMinus10Days_Click;
		buttonDownloadNeaListTodayMinus10Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus10Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus10Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus10Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus09DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus09DaysExtJson.AccessibleDescription = "Downloads NEAs today - 9 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus09DaysExtJson.AccessibleName = "NEAs today - 9 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus09DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus09DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus09DaysExtJson.Location = new Point(491, 624);
		buttonDownloadNeaListTodayMinus09DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus09DaysExtJson.Name = "buttonDownloadNeaListTodayMinus09DaysExtJson";
		buttonDownloadNeaListTodayMinus09DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus09DaysExtJson.TabIndex = 99;
		buttonDownloadNeaListTodayMinus09DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 9 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus09DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus09DaysExtJson.ToolTipValues.Heading = "NEAs today - 9 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus09DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus09DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus09DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus09DaysExtJson.Click += DownloadNeaListTodayMinus09DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus09DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus09DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus09DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus09DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus09DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus09DaysExtDat.AccessibleDescription = "Downloads NEAs today - 9 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus09DaysExtDat.AccessibleName = "NEAs today - 9 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus09DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus09DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus09DaysExtDat.Location = new Point(273, 624);
		buttonDownloadNeaListTodayMinus09DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus09DaysExtDat.Name = "buttonDownloadNeaListTodayMinus09DaysExtDat";
		buttonDownloadNeaListTodayMinus09DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus09DaysExtDat.TabIndex = 98;
		buttonDownloadNeaListTodayMinus09DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 9 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus09DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus09DaysExtDat.ToolTipValues.Heading = "NEAs today - 9 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus09DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus09DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus09DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus09DaysExtDat.Click += DownloadNeaListTodayMinus09DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus09DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus09DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus09DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus09DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus09Days
		// 
		buttonDownloadNeaListTodayMinus09Days.AccessibleDescription = "Downloads NEAs today - 9 days as .TXT file";
		buttonDownloadNeaListTodayMinus09Days.AccessibleName = "NEAs today - 9 days as .TXT file";
		buttonDownloadNeaListTodayMinus09Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus09Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus09Days.Location = new Point(130, 624);
		buttonDownloadNeaListTodayMinus09Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus09Days.Name = "buttonDownloadNeaListTodayMinus09Days";
		buttonDownloadNeaListTodayMinus09Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus09Days.TabIndex = 97;
		buttonDownloadNeaListTodayMinus09Days.ToolTipValues.Description = "Downloads NEAs today - 9 days as .TXT file";
		buttonDownloadNeaListTodayMinus09Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus09Days.ToolTipValues.Heading = "NEAs today - 9 days as .TXT file";
		buttonDownloadNeaListTodayMinus09Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus09Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus09Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus09Days.Click += DownloadNeaListTodayMinus09Days_Click;
		buttonDownloadNeaListTodayMinus09Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus09Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus09Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus09Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus08DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus08DaysExtJson.AccessibleDescription = "Downloads NEAs today - 8 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus08DaysExtJson.AccessibleName = "NEAs today - 8 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus08DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus08DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus08DaysExtJson.Location = new Point(491, 598);
		buttonDownloadNeaListTodayMinus08DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus08DaysExtJson.Name = "buttonDownloadNeaListTodayMinus08DaysExtJson";
		buttonDownloadNeaListTodayMinus08DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus08DaysExtJson.TabIndex = 95;
		buttonDownloadNeaListTodayMinus08DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 8 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus08DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus08DaysExtJson.ToolTipValues.Heading = "NEAs today - 8 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus08DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus08DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus08DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus08DaysExtJson.Click += DownloadNeaListTodayMinus08DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus08DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus08DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus08DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus08DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus08DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus08DaysExtDat.AccessibleDescription = "Downloads NEAs today - 8 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus08DaysExtDat.AccessibleName = "NEAs today - 8 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus08DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus08DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus08DaysExtDat.Location = new Point(273, 598);
		buttonDownloadNeaListTodayMinus08DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus08DaysExtDat.Name = "buttonDownloadNeaListTodayMinus08DaysExtDat";
		buttonDownloadNeaListTodayMinus08DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus08DaysExtDat.TabIndex = 94;
		buttonDownloadNeaListTodayMinus08DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + - 8 as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus08DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus08DaysExtDat.ToolTipValues.Heading = "NEAs today - 8 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus08DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus08DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus08DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus08DaysExtDat.Click += DownloadNeaListTodayMinus08DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus08DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus08DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus08DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus08DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus08Days
		// 
		buttonDownloadNeaListTodayMinus08Days.AccessibleDescription = "Downloads NEAs today - 8 days as .TXT file";
		buttonDownloadNeaListTodayMinus08Days.AccessibleName = "NEAs today - 8 days as .TXT file";
		buttonDownloadNeaListTodayMinus08Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus08Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus08Days.Location = new Point(130, 598);
		buttonDownloadNeaListTodayMinus08Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus08Days.Name = "buttonDownloadNeaListTodayMinus08Days";
		buttonDownloadNeaListTodayMinus08Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus08Days.TabIndex = 93;
		buttonDownloadNeaListTodayMinus08Days.ToolTipValues.Description = "Downloads NEAs today - 8 days as .TXT file";
		buttonDownloadNeaListTodayMinus08Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus08Days.ToolTipValues.Heading = "NEAs today - 8 days as .TXT file";
		buttonDownloadNeaListTodayMinus08Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus08Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus08Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus08Days.Click += DownloadNeaListTodayMinus08Days_Click;
		buttonDownloadNeaListTodayMinus08Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus08Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus08Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus08Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus07DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus07DaysExtJson.AccessibleDescription = "Downloads NEAs today - 7 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus07DaysExtJson.AccessibleName = "NEAs today - 7 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus07DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus07DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus07DaysExtJson.Location = new Point(491, 572);
		buttonDownloadNeaListTodayMinus07DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus07DaysExtJson.Name = "buttonDownloadNeaListTodayMinus07DaysExtJson";
		buttonDownloadNeaListTodayMinus07DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus07DaysExtJson.TabIndex = 91;
		buttonDownloadNeaListTodayMinus07DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 7 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus07DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus07DaysExtJson.ToolTipValues.Heading = "NEAs today - 7 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus07DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus07DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus07DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus07DaysExtJson.Click += DownloadNeaListTodayMinus07DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus07DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus07DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus07DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus07DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus07DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus07DaysExtDat.AccessibleDescription = "Downloads NEAs today - 7 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus07DaysExtDat.AccessibleName = "NEAs today - 7 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus07DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus07DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus07DaysExtDat.Location = new Point(273, 572);
		buttonDownloadNeaListTodayMinus07DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus07DaysExtDat.Name = "buttonDownloadNeaListTodayMinus07DaysExtDat";
		buttonDownloadNeaListTodayMinus07DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus07DaysExtDat.TabIndex = 90;
		buttonDownloadNeaListTodayMinus07DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 7 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus07DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus07DaysExtDat.ToolTipValues.Heading = "NEAs today - 7 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus07DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus07DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus07DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus07DaysExtDat.Click += DownloadNeaListTodayMinus07DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus07DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus07DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus07DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus07DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus07Days
		// 
		buttonDownloadNeaListTodayMinus07Days.AccessibleDescription = "Downloads NEAs today - 7 days as .TXT file";
		buttonDownloadNeaListTodayMinus07Days.AccessibleName = "NEAs today - 7 days as .TXT file";
		buttonDownloadNeaListTodayMinus07Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus07Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus07Days.Location = new Point(130, 572);
		buttonDownloadNeaListTodayMinus07Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus07Days.Name = "buttonDownloadNeaListTodayMinus07Days";
		buttonDownloadNeaListTodayMinus07Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus07Days.TabIndex = 89;
		buttonDownloadNeaListTodayMinus07Days.ToolTipValues.Description = "Downloads NEAs today - 7 days as .TXT file";
		buttonDownloadNeaListTodayMinus07Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus07Days.ToolTipValues.Heading = "NEAs today - 7 days as .TXT file";
		buttonDownloadNeaListTodayMinus07Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus07Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus07Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus07Days.Click += DownloadNeaListTodayMinus07Days_Click;
		buttonDownloadNeaListTodayMinus07Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus07Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus07Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus07Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus06DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus06DaysExtJson.AccessibleDescription = "Downloads NEAs today - 6 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus06DaysExtJson.AccessibleName = "NEAs today - 6 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus06DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus06DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus06DaysExtJson.Location = new Point(491, 546);
		buttonDownloadNeaListTodayMinus06DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus06DaysExtJson.Name = "buttonDownloadNeaListTodayMinus06DaysExtJson";
		buttonDownloadNeaListTodayMinus06DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus06DaysExtJson.TabIndex = 87;
		buttonDownloadNeaListTodayMinus06DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 6 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus06DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus06DaysExtJson.ToolTipValues.Heading = "NEAs today - 6 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus06DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus06DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus06DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus06DaysExtJson.Click += DownloadNeaListTodayMinus06DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus06DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus06DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus06DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus06DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus06DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus06DaysExtDat.AccessibleDescription = "Downloads NEAs today - 6 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus06DaysExtDat.AccessibleName = "NEAs today - 6 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus06DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus06DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus06DaysExtDat.Location = new Point(273, 546);
		buttonDownloadNeaListTodayMinus06DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus06DaysExtDat.Name = "buttonDownloadNeaListTodayMinus06DaysExtDat";
		buttonDownloadNeaListTodayMinus06DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus06DaysExtDat.TabIndex = 86;
		buttonDownloadNeaListTodayMinus06DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 6 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus06DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus06DaysExtDat.ToolTipValues.Heading = "NEAs today - 6 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus06DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus06DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus06DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus06DaysExtDat.Click += DownloadNeaListTodayMinus06DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus06DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus06DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus06DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus06DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus06Days
		// 
		buttonDownloadNeaListTodayMinus06Days.AccessibleDescription = "Downloads NEAs today - 6 days as .TXT file";
		buttonDownloadNeaListTodayMinus06Days.AccessibleName = "NEAs today - 6 days as .TXT file";
		buttonDownloadNeaListTodayMinus06Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus06Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus06Days.Location = new Point(130, 546);
		buttonDownloadNeaListTodayMinus06Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus06Days.Name = "buttonDownloadNeaListTodayMinus06Days";
		buttonDownloadNeaListTodayMinus06Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus06Days.TabIndex = 85;
		buttonDownloadNeaListTodayMinus06Days.ToolTipValues.Description = "Downloads NEAs today - 6 days as .TXT file";
		buttonDownloadNeaListTodayMinus06Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus06Days.ToolTipValues.Heading = "NEAs today - 6 days as .TXT file";
		buttonDownloadNeaListTodayMinus06Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus06Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus06Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus06Days.Click += DownloadNeaListTodayMinus06Days_Click;
		buttonDownloadNeaListTodayMinus06Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus06Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus06Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus06Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus05DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus05DaysExtJson.AccessibleDescription = "Downloads NEAs today - 5 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus05DaysExtJson.AccessibleName = "NEAs today - 5 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus05DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus05DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus05DaysExtJson.Location = new Point(491, 520);
		buttonDownloadNeaListTodayMinus05DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus05DaysExtJson.Name = "buttonDownloadNeaListTodayMinus05DaysExtJson";
		buttonDownloadNeaListTodayMinus05DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus05DaysExtJson.TabIndex = 83;
		buttonDownloadNeaListTodayMinus05DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 5 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus05DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus05DaysExtJson.ToolTipValues.Heading = "NEAs today - 5 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus05DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus05DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus05DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus05DaysExtJson.Click += DownloadNeaListTodayMinus05DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus05DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus05DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus05DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus05DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus05DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus05DaysExtDat.AccessibleDescription = "Downloads NEAs today - 5 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus05DaysExtDat.AccessibleName = "NEAs today - 5 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus05DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus05DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus05DaysExtDat.Location = new Point(273, 520);
		buttonDownloadNeaListTodayMinus05DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus05DaysExtDat.Name = "buttonDownloadNeaListTodayMinus05DaysExtDat";
		buttonDownloadNeaListTodayMinus05DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus05DaysExtDat.TabIndex = 82;
		buttonDownloadNeaListTodayMinus05DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 5 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus05DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus05DaysExtDat.ToolTipValues.Heading = "NEAs today - 5 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus05DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus05DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus05DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus05DaysExtDat.Click += DownloadNeaListTodayMinus05DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus05DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus05DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus05DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus05DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus05Days
		// 
		buttonDownloadNeaListTodayMinus05Days.AccessibleDescription = "Downloads NEAs today - 5 days as .TXT file";
		buttonDownloadNeaListTodayMinus05Days.AccessibleName = "NEAs today - 5 days as .TXT file";
		buttonDownloadNeaListTodayMinus05Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus05Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus05Days.Location = new Point(130, 520);
		buttonDownloadNeaListTodayMinus05Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus05Days.Name = "buttonDownloadNeaListTodayMinus05Days";
		buttonDownloadNeaListTodayMinus05Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus05Days.TabIndex = 81;
		buttonDownloadNeaListTodayMinus05Days.ToolTipValues.Description = "Downloads NEAs today - 5 days as .TXT file";
		buttonDownloadNeaListTodayMinus05Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus05Days.ToolTipValues.Heading = "NEAs today - 5 days as .TXT file";
		buttonDownloadNeaListTodayMinus05Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus05Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus05Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus05Days.Click += DownloadNeaListTodayMinus05Days_Click;
		buttonDownloadNeaListTodayMinus05Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus05Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus05Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus05Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus04DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus04DaysExtJson.AccessibleDescription = "Downloads NEAs today - 4 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus04DaysExtJson.AccessibleName = "NEAs today - 4 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus04DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus04DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus04DaysExtJson.Location = new Point(491, 494);
		buttonDownloadNeaListTodayMinus04DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus04DaysExtJson.Name = "buttonDownloadNeaListTodayMinus04DaysExtJson";
		buttonDownloadNeaListTodayMinus04DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus04DaysExtJson.TabIndex = 79;
		buttonDownloadNeaListTodayMinus04DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 4 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus04DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus04DaysExtJson.ToolTipValues.Heading = "NEAs today - 4 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus04DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus04DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus04DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus04DaysExtJson.Click += DownloadNeaListTodayMinus04DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus04DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus04DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus04DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus04DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus04DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus04DaysExtDat.AccessibleDescription = "Downloads NEAs today - 4 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus04DaysExtDat.AccessibleName = "NEAs today - 4 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus04DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus04DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus04DaysExtDat.Location = new Point(273, 494);
		buttonDownloadNeaListTodayMinus04DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus04DaysExtDat.Name = "buttonDownloadNeaListTodayMinus04DaysExtDat";
		buttonDownloadNeaListTodayMinus04DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus04DaysExtDat.TabIndex = 78;
		buttonDownloadNeaListTodayMinus04DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 4 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus04DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus04DaysExtDat.ToolTipValues.Heading = "NEAs today - 4 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus04DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus04DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus04DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus04DaysExtDat.Click += DownloadNeaListTodayMinus04DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus04DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus04DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus04DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus04DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus04Days
		// 
		buttonDownloadNeaListTodayMinus04Days.AccessibleDescription = "Downloads NEAs today - 4 days as .TXT file";
		buttonDownloadNeaListTodayMinus04Days.AccessibleName = "NEAs today - 4 days as .TXT file";
		buttonDownloadNeaListTodayMinus04Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus04Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus04Days.Location = new Point(130, 494);
		buttonDownloadNeaListTodayMinus04Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus04Days.Name = "buttonDownloadNeaListTodayMinus04Days";
		buttonDownloadNeaListTodayMinus04Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus04Days.TabIndex = 77;
		buttonDownloadNeaListTodayMinus04Days.ToolTipValues.Description = "Downloads NEAs today - 4 days as .TXT file";
		buttonDownloadNeaListTodayMinus04Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus04Days.ToolTipValues.Heading = "NEAs today - 4 days as .TXT file";
		buttonDownloadNeaListTodayMinus04Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus04Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus04Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus04Days.Click += DownloadNeaListTodayMinus04Days_Click;
		buttonDownloadNeaListTodayMinus04Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus04Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus04Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus04Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus03DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus03DaysExtJson.AccessibleDescription = "Downloads NEAs today - 3 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus03DaysExtJson.AccessibleName = "NEAs today - 3 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus03DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus03DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus03DaysExtJson.Location = new Point(491, 468);
		buttonDownloadNeaListTodayMinus03DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus03DaysExtJson.Name = "buttonDownloadNeaListTodayMinus03DaysExtJson";
		buttonDownloadNeaListTodayMinus03DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus03DaysExtJson.TabIndex = 75;
		buttonDownloadNeaListTodayMinus03DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 3 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus03DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus03DaysExtJson.ToolTipValues.Heading = "NEAs today - 3 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus03DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus03DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus03DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus03DaysExtJson.Click += DownloadNeaListTodayMinus03DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus03DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus03DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus03DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus03DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus03DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus03DaysExtDat.AccessibleDescription = "Downloads NEAs today  - 3 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus03DaysExtDat.AccessibleName = "NEAs today  - 3 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus03DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus03DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus03DaysExtDat.Location = new Point(273, 468);
		buttonDownloadNeaListTodayMinus03DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus03DaysExtDat.Name = "buttonDownloadNeaListTodayMinus03DaysExtDat";
		buttonDownloadNeaListTodayMinus03DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus03DaysExtDat.TabIndex = 74;
		buttonDownloadNeaListTodayMinus03DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 3 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus03DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus03DaysExtDat.ToolTipValues.Heading = "NEAs today - 3 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus03DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus03DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus03DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus03DaysExtDat.Click += DownloadNeaListTodayMinus03DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus03DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus03DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus03DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus03DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus03Days
		// 
		buttonDownloadNeaListTodayMinus03Days.AccessibleDescription = "Downloads NEAs today - 3 days as .TXT file";
		buttonDownloadNeaListTodayMinus03Days.AccessibleName = "NEAs today - 3 days as .TXT file";
		buttonDownloadNeaListTodayMinus03Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus03Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus03Days.Location = new Point(130, 468);
		buttonDownloadNeaListTodayMinus03Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus03Days.Name = "buttonDownloadNeaListTodayMinus03Days";
		buttonDownloadNeaListTodayMinus03Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus03Days.TabIndex = 73;
		buttonDownloadNeaListTodayMinus03Days.ToolTipValues.Description = "Downloads NEAs today - 3 days as .TXT file";
		buttonDownloadNeaListTodayMinus03Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus03Days.ToolTipValues.Heading = "NEAs today - 3 days as .TXT file";
		buttonDownloadNeaListTodayMinus03Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus03Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus03Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus03Days.Click += DownloadNeaListTodayMinus03Days_Click;
		buttonDownloadNeaListTodayMinus03Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus03Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus03Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus03Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus02DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus02DaysExtJson.AccessibleDescription = "Downloads NEAs today - 2 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus02DaysExtJson.AccessibleName = "NEAs today - 2 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus02DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus02DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus02DaysExtJson.Location = new Point(491, 442);
		buttonDownloadNeaListTodayMinus02DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus02DaysExtJson.Name = "buttonDownloadNeaListTodayMinus02DaysExtJson";
		buttonDownloadNeaListTodayMinus02DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus02DaysExtJson.TabIndex = 71;
		buttonDownloadNeaListTodayMinus02DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 2 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus02DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus02DaysExtJson.ToolTipValues.Heading = "NEAs today - 2 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus02DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus02DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus02DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus02DaysExtJson.Click += DownloadNeaListTodayMinus02DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus02DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus02DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus02DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus02DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus02DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus02DaysExtDat.AccessibleDescription = "Downloads NEAs today - 2 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus02DaysExtDat.AccessibleName = "NEAs today  - 2 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus02DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus02DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus02DaysExtDat.Location = new Point(273, 442);
		buttonDownloadNeaListTodayMinus02DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus02DaysExtDat.Name = "buttonDownloadNeaListTodayMinus02DaysExtDat";
		buttonDownloadNeaListTodayMinus02DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus02DaysExtDat.TabIndex = 70;
		buttonDownloadNeaListTodayMinus02DaysExtDat.ToolTipValues.Description = "Downloads NEAs today  - 2 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus02DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus02DaysExtDat.ToolTipValues.Heading = "NEAs today  - 2 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus02DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus02DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus02DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus02DaysExtDat.Click += DownloadNeaListTodayMinus02DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus02DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus02DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus02DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus02DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus02Days
		// 
		buttonDownloadNeaListTodayMinus02Days.AccessibleDescription = "Downloads NEAs today - 2 days as .TXT file";
		buttonDownloadNeaListTodayMinus02Days.AccessibleName = "NEAs today - 2 days as .TXT file";
		buttonDownloadNeaListTodayMinus02Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus02Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus02Days.Location = new Point(130, 442);
		buttonDownloadNeaListTodayMinus02Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus02Days.Name = "buttonDownloadNeaListTodayMinus02Days";
		buttonDownloadNeaListTodayMinus02Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus02Days.TabIndex = 69;
		buttonDownloadNeaListTodayMinus02Days.ToolTipValues.Description = "Downloads NEAs today - 2 days as .TXT file";
		buttonDownloadNeaListTodayMinus02Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus02Days.ToolTipValues.Heading = "NEAs today - 2 days as .TXT file";
		buttonDownloadNeaListTodayMinus02Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus02Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus02Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus02Days.Click += DownloadNeaListTodayMinus02Days_Click;
		buttonDownloadNeaListTodayMinus02Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus02Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus02Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus02Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus01DaysExtJson
		// 
		buttonDownloadNeaListTodayMinus01DaysExtJson.AccessibleDescription = "Downloads NEAs today - 1 day as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus01DaysExtJson.AccessibleName = "NEAs today - 1 day as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus01DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus01DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus01DaysExtJson.Location = new Point(491, 416);
		buttonDownloadNeaListTodayMinus01DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus01DaysExtJson.Name = "buttonDownloadNeaListTodayMinus01DaysExtJson";
		buttonDownloadNeaListTodayMinus01DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayMinus01DaysExtJson.TabIndex = 67;
		buttonDownloadNeaListTodayMinus01DaysExtJson.ToolTipValues.Description = "Downloads NEAs today - 1 day as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus01DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus01DaysExtJson.ToolTipValues.Heading = "NEAs today - 1 day as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayMinus01DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus01DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus01DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayMinus01DaysExtJson.Click += DownloadNeaListTodayMinus01DaysExtJson_Click;
		buttonDownloadNeaListTodayMinus01DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus01DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus01DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus01DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus01DaysExtDat
		// 
		buttonDownloadNeaListTodayMinus01DaysExtDat.AccessibleDescription = "Downloads NEAs today - 1 day as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus01DaysExtDat.AccessibleName = "NEAs today - 1 day as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus01DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus01DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus01DaysExtDat.Location = new Point(273, 416);
		buttonDownloadNeaListTodayMinus01DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus01DaysExtDat.Name = "buttonDownloadNeaListTodayMinus01DaysExtDat";
		buttonDownloadNeaListTodayMinus01DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayMinus01DaysExtDat.TabIndex = 66;
		buttonDownloadNeaListTodayMinus01DaysExtDat.ToolTipValues.Description = "Downloads NEAs today - 1 day as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus01DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus01DaysExtDat.ToolTipValues.Heading = "NEAs today - 1 day as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayMinus01DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus01DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus01DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayMinus01DaysExtDat.Click += DownloadNeaListTodayMinus01DaysExtDat_Click;
		buttonDownloadNeaListTodayMinus01DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus01DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus01DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus01DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayMinus01Days
		// 
		buttonDownloadNeaListTodayMinus01Days.AccessibleDescription = "Downloads NEAs today -1 day as .TXT file";
		buttonDownloadNeaListTodayMinus01Days.AccessibleName = "NEAs today -1 day as .TXT file";
		buttonDownloadNeaListTodayMinus01Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayMinus01Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayMinus01Days.Location = new Point(130, 416);
		buttonDownloadNeaListTodayMinus01Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayMinus01Days.Name = "buttonDownloadNeaListTodayMinus01Days";
		buttonDownloadNeaListTodayMinus01Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayMinus01Days.TabIndex = 65;
		buttonDownloadNeaListTodayMinus01Days.ToolTipValues.Description = "Downloads NEAs today -1 day as .TXT file";
		buttonDownloadNeaListTodayMinus01Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayMinus01Days.ToolTipValues.Heading = "NEAs today -1 day as .TXT file";
		buttonDownloadNeaListTodayMinus01Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayMinus01Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayMinus01Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayMinus01Days.Click += DownloadNeaListTodayMinus01Days_Click;
		buttonDownloadNeaListTodayMinus01Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayMinus01Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayMinus01Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayMinus01Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayExtJson
		// 
		buttonDownloadNeaListTodayExtJson.AccessibleDescription = "Downloads NEAs today as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayExtJson.AccessibleName = "NEAs today as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayExtJson.Location = new Point(491, 390);
		buttonDownloadNeaListTodayExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayExtJson.Name = "buttonDownloadNeaListTodayExtJson";
		buttonDownloadNeaListTodayExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayExtJson.TabIndex = 63;
		buttonDownloadNeaListTodayExtJson.ToolTipValues.Description = "Downloads NEAs today as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayExtJson.ToolTipValues.Heading = "NEAs today as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayExtJson.Click += DownloadNeaListTodayExtJson_Click;
		buttonDownloadNeaListTodayExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayExtDat
		// 
		buttonDownloadNeaListTodayExtDat.AccessibleDescription = "Downloads NEAs today as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayExtDat.AccessibleName = "NEAs today as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayExtDat.Location = new Point(273, 390);
		buttonDownloadNeaListTodayExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayExtDat.Name = "buttonDownloadNeaListTodayExtDat";
		buttonDownloadNeaListTodayExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayExtDat.TabIndex = 62;
		buttonDownloadNeaListTodayExtDat.ToolTipValues.Description = "Downloads NEAs today as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayExtDat.ToolTipValues.Heading = "NEAs today as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayExtDat.Click += DownloadNeaListTodayExtDat_Click;
		buttonDownloadNeaListTodayExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListToday
		// 
		buttonDownloadNeaListToday.AccessibleDescription = "Downloads NEAs today as .TXT file";
		buttonDownloadNeaListToday.AccessibleName = "NEAs today as .TXT file";
		buttonDownloadNeaListToday.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListToday.Dock = DockStyle.Fill;
		buttonDownloadNeaListToday.Location = new Point(130, 390);
		buttonDownloadNeaListToday.Margin = new Padding(0);
		buttonDownloadNeaListToday.Name = "buttonDownloadNeaListToday";
		buttonDownloadNeaListToday.Size = new Size(143, 26);
		buttonDownloadNeaListToday.TabIndex = 61;
		buttonDownloadNeaListToday.ToolTipValues.Description = "Downloads NEAs today as .TXT file";
		buttonDownloadNeaListToday.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListToday.ToolTipValues.Heading = "NEAs today as .TXT file";
		buttonDownloadNeaListToday.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListToday.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListToday.Values.Text = "Download .TXT";
		buttonDownloadNeaListToday.Click += DownloadNeaListToday_Click;
		buttonDownloadNeaListToday.Enter += Control_Enter;
		buttonDownloadNeaListToday.Leave += Control_Leave;
		buttonDownloadNeaListToday.MouseEnter += Control_Enter;
		buttonDownloadNeaListToday.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus01DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus01DaysExtJson.AccessibleDescription = "Downloads NEAs today + 1 day as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus01DaysExtJson.AccessibleName = "NEAs today + 1 day as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus01DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus01DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus01DaysExtJson.Location = new Point(491, 364);
		buttonDownloadNeaListTodayPlus01DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus01DaysExtJson.Name = "buttonDownloadNeaListTodayPlus01DaysExtJson";
		buttonDownloadNeaListTodayPlus01DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus01DaysExtJson.TabIndex = 59;
		buttonDownloadNeaListTodayPlus01DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 1 day as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus01DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus01DaysExtJson.ToolTipValues.Heading = "NEAs today + 1 day as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus01DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus01DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus01DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus01DaysExtJson.Click += DownloadNeaListTodayPlus01DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus01DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus01DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus01DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus01DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus01DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus01DaysExtDat.AccessibleDescription = "Downloads NEAs today + 1 day as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus01DaysExtDat.AccessibleName = "NEAs today + 1 day as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus01DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus01DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus01DaysExtDat.Location = new Point(273, 364);
		buttonDownloadNeaListTodayPlus01DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus01DaysExtDat.Name = "buttonDownloadNeaListTodayPlus01DaysExtDat";
		buttonDownloadNeaListTodayPlus01DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus01DaysExtDat.TabIndex = 58;
		buttonDownloadNeaListTodayPlus01DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 1 day as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus01DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus01DaysExtDat.ToolTipValues.Heading = "NEAs today 1 day as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus01DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus01DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus01DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus01DaysExtDat.Click += DownloadNeaListTodayPlus01DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus01DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus01DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus01DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus01DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus01Days
		// 
		buttonDownloadNeaListTodayPlus01Days.AccessibleDescription = "Downloads NEAs today + 1 day as .TXT file";
		buttonDownloadNeaListTodayPlus01Days.AccessibleName = "NEAs today + 1 day as .TXT file";
		buttonDownloadNeaListTodayPlus01Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus01Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus01Days.Location = new Point(130, 364);
		buttonDownloadNeaListTodayPlus01Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus01Days.Name = "buttonDownloadNeaListTodayPlus01Days";
		buttonDownloadNeaListTodayPlus01Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus01Days.TabIndex = 57;
		buttonDownloadNeaListTodayPlus01Days.ToolTipValues.Description = "Downloads NEAs today + 1 day as .TXT file";
		buttonDownloadNeaListTodayPlus01Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus01Days.ToolTipValues.Heading = "NEAs today + 1 day as .TXT file";
		buttonDownloadNeaListTodayPlus01Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus01Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus01Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus01Days.Click += DownloadNeaListTodayPlus01Days_Click;
		buttonDownloadNeaListTodayPlus01Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus01Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus01Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus01Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus02DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus02DaysExtJson.AccessibleDescription = "Downloads NEAs today + 2 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus02DaysExtJson.AccessibleName = "NEAs today + 2 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus02DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus02DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus02DaysExtJson.Location = new Point(491, 338);
		buttonDownloadNeaListTodayPlus02DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus02DaysExtJson.Name = "buttonDownloadNeaListTodayPlus02DaysExtJson";
		buttonDownloadNeaListTodayPlus02DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus02DaysExtJson.TabIndex = 55;
		buttonDownloadNeaListTodayPlus02DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 2 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus02DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus02DaysExtJson.ToolTipValues.Heading = "NEAs today + 2 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus02DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus02DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus02DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus02DaysExtJson.Click += DownloadNeaListTodayPlus02DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus02DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus02DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus02DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus02DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus02DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus02DaysExtDat.AccessibleDescription = "Downloads NEAs today + 2 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus02DaysExtDat.AccessibleName = "NEAs today + 2 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus02DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus02DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus02DaysExtDat.Location = new Point(273, 338);
		buttonDownloadNeaListTodayPlus02DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus02DaysExtDat.Name = "buttonDownloadNeaListTodayPlus02DaysExtDat";
		buttonDownloadNeaListTodayPlus02DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus02DaysExtDat.TabIndex = 54;
		buttonDownloadNeaListTodayPlus02DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 2 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus02DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus02DaysExtDat.ToolTipValues.Heading = "NEAs today + 2 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus02DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus02DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus02DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus02DaysExtDat.Click += DownloadNeaListTodayPlus02DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus02DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus02DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus02DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus02DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus02Days
		// 
		buttonDownloadNeaListTodayPlus02Days.AccessibleDescription = "Downloads NEAs today + 2 days as .TXT file";
		buttonDownloadNeaListTodayPlus02Days.AccessibleName = "NEAs today + 2 days as .TXT file";
		buttonDownloadNeaListTodayPlus02Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus02Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus02Days.Location = new Point(130, 338);
		buttonDownloadNeaListTodayPlus02Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus02Days.Name = "buttonDownloadNeaListTodayPlus02Days";
		buttonDownloadNeaListTodayPlus02Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus02Days.TabIndex = 53;
		buttonDownloadNeaListTodayPlus02Days.ToolTipValues.Description = "Downloads NEAs today + 2 days as .TXT file";
		buttonDownloadNeaListTodayPlus02Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus02Days.ToolTipValues.Heading = "NEAs today + 2 days as .TXT file";
		buttonDownloadNeaListTodayPlus02Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus02Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus02Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus02Days.Click += DownloadNeaListTodayPlus02Days_Click;
		buttonDownloadNeaListTodayPlus02Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus02Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus02Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus02Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus03DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus03DaysExtJson.AccessibleDescription = "Downloads NEAs today + 3 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus03DaysExtJson.AccessibleName = "NEAs today + 3 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus03DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus03DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus03DaysExtJson.Location = new Point(491, 312);
		buttonDownloadNeaListTodayPlus03DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus03DaysExtJson.Name = "buttonDownloadNeaListTodayPlus03DaysExtJson";
		buttonDownloadNeaListTodayPlus03DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus03DaysExtJson.TabIndex = 51;
		buttonDownloadNeaListTodayPlus03DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 3 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus03DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus03DaysExtJson.ToolTipValues.Heading = "NEAs today + 3 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus03DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus03DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus03DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus03DaysExtJson.Click += DownloadNeaListTodayPlus03DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus03DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus03DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus03DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus03DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus03DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus03DaysExtDat.AccessibleDescription = "Downloads NEAs today + 3 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus03DaysExtDat.AccessibleName = "NEAs today + 3 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus03DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus03DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus03DaysExtDat.Location = new Point(273, 312);
		buttonDownloadNeaListTodayPlus03DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus03DaysExtDat.Name = "buttonDownloadNeaListTodayPlus03DaysExtDat";
		buttonDownloadNeaListTodayPlus03DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus03DaysExtDat.TabIndex = 50;
		buttonDownloadNeaListTodayPlus03DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 3 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus03DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus03DaysExtDat.ToolTipValues.Heading = "NEAs today + 3 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus03DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus03DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus03DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus03DaysExtDat.Click += DownloadNeaListTodayPlus03DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus03DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus03DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus03DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus03DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus03Days
		// 
		buttonDownloadNeaListTodayPlus03Days.AccessibleDescription = "Downloads NEAs today + 3 days as .TXT file";
		buttonDownloadNeaListTodayPlus03Days.AccessibleName = "NEAs today + 3 days as .TXT file";
		buttonDownloadNeaListTodayPlus03Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus03Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus03Days.Location = new Point(130, 312);
		buttonDownloadNeaListTodayPlus03Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus03Days.Name = "buttonDownloadNeaListTodayPlus03Days";
		buttonDownloadNeaListTodayPlus03Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus03Days.TabIndex = 49;
		buttonDownloadNeaListTodayPlus03Days.ToolTipValues.Description = "Downloads NEAs today + 3 days as .TXT file";
		buttonDownloadNeaListTodayPlus03Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus03Days.ToolTipValues.Heading = "NEAs today + 3 days as .TXT file";
		buttonDownloadNeaListTodayPlus03Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus03Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus03Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus03Days.Click += DownloadNeaListTodayPlus03Days_Click;
		buttonDownloadNeaListTodayPlus03Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus03Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus03Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus03Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus04DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus04DaysExtJson.AccessibleDescription = "Downloads NEAs today + 4 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus04DaysExtJson.AccessibleName = "NEAs today + 4 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus04DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus04DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus04DaysExtJson.Location = new Point(491, 286);
		buttonDownloadNeaListTodayPlus04DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus04DaysExtJson.Name = "buttonDownloadNeaListTodayPlus04DaysExtJson";
		buttonDownloadNeaListTodayPlus04DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus04DaysExtJson.TabIndex = 47;
		buttonDownloadNeaListTodayPlus04DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 4 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus04DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus04DaysExtJson.ToolTipValues.Heading = "NEAs today + 4 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus04DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus04DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus04DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus04DaysExtJson.Click += DownloadNeaListTodayPlus04DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus04DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus04DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus04DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus04DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus04DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus04DaysExtDat.AccessibleDescription = "Downloads NEAs today + 4 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus04DaysExtDat.AccessibleName = "NEAs today + 4 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus04DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus04DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus04DaysExtDat.Location = new Point(273, 286);
		buttonDownloadNeaListTodayPlus04DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus04DaysExtDat.Name = "buttonDownloadNeaListTodayPlus04DaysExtDat";
		buttonDownloadNeaListTodayPlus04DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus04DaysExtDat.TabIndex = 46;
		buttonDownloadNeaListTodayPlus04DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 4 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus04DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus04DaysExtDat.ToolTipValues.Heading = "NEAs today + 4 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus04DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus04DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus04DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus04DaysExtDat.Click += DownloadNeaListTodayPlus04DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus04DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus04DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus04DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus04DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus04Days
		// 
		buttonDownloadNeaListTodayPlus04Days.AccessibleDescription = "Downloads NEAs today + 4 days as .TXT file";
		buttonDownloadNeaListTodayPlus04Days.AccessibleName = "NEAs today + 4 days as .TXT file";
		buttonDownloadNeaListTodayPlus04Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus04Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus04Days.Location = new Point(130, 286);
		buttonDownloadNeaListTodayPlus04Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus04Days.Name = "buttonDownloadNeaListTodayPlus04Days";
		buttonDownloadNeaListTodayPlus04Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus04Days.TabIndex = 45;
		buttonDownloadNeaListTodayPlus04Days.ToolTipValues.Description = "Downloads NEAs today + 4 days as .TXT file";
		buttonDownloadNeaListTodayPlus04Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus04Days.ToolTipValues.Heading = "NEAs today + 4 days as .TXT file";
		buttonDownloadNeaListTodayPlus04Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus04Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus04Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus04Days.Click += DownloadNeaListTodayPlus04Days_Click;
		buttonDownloadNeaListTodayPlus04Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus04Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus04Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus04Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus05DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus05DaysExtJson.AccessibleDescription = "Downloads NEAs today + 5 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus05DaysExtJson.AccessibleName = "NEAs today + 5 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus05DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus05DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus05DaysExtJson.Location = new Point(491, 260);
		buttonDownloadNeaListTodayPlus05DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus05DaysExtJson.Name = "buttonDownloadNeaListTodayPlus05DaysExtJson";
		buttonDownloadNeaListTodayPlus05DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus05DaysExtJson.TabIndex = 43;
		buttonDownloadNeaListTodayPlus05DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 5 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus05DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus05DaysExtJson.ToolTipValues.Heading = "NEAs today + 5 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus05DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus05DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus05DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus05DaysExtJson.Click += DownloadNeaListTodayPlus05DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus05DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus05DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus05DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus05DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus05DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus05DaysExtDat.AccessibleDescription = "Downloads NEAs today + 5 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus05DaysExtDat.AccessibleName = "NEAs today + 5 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus05DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus05DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus05DaysExtDat.Location = new Point(273, 260);
		buttonDownloadNeaListTodayPlus05DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus05DaysExtDat.Name = "buttonDownloadNeaListTodayPlus05DaysExtDat";
		buttonDownloadNeaListTodayPlus05DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus05DaysExtDat.TabIndex = 42;
		buttonDownloadNeaListTodayPlus05DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 5 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus05DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus05DaysExtDat.ToolTipValues.Heading = "NEAs today + 5 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus05DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus05DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus05DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus05DaysExtDat.Click += DownloadNeaListTodayPlus05DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus05DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus05DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus05DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus05DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus05Days
		// 
		buttonDownloadNeaListTodayPlus05Days.AccessibleDescription = "Downloads NEAs today + 5 days as .TXT file";
		buttonDownloadNeaListTodayPlus05Days.AccessibleName = "NEAs today + 5 days as .TXT file";
		buttonDownloadNeaListTodayPlus05Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus05Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus05Days.Location = new Point(130, 260);
		buttonDownloadNeaListTodayPlus05Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus05Days.Name = "buttonDownloadNeaListTodayPlus05Days";
		buttonDownloadNeaListTodayPlus05Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus05Days.TabIndex = 41;
		buttonDownloadNeaListTodayPlus05Days.ToolTipValues.Description = "Downloads NEAs today + 5 days as .TXT file";
		buttonDownloadNeaListTodayPlus05Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus05Days.ToolTipValues.Heading = "NEAs today + 5 days as .TXT file";
		buttonDownloadNeaListTodayPlus05Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus05Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus05Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus05Days.Click += DownloadNeaListTodayPlus05Days_Click;
		buttonDownloadNeaListTodayPlus05Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus05Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus05Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus05Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus06DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus06DaysExtJson.AccessibleDescription = "Downloads NEAs today + 6 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus06DaysExtJson.AccessibleName = "NEAs today + 6 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus06DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus06DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus06DaysExtJson.Location = new Point(491, 234);
		buttonDownloadNeaListTodayPlus06DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus06DaysExtJson.Name = "buttonDownloadNeaListTodayPlus06DaysExtJson";
		buttonDownloadNeaListTodayPlus06DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus06DaysExtJson.TabIndex = 39;
		buttonDownloadNeaListTodayPlus06DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 6 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus06DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus06DaysExtJson.ToolTipValues.Heading = "NEAs today + 6 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus06DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus06DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus06DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus06DaysExtJson.Click += DownloadNeaListTodayPlus06DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus06DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus06DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus06DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus06DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus06DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus06DaysExtDat.AccessibleDescription = "Downloads NEAs today + 6 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus06DaysExtDat.AccessibleName = "NEAs today + 6 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus06DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus06DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus06DaysExtDat.Location = new Point(273, 234);
		buttonDownloadNeaListTodayPlus06DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus06DaysExtDat.Name = "buttonDownloadNeaListTodayPlus06DaysExtDat";
		buttonDownloadNeaListTodayPlus06DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus06DaysExtDat.TabIndex = 38;
		buttonDownloadNeaListTodayPlus06DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 6 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus06DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus06DaysExtDat.ToolTipValues.Heading = "NEAs today + 6 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus06DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus06DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus06DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus06DaysExtDat.Click += DownloadNeaListTodayPlus06DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus06DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus06DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus06DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus06DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus06Days
		// 
		buttonDownloadNeaListTodayPlus06Days.AccessibleDescription = "Downloads NEAs today + 6 days as .TXT file";
		buttonDownloadNeaListTodayPlus06Days.AccessibleName = "NEAs today + 6 days as .TXT file";
		buttonDownloadNeaListTodayPlus06Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus06Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus06Days.Location = new Point(130, 234);
		buttonDownloadNeaListTodayPlus06Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus06Days.Name = "buttonDownloadNeaListTodayPlus06Days";
		buttonDownloadNeaListTodayPlus06Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus06Days.TabIndex = 37;
		buttonDownloadNeaListTodayPlus06Days.ToolTipValues.Description = "Downloads NEAs today + 6 days as .TXT file";
		buttonDownloadNeaListTodayPlus06Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus06Days.ToolTipValues.Heading = "NEAs today + 6 days as .TXT file";
		buttonDownloadNeaListTodayPlus06Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus06Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus06Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus06Days.Click += DownloadNeaListTodayPlus06Days_Click;
		buttonDownloadNeaListTodayPlus06Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus06Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus06Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus06Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus07DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus07DaysExtJson.AccessibleDescription = "Downloads NEAs today + 7 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus07DaysExtJson.AccessibleName = "NEAs today + 7 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus07DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus07DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus07DaysExtJson.Location = new Point(491, 208);
		buttonDownloadNeaListTodayPlus07DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus07DaysExtJson.Name = "buttonDownloadNeaListTodayPlus07DaysExtJson";
		buttonDownloadNeaListTodayPlus07DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus07DaysExtJson.TabIndex = 35;
		buttonDownloadNeaListTodayPlus07DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 7 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus07DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus07DaysExtJson.ToolTipValues.Heading = "NEAs today + 7 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus07DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus07DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus07DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus07DaysExtJson.Click += DownloadNeaListTodayPlus07DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus07DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus07DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus07DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus07DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus07DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus07DaysExtDat.AccessibleDescription = "Downloads NEAs today + 7 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus07DaysExtDat.AccessibleName = "NEAs today + 7 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus07DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus07DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus07DaysExtDat.Location = new Point(273, 208);
		buttonDownloadNeaListTodayPlus07DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus07DaysExtDat.Name = "buttonDownloadNeaListTodayPlus07DaysExtDat";
		buttonDownloadNeaListTodayPlus07DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus07DaysExtDat.TabIndex = 34;
		buttonDownloadNeaListTodayPlus07DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 7 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus07DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus07DaysExtDat.ToolTipValues.Heading = "NEAs today + 7 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus07DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus07DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus07DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus07DaysExtDat.Click += DownloadNeaListTodayPlus07DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus07DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus07DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus07DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus07DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus07Days
		// 
		buttonDownloadNeaListTodayPlus07Days.AccessibleDescription = "Downloads NEAs today + 7 days as .TXT file";
		buttonDownloadNeaListTodayPlus07Days.AccessibleName = "NEAs today + 7 days as .TXT file";
		buttonDownloadNeaListTodayPlus07Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus07Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus07Days.Location = new Point(130, 208);
		buttonDownloadNeaListTodayPlus07Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus07Days.Name = "buttonDownloadNeaListTodayPlus07Days";
		buttonDownloadNeaListTodayPlus07Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus07Days.TabIndex = 33;
		buttonDownloadNeaListTodayPlus07Days.ToolTipValues.Description = "Downloads NEAs today + 7 days as .TXT file";
		buttonDownloadNeaListTodayPlus07Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus07Days.ToolTipValues.Heading = "NEAs today + 7 days as .TXT file";
		buttonDownloadNeaListTodayPlus07Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus07Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus07Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus07Days.Click += DownloadNeaListTodayPlus07Days_Click;
		buttonDownloadNeaListTodayPlus07Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus07Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus07Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus07Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus08DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus08DaysExtJson.AccessibleDescription = "Downloads NEAs today + 8 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus08DaysExtJson.AccessibleName = "NEAs today + 8 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus08DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus08DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus08DaysExtJson.Location = new Point(491, 182);
		buttonDownloadNeaListTodayPlus08DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus08DaysExtJson.Name = "buttonDownloadNeaListTodayPlus08DaysExtJson";
		buttonDownloadNeaListTodayPlus08DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus08DaysExtJson.TabIndex = 31;
		buttonDownloadNeaListTodayPlus08DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 8 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus08DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus08DaysExtJson.ToolTipValues.Heading = "NEAs today + 8 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus08DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus08DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus08DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus08DaysExtJson.Click += DownloadNeaListTodayPlus08DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus08DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus08DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus08DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus08DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus08DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus08DaysExtDat.AccessibleDescription = "Downloads NEAs today + 8 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus08DaysExtDat.AccessibleName = "NEAs today + 8 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus08DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus08DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus08DaysExtDat.Location = new Point(273, 182);
		buttonDownloadNeaListTodayPlus08DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus08DaysExtDat.Name = "buttonDownloadNeaListTodayPlus08DaysExtDat";
		buttonDownloadNeaListTodayPlus08DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus08DaysExtDat.TabIndex = 30;
		buttonDownloadNeaListTodayPlus08DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 8 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus08DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus08DaysExtDat.ToolTipValues.Heading = "NEAs today + 8 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus08DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus08DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus08DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus08DaysExtDat.Click += DownloadNeaListTodayPlus08DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus08DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus08DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus08DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus08DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus08Days
		// 
		buttonDownloadNeaListTodayPlus08Days.AccessibleDescription = "Downloads NEAs today + 8 days as .TXT file";
		buttonDownloadNeaListTodayPlus08Days.AccessibleName = "NEAs today + 8 days as .TXT file";
		buttonDownloadNeaListTodayPlus08Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus08Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus08Days.Location = new Point(130, 182);
		buttonDownloadNeaListTodayPlus08Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus08Days.Name = "buttonDownloadNeaListTodayPlus08Days";
		buttonDownloadNeaListTodayPlus08Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus08Days.TabIndex = 29;
		buttonDownloadNeaListTodayPlus08Days.ToolTipValues.Description = "Downloads NEAs today + 8 days as .TXT file";
		buttonDownloadNeaListTodayPlus08Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus08Days.ToolTipValues.Heading = "NEAs today + 8 days as .TXT file";
		buttonDownloadNeaListTodayPlus08Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus08Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus08Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus08Days.Click += DownloadNeaListTodayPlus08Days_Click;
		buttonDownloadNeaListTodayPlus08Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus08Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus08Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus08Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus09DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus09DaysExtJson.AccessibleDescription = "Downloads NEAs today + 9 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus09DaysExtJson.AccessibleName = "NEAs today + 9 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus09DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus09DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus09DaysExtJson.Location = new Point(491, 156);
		buttonDownloadNeaListTodayPlus09DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus09DaysExtJson.Name = "buttonDownloadNeaListTodayPlus09DaysExtJson";
		buttonDownloadNeaListTodayPlus09DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus09DaysExtJson.TabIndex = 27;
		buttonDownloadNeaListTodayPlus09DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 9 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus09DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus09DaysExtJson.ToolTipValues.Heading = "NEAs today + 9 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus09DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus09DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus09DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus09DaysExtJson.Click += DownloadNeaListTodayPlus09DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus09DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus09DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus09DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus09DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus09DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus09DaysExtDat.AccessibleDescription = "Downloads NEAs today + 9 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus09DaysExtDat.AccessibleName = "NEAs today + 9 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus09DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus09DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus09DaysExtDat.Location = new Point(273, 156);
		buttonDownloadNeaListTodayPlus09DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus09DaysExtDat.Name = "buttonDownloadNeaListTodayPlus09DaysExtDat";
		buttonDownloadNeaListTodayPlus09DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus09DaysExtDat.TabIndex = 26;
		buttonDownloadNeaListTodayPlus09DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 9 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus09DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus09DaysExtDat.ToolTipValues.Heading = "NEAs today + 9 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus09DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus09DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus09DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus09DaysExtDat.Click += DownloadNeaListTodayPlus09DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus09DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus09DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus09DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus09DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus09Days
		// 
		buttonDownloadNeaListTodayPlus09Days.AccessibleDescription = "Downloads NEAs today + 9 days as .TXT file";
		buttonDownloadNeaListTodayPlus09Days.AccessibleName = "NEAs today + 9 days as .TXT file";
		buttonDownloadNeaListTodayPlus09Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus09Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus09Days.Location = new Point(130, 156);
		buttonDownloadNeaListTodayPlus09Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus09Days.Name = "buttonDownloadNeaListTodayPlus09Days";
		buttonDownloadNeaListTodayPlus09Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus09Days.TabIndex = 25;
		buttonDownloadNeaListTodayPlus09Days.ToolTipValues.Description = "Downloads NEAs today + 9 days as .TXT file";
		buttonDownloadNeaListTodayPlus09Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus09Days.ToolTipValues.Heading = "NEAs today + 9 days as .TXT file";
		buttonDownloadNeaListTodayPlus09Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus09Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus09Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus09Days.Click += DownloadNeaListTodayPlus09Days_Click;
		buttonDownloadNeaListTodayPlus09Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus09Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus09Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus09Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus10DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus10DaysExtJson.AccessibleDescription = "Downloads NEAs today + 10 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus10DaysExtJson.AccessibleName = "NEAs today + 10 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus10DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus10DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus10DaysExtJson.Location = new Point(491, 130);
		buttonDownloadNeaListTodayPlus10DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus10DaysExtJson.Name = "buttonDownloadNeaListTodayPlus10DaysExtJson";
		buttonDownloadNeaListTodayPlus10DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus10DaysExtJson.TabIndex = 23;
		buttonDownloadNeaListTodayPlus10DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 10 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus10DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus10DaysExtJson.ToolTipValues.Heading = "NEAs today + 10 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus10DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus10DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus10DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus10DaysExtJson.Click += DownloadNeaListTodayPlus10DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus10DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus10DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus10DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus10DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus10DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus10DaysExtDat.AccessibleDescription = "Downloads NEAs today + 10 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus10DaysExtDat.AccessibleName = "NEAs today + 10 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus10DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus10DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus10DaysExtDat.Location = new Point(273, 130);
		buttonDownloadNeaListTodayPlus10DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus10DaysExtDat.Name = "buttonDownloadNeaListTodayPlus10DaysExtDat";
		buttonDownloadNeaListTodayPlus10DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus10DaysExtDat.TabIndex = 22;
		buttonDownloadNeaListTodayPlus10DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 10 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus10DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus10DaysExtDat.ToolTipValues.Heading = "NEAs today + 10 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus10DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus10DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus10DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus10DaysExtDat.Click += DownloadNeaListTodayPlus10DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus10DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus10DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus10DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus10DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus10Days
		// 
		buttonDownloadNeaListTodayPlus10Days.AccessibleDescription = "Downloads NEAs today + 10 days as .TXT file";
		buttonDownloadNeaListTodayPlus10Days.AccessibleName = "NEAs today + 10 days as .TXT file";
		buttonDownloadNeaListTodayPlus10Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus10Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus10Days.Location = new Point(130, 130);
		buttonDownloadNeaListTodayPlus10Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus10Days.Name = "buttonDownloadNeaListTodayPlus10Days";
		buttonDownloadNeaListTodayPlus10Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus10Days.TabIndex = 21;
		buttonDownloadNeaListTodayPlus10Days.ToolTipValues.Description = "Downloads NEAs today + 10 days as .TXT file";
		buttonDownloadNeaListTodayPlus10Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus10Days.ToolTipValues.Heading = "NEAs today + 10 days as .TXT file";
		buttonDownloadNeaListTodayPlus10Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus10Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus10Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus10Days.Click += DownloadNeaListTodayPlus10Days_Click;
		buttonDownloadNeaListTodayPlus10Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus10Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus10Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus10Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus11DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus11DaysExtJson.AccessibleDescription = "Downloads NEAs today + 11 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus11DaysExtJson.AccessibleName = "NEAs today + 11 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus11DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus11DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus11DaysExtJson.Location = new Point(491, 104);
		buttonDownloadNeaListTodayPlus11DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus11DaysExtJson.Name = "buttonDownloadNeaListTodayPlus11DaysExtJson";
		buttonDownloadNeaListTodayPlus11DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus11DaysExtJson.TabIndex = 19;
		buttonDownloadNeaListTodayPlus11DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 11 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus11DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus11DaysExtJson.ToolTipValues.Heading = "NEAs today + 11 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus11DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus11DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus11DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus11DaysExtJson.Click += DownloadNeaListTodayPlus11DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus11DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus11DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus11DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus11DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus11DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus11DaysExtDat.AccessibleDescription = "Downloads NEAs today + 11 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus11DaysExtDat.AccessibleName = "NEAs today + 11 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus11DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus11DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus11DaysExtDat.Location = new Point(273, 104);
		buttonDownloadNeaListTodayPlus11DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus11DaysExtDat.Name = "buttonDownloadNeaListTodayPlus11DaysExtDat";
		buttonDownloadNeaListTodayPlus11DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus11DaysExtDat.TabIndex = 18;
		buttonDownloadNeaListTodayPlus11DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 11 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus11DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus11DaysExtDat.ToolTipValues.Heading = "NEAs today + 11 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus11DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus11DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus11DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus11DaysExtDat.Click += DownloadNeaListTodayPlus11DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus11DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus11DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus11DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus11DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus11Days
		// 
		buttonDownloadNeaListTodayPlus11Days.AccessibleDescription = "Downloads NEAs today + 11 days as .TXT file";
		buttonDownloadNeaListTodayPlus11Days.AccessibleName = "NEAs today + 11 days as .TXT file";
		buttonDownloadNeaListTodayPlus11Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus11Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus11Days.Location = new Point(130, 104);
		buttonDownloadNeaListTodayPlus11Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus11Days.Name = "buttonDownloadNeaListTodayPlus11Days";
		buttonDownloadNeaListTodayPlus11Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus11Days.TabIndex = 17;
		buttonDownloadNeaListTodayPlus11Days.ToolTipValues.Description = "Downloads NEAs today + 11 days as .TXT file";
		buttonDownloadNeaListTodayPlus11Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus11Days.ToolTipValues.Heading = "NEAs today + 11 days as .TXT file";
		buttonDownloadNeaListTodayPlus11Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus11Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus11Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus11Days.Click += DownloadNeaListTodayPlus11Days_Click;
		buttonDownloadNeaListTodayPlus11Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus11Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus11Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus11Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus12DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus12DaysExtJson.AccessibleDescription = "Downloads NEAs today + 12 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus12DaysExtJson.AccessibleName = "NEAs today + 12 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus12DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus12DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus12DaysExtJson.Location = new Point(491, 78);
		buttonDownloadNeaListTodayPlus12DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus12DaysExtJson.Name = "buttonDownloadNeaListTodayPlus12DaysExtJson";
		buttonDownloadNeaListTodayPlus12DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus12DaysExtJson.TabIndex = 15;
		buttonDownloadNeaListTodayPlus12DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 12 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus12DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus12DaysExtJson.ToolTipValues.Heading = "NEAs today + 12 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus12DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus12DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus12DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus12DaysExtJson.Click += DownloadNeaListTodayPlus12DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus12DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus12DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus12DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus12DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus12DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus12DaysExtDat.AccessibleDescription = "Downloads NEAs today + 12 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus12DaysExtDat.AccessibleName = "NEAs today + 12 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus12DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus12DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus12DaysExtDat.Location = new Point(273, 78);
		buttonDownloadNeaListTodayPlus12DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus12DaysExtDat.Name = "buttonDownloadNeaListTodayPlus12DaysExtDat";
		buttonDownloadNeaListTodayPlus12DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus12DaysExtDat.TabIndex = 14;
		buttonDownloadNeaListTodayPlus12DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 12 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus12DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus12DaysExtDat.ToolTipValues.Heading = "NEAs today + 12 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus12DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus12DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus12DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus12DaysExtDat.Click += DownloadNeaListTodayPlus12DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus12DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus12DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus12DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus12DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus12Days
		// 
		buttonDownloadNeaListTodayPlus12Days.AccessibleDescription = "Downloads NEAs today + 12 days as .TXT file";
		buttonDownloadNeaListTodayPlus12Days.AccessibleName = "NEAs today + 12 days as .TXT file";
		buttonDownloadNeaListTodayPlus12Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus12Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus12Days.Location = new Point(130, 78);
		buttonDownloadNeaListTodayPlus12Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus12Days.Name = "buttonDownloadNeaListTodayPlus12Days";
		buttonDownloadNeaListTodayPlus12Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus12Days.TabIndex = 13;
		buttonDownloadNeaListTodayPlus12Days.ToolTipValues.Description = "Downloads NEAs today + 12 days as .TXT file";
		buttonDownloadNeaListTodayPlus12Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus12Days.ToolTipValues.Heading = "NEAs today + 12 days as .TXT file";
		buttonDownloadNeaListTodayPlus12Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus12Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus12Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus12Days.Click += DownloadNeaListTodayPlus12Days_Click;
		buttonDownloadNeaListTodayPlus12Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus12Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus12Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus12Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus13DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus13DaysExtJson.AccessibleDescription = "Downloads NEAs today + 13 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus13DaysExtJson.AccessibleName = "NEAs today + 13 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus13DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus13DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus13DaysExtJson.Location = new Point(491, 52);
		buttonDownloadNeaListTodayPlus13DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus13DaysExtJson.Name = "buttonDownloadNeaListTodayPlus13DaysExtJson";
		buttonDownloadNeaListTodayPlus13DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus13DaysExtJson.TabIndex = 11;
		buttonDownloadNeaListTodayPlus13DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 13 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus13DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus13DaysExtJson.ToolTipValues.Heading = "NEAs today + 13 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus13DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus13DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus13DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus13DaysExtJson.Click += DownloadNeaListTodayPlus13DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus13DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus13DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus13DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus13DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus13DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus13DaysExtDat.AccessibleDescription = "Downloads NEAs today + 13 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus13DaysExtDat.AccessibleName = "NEAs today + 13 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus13DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus13DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus13DaysExtDat.Location = new Point(273, 52);
		buttonDownloadNeaListTodayPlus13DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus13DaysExtDat.Name = "buttonDownloadNeaListTodayPlus13DaysExtDat";
		buttonDownloadNeaListTodayPlus13DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus13DaysExtDat.TabIndex = 10;
		buttonDownloadNeaListTodayPlus13DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 13 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus13DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus13DaysExtDat.ToolTipValues.Heading = "NEAs today + 13 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus13DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus13DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus13DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus13DaysExtDat.Click += DownloadNeaListTodayPlus13DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus13DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus13DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus13DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus13DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus13Days
		// 
		buttonDownloadNeaListTodayPlus13Days.AccessibleDescription = "Downloads NEAs today + 13 days as .TXT file";
		buttonDownloadNeaListTodayPlus13Days.AccessibleName = "NEAs today + 13 days as .TXT file";
		buttonDownloadNeaListTodayPlus13Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus13Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus13Days.Location = new Point(130, 52);
		buttonDownloadNeaListTodayPlus13Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus13Days.Name = "buttonDownloadNeaListTodayPlus13Days";
		buttonDownloadNeaListTodayPlus13Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus13Days.TabIndex = 9;
		buttonDownloadNeaListTodayPlus13Days.ToolTipValues.Description = "Downloads NEAs today + 13 days as .TXT file";
		buttonDownloadNeaListTodayPlus13Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus13Days.ToolTipValues.Heading = "NEAs today + 13 days as .TXT file";
		buttonDownloadNeaListTodayPlus13Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus13Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus13Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus13Days.Click += DownloadNeaListTodayPlus13Days_Click;
		buttonDownloadNeaListTodayPlus13Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus13Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus13Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus13Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus14DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus14DaysExtJson.AccessibleDescription = "Downloads NEAs today + 14 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus14DaysExtJson.AccessibleName = "NEAs today + 14 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus14DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus14DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus14DaysExtJson.Location = new Point(491, 26);
		buttonDownloadNeaListTodayPlus14DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus14DaysExtJson.Name = "buttonDownloadNeaListTodayPlus14DaysExtJson";
		buttonDownloadNeaListTodayPlus14DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus14DaysExtJson.TabIndex = 7;
		buttonDownloadNeaListTodayPlus14DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 14 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus14DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus14DaysExtJson.ToolTipValues.Heading = "NEAs today + 14 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus14DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus14DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus14DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus14DaysExtJson.Click += DownloadNeaListTodayPlus14DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus14DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus14DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus14DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus14DaysExtJson.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus14DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus14DaysExtDat.AccessibleDescription = "Downloads NEAs today + 14 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus14DaysExtDat.AccessibleName = "NEAs today + 14 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus14DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus14DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus14DaysExtDat.Location = new Point(273, 26);
		buttonDownloadNeaListTodayPlus14DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus14DaysExtDat.Name = "buttonDownloadNeaListTodayPlus14DaysExtDat";
		buttonDownloadNeaListTodayPlus14DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus14DaysExtDat.TabIndex = 6;
		buttonDownloadNeaListTodayPlus14DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 14 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus14DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus14DaysExtDat.ToolTipValues.Heading = "NEAs today + 14 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus14DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus14DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus14DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus14DaysExtDat.Click += DownloadNeaListTodayPlus14DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus14DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus14DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus14DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus14DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus14Days
		// 
		buttonDownloadNeaListTodayPlus14Days.AccessibleDescription = "Downloads NEAs today + 14 days as .TXT file";
		buttonDownloadNeaListTodayPlus14Days.AccessibleName = "NEAs today + 14 days as .TXT file";
		buttonDownloadNeaListTodayPlus14Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus14Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus14Days.Location = new Point(130, 26);
		buttonDownloadNeaListTodayPlus14Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus14Days.Name = "buttonDownloadNeaListTodayPlus14Days";
		buttonDownloadNeaListTodayPlus14Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus14Days.TabIndex = 5;
		buttonDownloadNeaListTodayPlus14Days.ToolTipValues.Description = "Downloads NEAs today + 14 days as .TXT file";
		buttonDownloadNeaListTodayPlus14Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus14Days.ToolTipValues.Heading = "NEAs today + 14 days as .TXT file";
		buttonDownloadNeaListTodayPlus14Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus14Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus14Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus14Days.Click += DownloadNeaListTodayPlus14Days_Click;
		buttonDownloadNeaListTodayPlus14Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus14Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus14Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus14Days.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus15DaysExtJson
		// 
		buttonDownloadNeaListTodayPlus15DaysExtJson.AccessibleDescription = "Downloads NEAs today + 15 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus15DaysExtJson.AccessibleName = "NEAs today + 15 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus15DaysExtJson.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus15DaysExtJson.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus15DaysExtJson.Location = new Point(491, 0);
		buttonDownloadNeaListTodayPlus15DaysExtJson.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus15DaysExtJson.Name = "buttonDownloadNeaListTodayPlus15DaysExtJson";
		buttonDownloadNeaListTodayPlus15DaysExtJson.Size = new Size(240, 26);
		buttonDownloadNeaListTodayPlus15DaysExtJson.TabIndex = 3;
		buttonDownloadNeaListTodayPlus15DaysExtJson.ToolTipValues.Description = "Downloads NEAs today + 15 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus15DaysExtJson.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus15DaysExtJson.ToolTipValues.Heading = "NEAs today + 15 days as .EXTENDED.JSON.GZ file";
		buttonDownloadNeaListTodayPlus15DaysExtJson.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus15DaysExtJson.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus15DaysExtJson.Values.Text = "Download .EXTENDED.JSON.GZ";
		buttonDownloadNeaListTodayPlus15DaysExtJson.Click += DownloadNeaListTodayPlus15DaysExtJson_Click;
		buttonDownloadNeaListTodayPlus15DaysExtJson.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus15DaysExtJson.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus15DaysExtJson.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus15DaysExtJson.MouseLeave += Control_Leave;
		// 
		// labelNeaListTodayPlus15Days
		// 
		labelNeaListTodayPlus15Days.AccessibleDescription = "Downloads NEAs today + 15 days";
		labelNeaListTodayPlus15Days.AccessibleName = "NEAs today + 15 days";
		labelNeaListTodayPlus15Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus15Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus15Days.Location = new Point(0, 0);
		labelNeaListTodayPlus15Days.Margin = new Padding(0);
		labelNeaListTodayPlus15Days.Name = "labelNeaListTodayPlus15Days";
		labelNeaListTodayPlus15Days.Size = new Size(130, 26);
		labelNeaListTodayPlus15Days.TabIndex = 0;
		labelNeaListTodayPlus15Days.ToolTipValues.Description = "Downloads NEAs today + 15 days";
		labelNeaListTodayPlus15Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus15Days.ToolTipValues.Heading = "NEAs today + 15 days";
		labelNeaListTodayPlus15Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus15Days.Values.Text = "NEAs today + 15 days";
		labelNeaListTodayPlus15Days.Enter += Control_Enter;
		labelNeaListTodayPlus15Days.Leave += Control_Leave;
		labelNeaListTodayPlus15Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus15Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus14Days
		// 
		labelNeaListTodayPlus14Days.AccessibleDescription = "Downloads NEAs today + 14 days";
		labelNeaListTodayPlus14Days.AccessibleName = "NEAs today + 14 days";
		labelNeaListTodayPlus14Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus14Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus14Days.Location = new Point(0, 26);
		labelNeaListTodayPlus14Days.Margin = new Padding(0);
		labelNeaListTodayPlus14Days.Name = "labelNeaListTodayPlus14Days";
		labelNeaListTodayPlus14Days.Size = new Size(130, 26);
		labelNeaListTodayPlus14Days.TabIndex = 4;
		labelNeaListTodayPlus14Days.ToolTipValues.Description = "Downloads NEAs today + 14 days";
		labelNeaListTodayPlus14Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus14Days.ToolTipValues.Heading = "NEAs today + 14 days";
		labelNeaListTodayPlus14Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus14Days.Values.Text = "NEAs today + 14 days";
		labelNeaListTodayPlus14Days.Enter += Control_Enter;
		labelNeaListTodayPlus14Days.Leave += Control_Leave;
		labelNeaListTodayPlus14Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus14Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus13Days
		// 
		labelNeaListTodayPlus13Days.AccessibleDescription = "Downloads NEAs today + 13 days";
		labelNeaListTodayPlus13Days.AccessibleName = "NEAs today + 13 days";
		labelNeaListTodayPlus13Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus13Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus13Days.Location = new Point(0, 52);
		labelNeaListTodayPlus13Days.Margin = new Padding(0);
		labelNeaListTodayPlus13Days.Name = "labelNeaListTodayPlus13Days";
		labelNeaListTodayPlus13Days.Size = new Size(130, 26);
		labelNeaListTodayPlus13Days.TabIndex = 8;
		labelNeaListTodayPlus13Days.ToolTipValues.Description = "Downloads NEAs today + 13 days";
		labelNeaListTodayPlus13Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus13Days.ToolTipValues.Heading = "NEAs today + 13 days";
		labelNeaListTodayPlus13Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus13Days.Values.Text = "NEAs today + 13 days";
		labelNeaListTodayPlus13Days.Enter += Control_Enter;
		labelNeaListTodayPlus13Days.Leave += Control_Leave;
		labelNeaListTodayPlus13Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus13Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus12Days
		// 
		labelNeaListTodayPlus12Days.AccessibleDescription = "Downloads NEAs today + 12 days";
		labelNeaListTodayPlus12Days.AccessibleName = "NEAs today + 12 days";
		labelNeaListTodayPlus12Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus12Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus12Days.Location = new Point(0, 78);
		labelNeaListTodayPlus12Days.Margin = new Padding(0);
		labelNeaListTodayPlus12Days.Name = "labelNeaListTodayPlus12Days";
		labelNeaListTodayPlus12Days.Size = new Size(130, 26);
		labelNeaListTodayPlus12Days.TabIndex = 12;
		labelNeaListTodayPlus12Days.ToolTipValues.Description = "Downloads NEAs today + 12 days";
		labelNeaListTodayPlus12Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus12Days.ToolTipValues.Heading = "NEAs today + 12 days";
		labelNeaListTodayPlus12Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus12Days.Values.Text = "NEAs today + 12 days";
		labelNeaListTodayPlus12Days.Enter += Control_Enter;
		labelNeaListTodayPlus12Days.Leave += Control_Leave;
		labelNeaListTodayPlus12Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus12Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus11Days
		// 
		labelNeaListTodayPlus11Days.AccessibleDescription = "Downloads NEAs today + 11 days";
		labelNeaListTodayPlus11Days.AccessibleName = "NEAs today + 11 days";
		labelNeaListTodayPlus11Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus11Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus11Days.Location = new Point(0, 104);
		labelNeaListTodayPlus11Days.Margin = new Padding(0);
		labelNeaListTodayPlus11Days.Name = "labelNeaListTodayPlus11Days";
		labelNeaListTodayPlus11Days.Size = new Size(130, 26);
		labelNeaListTodayPlus11Days.TabIndex = 16;
		labelNeaListTodayPlus11Days.ToolTipValues.Description = "Downloads NEAs today + 11 days";
		labelNeaListTodayPlus11Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus11Days.ToolTipValues.Heading = "NEAs today + 11 days";
		labelNeaListTodayPlus11Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus11Days.Values.Text = "NEAs today + 11 days";
		labelNeaListTodayPlus11Days.Enter += Control_Enter;
		labelNeaListTodayPlus11Days.Leave += Control_Leave;
		labelNeaListTodayPlus11Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus11Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus10Days
		// 
		labelNeaListTodayPlus10Days.AccessibleDescription = "Downloads NEAs today + 10 days";
		labelNeaListTodayPlus10Days.AccessibleName = "NEAs today + 10 days";
		labelNeaListTodayPlus10Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus10Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus10Days.Location = new Point(0, 130);
		labelNeaListTodayPlus10Days.Margin = new Padding(0);
		labelNeaListTodayPlus10Days.Name = "labelNeaListTodayPlus10Days";
		labelNeaListTodayPlus10Days.Size = new Size(130, 26);
		labelNeaListTodayPlus10Days.TabIndex = 20;
		labelNeaListTodayPlus10Days.ToolTipValues.Description = "Downloads NEAs today + 10 days";
		labelNeaListTodayPlus10Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus10Days.ToolTipValues.Heading = "NEAs today + 10 days";
		labelNeaListTodayPlus10Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus10Days.Values.Text = "NEAs today + 10 days";
		labelNeaListTodayPlus10Days.Enter += Control_Enter;
		labelNeaListTodayPlus10Days.Leave += Control_Leave;
		labelNeaListTodayPlus10Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus10Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus09Days
		// 
		labelNeaListTodayPlus09Days.AccessibleDescription = "Downloads NEAs today + 9 days";
		labelNeaListTodayPlus09Days.AccessibleName = "NEAs today + 9 days";
		labelNeaListTodayPlus09Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus09Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus09Days.Location = new Point(0, 156);
		labelNeaListTodayPlus09Days.Margin = new Padding(0);
		labelNeaListTodayPlus09Days.Name = "labelNeaListTodayPlus09Days";
		labelNeaListTodayPlus09Days.Size = new Size(130, 26);
		labelNeaListTodayPlus09Days.TabIndex = 24;
		labelNeaListTodayPlus09Days.ToolTipValues.Description = "Downloads NEAs today + 9 days";
		labelNeaListTodayPlus09Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus09Days.ToolTipValues.Heading = "NEAs today + 9 days";
		labelNeaListTodayPlus09Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus09Days.Values.Text = "NEAs today + 9 days";
		labelNeaListTodayPlus09Days.Enter += Control_Enter;
		labelNeaListTodayPlus09Days.Leave += Control_Leave;
		labelNeaListTodayPlus09Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus09Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus08Days
		// 
		labelNeaListTodayPlus08Days.AccessibleDescription = "Downloads NEAs today + 8 days";
		labelNeaListTodayPlus08Days.AccessibleName = "NEAs today + 8 days";
		labelNeaListTodayPlus08Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus08Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus08Days.Location = new Point(0, 182);
		labelNeaListTodayPlus08Days.Margin = new Padding(0);
		labelNeaListTodayPlus08Days.Name = "labelNeaListTodayPlus08Days";
		labelNeaListTodayPlus08Days.Size = new Size(130, 26);
		labelNeaListTodayPlus08Days.TabIndex = 28;
		labelNeaListTodayPlus08Days.ToolTipValues.Description = "Downloads NEAs today + 8 days";
		labelNeaListTodayPlus08Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus08Days.ToolTipValues.Heading = "NEAs today + 8 days";
		labelNeaListTodayPlus08Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus08Days.Values.Text = "NEAs today + 8 days";
		labelNeaListTodayPlus08Days.Enter += Control_Enter;
		labelNeaListTodayPlus08Days.Leave += Control_Leave;
		labelNeaListTodayPlus08Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus08Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus07Days
		// 
		labelNeaListTodayPlus07Days.AccessibleDescription = "Downloads NEAs today + 7 days";
		labelNeaListTodayPlus07Days.AccessibleName = "NEAs today + 7 days";
		labelNeaListTodayPlus07Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus07Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus07Days.Location = new Point(0, 208);
		labelNeaListTodayPlus07Days.Margin = new Padding(0);
		labelNeaListTodayPlus07Days.Name = "labelNeaListTodayPlus07Days";
		labelNeaListTodayPlus07Days.Size = new Size(130, 26);
		labelNeaListTodayPlus07Days.TabIndex = 32;
		labelNeaListTodayPlus07Days.ToolTipValues.Description = "Downloads NEAs today + 7 days";
		labelNeaListTodayPlus07Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus07Days.ToolTipValues.Heading = "NEAs today + 7 days";
		labelNeaListTodayPlus07Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus07Days.Values.Text = "NEAs today + 7 days";
		labelNeaListTodayPlus07Days.Enter += Control_Enter;
		labelNeaListTodayPlus07Days.Leave += Control_Leave;
		labelNeaListTodayPlus07Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus07Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus06Days
		// 
		labelNeaListTodayPlus06Days.AccessibleDescription = "Downloads NEAs today + 6 days";
		labelNeaListTodayPlus06Days.AccessibleName = "NEAs today + 6 days";
		labelNeaListTodayPlus06Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus06Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus06Days.Location = new Point(0, 234);
		labelNeaListTodayPlus06Days.Margin = new Padding(0);
		labelNeaListTodayPlus06Days.Name = "labelNeaListTodayPlus06Days";
		labelNeaListTodayPlus06Days.Size = new Size(130, 26);
		labelNeaListTodayPlus06Days.TabIndex = 36;
		labelNeaListTodayPlus06Days.ToolTipValues.Description = "Downloads NEAs today + 6 days";
		labelNeaListTodayPlus06Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus06Days.ToolTipValues.Heading = "NEAs today + 6 days";
		labelNeaListTodayPlus06Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus06Days.Values.Text = "NEAs today + 6 days";
		labelNeaListTodayPlus06Days.Enter += Control_Enter;
		labelNeaListTodayPlus06Days.Leave += Control_Leave;
		labelNeaListTodayPlus06Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus06Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus05Days
		// 
		labelNeaListTodayPlus05Days.AccessibleDescription = "Downloads NEAs today + 5 days";
		labelNeaListTodayPlus05Days.AccessibleName = "NEAs today + 5 days";
		labelNeaListTodayPlus05Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus05Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus05Days.Location = new Point(0, 260);
		labelNeaListTodayPlus05Days.Margin = new Padding(0);
		labelNeaListTodayPlus05Days.Name = "labelNeaListTodayPlus05Days";
		labelNeaListTodayPlus05Days.Size = new Size(130, 26);
		labelNeaListTodayPlus05Days.TabIndex = 40;
		labelNeaListTodayPlus05Days.ToolTipValues.Description = "Downloads NEAs today + 5 days";
		labelNeaListTodayPlus05Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus05Days.ToolTipValues.Heading = "NEAs today + 5 days";
		labelNeaListTodayPlus05Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus05Days.Values.Text = "NEAs today + 5 days";
		labelNeaListTodayPlus05Days.Enter += Control_Enter;
		labelNeaListTodayPlus05Days.Leave += Control_Leave;
		labelNeaListTodayPlus05Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus05Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus04Days
		// 
		labelNeaListTodayPlus04Days.AccessibleDescription = "Downloads NEAs today + 4 days";
		labelNeaListTodayPlus04Days.AccessibleName = "NEAs today + 4 days";
		labelNeaListTodayPlus04Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus04Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus04Days.Location = new Point(0, 286);
		labelNeaListTodayPlus04Days.Margin = new Padding(0);
		labelNeaListTodayPlus04Days.Name = "labelNeaListTodayPlus04Days";
		labelNeaListTodayPlus04Days.Size = new Size(130, 26);
		labelNeaListTodayPlus04Days.TabIndex = 44;
		labelNeaListTodayPlus04Days.ToolTipValues.Description = "Downloads NEAs today + 4 days";
		labelNeaListTodayPlus04Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus04Days.ToolTipValues.Heading = "NEAs today + 4 days";
		labelNeaListTodayPlus04Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus04Days.Values.Text = "NEAs today + 4 days";
		labelNeaListTodayPlus04Days.Enter += Control_Enter;
		labelNeaListTodayPlus04Days.Leave += Control_Leave;
		labelNeaListTodayPlus04Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus04Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus03Days
		// 
		labelNeaListTodayPlus03Days.AccessibleDescription = "Downloads NEAs today + 3 days";
		labelNeaListTodayPlus03Days.AccessibleName = "NEAs today + 3 days";
		labelNeaListTodayPlus03Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus03Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus03Days.Location = new Point(0, 312);
		labelNeaListTodayPlus03Days.Margin = new Padding(0);
		labelNeaListTodayPlus03Days.Name = "labelNeaListTodayPlus03Days";
		labelNeaListTodayPlus03Days.Size = new Size(130, 26);
		labelNeaListTodayPlus03Days.TabIndex = 48;
		labelNeaListTodayPlus03Days.ToolTipValues.Description = "Downloads NEAs today + 3 days";
		labelNeaListTodayPlus03Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus03Days.ToolTipValues.Heading = "NEAs today + 3 days";
		labelNeaListTodayPlus03Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus03Days.Values.Text = "NEAs today + 3 days";
		labelNeaListTodayPlus03Days.Enter += Control_Enter;
		labelNeaListTodayPlus03Days.Leave += Control_Leave;
		labelNeaListTodayPlus03Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus03Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus02Days
		// 
		labelNeaListTodayPlus02Days.AccessibleDescription = "Downloads NEAs today + 2 days";
		labelNeaListTodayPlus02Days.AccessibleName = "NEAs today + 2 days";
		labelNeaListTodayPlus02Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus02Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus02Days.Location = new Point(0, 338);
		labelNeaListTodayPlus02Days.Margin = new Padding(0);
		labelNeaListTodayPlus02Days.Name = "labelNeaListTodayPlus02Days";
		labelNeaListTodayPlus02Days.Size = new Size(130, 26);
		labelNeaListTodayPlus02Days.TabIndex = 52;
		labelNeaListTodayPlus02Days.ToolTipValues.Description = "Downloads NEAs today + 2 days";
		labelNeaListTodayPlus02Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus02Days.ToolTipValues.Heading = "NEAs today + 2 days";
		labelNeaListTodayPlus02Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus02Days.Values.Text = "NEAs today + 2 days";
		labelNeaListTodayPlus02Days.Enter += Control_Enter;
		labelNeaListTodayPlus02Days.Leave += Control_Leave;
		labelNeaListTodayPlus02Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus02Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayPlus01Days
		// 
		labelNeaListTodayPlus01Days.AccessibleDescription = "Downloads NEAs today + 1 day";
		labelNeaListTodayPlus01Days.AccessibleName = "NEAs today + 1 day";
		labelNeaListTodayPlus01Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayPlus01Days.Dock = DockStyle.Fill;
		labelNeaListTodayPlus01Days.Location = new Point(0, 364);
		labelNeaListTodayPlus01Days.Margin = new Padding(0);
		labelNeaListTodayPlus01Days.Name = "labelNeaListTodayPlus01Days";
		labelNeaListTodayPlus01Days.Size = new Size(130, 26);
		labelNeaListTodayPlus01Days.TabIndex = 56;
		labelNeaListTodayPlus01Days.ToolTipValues.Description = "Downloads NEAs today + 1 days";
		labelNeaListTodayPlus01Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayPlus01Days.ToolTipValues.Heading = "NEAs today + 1 days";
		labelNeaListTodayPlus01Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayPlus01Days.Values.Text = "NEAs today + 1 day";
		labelNeaListTodayPlus01Days.Enter += Control_Enter;
		labelNeaListTodayPlus01Days.Leave += Control_Leave;
		labelNeaListTodayPlus01Days.MouseEnter += Control_Enter;
		labelNeaListTodayPlus01Days.MouseHover += Control_Leave;
		// 
		// labelNeaListToday
		// 
		labelNeaListToday.AccessibleDescription = "Downloads NEAs today";
		labelNeaListToday.AccessibleName = "NEAs today";
		labelNeaListToday.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListToday.Dock = DockStyle.Fill;
		labelNeaListToday.Location = new Point(0, 390);
		labelNeaListToday.Margin = new Padding(0);
		labelNeaListToday.Name = "labelNeaListToday";
		labelNeaListToday.Size = new Size(130, 26);
		labelNeaListToday.TabIndex = 60;
		labelNeaListToday.ToolTipValues.Description = "Downloads NEAs today";
		labelNeaListToday.ToolTipValues.EnableToolTips = true;
		labelNeaListToday.ToolTipValues.Heading = "NEAs today";
		labelNeaListToday.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListToday.Values.Text = "NEAs today";
		labelNeaListToday.Enter += Control_Enter;
		labelNeaListToday.Leave += Control_Leave;
		labelNeaListToday.MouseEnter += Control_Enter;
		labelNeaListToday.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus01Days
		// 
		labelNeaListTodayMinus01Days.AccessibleDescription = "Downloads NEAs today - 1 day";
		labelNeaListTodayMinus01Days.AccessibleName = "NEAs today - 1 day";
		labelNeaListTodayMinus01Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus01Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus01Days.Location = new Point(0, 416);
		labelNeaListTodayMinus01Days.Margin = new Padding(0);
		labelNeaListTodayMinus01Days.Name = "labelNeaListTodayMinus01Days";
		labelNeaListTodayMinus01Days.Size = new Size(130, 26);
		labelNeaListTodayMinus01Days.TabIndex = 64;
		labelNeaListTodayMinus01Days.ToolTipValues.Description = "Downloads NEAs today - 1 day";
		labelNeaListTodayMinus01Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus01Days.ToolTipValues.Heading = "NEAs today - 1 day";
		labelNeaListTodayMinus01Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus01Days.Values.Text = "NEAs today - 1 day";
		labelNeaListTodayMinus01Days.Enter += Control_Enter;
		labelNeaListTodayMinus01Days.Leave += Control_Leave;
		labelNeaListTodayMinus01Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus01Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus02Days
		// 
		labelNeaListTodayMinus02Days.AccessibleDescription = "Downloads NEAs today - 2 days";
		labelNeaListTodayMinus02Days.AccessibleName = "NEAs today - 2 days";
		labelNeaListTodayMinus02Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus02Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus02Days.Location = new Point(0, 442);
		labelNeaListTodayMinus02Days.Margin = new Padding(0);
		labelNeaListTodayMinus02Days.Name = "labelNeaListTodayMinus02Days";
		labelNeaListTodayMinus02Days.Size = new Size(130, 26);
		labelNeaListTodayMinus02Days.TabIndex = 68;
		labelNeaListTodayMinus02Days.ToolTipValues.Description = "Downloads NEAs today - 2 days";
		labelNeaListTodayMinus02Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus02Days.ToolTipValues.Heading = "NEAs today - 2 days";
		labelNeaListTodayMinus02Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus02Days.Values.Text = "NEAs today - 2 days";
		labelNeaListTodayMinus02Days.Enter += Control_Enter;
		labelNeaListTodayMinus02Days.Leave += Control_Leave;
		labelNeaListTodayMinus02Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus02Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus03Days
		// 
		labelNeaListTodayMinus03Days.AccessibleDescription = "Downloads NEAs today - 3 days";
		labelNeaListTodayMinus03Days.AccessibleName = "NEAs today - 3 days";
		labelNeaListTodayMinus03Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus03Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus03Days.Location = new Point(0, 468);
		labelNeaListTodayMinus03Days.Margin = new Padding(0);
		labelNeaListTodayMinus03Days.Name = "labelNeaListTodayMinus03Days";
		labelNeaListTodayMinus03Days.Size = new Size(130, 26);
		labelNeaListTodayMinus03Days.TabIndex = 72;
		labelNeaListTodayMinus03Days.ToolTipValues.Description = "Downloads NEAs today - 3 days";
		labelNeaListTodayMinus03Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus03Days.ToolTipValues.Heading = "NEAs today - 3 days";
		labelNeaListTodayMinus03Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus03Days.Values.Text = "NEAs today - 3 days";
		labelNeaListTodayMinus03Days.Enter += Control_Enter;
		labelNeaListTodayMinus03Days.Leave += Control_Leave;
		labelNeaListTodayMinus03Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus03Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus04Days
		// 
		labelNeaListTodayMinus04Days.AccessibleDescription = "Downloads NEAs today - 4 days";
		labelNeaListTodayMinus04Days.AccessibleName = "NEAs today - 4 days";
		labelNeaListTodayMinus04Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus04Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus04Days.Location = new Point(0, 494);
		labelNeaListTodayMinus04Days.Margin = new Padding(0);
		labelNeaListTodayMinus04Days.Name = "labelNeaListTodayMinus04Days";
		labelNeaListTodayMinus04Days.Size = new Size(130, 26);
		labelNeaListTodayMinus04Days.TabIndex = 76;
		labelNeaListTodayMinus04Days.ToolTipValues.Description = "Downloads NEAs today - 4 days";
		labelNeaListTodayMinus04Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus04Days.ToolTipValues.Heading = "NEAs today - 4 days";
		labelNeaListTodayMinus04Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus04Days.Values.Text = "NEAs today - 4 days";
		labelNeaListTodayMinus04Days.Enter += Control_Enter;
		labelNeaListTodayMinus04Days.Leave += Control_Leave;
		labelNeaListTodayMinus04Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus04Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus05Days
		// 
		labelNeaListTodayMinus05Days.AccessibleDescription = "Downloads NEAs today - 5 days";
		labelNeaListTodayMinus05Days.AccessibleName = "NEAs today - 5 days";
		labelNeaListTodayMinus05Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus05Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus05Days.Location = new Point(0, 520);
		labelNeaListTodayMinus05Days.Margin = new Padding(0);
		labelNeaListTodayMinus05Days.Name = "labelNeaListTodayMinus05Days";
		labelNeaListTodayMinus05Days.Size = new Size(130, 26);
		labelNeaListTodayMinus05Days.TabIndex = 80;
		labelNeaListTodayMinus05Days.ToolTipValues.Description = "Downloads NEAs today - 5 days";
		labelNeaListTodayMinus05Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus05Days.ToolTipValues.Heading = "NEAs today - 5 days";
		labelNeaListTodayMinus05Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus05Days.Values.Text = "NEAs today - 5 days";
		labelNeaListTodayMinus05Days.Enter += Control_Enter;
		labelNeaListTodayMinus05Days.Leave += Control_Leave;
		labelNeaListTodayMinus05Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus05Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus06Days
		// 
		labelNeaListTodayMinus06Days.AccessibleDescription = "Downloads NEAs today - 6 days";
		labelNeaListTodayMinus06Days.AccessibleName = "NEAs today - 6 days";
		labelNeaListTodayMinus06Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus06Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus06Days.Location = new Point(0, 546);
		labelNeaListTodayMinus06Days.Margin = new Padding(0);
		labelNeaListTodayMinus06Days.Name = "labelNeaListTodayMinus06Days";
		labelNeaListTodayMinus06Days.Size = new Size(130, 26);
		labelNeaListTodayMinus06Days.TabIndex = 84;
		labelNeaListTodayMinus06Days.ToolTipValues.Description = "Downloads NEAs today - 6 days";
		labelNeaListTodayMinus06Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus06Days.ToolTipValues.Heading = "NEAs today - 6 days";
		labelNeaListTodayMinus06Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus06Days.Values.Text = "NEAs today - 6 days";
		labelNeaListTodayMinus06Days.Enter += Control_Enter;
		labelNeaListTodayMinus06Days.Leave += Control_Leave;
		labelNeaListTodayMinus06Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus06Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus07Days
		// 
		labelNeaListTodayMinus07Days.AccessibleDescription = "Downloads NEAs today - 7 days";
		labelNeaListTodayMinus07Days.AccessibleName = "NEAs today - 7 days";
		labelNeaListTodayMinus07Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus07Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus07Days.Location = new Point(0, 572);
		labelNeaListTodayMinus07Days.Margin = new Padding(0);
		labelNeaListTodayMinus07Days.Name = "labelNeaListTodayMinus07Days";
		labelNeaListTodayMinus07Days.Size = new Size(130, 26);
		labelNeaListTodayMinus07Days.TabIndex = 88;
		labelNeaListTodayMinus07Days.ToolTipValues.Description = "Downloads NEAs today - 7 days";
		labelNeaListTodayMinus07Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus07Days.ToolTipValues.Heading = "NEAs today - 7 days";
		labelNeaListTodayMinus07Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus07Days.Values.Text = "NEAs today - 7 days";
		labelNeaListTodayMinus07Days.Enter += Control_Enter;
		labelNeaListTodayMinus07Days.Leave += Control_Leave;
		labelNeaListTodayMinus07Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus07Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus08Days
		// 
		labelNeaListTodayMinus08Days.AccessibleDescription = "Downloads NEAs today - 8 days";
		labelNeaListTodayMinus08Days.AccessibleName = "NEAs today - 8 days";
		labelNeaListTodayMinus08Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus08Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus08Days.Location = new Point(0, 598);
		labelNeaListTodayMinus08Days.Margin = new Padding(0);
		labelNeaListTodayMinus08Days.Name = "labelNeaListTodayMinus08Days";
		labelNeaListTodayMinus08Days.Size = new Size(130, 26);
		labelNeaListTodayMinus08Days.TabIndex = 92;
		labelNeaListTodayMinus08Days.ToolTipValues.Description = "Downloads NEAs today - 8 days";
		labelNeaListTodayMinus08Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus08Days.ToolTipValues.Heading = "NEAs today - 8 days";
		labelNeaListTodayMinus08Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus08Days.Values.Text = "NEAs today - 8 days";
		labelNeaListTodayMinus08Days.Enter += Control_Enter;
		labelNeaListTodayMinus08Days.Leave += Control_Leave;
		labelNeaListTodayMinus08Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus08Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus09Days
		// 
		labelNeaListTodayMinus09Days.AccessibleDescription = "Downloads NEAs today - 9 days";
		labelNeaListTodayMinus09Days.AccessibleName = "NEAs today - 9 days";
		labelNeaListTodayMinus09Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus09Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus09Days.Location = new Point(0, 624);
		labelNeaListTodayMinus09Days.Margin = new Padding(0);
		labelNeaListTodayMinus09Days.Name = "labelNeaListTodayMinus09Days";
		labelNeaListTodayMinus09Days.Size = new Size(130, 26);
		labelNeaListTodayMinus09Days.TabIndex = 96;
		labelNeaListTodayMinus09Days.ToolTipValues.Description = "Downloads NEAs today - 9 days";
		labelNeaListTodayMinus09Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus09Days.ToolTipValues.Heading = "NEAs today - 9 days";
		labelNeaListTodayMinus09Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus09Days.Values.Text = "NEAs today - 9 days";
		labelNeaListTodayMinus09Days.Enter += Control_Enter;
		labelNeaListTodayMinus09Days.Leave += Control_Leave;
		labelNeaListTodayMinus09Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus09Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus10Days
		// 
		labelNeaListTodayMinus10Days.AccessibleDescription = "Downloads NEAs today - 10 days";
		labelNeaListTodayMinus10Days.AccessibleName = "NEAs today - 10 days";
		labelNeaListTodayMinus10Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus10Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus10Days.Location = new Point(0, 650);
		labelNeaListTodayMinus10Days.Margin = new Padding(0);
		labelNeaListTodayMinus10Days.Name = "labelNeaListTodayMinus10Days";
		labelNeaListTodayMinus10Days.Size = new Size(130, 26);
		labelNeaListTodayMinus10Days.TabIndex = 100;
		labelNeaListTodayMinus10Days.ToolTipValues.Description = "Downloads NEAs today - 10 days";
		labelNeaListTodayMinus10Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus10Days.ToolTipValues.Heading = "NEAs today - 10 days";
		labelNeaListTodayMinus10Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus10Days.Values.Text = "NEAs today - 10 days";
		labelNeaListTodayMinus10Days.Enter += Control_Enter;
		labelNeaListTodayMinus10Days.Leave += Control_Leave;
		labelNeaListTodayMinus10Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus10Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus11Days
		// 
		labelNeaListTodayMinus11Days.AccessibleDescription = "Downloads NEAs today - 11 days";
		labelNeaListTodayMinus11Days.AccessibleName = "NEAs today - 11 days";
		labelNeaListTodayMinus11Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus11Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus11Days.Location = new Point(0, 676);
		labelNeaListTodayMinus11Days.Margin = new Padding(0);
		labelNeaListTodayMinus11Days.Name = "labelNeaListTodayMinus11Days";
		labelNeaListTodayMinus11Days.Size = new Size(130, 26);
		labelNeaListTodayMinus11Days.TabIndex = 104;
		labelNeaListTodayMinus11Days.ToolTipValues.Description = "Downloads NEAs today - 11 days";
		labelNeaListTodayMinus11Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus11Days.ToolTipValues.Heading = "NEAs today - 11 days";
		labelNeaListTodayMinus11Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus11Days.Values.Text = "NEAs today - 11 days";
		labelNeaListTodayMinus11Days.Enter += Control_Enter;
		labelNeaListTodayMinus11Days.Leave += Control_Leave;
		labelNeaListTodayMinus11Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus11Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus12Days
		// 
		labelNeaListTodayMinus12Days.AccessibleDescription = "Downloads NEAs today - 12 days";
		labelNeaListTodayMinus12Days.AccessibleName = "NEAs today - 12 days";
		labelNeaListTodayMinus12Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus12Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus12Days.Location = new Point(0, 702);
		labelNeaListTodayMinus12Days.Margin = new Padding(0);
		labelNeaListTodayMinus12Days.Name = "labelNeaListTodayMinus12Days";
		labelNeaListTodayMinus12Days.Size = new Size(130, 26);
		labelNeaListTodayMinus12Days.TabIndex = 109;
		labelNeaListTodayMinus12Days.ToolTipValues.Description = "Downloads NEAs today - 12 days";
		labelNeaListTodayMinus12Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus12Days.ToolTipValues.Heading = "NEAs today - 12 days";
		labelNeaListTodayMinus12Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus12Days.Values.Text = "NEAs today - 12 days";
		labelNeaListTodayMinus12Days.Enter += Control_Enter;
		labelNeaListTodayMinus12Days.Leave += Control_Leave;
		labelNeaListTodayMinus12Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus12Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus13Days
		// 
		labelNeaListTodayMinus13Days.AccessibleDescription = "Downloads NEAs today - 13 days";
		labelNeaListTodayMinus13Days.AccessibleName = "NEAs today - 13 days";
		labelNeaListTodayMinus13Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus13Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus13Days.Location = new Point(0, 728);
		labelNeaListTodayMinus13Days.Margin = new Padding(0);
		labelNeaListTodayMinus13Days.Name = "labelNeaListTodayMinus13Days";
		labelNeaListTodayMinus13Days.Size = new Size(130, 26);
		labelNeaListTodayMinus13Days.TabIndex = 113;
		labelNeaListTodayMinus13Days.ToolTipValues.Description = "Downloads NEAs today - 13 days";
		labelNeaListTodayMinus13Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus13Days.ToolTipValues.Heading = "NEAs today - 13 days";
		labelNeaListTodayMinus13Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus13Days.Values.Text = "NEAs today - 13 days";
		labelNeaListTodayMinus13Days.Enter += Control_Enter;
		labelNeaListTodayMinus13Days.Leave += Control_Leave;
		labelNeaListTodayMinus13Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus13Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus14Days
		// 
		labelNeaListTodayMinus14Days.AccessibleDescription = "Downloads NEAs today - 14 days";
		labelNeaListTodayMinus14Days.AccessibleName = "NEAs today - 14 days";
		labelNeaListTodayMinus14Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus14Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus14Days.Location = new Point(0, 754);
		labelNeaListTodayMinus14Days.Margin = new Padding(0);
		labelNeaListTodayMinus14Days.Name = "labelNeaListTodayMinus14Days";
		labelNeaListTodayMinus14Days.Size = new Size(130, 26);
		labelNeaListTodayMinus14Days.TabIndex = 117;
		labelNeaListTodayMinus14Days.ToolTipValues.Description = "Downloads NEAs today - 14 days";
		labelNeaListTodayMinus14Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus14Days.ToolTipValues.Heading = "NEAs today - 14 days";
		labelNeaListTodayMinus14Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus14Days.Values.Text = "NEAs today - 14 days";
		labelNeaListTodayMinus14Days.Enter += Control_Enter;
		labelNeaListTodayMinus14Days.Leave += Control_Leave;
		labelNeaListTodayMinus14Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus14Days.MouseHover += Control_Leave;
		// 
		// labelNeaListTodayMinus15Days
		// 
		labelNeaListTodayMinus15Days.AccessibleDescription = "Downloads NEAs today - 15 days";
		labelNeaListTodayMinus15Days.AccessibleName = "NEAs today - 15 days";
		labelNeaListTodayMinus15Days.AccessibleRole = AccessibleRole.StaticText;
		labelNeaListTodayMinus15Days.Dock = DockStyle.Fill;
		labelNeaListTodayMinus15Days.Location = new Point(0, 780);
		labelNeaListTodayMinus15Days.Margin = new Padding(0);
		labelNeaListTodayMinus15Days.Name = "labelNeaListTodayMinus15Days";
		labelNeaListTodayMinus15Days.Size = new Size(130, 30);
		labelNeaListTodayMinus15Days.TabIndex = 121;
		labelNeaListTodayMinus15Days.ToolTipValues.Description = "Downloads NEAs today - 15 days";
		labelNeaListTodayMinus15Days.ToolTipValues.EnableToolTips = true;
		labelNeaListTodayMinus15Days.ToolTipValues.Heading = "NEAs today - 15 days";
		labelNeaListTodayMinus15Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		labelNeaListTodayMinus15Days.Values.Text = "NEAs today - 15 days";
		labelNeaListTodayMinus15Days.Enter += Control_Enter;
		labelNeaListTodayMinus15Days.Leave += Control_Leave;
		labelNeaListTodayMinus15Days.MouseEnter += Control_Enter;
		labelNeaListTodayMinus15Days.MouseHover += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus15DaysExtDat
		// 
		buttonDownloadNeaListTodayPlus15DaysExtDat.AccessibleDescription = "Downloads NEAs today + 15 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus15DaysExtDat.AccessibleName = "NEAs today + 15 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus15DaysExtDat.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus15DaysExtDat.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus15DaysExtDat.Location = new Point(273, 0);
		buttonDownloadNeaListTodayPlus15DaysExtDat.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus15DaysExtDat.Name = "buttonDownloadNeaListTodayPlus15DaysExtDat";
		buttonDownloadNeaListTodayPlus15DaysExtDat.Size = new Size(218, 26);
		buttonDownloadNeaListTodayPlus15DaysExtDat.TabIndex = 2;
		buttonDownloadNeaListTodayPlus15DaysExtDat.ToolTipValues.Description = "Downloads NEAs today + 15 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus15DaysExtDat.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus15DaysExtDat.ToolTipValues.Heading = "NEAs today + 15 days as .EXTENDED.DAT.GZ file";
		buttonDownloadNeaListTodayPlus15DaysExtDat.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus15DaysExtDat.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus15DaysExtDat.Values.Text = "Download .EXTENDED.DAT.GZ";
		buttonDownloadNeaListTodayPlus15DaysExtDat.Click += DownloadNeaListTodayPlus15DaysExtDat_Click;
		buttonDownloadNeaListTodayPlus15DaysExtDat.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus15DaysExtDat.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus15DaysExtDat.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus15DaysExtDat.MouseLeave += Control_Leave;
		// 
		// buttonDownloadNeaListTodayPlus15Days
		// 
		buttonDownloadNeaListTodayPlus15Days.AccessibleDescription = "Downloads NEAs today + 15 days as .TXT file";
		buttonDownloadNeaListTodayPlus15Days.AccessibleName = "NEAs today + 15 days as .TXT file";
		buttonDownloadNeaListTodayPlus15Days.AccessibleRole = AccessibleRole.PushButton;
		buttonDownloadNeaListTodayPlus15Days.Dock = DockStyle.Fill;
		buttonDownloadNeaListTodayPlus15Days.Location = new Point(130, 0);
		buttonDownloadNeaListTodayPlus15Days.Margin = new Padding(0);
		buttonDownloadNeaListTodayPlus15Days.Name = "buttonDownloadNeaListTodayPlus15Days";
		buttonDownloadNeaListTodayPlus15Days.Size = new Size(143, 26);
		buttonDownloadNeaListTodayPlus15Days.TabIndex = 1;
		buttonDownloadNeaListTodayPlus15Days.ToolTipValues.Description = "Downloads NEAs today + 15 days as .TXT file";
		buttonDownloadNeaListTodayPlus15Days.ToolTipValues.EnableToolTips = true;
		buttonDownloadNeaListTodayPlus15Days.ToolTipValues.Heading = "NEAs today + 15 days as .TXT file";
		buttonDownloadNeaListTodayPlus15Days.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		buttonDownloadNeaListTodayPlus15Days.Values.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		buttonDownloadNeaListTodayPlus15Days.Values.Text = "Download .TXT";
		buttonDownloadNeaListTodayPlus15Days.Click += DownloadNeaListTodayPlus15Days_Click;
		buttonDownloadNeaListTodayPlus15Days.Enter += Control_Enter;
		buttonDownloadNeaListTodayPlus15Days.Leave += Control_Leave;
		buttonDownloadNeaListTodayPlus15Days.MouseEnter += Control_Enter;
		buttonDownloadNeaListTodayPlus15Days.MouseLeave += Control_Leave;
		// 
		// toolStripIcons
		// 
		toolStrip.AccessibleDescription = "Toolbar of bulk downloads";
		toolStrip.AccessibleName = "Toolbar of bulk downloads";
		toolStrip.AccessibleRole = AccessibleRole.ToolTip;
		toolStrip.AllowClickThrough = true;
		toolStrip.AllowItemReorder = true;
		toolStrip.Dock = DockStyle.None;
		toolStrip.Font = new Font("Segoe UI", 9F);
		toolStrip.Items.AddRange(new ToolStripItem[] { dropDownButtonBulkDownloadNeaLists });
		toolStrip.Location = new Point(0, 0);
		toolStrip.Name = "toolStripIcons";
		toolStrip.Size = new Size(731, 25);
		toolStrip.Stretch = true;
		toolStrip.TabIndex = 0;
		toolStrip.TabStop = true;
		toolStrip.Enter += Control_Enter;
		toolStrip.Leave += Control_Leave;
		toolStrip.MouseEnter += Control_Enter;
		toolStrip.MouseLeave += Control_Leave;
		// 
		// dropDownButtonBulkDownloadNeaLists
		// 
		dropDownButtonBulkDownloadNeaLists.AccessibleDescription = "Shows the bulk downloads";
		dropDownButtonBulkDownloadNeaLists.AccessibleName = "Bulk downloads";
		dropDownButtonBulkDownloadNeaLists.AccessibleRole = AccessibleRole.PushButton;
		dropDownButtonBulkDownloadNeaLists.DropDown = contextMenuStripBulkDownloads;
		dropDownButtonBulkDownloadNeaLists.Image = Resources.FatcowIcons16px.fatcow_package_16px;
		dropDownButtonBulkDownloadNeaLists.ImageTransparentColor = Color.Magenta;
		dropDownButtonBulkDownloadNeaLists.Name = "dropDownButtonBulkDownloadNeaLists";
		dropDownButtonBulkDownloadNeaLists.Size = new Size(120, 22);
		dropDownButtonBulkDownloadNeaLists.Text = "&Bulk downloads";
		dropDownButtonBulkDownloadNeaLists.MouseEnter += Control_Enter;
		dropDownButtonBulkDownloadNeaLists.MouseLeave += Control_Leave;
		// 
		// contextMenuStripBulkDownloads
		// 
		contextMenuStripBulkDownloads.AccessibleDescription = "Shows the bulk downloads";
		contextMenuStripBulkDownloads.AccessibleName = "Bulk downloads";
		contextMenuStripBulkDownloads.AccessibleRole = AccessibleRole.MenuPopup;
		contextMenuStripBulkDownloads.AllowClickThrough = true;
		contextMenuStripBulkDownloads.Font = new Font("Segoe UI", 9F);
		contextMenuStripBulkDownloads.Items.AddRange(new ToolStripItem[] { menuItemBulkDownloadsTxt, menuItemBulkDownloadsExtendedDatGz, menuItemBulkDownloadsExtendedJsonGz });
		contextMenuStripBulkDownloads.Name = "contextMenuStripBulkDownloads";
		contextMenuStripBulkDownloads.OwnerItem = dropDownButtonBulkDownloadNeaLists;
		contextMenuStripBulkDownloads.Size = new Size(183, 70);
		contextMenuStripBulkDownloads.TabStop = true;
		contextMenuStripBulkDownloads.Text = "&Bulk downloads";
		contextMenuStripBulkDownloads.Enter += Control_Enter;
		contextMenuStripBulkDownloads.Leave += Control_Leave;
		contextMenuStripBulkDownloads.MouseEnter += Control_Enter;
		contextMenuStripBulkDownloads.MouseLeave += Control_Leave;
		// 
		// menuItemBulkDownloadsTxt
		// 
		menuItemBulkDownloadsTxt.AccessibleDescription = "Downloads all NEA list as .TXT file";
		menuItemBulkDownloadsTxt.AccessibleName = "Download all NEA list as .TXT file";
		menuItemBulkDownloadsTxt.AccessibleRole = AccessibleRole.MenuItem;
		menuItemBulkDownloadsTxt.AutoToolTip = true;
		menuItemBulkDownloadsTxt.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		menuItemBulkDownloadsTxt.Name = "menuItemBulkDownloadsTxt";
		menuItemBulkDownloadsTxt.Size = new Size(182, 22);
		menuItemBulkDownloadsTxt.Text = ".&TXT";
		menuItemBulkDownloadsTxt.Click += BulkDownloadsTxt_Click;
		menuItemBulkDownloadsTxt.MouseEnter += Control_Enter;
		menuItemBulkDownloadsTxt.MouseLeave += Control_Leave;
		// 
		// menuItemBulkDownloadsExtendedDatGz
		// 
		menuItemBulkDownloadsExtendedDatGz.AccessibleDescription = "Downloads all NEA list as .EXTENDED.DAT.GZ file";
		menuItemBulkDownloadsExtendedDatGz.AccessibleName = "Download all NEA list as .EXTENDED.DAT.GZ file";
		menuItemBulkDownloadsExtendedDatGz.AccessibleRole = AccessibleRole.MenuItem;
		menuItemBulkDownloadsExtendedDatGz.AutoToolTip = true;
		menuItemBulkDownloadsExtendedDatGz.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		menuItemBulkDownloadsExtendedDatGz.Name = "menuItemBulkDownloadsExtendedDatGz";
		menuItemBulkDownloadsExtendedDatGz.Size = new Size(182, 22);
		menuItemBulkDownloadsExtendedDatGz.Text = ".EXTENDED.&DAT.GZ";
		menuItemBulkDownloadsExtendedDatGz.Click += BulkDownloadsExtendedDatGz_Click;
		menuItemBulkDownloadsExtendedDatGz.MouseEnter += Control_Enter;
		menuItemBulkDownloadsExtendedDatGz.MouseLeave += Control_Leave;
		// 
		// menuItemBulkDownloadsExtendedJsonGz
		// 
		menuItemBulkDownloadsExtendedJsonGz.AccessibleDescription = "Downloads all NEA list as .EXTENDED.JSON.GZ file";
		menuItemBulkDownloadsExtendedJsonGz.AccessibleName = "Download all NEA list as .EXTENDED.JSON.GZ file";
		menuItemBulkDownloadsExtendedJsonGz.AccessibleRole = AccessibleRole.MenuItem;
		menuItemBulkDownloadsExtendedJsonGz.AutoToolTip = true;
		menuItemBulkDownloadsExtendedJsonGz.Image = Resources.FatcowIcons16px.fatcow_package_go_16px;
		menuItemBulkDownloadsExtendedJsonGz.Name = "menuItemBulkDownloadsExtendedJsonGz";
		menuItemBulkDownloadsExtendedJsonGz.Size = new Size(182, 22);
		menuItemBulkDownloadsExtendedJsonGz.Text = ".EXTENDED.&JSON.GZ";
		menuItemBulkDownloadsExtendedJsonGz.Click += BulkDownloadsExtendedJsonGz_Click;
		menuItemBulkDownloadsExtendedJsonGz.MouseEnter += Control_Enter;
		menuItemBulkDownloadsExtendedJsonGz.MouseLeave += Control_Leave;
		// 
		// kryptonManager
		// 
		kryptonManager.GlobalPaletteMode = PaletteMode.Global;
		// 
		// NeaListDownloadForm
		// 
		AccessibleDescription = "Downloads several NEA lists";
		AccessibleName = "NEA list download";
		AccessibleRole = AccessibleRole.Window;
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		AutoScroll = true;
		ClientSize = new Size(731, 857);
		Controls.Add(toolStripContainer);
		Icon = (Icon)resources.GetObject("$this.Icon");
		Name = "NeaListDownloadForm";
		SizeGripStyle = SizeGripStyle.Hide;
		StartPosition = FormStartPosition.CenterScreen;
		Text = "NEA list download";
		FormClosing += NeaListDownloadForm_FormClosing;
		Load += NeaListDownloadForm_Load;
		Enter += Control_Enter;
		Leave += Control_Leave;
		MouseEnter += Control_Enter;
		MouseLeave += Control_Leave;
		toolStripContainer.BottomToolStripPanel.ResumeLayout(false);
		toolStripContainer.BottomToolStripPanel.PerformLayout();
		toolStripContainer.ContentPanel.ResumeLayout(false);
		toolStripContainer.TopToolStripPanel.ResumeLayout(false);
		toolStripContainer.TopToolStripPanel.PerformLayout();
		toolStripContainer.ResumeLayout(false);
		toolStripContainer.PerformLayout();
		statusStrip.ResumeLayout(false);
		statusStrip.PerformLayout();
		contextMenuShowControlsInStatusBar.ResumeLayout(false);
		tableLayoutPanel.ResumeLayout(false);
		tableLayoutPanel.PerformLayout();
		toolStrip.ResumeLayout(false);
		toolStrip.PerformLayout();
		contextMenuStripBulkDownloads.ResumeLayout(false);
		ResumeLayout(false);
	}

	#endregion

	private ContextMenuStrip contextMenuStripBulkDownloads;
	private ContextMenuStrip contextMenuShowControlsInStatusBar;
	private KryptonButton buttonDownloadNeaListTodayPlus15DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus15DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus15Days;
	private KryptonButton buttonDownloadNeaListTodayMinus11DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus11DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus11Days;
	private KryptonButton buttonDownloadNeaListTodayMinus10DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus10DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus10Days;
	private KryptonButton buttonDownloadNeaListTodayMinus09DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus09DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus09Days;
	private KryptonButton buttonDownloadNeaListTodayMinus08DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus08DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus08Days;
	private KryptonButton buttonDownloadNeaListTodayMinus07DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus07DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus07Days;
	private KryptonButton buttonDownloadNeaListTodayMinus06DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus06DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus06Days;
	private KryptonButton buttonDownloadNeaListTodayMinus05DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus05DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus05Days;
	private KryptonButton buttonDownloadNeaListTodayMinus04DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus04DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus04Days;
	private KryptonButton buttonDownloadNeaListTodayMinus03DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus03DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus03Days;
	private KryptonButton buttonDownloadNeaListTodayMinus02DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus02DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus02Days;
	private KryptonButton buttonDownloadNeaListTodayMinus01DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus01DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus01Days;
	private KryptonButton buttonDownloadNeaListTodayExtJson;
	private KryptonButton buttonDownloadNeaListTodayExtDat;
	private KryptonButton buttonDownloadNeaListToday;
	private KryptonButton buttonDownloadNeaListTodayPlus01DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus01DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus01Days;
	private KryptonButton buttonDownloadNeaListTodayPlus02DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus02DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus02Days;
	private KryptonButton buttonDownloadNeaListTodayPlus03DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus03DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus03Days;
	private KryptonButton buttonDownloadNeaListTodayPlus04DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus04DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus04Days;
	private KryptonButton buttonDownloadNeaListTodayPlus05DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus05DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus05Days;
	private KryptonButton buttonDownloadNeaListTodayPlus06DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus06DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus06Days;
	private KryptonButton buttonDownloadNeaListTodayPlus07DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus07DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus07Days;
	private KryptonButton buttonDownloadNeaListTodayPlus08DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus08DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus08Days;
	private KryptonButton buttonDownloadNeaListTodayPlus09DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus09DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus09Days;
	private KryptonButton buttonDownloadNeaListTodayPlus10DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus10DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus10Days;
	private KryptonButton buttonDownloadNeaListTodayPlus11DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus11DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus11Days;
	private KryptonButton buttonDownloadNeaListTodayPlus12DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus12DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus12Days;
	private KryptonButton buttonDownloadNeaListTodayPlus13DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus13DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus13Days;
	private KryptonButton buttonDownloadNeaListTodayPlus14DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayPlus14DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayPlus14Days;
	private KryptonButton buttonDownloadNeaListTodayMinus15DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus15DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus15Days;
	private KryptonButton buttonDownloadNeaListTodayMinus14DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus14DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus14Days;
	private KryptonButton buttonDownloadNeaListTodayMinus13DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus13DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus13Days;
	private KryptonButton buttonDownloadNeaListTodayMinus12DaysExtJson;
	private KryptonButton buttonDownloadNeaListTodayMinus12DaysExtDat;
	private KryptonButton buttonDownloadNeaListTodayMinus12Days;
	private KryptonLabel labelNeaListTodayPlus15Days;
	private KryptonLabel labelNeaListTodayPlus14Days;
	private KryptonLabel labelNeaListTodayPlus13Days;
	private KryptonLabel labelNeaListTodayPlus12Days;
	private KryptonLabel labelNeaListTodayPlus11Days;
	private KryptonLabel labelNeaListTodayPlus10Days;
	private KryptonLabel labelNeaListTodayPlus09Days;
	private KryptonLabel labelNeaListTodayPlus08Days;
	private KryptonLabel labelNeaListTodayPlus07Days;
	private KryptonLabel labelNeaListTodayPlus06Days;
	private KryptonLabel labelNeaListTodayPlus05Days;
	private KryptonLabel labelNeaListTodayPlus04Days;
	private KryptonLabel labelNeaListTodayPlus03Days;
	private KryptonLabel labelNeaListTodayPlus02Days;
	private KryptonLabel labelNeaListTodayPlus01Days;
	private KryptonLabel labelNeaListToday;
	private KryptonLabel labelNeaListTodayMinus01Days;
	private KryptonLabel labelNeaListTodayMinus02Days;
	private KryptonLabel labelNeaListTodayMinus03Days;
	private KryptonLabel labelNeaListTodayMinus04Days;
	private KryptonLabel labelNeaListTodayMinus05Days;
	private KryptonLabel labelNeaListTodayMinus06Days;
	private KryptonLabel labelNeaListTodayMinus07Days;
	private KryptonLabel labelNeaListTodayMinus08Days;
	private KryptonLabel labelNeaListTodayMinus09Days;
	private KryptonLabel labelNeaListTodayMinus10Days;
	private KryptonLabel labelNeaListTodayMinus11Days;
	private KryptonLabel labelNeaListTodayMinus12Days;
	private KryptonLabel labelNeaListTodayMinus13Days;
	private KryptonLabel labelNeaListTodayMinus14Days;
	private KryptonLabel labelNeaListTodayMinus15Days;
	private KryptonManager kryptonManager;
	private KryptonStatusStrip statusStrip;
	private KryptonTableLayoutPanel tableLayoutPanel;
	private KryptonToolStrip toolStrip;
	private ToolStripContainer toolStripContainer;
	private ToolStripDropDownButton dropDownButtonBulkDownloadNeaLists;
	private ToolStripMenuItem menuItemBulkDownloadsTxt;
	private ToolStripMenuItem menuItemBulkDownloadsExtendedDatGz;
	private ToolStripMenuItem menuItemBulkDownloadsExtendedJsonGz;
	private ToolStripMenuItem menuItemShowInformationLabel;
	private ToolStripStatusLabel labelInformation;
}
