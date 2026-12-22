/*
 * File:        RecordsTop10Form.Designer.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Represents the main form for displaying and managing the top ten records.
 * Remarks:     This file contains the Windows Forms designer-generated code for the RecordsTop10Form. Do not modify this file manually.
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

/// <summary>Represents the main form for displaying and managing the top ten records.</summary>
/// <remarks>This form provides functionality to detect records and export them in various formats such as JSON, XML, TXT, and HTML. It includes a progress bar to indicate the status of record detection and a status strip for displaying additional information.</remarks>
partial class RecordsTop10Form
{
	/// <summary>Required designer variable.</summary>
	/// <remarks>This field stores the components used by the form.</remarks>
	private IContainer components = null;

	/// <summary>Clean up any resources being used.</summary>
	/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
	/// <remarks>This method disposes of the resources used by the form.</remarks>
	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			cancellationTokenSource?.Cancel();
			cancellationTokenSource?.Dispose();
			cancellationTokenSource = null;
			components?.Dispose();
		}
		base.Dispose(disposing: disposing);
	}

	#region Windows Form Designer generated code

	/// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
	/// <remarks>This method initializes the components of the form.</remarks>
	private void InitializeComponent()
	{
		components = new Container();
		ComponentResourceManager resources = new ComponentResourceManager(typeof(RecordsTop10Form));
		panelMain = new KryptonPanel();
		splitContainerMain = new SplitContainer();
		panelSplitterContainerLeft = new KryptonPanel();
		listBox = new KryptonListBox();
		panelSplitterContainerRight = new KryptonPanel();
		tableLayoutPanel = new KryptonTableLayoutPanel();
		contextMenuSaveToFile = new ContextMenuStrip(components);
		menuItemTextFiles = new ToolStripMenuItem();
		menuItemSaveAsText = new ToolStripMenuItem();
		menuItemSaveAsLatex = new ToolStripMenuItem();
		menuItemSaveAsMarkdown = new ToolStripMenuItem();
		menuItemSaveAsAsciiDoc = new ToolStripMenuItem();
		menuItemSaveAsReStructuredText = new ToolStripMenuItem();
		menuItemSaveAsTextile = new ToolStripMenuItem();
		menuItemSaveAsTypst = new ToolStripMenuItem();
		menuItemWriterDocuments = new ToolStripMenuItem();
		menuItemSaveAsWord = new ToolStripMenuItem();
		menuItemSaveAsOdt = new ToolStripMenuItem();
		menuItemSaveAsRtf = new ToolStripMenuItem();
		menuItemSaveAsAbiword = new ToolStripMenuItem();
		menuItemSaveAsWps = new ToolStripMenuItem();
		menuItemSpreadsheetDocuments = new ToolStripMenuItem();
		menuItemSaveAsExcel = new ToolStripMenuItem();
		menuItemSaveAsOds = new ToolStripMenuItem();
		menuItemSaveAsCsv = new ToolStripMenuItem();
		menuItemSaveAsTsv = new ToolStripMenuItem();
		menuItemSaveAsPsv = new ToolStripMenuItem();
		menuItemSaveAsEt = new ToolStripMenuItem();
		menuItemXmlDocuments = new ToolStripMenuItem();
		menuItemSaveAsHtml = new ToolStripMenuItem();
		menuItemSaveAsXml = new ToolStripMenuItem();
		menuItemSaveAsDocBook = new ToolStripMenuItem();
		menuItemConfigurationFiles = new ToolStripMenuItem();
		menuItemSaveAsJson = new ToolStripMenuItem();
		menuItemSaveAsToml = new ToolStripMenuItem();
		menuItemSaveAsYaml = new ToolStripMenuItem();
		menuItemDatabaseScripts = new ToolStripMenuItem();
		menuItemSaveAsSql = new ToolStripMenuItem();
		menuItemSaveAsSqlite = new ToolStripMenuItem();
		menuItemPortableDocuments = new ToolStripMenuItem();
		menuItemSaveAsPdf = new ToolStripMenuItem();
		menuItemSaveAsPostScript = new ToolStripMenuItem();
		menuItemSaveAsEpub = new ToolStripMenuItem();
		menuItemSaveAsMobi = new ToolStripMenuItem();
		menuItemSaveAsXps = new ToolStripMenuItem();
		menuItemSaveAsFictionBook2 = new ToolStripMenuItem();
		menuItemSaveAsChm = new ToolStripMenuItem();
		dropDownButtonSaveList = new ToolStripDropDownButton();
		labelGoToObjectHeader = new KryptonLabel();
		contextMenuCopyToClipboard = new ContextMenuStrip(components);
		menuItemCopyToClipboardInContextMenu = new ToolStripMenuItem();
		labelPlaceHeader = new KryptonLabel();
		buttonGoto09 = new KryptonButton();
		buttonGoto08 = new KryptonButton();
		buttonGoto07 = new KryptonButton();
		buttonGoto06 = new KryptonButton();
		buttonGoto05 = new KryptonButton();
		buttonGoto04 = new KryptonButton();
		buttonGoto03 = new KryptonButton();
		buttonGoto02 = new KryptonButton();
		labelPlace10 = new KryptonLabel();
		labelPlace05 = new KryptonLabel();
		labelPlace04 = new KryptonLabel();
		labelPlace03 = new KryptonLabel();
		labelPlace01 = new KryptonLabel();
		labelPlace02 = new KryptonLabel();
		labelPlace06 = new KryptonLabel();
		labelPlace07 = new KryptonLabel();
		labelPlace08 = new KryptonLabel();
		labelPlace09 = new KryptonLabel();
		labelReadableDesignationHeader = new KryptonLabel();
		labelValueHeader = new KryptonLabel();
		labelReadableDesignation01 = new KryptonLabel();
		labelReadableDesignation02 = new KryptonLabel();
		labelReadableDesignation03 = new KryptonLabel();
		labelReadableDesignation04 = new KryptonLabel();
		labelReadableDesignation05 = new KryptonLabel();
		labelReadableDesignation06 = new KryptonLabel();
		labelReadableDesignation07 = new KryptonLabel();
		labelReadableDesignation08 = new KryptonLabel();
		labelReadableDesignation09 = new KryptonLabel();
		labelReadableDesignation10 = new KryptonLabel();
		labelValue01 = new KryptonLabel();
		labelValue02 = new KryptonLabel();
		labelValue03 = new KryptonLabel();
		labelValue04 = new KryptonLabel();
		labelValue05 = new KryptonLabel();
		labelValue06 = new KryptonLabel();
		labelValue07 = new KryptonLabel();
		labelValue08 = new KryptonLabel();
		labelValue09 = new KryptonLabel();
		labelValue10 = new KryptonLabel();
		buttonGoto10 = new KryptonButton();
		buttonGoto01 = new KryptonButton();
		statusStrip = new KryptonStatusStrip();
		labelInformation = new ToolStripStatusLabel();
		kryptonManager = new KryptonManager(components);
		toolStripContainer = new ToolStripContainer();
		toolStripGenerateList = new KryptonToolStrip();
		buttonStart = new ToolStripButton();
		buttonCancel = new ToolStripButton();
		separator2 = new ToolStripSeparator();
		buttonSortOrderAscending = new ToolStripButton();
		buttonSortOrderDescending = new ToolStripButton();
		separator1 = new ToolStripSeparator();
		separator3 = new ToolStripSeparator();
		toolStripProgress = new KryptonToolStrip();
		labelProgress = new ToolStripLabel();
		progressBar = new KryptonProgressBarToolStripItem();
		contextMenuShowControlsInStatusBar = new ContextMenuStrip(components);
		menuItemShowInformationLabel = new ToolStripMenuItem();
		((ISupportInitialize)panelMain).BeginInit();
		panelMain.SuspendLayout();
		((ISupportInitialize)splitContainerMain).BeginInit();
		splitContainerMain.Panel1.SuspendLayout();
		splitContainerMain.Panel2.SuspendLayout();
		splitContainerMain.SuspendLayout();
		((ISupportInitialize)panelSplitterContainerLeft).BeginInit();
		panelSplitterContainerLeft.SuspendLayout();
		((ISupportInitialize)panelSplitterContainerRight).BeginInit();
		panelSplitterContainerRight.SuspendLayout();
		tableLayoutPanel.SuspendLayout();
		contextMenuSaveToFile.SuspendLayout();
		contextMenuCopyToClipboard.SuspendLayout();
		statusStrip.SuspendLayout();
		toolStripContainer.BottomToolStripPanel.SuspendLayout();
		toolStripContainer.ContentPanel.SuspendLayout();
		toolStripContainer.TopToolStripPanel.SuspendLayout();
		toolStripContainer.SuspendLayout();
		toolStripGenerateList.SuspendLayout();
		toolStripProgress.SuspendLayout();
		contextMenuShowControlsInStatusBar.SuspendLayout();
		SuspendLayout();
		// 
		// panelMain
		// 
		panelMain.AccessibleDescription = "Groups the data";
		panelMain.AccessibleName = "Panel";
		panelMain.AccessibleRole = AccessibleRole.Pane;
		panelMain.AutoScroll = true;
		panelMain.Controls.Add(splitContainerMain);
		panelMain.Dock = DockStyle.Fill;
		panelMain.Location = new Point(0, 0);
		panelMain.Name = "panelMain";
		panelMain.PanelBackStyle = PaletteBackStyle.FormMain;
		panelMain.Size = new Size(706, 253);
		panelMain.TabIndex = 0;
		panelMain.TabStop = true;
		panelMain.Text = "panelMain";
		panelMain.Enter += Control_Enter;
		panelMain.Leave += Control_Leave;
		panelMain.MouseEnter += Control_Enter;
		panelMain.MouseLeave += Control_Leave;
		// 
		// splitContainerMain
		// 
		splitContainerMain.AccessibleDescription = "Splits the main content";
		splitContainerMain.AccessibleName = "Split toolStripContainer";
		splitContainerMain.AccessibleRole = AccessibleRole.Grouping;
		splitContainerMain.Dock = DockStyle.Fill;
		splitContainerMain.FixedPanel = FixedPanel.Panel1;
		splitContainerMain.Location = new Point(0, 0);
		splitContainerMain.Name = "splitContainerMain";
		// 
		// splitContainerMain.Panel1
		// 
		splitContainerMain.Panel1.AccessibleDescription = "Split toolStripContainer panel 1";
		splitContainerMain.Panel1.AccessibleName = "Split toolStripContainer panel 1";
		splitContainerMain.Panel1.AccessibleRole = AccessibleRole.Grouping;
		splitContainerMain.Panel1.Controls.Add(panelSplitterContainerLeft);
		// 
		// splitContainerMain.Panel2
		// 
		splitContainerMain.Panel2.AccessibleDescription = "Split toolStripContainer panel 2";
		splitContainerMain.Panel2.AccessibleName = "Split toolStripContainer panel 2";
		splitContainerMain.Panel2.AccessibleRole = AccessibleRole.Grouping;
		splitContainerMain.Panel2.Controls.Add(panelSplitterContainerRight);
		splitContainerMain.Size = new Size(706, 253);
		splitContainerMain.SplitterDistance = 238;
		splitContainerMain.TabIndex = 0;
		splitContainerMain.Enter += Control_Enter;
		splitContainerMain.Leave += Control_Leave;
		splitContainerMain.MouseEnter += Control_Enter;
		splitContainerMain.MouseLeave += Control_Leave;
		// 
		// panelSplitterContainerLeft
		// 
		panelSplitterContainerLeft.AccessibleDescription = "Groups the data";
		panelSplitterContainerLeft.AccessibleName = "Panel";
		panelSplitterContainerLeft.AccessibleRole = AccessibleRole.Pane;
		panelSplitterContainerLeft.Controls.Add(listBox);
		panelSplitterContainerLeft.Dock = DockStyle.Fill;
		panelSplitterContainerLeft.Location = new Point(0, 0);
		panelSplitterContainerLeft.Name = "panelSplitterContainerLeft";
		panelSplitterContainerLeft.PanelBackStyle = PaletteBackStyle.FormMain;
		panelSplitterContainerLeft.Size = new Size(238, 253);
		panelSplitterContainerLeft.TabIndex = 2;
		panelSplitterContainerLeft.TabStop = true;
		panelSplitterContainerLeft.Text = "panelSplitterContainerLeft";
		panelSplitterContainerLeft.Enter += Control_Enter;
		panelSplitterContainerLeft.Leave += Control_Leave;
		panelSplitterContainerLeft.MouseEnter += Control_Enter;
		panelSplitterContainerLeft.MouseLeave += Control_Leave;
		// 
		// listBox
		// 
		listBox.AccessibleDescription = "Lists the terms that can be looked up";
		listBox.AccessibleName = "Terms list";
		listBox.AccessibleRole = AccessibleRole.List;
		listBox.BackStyle = PaletteBackStyle.PanelClient;
		listBox.Dock = DockStyle.Fill;
		listBox.Items.AddRange(new object[] { "Mean anomaly at the epoch", "Argument of the perihelion, J2000.0", "Longitude of the ascending node, J2000.0", "Inclination to the ecliptic, J2000.0", "Orbital eccentricity", "Mean daily motion", "Semi-major axis", "Absolute magnitude, H", "Slope parameter, G", "Number of oppositions", "Number of observations", "r.m.s. residual" });
		listBox.Location = new Point(0, 0);
		listBox.Name = "listBox";
		listBox.Size = new Size(238, 253);
		listBox.TabIndex = 0;
		listBox.ToolTipValues.Description = "Lists the terms that can be looked up.\r\nDouble-click or right-click to copy the information to the clipboard.";
		listBox.ToolTipValues.EnableToolTips = true;
		listBox.ToolTipValues.Heading = "Terms list";
		listBox.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		listBox.Enter += Control_Enter;
		listBox.Leave += Control_Leave;
		listBox.MouseEnter += Control_Enter;
		listBox.MouseLeave += Control_Leave;
		// 
		// panelSplitterContainerRight
		// 
		panelSplitterContainerRight.AccessibleDescription = "Groups the data";
		panelSplitterContainerRight.AccessibleName = "Panel";
		panelSplitterContainerRight.AccessibleRole = AccessibleRole.Pane;
		panelSplitterContainerRight.Controls.Add(tableLayoutPanel);
		panelSplitterContainerRight.Dock = DockStyle.Fill;
		panelSplitterContainerRight.Location = new Point(0, 0);
		panelSplitterContainerRight.Name = "panelSplitterContainerRight";
		panelSplitterContainerRight.PanelBackStyle = PaletteBackStyle.FormMain;
		panelSplitterContainerRight.Size = new Size(464, 253);
		panelSplitterContainerRight.TabIndex = 1;
		panelSplitterContainerRight.TabStop = true;
		panelSplitterContainerRight.Text = "panelSplitterContainerRight";
		panelSplitterContainerRight.Enter += Control_Enter;
		panelSplitterContainerRight.Leave += Control_Leave;
		panelSplitterContainerRight.MouseEnter += Control_Enter;
		panelSplitterContainerRight.MouseLeave += Control_Leave;
		// 
		// tableLayoutPanelEncounterVelocity
		// 
		tableLayoutPanel.AccessibleDescription = "Groups the data";
		tableLayoutPanel.AccessibleName = "Table panel";
		tableLayoutPanel.AccessibleRole = AccessibleRole.Grouping;
		tableLayoutPanel.AutoScroll = true;
		tableLayoutPanel.ColumnCount = 4;
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ContextMenuStrip = contextMenuSaveToFile;
		tableLayoutPanel.Controls.Add(labelGoToObjectHeader, 3, 0);
		tableLayoutPanel.Controls.Add(labelPlaceHeader, 0, 0);
		tableLayoutPanel.Controls.Add(buttonGoto09, 3, 9);
		tableLayoutPanel.Controls.Add(buttonGoto08, 3, 8);
		tableLayoutPanel.Controls.Add(buttonGoto07, 3, 7);
		tableLayoutPanel.Controls.Add(buttonGoto06, 3, 6);
		tableLayoutPanel.Controls.Add(buttonGoto05, 3, 5);
		tableLayoutPanel.Controls.Add(buttonGoto04, 3, 4);
		tableLayoutPanel.Controls.Add(buttonGoto03, 3, 3);
		tableLayoutPanel.Controls.Add(buttonGoto02, 3, 2);
		tableLayoutPanel.Controls.Add(labelPlace10, 0, 10);
		tableLayoutPanel.Controls.Add(labelPlace05, 0, 5);
		tableLayoutPanel.Controls.Add(labelPlace04, 0, 4);
		tableLayoutPanel.Controls.Add(labelPlace03, 0, 3);
		tableLayoutPanel.Controls.Add(labelPlace01, 0, 1);
		tableLayoutPanel.Controls.Add(labelPlace02, 0, 2);
		tableLayoutPanel.Controls.Add(labelPlace06, 0, 6);
		tableLayoutPanel.Controls.Add(labelPlace07, 0, 7);
		tableLayoutPanel.Controls.Add(labelPlace08, 0, 8);
		tableLayoutPanel.Controls.Add(labelPlace09, 0, 9);
		tableLayoutPanel.Controls.Add(labelReadableDesignationHeader, 1, 0);
		tableLayoutPanel.Controls.Add(labelValueHeader, 2, 0);
		tableLayoutPanel.Controls.Add(labelReadableDesignation01, 1, 1);
		tableLayoutPanel.Controls.Add(labelReadableDesignation02, 1, 2);
		tableLayoutPanel.Controls.Add(labelReadableDesignation03, 1, 3);
		tableLayoutPanel.Controls.Add(labelReadableDesignation04, 1, 4);
		tableLayoutPanel.Controls.Add(labelReadableDesignation05, 1, 5);
		tableLayoutPanel.Controls.Add(labelReadableDesignation06, 1, 6);
		tableLayoutPanel.Controls.Add(labelReadableDesignation07, 1, 7);
		tableLayoutPanel.Controls.Add(labelReadableDesignation08, 1, 8);
		tableLayoutPanel.Controls.Add(labelReadableDesignation09, 1, 9);
		tableLayoutPanel.Controls.Add(labelReadableDesignation10, 1, 10);
		tableLayoutPanel.Controls.Add(labelValue01, 2, 1);
		tableLayoutPanel.Controls.Add(labelValue02, 2, 2);
		tableLayoutPanel.Controls.Add(labelValue03, 2, 3);
		tableLayoutPanel.Controls.Add(labelValue04, 2, 4);
		tableLayoutPanel.Controls.Add(labelValue05, 2, 5);
		tableLayoutPanel.Controls.Add(labelValue06, 2, 6);
		tableLayoutPanel.Controls.Add(labelValue07, 2, 7);
		tableLayoutPanel.Controls.Add(labelValue08, 2, 8);
		tableLayoutPanel.Controls.Add(labelValue09, 2, 9);
		tableLayoutPanel.Controls.Add(labelValue10, 2, 10);
		tableLayoutPanel.Controls.Add(buttonGoto10, 3, 10);
		tableLayoutPanel.Controls.Add(buttonGoto01, 3, 1);
		tableLayoutPanel.Dock = DockStyle.Fill;
		tableLayoutPanel.Location = new Point(0, 0);
		tableLayoutPanel.Name = "tableLayoutPanelEncounterVelocity";
		tableLayoutPanel.RowCount = 11;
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
		tableLayoutPanel.Size = new Size(464, 253);
		tableLayoutPanel.TabIndex = 0;
		tableLayoutPanel.Enter += Control_Enter;
		tableLayoutPanel.Leave += Control_Leave;
		tableLayoutPanel.MouseEnter += Control_Enter;
		tableLayoutPanel.MouseLeave += Control_Leave;
		// 
		// contextMenuSaveToFile
		// 
		contextMenuSaveToFile.AccessibleDescription = "Save the list as file";
		contextMenuSaveToFile.AccessibleName = "Save list";
		contextMenuSaveToFile.AccessibleRole = AccessibleRole.MenuPopup;
		contextMenuSaveToFile.AllowClickThrough = true;
		contextMenuSaveToFile.Font = new Font("Segoe UI", 9F);
		contextMenuSaveToFile.Items.AddRange(new ToolStripItem[] { menuItemTextFiles, menuItemWriterDocuments, menuItemSpreadsheetDocuments, menuItemXmlDocuments, menuItemConfigurationFiles, menuItemDatabaseScripts, menuItemPortableDocuments });
		contextMenuSaveToFile.Name = "contextMenuSaveList";
		contextMenuSaveToFile.OwnerItem = dropDownButtonSaveList;
		contextMenuSaveToFile.Size = new Size(202, 158);
		contextMenuSaveToFile.TabStop = true;
		contextMenuSaveToFile.Text = "&Save list";
		contextMenuSaveToFile.Enter += Control_Enter;
		contextMenuSaveToFile.Leave += Control_Leave;
		contextMenuSaveToFile.MouseEnter += Control_Enter;
		contextMenuSaveToFile.MouseLeave += Control_Leave;
		// 
		// menuItemTextFiles
		// 
		menuItemTextFiles.AccessibleDescription = "Saves the list as text file";
		menuItemTextFiles.AccessibleName = "Save as text file";
		menuItemTextFiles.AccessibleRole = AccessibleRole.MenuItem;
		menuItemTextFiles.AutoToolTip = true;
		menuItemTextFiles.DropDownItems.AddRange(new ToolStripItem[] { menuItemSaveAsText, menuItemSaveAsLatex, menuItemSaveAsMarkdown, menuItemSaveAsAsciiDoc, menuItemSaveAsReStructuredText, menuItemSaveAsTextile, menuItemSaveAsTypst });
		menuItemTextFiles.Image = FatcowIcons16px.fatcow_file_extension_txt_16px;
		menuItemTextFiles.Name = "menuItemTextFiles";
		menuItemTextFiles.Size = new Size(201, 22);
		menuItemTextFiles.Text = "&Text files";
		menuItemTextFiles.MouseEnter += Control_Enter;
		menuItemTextFiles.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsText
		// 
		menuItemSaveAsText.AccessibleDescription = "Saves the list as text file";
		menuItemSaveAsText.AccessibleName = "Save as text";
		menuItemSaveAsText.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsText.AutoToolTip = true;
		menuItemSaveAsText.Image = FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsText.Name = "menuItemSaveAsText";
		menuItemSaveAsText.Size = new Size(201, 22);
		menuItemSaveAsText.Text = "Save as &text";
		menuItemSaveAsText.Click += SaveAsText_Click;
		menuItemSaveAsText.MouseEnter += Control_Enter;
		menuItemSaveAsText.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsLatex
		// 
		menuItemSaveAsLatex.AccessibleDescription = "Saves the list as Latex file";
		menuItemSaveAsLatex.AccessibleName = "Save as Latex";
		menuItemSaveAsLatex.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsLatex.AutoToolTip = true;
		menuItemSaveAsLatex.Image = FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsLatex.Name = "menuItemSaveAsLatex";
		menuItemSaveAsLatex.Size = new Size(201, 22);
		menuItemSaveAsLatex.Text = "Save as &Latex";
		menuItemSaveAsLatex.Click += SaveAsLatex_Click;
		menuItemSaveAsLatex.MouseEnter += Control_Enter;
		menuItemSaveAsLatex.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsMarkdown
		// 
		menuItemSaveAsMarkdown.AccessibleDescription = "Saves the list as Markdown file";
		menuItemSaveAsMarkdown.AccessibleName = "Save as Markdown";
		menuItemSaveAsMarkdown.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsMarkdown.AutoToolTip = true;
		menuItemSaveAsMarkdown.Image = FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsMarkdown.Name = "menuItemSaveAsMarkdown";
		menuItemSaveAsMarkdown.Size = new Size(201, 22);
		menuItemSaveAsMarkdown.Text = "Save as &Markdown";
		menuItemSaveAsMarkdown.Click += SaveAsMarkdown_Click;
		menuItemSaveAsMarkdown.MouseEnter += Control_Enter;
		menuItemSaveAsMarkdown.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsAsciiDoc
		// 
		menuItemSaveAsAsciiDoc.AccessibleDescription = "Saves the list as AsciiDoc file";
		menuItemSaveAsAsciiDoc.AccessibleName = "Save as AsciiDoc";
		menuItemSaveAsAsciiDoc.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsAsciiDoc.AutoToolTip = true;
		menuItemSaveAsAsciiDoc.Image = FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsAsciiDoc.Name = "menuItemSaveAsAsciiDoc";
		menuItemSaveAsAsciiDoc.Size = new Size(201, 22);
		menuItemSaveAsAsciiDoc.Text = "Save as &AsciiDoc";
		menuItemSaveAsAsciiDoc.Click += SaveAsAsciiDoc_Click;
		menuItemSaveAsAsciiDoc.MouseEnter += Control_Enter;
		menuItemSaveAsAsciiDoc.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsReStructuredText
		// 
		menuItemSaveAsReStructuredText.AccessibleDescription = "Saves the list as reStructuredText file";
		menuItemSaveAsReStructuredText.AccessibleName = "Save as reStructuredText";
		menuItemSaveAsReStructuredText.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsReStructuredText.AutoToolTip = true;
		menuItemSaveAsReStructuredText.Image = FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsReStructuredText.Name = "menuItemSaveAsReStructuredText";
		menuItemSaveAsReStructuredText.Size = new Size(201, 22);
		menuItemSaveAsReStructuredText.Text = "Save as &reStructuredText";
		menuItemSaveAsReStructuredText.Click += SaveAsReStructuredText_Click;
		menuItemSaveAsReStructuredText.MouseEnter += Control_Enter;
		menuItemSaveAsReStructuredText.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsTextile
		// 
		menuItemSaveAsTextile.AccessibleDescription = "Saves the list as Textile file";
		menuItemSaveAsTextile.AccessibleName = "Save as Textile";
		menuItemSaveAsTextile.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsTextile.AutoToolTip = true;
		menuItemSaveAsTextile.Image = FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsTextile.Name = "menuItemSaveAsTextile";
		menuItemSaveAsTextile.Size = new Size(201, 22);
		menuItemSaveAsTextile.Text = "Save as Te&xtile";
		menuItemSaveAsTextile.Click += SaveAsTextile_Click;
		menuItemSaveAsTextile.MouseEnter += Control_Enter;
		menuItemSaveAsTextile.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsTypst
		// 
		menuItemSaveAsTypst.AccessibleDescription = "Saves the list as Typst file";
		menuItemSaveAsTypst.AccessibleName = "Save as Typst";
		menuItemSaveAsTypst.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsTypst.AutoToolTip = true;
		menuItemSaveAsTypst.Image = FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsTypst.Name = "menuItemSaveAsTypst";
		menuItemSaveAsTypst.Size = new Size(201, 22);
		menuItemSaveAsTypst.Text = "Save as T&ypst";
		menuItemSaveAsTypst.Click += SaveAsTypst_Click;
		menuItemSaveAsTypst.MouseEnter += Control_Enter;
		menuItemSaveAsTypst.MouseLeave += Control_Leave;
		// 
		// menuItemWriterDocuments
		// 
		menuItemWriterDocuments.AccessibleDescription = "Saves the list as writer document";
		menuItemWriterDocuments.AccessibleName = "Save as writer document";
		menuItemWriterDocuments.AccessibleRole = AccessibleRole.MenuItem;
		menuItemWriterDocuments.AutoToolTip = true;
		menuItemWriterDocuments.DropDownItems.AddRange(new ToolStripItem[] { menuItemSaveAsWord, menuItemSaveAsOdt, menuItemSaveAsRtf, menuItemSaveAsAbiword, menuItemSaveAsWps });
		menuItemWriterDocuments.Image = FatcowIcons16px.fatcow_file_extension_doc_16px;
		menuItemWriterDocuments.Name = "menuItemWriterDocuments";
		menuItemWriterDocuments.Size = new Size(201, 22);
		menuItemWriterDocuments.Text = "&Writer documents";
		menuItemWriterDocuments.MouseEnter += Control_Enter;
		menuItemWriterDocuments.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsWord
		// 
		menuItemSaveAsWord.AccessibleDescription = "Saves the list as Word file";
		menuItemSaveAsWord.AccessibleName = "Save as Word";
		menuItemSaveAsWord.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsWord.AutoToolTip = true;
		menuItemSaveAsWord.Image = FatcowIcons16px.fatcow_page_white_word_16px;
		menuItemSaveAsWord.Name = "menuItemSaveAsWord";
		menuItemSaveAsWord.Size = new Size(257, 22);
		menuItemSaveAsWord.Text = "Save as &Word Text (DOCX)";
		menuItemSaveAsWord.Click += SaveAsWord_Click;
		menuItemSaveAsWord.MouseEnter += Control_Enter;
		menuItemSaveAsWord.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsOdt
		// 
		menuItemSaveAsOdt.AccessibleDescription = "Saves the list as ODT file";
		menuItemSaveAsOdt.AccessibleName = "Save as ODT";
		menuItemSaveAsOdt.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsOdt.AutoToolTip = true;
		menuItemSaveAsOdt.Image = FatcowIcons16px.fatcow_page_white_word_16px;
		menuItemSaveAsOdt.Name = "menuItemSaveAsOdt";
		menuItemSaveAsOdt.Size = new Size(257, 22);
		menuItemSaveAsOdt.Text = "Save as &OpenDocument Text (ODT)";
		menuItemSaveAsOdt.Click += SaveAsOdt_Click;
		menuItemSaveAsOdt.MouseEnter += Control_Enter;
		menuItemSaveAsOdt.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsRtf
		// 
		menuItemSaveAsRtf.AccessibleDescription = "Saves the list as RTF file";
		menuItemSaveAsRtf.AccessibleName = "Save as RTF";
		menuItemSaveAsRtf.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsRtf.AutoToolTip = true;
		menuItemSaveAsRtf.Image = FatcowIcons16px.fatcow_page_white_word_16px;
		menuItemSaveAsRtf.Name = "menuItemSaveAsRtf";
		menuItemSaveAsRtf.Size = new Size(257, 22);
		menuItemSaveAsRtf.Text = "Save as &Rich Text Format (RTF)";
		menuItemSaveAsRtf.Click += SaveAsRtf_Click;
		menuItemSaveAsRtf.MouseEnter += Control_Enter;
		menuItemSaveAsRtf.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsAbiword
		// 
		menuItemSaveAsAbiword.AccessibleDescription = "Saves the list as Abiword file";
		menuItemSaveAsAbiword.AccessibleName = "Save as Abiword";
		menuItemSaveAsAbiword.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsAbiword.AutoToolTip = true;
		menuItemSaveAsAbiword.Image = FatcowIcons16px.fatcow_page_white_word_16px;
		menuItemSaveAsAbiword.Name = "menuItemSaveAsAbiword";
		menuItemSaveAsAbiword.Size = new Size(257, 22);
		menuItemSaveAsAbiword.Text = "Save as &Abiword file (ABW)";
		menuItemSaveAsAbiword.Click += SaveAsAbiword_Click;
		menuItemSaveAsAbiword.MouseEnter += Control_Enter;
		menuItemSaveAsAbiword.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsWps
		// 
		menuItemSaveAsWps.AccessibleDescription = "Saves the list as WPS file";
		menuItemSaveAsWps.AccessibleName = "Save as WPS";
		menuItemSaveAsWps.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsWps.AutoToolTip = true;
		menuItemSaveAsWps.Image = FatcowIcons16px.fatcow_page_white_word_16px;
		menuItemSaveAsWps.Name = "menuItemSaveAsWps";
		menuItemSaveAsWps.Size = new Size(257, 22);
		menuItemSaveAsWps.Text = "Save as W&PS Office Writer (WPS)";
		menuItemSaveAsWps.Click += SaveAsWps_Click;
		menuItemSaveAsWps.MouseEnter += Control_Enter;
		menuItemSaveAsWps.MouseLeave += Control_Leave;
		// 
		// menuItemSpreadsheetDocuments
		// 
		menuItemSpreadsheetDocuments.AccessibleDescription = "Saves the list as spreadsheet document";
		menuItemSpreadsheetDocuments.AccessibleName = "Save as spreadsheet document";
		menuItemSpreadsheetDocuments.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSpreadsheetDocuments.AutoToolTip = true;
		menuItemSpreadsheetDocuments.DropDownItems.AddRange(new ToolStripItem[] { menuItemSaveAsExcel, menuItemSaveAsOds, menuItemSaveAsCsv, menuItemSaveAsTsv, menuItemSaveAsPsv, menuItemSaveAsEt });
		menuItemSpreadsheetDocuments.Image = FatcowIcons16px.fatcow_file_extension_xls_16px;
		menuItemSpreadsheetDocuments.Name = "menuItemSpreadsheetDocuments";
		menuItemSpreadsheetDocuments.Size = new Size(201, 22);
		menuItemSpreadsheetDocuments.Text = "&Spreadsheet documents";
		menuItemSpreadsheetDocuments.MouseEnter += Control_Enter;
		menuItemSpreadsheetDocuments.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsExcel
		// 
		menuItemSaveAsExcel.AccessibleDescription = "Saves the list as Excel file";
		menuItemSaveAsExcel.AccessibleName = "Save as Excel";
		menuItemSaveAsExcel.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsExcel.AutoToolTip = true;
		menuItemSaveAsExcel.Image = FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsExcel.Name = "menuItemSaveAsExcel";
		menuItemSaveAsExcel.Size = new Size(301, 22);
		menuItemSaveAsExcel.Text = "Save as &Excel Spreadsheet (XLSX)";
		menuItemSaveAsExcel.Click += SaveAsExcel_Click;
		menuItemSaveAsExcel.MouseEnter += Control_Enter;
		menuItemSaveAsExcel.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsOds
		// 
		menuItemSaveAsOds.AccessibleDescription = "Saves the list as ODS file";
		menuItemSaveAsOds.AccessibleName = "Save as ODS";
		menuItemSaveAsOds.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsOds.AutoToolTip = true;
		menuItemSaveAsOds.Image = FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsOds.Name = "menuItemSaveAsOds";
		menuItemSaveAsOds.Size = new Size(301, 22);
		menuItemSaveAsOds.Text = "Save as &OpenDocument Spreadsheet (ODS)";
		menuItemSaveAsOds.Click += SaveAsOds_Click;
		menuItemSaveAsOds.MouseEnter += Control_Enter;
		menuItemSaveAsOds.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsCsv
		// 
		menuItemSaveAsCsv.AccessibleDescription = "Saves the list as CSV file";
		menuItemSaveAsCsv.AccessibleName = "Save as CSV";
		menuItemSaveAsCsv.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsCsv.AutoToolTip = true;
		menuItemSaveAsCsv.Image = FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsCsv.Name = "menuItemSaveAsCsv";
		menuItemSaveAsCsv.Size = new Size(301, 22);
		menuItemSaveAsCsv.Text = "Save as &Comma separated value (CSV)";
		menuItemSaveAsCsv.Click += SaveAsCsv_Click;
		menuItemSaveAsCsv.MouseEnter += Control_Enter;
		menuItemSaveAsCsv.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsTsv
		// 
		menuItemSaveAsTsv.AccessibleDescription = "Saves the list as TSV file";
		menuItemSaveAsTsv.AccessibleName = "Save as TSV";
		menuItemSaveAsTsv.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsTsv.AutoToolTip = true;
		menuItemSaveAsTsv.Image = FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsTsv.Name = "menuItemSaveAsTsv";
		menuItemSaveAsTsv.Size = new Size(301, 22);
		menuItemSaveAsTsv.Text = "Save as &Tabulator separated value (TSV)";
		menuItemSaveAsTsv.Click += SaveAsTsv_Click;
		menuItemSaveAsTsv.MouseEnter += Control_Enter;
		menuItemSaveAsTsv.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsPsv
		// 
		menuItemSaveAsPsv.AccessibleDescription = "Saves the list as PSV file";
		menuItemSaveAsPsv.AccessibleName = "Save as PSV";
		menuItemSaveAsPsv.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsPsv.AutoToolTip = true;
		menuItemSaveAsPsv.Image = FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsPsv.Name = "menuItemSaveAsPsv";
		menuItemSaveAsPsv.Size = new Size(301, 22);
		menuItemSaveAsPsv.Text = "Save as &Pipe separated value (PSV)";
		menuItemSaveAsPsv.Click += SaveAsPsv_Click;
		menuItemSaveAsPsv.MouseEnter += Control_Enter;
		menuItemSaveAsPsv.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsEt
		// 
		menuItemSaveAsEt.AccessibleDescription = "Saves the list as ET";
		menuItemSaveAsEt.AccessibleName = "Save as ET";
		menuItemSaveAsEt.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsEt.AutoToolTip = true;
		menuItemSaveAsEt.Image = FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsEt.Name = "menuItemSaveAsEt";
		menuItemSaveAsEt.Size = new Size(301, 22);
		menuItemSaveAsEt.Text = "Save as &WPS Office Spreadsheet (ET)";
		menuItemSaveAsEt.Click += SaveAsEt_Click;
		menuItemSaveAsEt.MouseEnter += Control_Enter;
		menuItemSaveAsEt.MouseLeave += Control_Leave;
		// 
		// menuItemXmlDocuments
		// 
		menuItemXmlDocuments.AccessibleDescription = "Saves the list as XML documents";
		menuItemXmlDocuments.AccessibleName = "Save as XML documents";
		menuItemXmlDocuments.AccessibleRole = AccessibleRole.MenuItem;
		menuItemXmlDocuments.AutoToolTip = true;
		menuItemXmlDocuments.DropDownItems.AddRange(new ToolStripItem[] { menuItemSaveAsHtml, menuItemSaveAsXml, menuItemSaveAsDocBook });
		menuItemXmlDocuments.Image = FatcowIcons16px.fatcow_file_extension_bin_16px;
		menuItemXmlDocuments.Name = "menuItemXmlDocuments";
		menuItemXmlDocuments.Size = new Size(201, 22);
		menuItemXmlDocuments.Text = "&XML documents";
		menuItemXmlDocuments.MouseEnter += Control_Enter;
		menuItemXmlDocuments.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsHtml
		// 
		menuItemSaveAsHtml.AccessibleDescription = "Saves the list as HTML file";
		menuItemSaveAsHtml.AccessibleName = "Save as HTML";
		menuItemSaveAsHtml.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsHtml.AutoToolTip = true;
		menuItemSaveAsHtml.Image = FatcowIcons16px.fatcow_page_white_code_16px;
		menuItemSaveAsHtml.Name = "menuItemSaveAsHtml";
		menuItemSaveAsHtml.Size = new Size(163, 22);
		menuItemSaveAsHtml.Text = "Save as &HTML";
		menuItemSaveAsHtml.Click += SaveAsHtml_Click;
		menuItemSaveAsHtml.MouseEnter += Control_Enter;
		menuItemSaveAsHtml.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsXml
		// 
		menuItemSaveAsXml.AccessibleDescription = "Saves the list as XML file";
		menuItemSaveAsXml.AccessibleName = "Save as XML";
		menuItemSaveAsXml.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsXml.AutoToolTip = true;
		menuItemSaveAsXml.Image = FatcowIcons16px.fatcow_page_white_code_16px;
		menuItemSaveAsXml.Name = "menuItemSaveAsXml";
		menuItemSaveAsXml.Size = new Size(163, 22);
		menuItemSaveAsXml.Text = "Save as &XML";
		menuItemSaveAsXml.Click += SaveAsXml_Click;
		menuItemSaveAsXml.MouseEnter += Control_Enter;
		menuItemSaveAsXml.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsDocBook
		// 
		menuItemSaveAsDocBook.AccessibleDescription = "Saves the list as DocBook file";
		menuItemSaveAsDocBook.AccessibleName = "Save as DocBook";
		menuItemSaveAsDocBook.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsDocBook.AutoToolTip = true;
		menuItemSaveAsDocBook.Image = FatcowIcons16px.fatcow_page_white_code_16px;
		menuItemSaveAsDocBook.Name = "menuItemSaveAsDocBook";
		menuItemSaveAsDocBook.Size = new Size(163, 22);
		menuItemSaveAsDocBook.Text = "Save as &DocBook";
		menuItemSaveAsDocBook.Click += SaveAsDocBook_Click;
		menuItemSaveAsDocBook.MouseEnter += Control_Enter;
		menuItemSaveAsDocBook.MouseLeave += Control_Leave;
		// 
		// menuItemConfigurationFiles
		// 
		menuItemConfigurationFiles.AccessibleDescription = "Saves the list as configuration file";
		menuItemConfigurationFiles.AccessibleName = "Save as configuration file";
		menuItemConfigurationFiles.AccessibleRole = AccessibleRole.MenuItem;
		menuItemConfigurationFiles.AutoToolTip = true;
		menuItemConfigurationFiles.DropDownItems.AddRange(new ToolStripItem[] { menuItemSaveAsJson, menuItemSaveAsToml, menuItemSaveAsYaml });
		menuItemConfigurationFiles.Image = FatcowIcons16px.fatcow_file_extension_bat_16px;
		menuItemConfigurationFiles.Name = "menuItemConfigurationFiles";
		menuItemConfigurationFiles.Size = new Size(201, 22);
		menuItemConfigurationFiles.Text = "&Configuration files";
		menuItemConfigurationFiles.MouseEnter += Control_Enter;
		menuItemConfigurationFiles.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsJson
		// 
		menuItemSaveAsJson.AccessibleDescription = "Saves the list as JSON file";
		menuItemSaveAsJson.AccessibleName = "Save as JSON";
		menuItemSaveAsJson.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsJson.AutoToolTip = true;
		menuItemSaveAsJson.Image = FatcowIcons16px.fatcow_page_white_code_red_16px;
		menuItemSaveAsJson.Name = "menuItemSaveAsJson";
		menuItemSaveAsJson.Size = new Size(146, 22);
		menuItemSaveAsJson.Text = "Save as &JSON";
		menuItemSaveAsJson.Click += SaveAsJson_Click;
		menuItemSaveAsJson.MouseEnter += Control_Enter;
		menuItemSaveAsJson.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsToml
		// 
		menuItemSaveAsToml.AccessibleDescription = "Saves the list as TOML file";
		menuItemSaveAsToml.AccessibleName = "Save as TOML";
		menuItemSaveAsToml.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsToml.AutoToolTip = true;
		menuItemSaveAsToml.Image = FatcowIcons16px.fatcow_page_white_code_red_16px;
		menuItemSaveAsToml.Name = "menuItemSaveAsToml";
		menuItemSaveAsToml.Size = new Size(146, 22);
		menuItemSaveAsToml.Text = "Save as &TOML";
		menuItemSaveAsToml.Click += SaveAsToml_Click;
		menuItemSaveAsToml.MouseEnter += Control_Enter;
		menuItemSaveAsToml.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsYaml
		// 
		menuItemSaveAsYaml.AccessibleDescription = "Saves the list as YAML file";
		menuItemSaveAsYaml.AccessibleName = "Save as YAML";
		menuItemSaveAsYaml.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsYaml.AutoToolTip = true;
		menuItemSaveAsYaml.Image = FatcowIcons16px.fatcow_page_white_code_red_16px;
		menuItemSaveAsYaml.Name = "menuItemSaveAsYaml";
		menuItemSaveAsYaml.Size = new Size(146, 22);
		menuItemSaveAsYaml.Text = "Save as &YAML";
		menuItemSaveAsYaml.Click += SaveAsYaml_Click;
		menuItemSaveAsYaml.MouseEnter += Control_Enter;
		menuItemSaveAsYaml.MouseLeave += Control_Leave;
		// 
		// menuItemDatabaseScripts
		// 
		menuItemDatabaseScripts.AccessibleDescription = "Saves the list as database script";
		menuItemDatabaseScripts.AccessibleName = "Save as database script";
		menuItemDatabaseScripts.AccessibleRole = AccessibleRole.MenuItem;
		menuItemDatabaseScripts.AutoToolTip = true;
		menuItemDatabaseScripts.DropDownItems.AddRange(new ToolStripItem[] { menuItemSaveAsSql, menuItemSaveAsSqlite });
		menuItemDatabaseScripts.Image = FatcowIcons16px.fatcow_file_extension_ptb_16px;
		menuItemDatabaseScripts.Name = "menuItemDatabaseScripts";
		menuItemDatabaseScripts.Size = new Size(201, 22);
		menuItemDatabaseScripts.Text = "&Database scripts";
		menuItemDatabaseScripts.MouseEnter += Control_Enter;
		menuItemDatabaseScripts.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsSql
		// 
		menuItemSaveAsSql.AccessibleDescription = "Saves the list as SQL script";
		menuItemSaveAsSql.AccessibleName = "Save as SQL";
		menuItemSaveAsSql.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsSql.AutoToolTip = true;
		menuItemSaveAsSql.Image = FatcowIcons16px.fatcow_page_white_database_16px;
		menuItemSaveAsSql.Name = "menuItemSaveAsSql";
		menuItemSaveAsSql.Size = new Size(168, 22);
		menuItemSaveAsSql.Text = "Save as &SQL script";
		menuItemSaveAsSql.Click += SaveAsSql_Click;
		menuItemSaveAsSql.MouseEnter += Control_Enter;
		menuItemSaveAsSql.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsSqlite
		// 
		menuItemSaveAsSqlite.AccessibleDescription = "Saves the list as SQLite file";
		menuItemSaveAsSqlite.AccessibleName = "Save as SQLite";
		menuItemSaveAsSqlite.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsSqlite.AutoToolTip = true;
		menuItemSaveAsSqlite.Image = FatcowIcons16px.fatcow_page_white_database_16px;
		menuItemSaveAsSqlite.Name = "menuItemSaveAsSqlite";
		menuItemSaveAsSqlite.Size = new Size(168, 22);
		menuItemSaveAsSqlite.Text = "Save as SQ&Lite";
		menuItemSaveAsSqlite.Click += SaveAsSqlite_Click;
		menuItemSaveAsSqlite.MouseEnter += Control_Enter;
		menuItemSaveAsSqlite.MouseLeave += Control_Leave;
		// 
		// menuItemPortableDocuments
		// 
		menuItemPortableDocuments.AccessibleDescription = "Saves the list as portable document";
		menuItemPortableDocuments.AccessibleName = "Save as portable document";
		menuItemPortableDocuments.AccessibleRole = AccessibleRole.MenuItem;
		menuItemPortableDocuments.AutoToolTip = true;
		menuItemPortableDocuments.DropDownItems.AddRange(new ToolStripItem[] { menuItemSaveAsPdf, menuItemSaveAsPostScript, menuItemSaveAsEpub, menuItemSaveAsMobi, menuItemSaveAsXps, menuItemSaveAsFictionBook2, menuItemSaveAsChm });
		menuItemPortableDocuments.Image = FatcowIcons16px.fatcow_file_extension_pdf_16px;
		menuItemPortableDocuments.Name = "menuItemPortableDocuments";
		menuItemPortableDocuments.Size = new Size(201, 22);
		menuItemPortableDocuments.Text = "&Portable documents";
		menuItemPortableDocuments.MouseEnter += Control_Enter;
		menuItemPortableDocuments.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsPdf
		// 
		menuItemSaveAsPdf.AccessibleDescription = "Saves the list as PDF file";
		menuItemSaveAsPdf.AccessibleName = "Save as PDF";
		menuItemSaveAsPdf.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsPdf.AutoToolTip = true;
		menuItemSaveAsPdf.Image = FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsPdf.Name = "menuItemSaveAsPdf";
		menuItemSaveAsPdf.Size = new Size(214, 22);
		menuItemSaveAsPdf.Text = "Save as &PDF";
		menuItemSaveAsPdf.Click += SaveAsPdf_Click;
		menuItemSaveAsPdf.MouseEnter += Control_Enter;
		menuItemSaveAsPdf.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsPostScript
		// 
		menuItemSaveAsPostScript.AccessibleDescription = "Saves the list as PostScript file";
		menuItemSaveAsPostScript.AccessibleName = "Save as PostScript";
		menuItemSaveAsPostScript.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsPostScript.AutoToolTip = true;
		menuItemSaveAsPostScript.Image = FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsPostScript.Name = "menuItemSaveAsPostScript";
		menuItemSaveAsPostScript.Size = new Size(214, 22);
		menuItemSaveAsPostScript.Text = "Save as Post&Script (PS)";
		menuItemSaveAsPostScript.Click += SaveAsPostScript_Click;
		menuItemSaveAsPostScript.MouseEnter += Control_Enter;
		menuItemSaveAsPostScript.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsEpub
		// 
		menuItemSaveAsEpub.AccessibleDescription = "Saves the list as EPUB file";
		menuItemSaveAsEpub.AccessibleName = "Save as EPUB";
		menuItemSaveAsEpub.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsEpub.AutoToolTip = true;
		menuItemSaveAsEpub.Image = FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsEpub.Name = "menuItemSaveAsEpub";
		menuItemSaveAsEpub.Size = new Size(214, 22);
		menuItemSaveAsEpub.Text = "Save as &EPUB";
		menuItemSaveAsEpub.Click += SaveAsEpub_Click;
		menuItemSaveAsEpub.MouseEnter += Control_Enter;
		menuItemSaveAsEpub.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsMobi
		// 
		menuItemSaveAsMobi.AccessibleDescription = "Saves the list as MOBI file";
		menuItemSaveAsMobi.AccessibleName = "Save as MOBI";
		menuItemSaveAsMobi.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsMobi.AutoToolTip = true;
		menuItemSaveAsMobi.Image = FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsMobi.Name = "menuItemSaveAsMobi";
		menuItemSaveAsMobi.Size = new Size(214, 22);
		menuItemSaveAsMobi.Text = "Save as &MOBI";
		menuItemSaveAsMobi.Click += SaveAsMobi_Click;
		menuItemSaveAsMobi.MouseEnter += Control_Enter;
		menuItemSaveAsMobi.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsXps
		// 
		menuItemSaveAsXps.AccessibleDescription = "Saves the list as XPS file";
		menuItemSaveAsXps.AccessibleName = "Save as XPS";
		menuItemSaveAsXps.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsXps.AutoToolTip = true;
		menuItemSaveAsXps.Image = FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsXps.Name = "menuItemSaveAsXps";
		menuItemSaveAsXps.Size = new Size(214, 22);
		menuItemSaveAsXps.Text = "Save as &XPS";
		menuItemSaveAsXps.Click += SaveAsXps_Click;
		menuItemSaveAsXps.MouseEnter += Control_Enter;
		menuItemSaveAsXps.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsFictionBook2
		// 
		menuItemSaveAsFictionBook2.AccessibleDescription = "Saves the list as FictionBook2 file";
		menuItemSaveAsFictionBook2.AccessibleName = "Save as FB2";
		menuItemSaveAsFictionBook2.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsFictionBook2.AutoToolTip = true;
		menuItemSaveAsFictionBook2.Image = FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsFictionBook2.Name = "menuItemSaveAsFictionBook2";
		menuItemSaveAsFictionBook2.Size = new Size(214, 22);
		menuItemSaveAsFictionBook2.Text = "Save as &FictionBook2 (FB2)";
		menuItemSaveAsFictionBook2.Click += SaveAsFictionBook2_Click;
		menuItemSaveAsFictionBook2.MouseEnter += Control_Enter;
		menuItemSaveAsFictionBook2.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsChm
		// 
		menuItemSaveAsChm.AccessibleDescription = "Saves the list as CHM file";
		menuItemSaveAsChm.AccessibleName = "Save as CHM";
		menuItemSaveAsChm.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsChm.AutoToolTip = true;
		menuItemSaveAsChm.Image = FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsChm.Name = "menuItemSaveAsChm";
		menuItemSaveAsChm.Size = new Size(214, 22);
		menuItemSaveAsChm.Text = "Save as &CHM";
		menuItemSaveAsChm.Click += SaveAsChm_Click;
		menuItemSaveAsChm.MouseEnter += Control_Enter;
		menuItemSaveAsChm.MouseLeave += Control_Leave;
		// 
		// dropDownButtonSaveList
		// 
		dropDownButtonSaveList.AccessibleDescription = "Saves the list as file";
		dropDownButtonSaveList.AccessibleName = "Save list";
		dropDownButtonSaveList.AccessibleRole = AccessibleRole.ButtonDropDown;
		dropDownButtonSaveList.DropDown = contextMenuSaveToFile;
		dropDownButtonSaveList.Image = FatcowIcons16px.fatcow_diskette_16px;
		dropDownButtonSaveList.ImageTransparentColor = Color.Magenta;
		dropDownButtonSaveList.Name = "dropDownButtonSaveList";
		dropDownButtonSaveList.Size = new Size(78, 22);
		dropDownButtonSaveList.Text = "&Save list";
		dropDownButtonSaveList.MouseEnter += Control_Enter;
		dropDownButtonSaveList.MouseLeave += Control_Leave;
		// 
		// labelGoToObjectHeader
		// 
		labelGoToObjectHeader.AccessibleDescription = "Shows the go to object header";
		labelGoToObjectHeader.AccessibleName = "Go to object header";
		labelGoToObjectHeader.AccessibleRole = AccessibleRole.StaticText;
		labelGoToObjectHeader.ContextMenuStrip = contextMenuCopyToClipboard;
		labelGoToObjectHeader.Dock = DockStyle.Top;
		labelGoToObjectHeader.LabelStyle = LabelStyle.BoldPanel;
		labelGoToObjectHeader.Location = new Point(220, 0);
		labelGoToObjectHeader.Margin = new Padding(0);
		labelGoToObjectHeader.Name = "labelGoToObjectHeader";
		labelGoToObjectHeader.Size = new Size(244, 20);
		labelGoToObjectHeader.TabIndex = 3;
		labelGoToObjectHeader.ToolTipValues.Description = "Shows the go to object header.";
		labelGoToObjectHeader.ToolTipValues.EnableToolTips = true;
		labelGoToObjectHeader.ToolTipValues.Heading = "Go to object header";
		labelGoToObjectHeader.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelGoToObjectHeader.Values.Text = "Go to object";
		labelGoToObjectHeader.Enter += Control_Enter;
		labelGoToObjectHeader.Leave += Control_Leave;
		labelGoToObjectHeader.MouseDown += Control_MouseDown;
		labelGoToObjectHeader.MouseEnter += Control_Enter;
		labelGoToObjectHeader.MouseLeave += Control_Leave;
		// 
		// contextMenuCopyToClipboard
		// 
		contextMenuCopyToClipboard.AccessibleDescription = "Shows the context menu for copying database information to the clipboard";
		contextMenuCopyToClipboard.AccessibleName = "Context menu for copying database information to the clipboard";
		contextMenuCopyToClipboard.AccessibleRole = AccessibleRole.MenuPopup;
		contextMenuCopyToClipboard.AllowClickThrough = true;
		contextMenuCopyToClipboard.Font = new Font("Segoe UI", 9F);
		contextMenuCopyToClipboard.Items.AddRange(new ToolStripItem[] { menuItemCopyToClipboardInContextMenu });
		contextMenuCopyToClipboard.Name = "contextMenuStrip";
		contextMenuCopyToClipboard.Size = new Size(212, 26);
		contextMenuCopyToClipboard.TabStop = true;
		contextMenuCopyToClipboard.Text = "Copy to clipboard";
		contextMenuCopyToClipboard.Enter += Control_Enter;
		contextMenuCopyToClipboard.Leave += Control_Leave;
		contextMenuCopyToClipboard.MouseEnter += Control_Enter;
		contextMenuCopyToClipboard.MouseLeave += Control_Leave;
		// 
		// menuItemCopyToClipboardInContextMenu
		// 
		menuItemCopyToClipboardInContextMenu.AccessibleDescription = "Copies the text/value to the clipboard";
		menuItemCopyToClipboardInContextMenu.AccessibleName = "Copy to clipboard";
		menuItemCopyToClipboardInContextMenu.AccessibleRole = AccessibleRole.MenuItem;
		menuItemCopyToClipboardInContextMenu.AutoToolTip = true;
		menuItemCopyToClipboardInContextMenu.Image = FatcowIcons16px.fatcow_page_copy_16px;
		menuItemCopyToClipboardInContextMenu.Name = "menuItemCopyToClipboardInContextMenu";
		menuItemCopyToClipboardInContextMenu.ShortcutKeyDisplayString = "Ctrl+C";
		menuItemCopyToClipboardInContextMenu.ShortcutKeys = Keys.Control | Keys.C;
		menuItemCopyToClipboardInContextMenu.Size = new Size(211, 22);
		menuItemCopyToClipboardInContextMenu.Text = "&Copy to clipboard";
		menuItemCopyToClipboardInContextMenu.Click += CopyToClipboard_DoubleClick;
		menuItemCopyToClipboardInContextMenu.MouseEnter += Control_Enter;
		menuItemCopyToClipboardInContextMenu.MouseLeave += Control_Leave;
		// 
		// labelPlaceHeader
		// 
		labelPlaceHeader.AccessibleDescription = "Shows the place header";
		labelPlaceHeader.AccessibleName = "Place header";
		labelPlaceHeader.AccessibleRole = AccessibleRole.StaticText;
		labelPlaceHeader.ContextMenuStrip = contextMenuCopyToClipboard;
		labelPlaceHeader.Dock = DockStyle.Top;
		labelPlaceHeader.LabelStyle = LabelStyle.BoldPanel;
		labelPlaceHeader.Location = new Point(0, 0);
		labelPlaceHeader.Margin = new Padding(0);
		labelPlaceHeader.Name = "labelPlaceHeader";
		labelPlaceHeader.Size = new Size(41, 20);
		labelPlaceHeader.TabIndex = 0;
		labelPlaceHeader.ToolTipValues.Description = "Shows the place header.";
		labelPlaceHeader.ToolTipValues.EnableToolTips = true;
		labelPlaceHeader.ToolTipValues.Heading = "Place header";
		labelPlaceHeader.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelPlaceHeader.Values.Text = "Place";
		labelPlaceHeader.Enter += Control_Enter;
		labelPlaceHeader.Leave += Control_Leave;
		labelPlaceHeader.MouseDown += Control_MouseDown;
		labelPlaceHeader.MouseEnter += Control_Enter;
		labelPlaceHeader.MouseLeave += Control_Leave;
		// 
		// buttonGoto09
		// 
		buttonGoto09.AccessibleDescription = "Goes to the element of the place no. 9";
		buttonGoto09.AccessibleName = "Go to the element of the place no. 9";
		buttonGoto09.AccessibleRole = AccessibleRole.PushButton;
		buttonGoto09.ButtonStyle = ButtonStyle.Form;
		buttonGoto09.Location = new Point(220, 204);
		buttonGoto09.Margin = new Padding(0);
		buttonGoto09.Name = "buttonGoto09";
		buttonGoto09.Size = new Size(69, 23);
		buttonGoto09.TabIndex = 39;
		buttonGoto09.ToolTipValues.Description = "Goes to the element of the place no. 9.";
		buttonGoto09.ToolTipValues.EnableToolTips = true;
		buttonGoto09.ToolTipValues.Heading = "Go to the element of the place no. 9";
		buttonGoto09.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		buttonGoto09.Values.Image = FatcowIcons16px.fatcow_bullet_go_16px;
		buttonGoto09.Values.Text = "Goto";
		buttonGoto09.Click += Goto09_Click;
		buttonGoto09.Enter += Control_Enter;
		buttonGoto09.Leave += Control_Leave;
		buttonGoto09.MouseEnter += Control_Enter;
		buttonGoto09.MouseLeave += Control_Leave;
		// 
		// buttonGoto08
		// 
		buttonGoto08.AccessibleDescription = "Goes to the element of the place no. 8";
		buttonGoto08.AccessibleName = "Go to the element of the place no. 8";
		buttonGoto08.AccessibleRole = AccessibleRole.PushButton;
		buttonGoto08.ButtonStyle = ButtonStyle.Form;
		buttonGoto08.Location = new Point(220, 181);
		buttonGoto08.Margin = new Padding(0);
		buttonGoto08.Name = "buttonGoto08";
		buttonGoto08.Size = new Size(69, 23);
		buttonGoto08.TabIndex = 35;
		buttonGoto08.ToolTipValues.Description = "Goes to the element of the place no. 8.";
		buttonGoto08.ToolTipValues.EnableToolTips = true;
		buttonGoto08.ToolTipValues.Heading = "Go to the element of the place no. 8";
		buttonGoto08.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		buttonGoto08.Values.Image = FatcowIcons16px.fatcow_bullet_go_16px;
		buttonGoto08.Values.Text = "Goto";
		buttonGoto08.Click += Goto08_Click;
		buttonGoto08.Enter += Control_Enter;
		buttonGoto08.Leave += Control_Leave;
		buttonGoto08.MouseEnter += Control_Enter;
		buttonGoto08.MouseLeave += Control_Leave;
		// 
		// buttonGoto07
		// 
		buttonGoto07.AccessibleDescription = "Goes to the element of the place no. 7";
		buttonGoto07.AccessibleName = "Go to the element of the place no. 7";
		buttonGoto07.AccessibleRole = AccessibleRole.PushButton;
		buttonGoto07.ButtonStyle = ButtonStyle.Form;
		buttonGoto07.Location = new Point(220, 158);
		buttonGoto07.Margin = new Padding(0);
		buttonGoto07.Name = "buttonGoto07";
		buttonGoto07.Size = new Size(69, 23);
		buttonGoto07.TabIndex = 31;
		buttonGoto07.ToolTipValues.Description = "Goes to the element of the place no. 7.";
		buttonGoto07.ToolTipValues.EnableToolTips = true;
		buttonGoto07.ToolTipValues.Heading = "Go to the element of the place no. 7";
		buttonGoto07.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		buttonGoto07.Values.Image = FatcowIcons16px.fatcow_bullet_go_16px;
		buttonGoto07.Values.Text = "Goto";
		buttonGoto07.Click += Goto07_Click;
		buttonGoto07.Enter += Control_Enter;
		buttonGoto07.Leave += Control_Leave;
		buttonGoto07.MouseEnter += Control_Enter;
		buttonGoto07.MouseLeave += Control_Leave;
		// 
		// buttonGoto06
		// 
		buttonGoto06.AccessibleDescription = "Goes to the element of the place no. 6";
		buttonGoto06.AccessibleName = "Go to the element of the place no. 6";
		buttonGoto06.AccessibleRole = AccessibleRole.PushButton;
		buttonGoto06.ButtonStyle = ButtonStyle.Form;
		buttonGoto06.Location = new Point(220, 135);
		buttonGoto06.Margin = new Padding(0);
		buttonGoto06.Name = "buttonGoto06";
		buttonGoto06.Size = new Size(69, 23);
		buttonGoto06.TabIndex = 27;
		buttonGoto06.ToolTipValues.Description = "Goes to the element of the place no. 6.";
		buttonGoto06.ToolTipValues.EnableToolTips = true;
		buttonGoto06.ToolTipValues.Heading = "Go to the element of the place no. 6";
		buttonGoto06.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		buttonGoto06.Values.Image = FatcowIcons16px.fatcow_bullet_go_16px;
		buttonGoto06.Values.Text = "Goto";
		buttonGoto06.Click += Goto06_Click;
		buttonGoto06.Enter += Control_Enter;
		buttonGoto06.Leave += Control_Leave;
		buttonGoto06.MouseEnter += Control_Enter;
		buttonGoto06.MouseLeave += Control_Leave;
		// 
		// buttonGoto05
		// 
		buttonGoto05.AccessibleDescription = "Goes to the element of the place no. 5";
		buttonGoto05.AccessibleName = "Go to the element of the place no. 5";
		buttonGoto05.AccessibleRole = AccessibleRole.PushButton;
		buttonGoto05.ButtonStyle = ButtonStyle.Form;
		buttonGoto05.Location = new Point(220, 112);
		buttonGoto05.Margin = new Padding(0);
		buttonGoto05.Name = "buttonGoto05";
		buttonGoto05.Size = new Size(69, 23);
		buttonGoto05.TabIndex = 23;
		buttonGoto05.ToolTipValues.Description = "Goes to the element of the place no. 5.";
		buttonGoto05.ToolTipValues.EnableToolTips = true;
		buttonGoto05.ToolTipValues.Heading = "Go to the element of the place no. 5";
		buttonGoto05.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		buttonGoto05.Values.Image = FatcowIcons16px.fatcow_bullet_go_16px;
		buttonGoto05.Values.Text = "Goto";
		buttonGoto05.Click += Goto05_Click;
		buttonGoto05.Enter += Control_Enter;
		buttonGoto05.Leave += Control_Leave;
		buttonGoto05.MouseEnter += Control_Enter;
		buttonGoto05.MouseLeave += Control_Leave;
		// 
		// buttonGoto04
		// 
		buttonGoto04.AccessibleDescription = "Goes to the element of the place no. 4";
		buttonGoto04.AccessibleName = "Go to the element of the place no. 4";
		buttonGoto04.AccessibleRole = AccessibleRole.PushButton;
		buttonGoto04.ButtonStyle = ButtonStyle.Form;
		buttonGoto04.Location = new Point(220, 89);
		buttonGoto04.Margin = new Padding(0);
		buttonGoto04.Name = "buttonGoto04";
		buttonGoto04.Size = new Size(69, 23);
		buttonGoto04.TabIndex = 19;
		buttonGoto04.ToolTipValues.Description = "Goes to the element of the place no. 4.";
		buttonGoto04.ToolTipValues.EnableToolTips = true;
		buttonGoto04.ToolTipValues.Heading = "Go to the element of the place no. 4";
		buttonGoto04.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		buttonGoto04.Values.Image = FatcowIcons16px.fatcow_bullet_go_16px;
		buttonGoto04.Values.Text = "Goto";
		buttonGoto04.Click += Goto04_Click;
		buttonGoto04.Enter += Control_Enter;
		buttonGoto04.Leave += Control_Leave;
		buttonGoto04.MouseEnter += Control_Enter;
		buttonGoto04.MouseLeave += Control_Leave;
		// 
		// buttonGoto03
		// 
		buttonGoto03.AccessibleDescription = "Goes to the element of the place no. 3";
		buttonGoto03.AccessibleName = "Go to the element of the place no. 3";
		buttonGoto03.AccessibleRole = AccessibleRole.PushButton;
		buttonGoto03.ButtonStyle = ButtonStyle.Form;
		buttonGoto03.Location = new Point(220, 66);
		buttonGoto03.Margin = new Padding(0);
		buttonGoto03.Name = "buttonGoto03";
		buttonGoto03.Size = new Size(69, 23);
		buttonGoto03.TabIndex = 15;
		buttonGoto03.ToolTipValues.Description = "Goes to the element of the place no. 3.";
		buttonGoto03.ToolTipValues.EnableToolTips = true;
		buttonGoto03.ToolTipValues.Heading = "Go to the element of the place no. 3";
		buttonGoto03.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		buttonGoto03.Values.Image = FatcowIcons16px.fatcow_bullet_go_16px;
		buttonGoto03.Values.Text = "Goto";
		buttonGoto03.Click += Goto03_Click;
		buttonGoto03.Enter += Control_Enter;
		buttonGoto03.Leave += Control_Leave;
		buttonGoto03.MouseEnter += Control_Enter;
		buttonGoto03.MouseLeave += Control_Leave;
		// 
		// buttonGoto02
		// 
		buttonGoto02.AccessibleDescription = "Goes to the element of the place no. 2";
		buttonGoto02.AccessibleName = "Go to the element of the place no. 2";
		buttonGoto02.AccessibleRole = AccessibleRole.PushButton;
		buttonGoto02.ButtonStyle = ButtonStyle.Form;
		buttonGoto02.Location = new Point(220, 43);
		buttonGoto02.Margin = new Padding(0);
		buttonGoto02.Name = "buttonGoto02";
		buttonGoto02.Size = new Size(69, 23);
		buttonGoto02.TabIndex = 11;
		buttonGoto02.ToolTipValues.Description = "Goes to the element of the place no. 2.";
		buttonGoto02.ToolTipValues.EnableToolTips = true;
		buttonGoto02.ToolTipValues.Heading = "Go to the element of the place no. 2";
		buttonGoto02.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		buttonGoto02.Values.Image = FatcowIcons16px.fatcow_bullet_go_16px;
		buttonGoto02.Values.Text = "Goto";
		buttonGoto02.Click += Goto02_Click;
		buttonGoto02.Enter += Control_Enter;
		buttonGoto02.Leave += Control_Leave;
		buttonGoto02.MouseEnter += Control_Enter;
		buttonGoto02.MouseLeave += Control_Leave;
		// 
		// labelPlace10
		// 
		labelPlace10.AccessibleDescription = "Shows the record place no. 10";
		labelPlace10.AccessibleName = "Record place no. 10";
		labelPlace10.AccessibleRole = AccessibleRole.StaticText;
		labelPlace10.ContextMenuStrip = contextMenuCopyToClipboard;
		labelPlace10.Dock = DockStyle.Top;
		labelPlace10.LabelStyle = LabelStyle.ItalicPanel;
		labelPlace10.Location = new Point(0, 227);
		labelPlace10.Margin = new Padding(0);
		labelPlace10.Name = "labelPlace10";
		labelPlace10.Size = new Size(41, 20);
		labelPlace10.TabIndex = 40;
		labelPlace10.ToolTipValues.Description = "Shows the record place no. 10.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelPlace10.ToolTipValues.EnableToolTips = true;
		labelPlace10.ToolTipValues.Heading = "Record place no. 10";
		labelPlace10.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelPlace10.Values.Text = "10";
		labelPlace10.Enter += Control_Enter;
		labelPlace10.Leave += Control_Leave;
		labelPlace10.MouseDown += Control_MouseDown;
		labelPlace10.MouseEnter += Control_Enter;
		labelPlace10.MouseLeave += Control_Leave;
		// 
		// labelPlace05
		// 
		labelPlace05.AccessibleDescription = "Shows the record place no. 5";
		labelPlace05.AccessibleName = "Record place no. 5";
		labelPlace05.AccessibleRole = AccessibleRole.StaticText;
		labelPlace05.ContextMenuStrip = contextMenuCopyToClipboard;
		labelPlace05.Dock = DockStyle.Top;
		labelPlace05.LabelStyle = LabelStyle.ItalicPanel;
		labelPlace05.Location = new Point(0, 112);
		labelPlace05.Margin = new Padding(0);
		labelPlace05.Name = "labelPlace05";
		labelPlace05.Size = new Size(41, 20);
		labelPlace05.TabIndex = 20;
		labelPlace05.ToolTipValues.Description = "Shows the record place no. 5.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelPlace05.ToolTipValues.EnableToolTips = true;
		labelPlace05.ToolTipValues.Heading = "Record place no. 5";
		labelPlace05.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelPlace05.Values.Text = "5";
		labelPlace05.Enter += Control_Enter;
		labelPlace05.Leave += Control_Leave;
		labelPlace05.MouseDown += Control_MouseDown;
		labelPlace05.MouseEnter += Control_Enter;
		labelPlace05.MouseLeave += Control_Leave;
		// 
		// labelPlace04
		// 
		labelPlace04.AccessibleDescription = "Shows the record place no. 4";
		labelPlace04.AccessibleName = "Record place no. 4";
		labelPlace04.AccessibleRole = AccessibleRole.StaticText;
		labelPlace04.ContextMenuStrip = contextMenuCopyToClipboard;
		labelPlace04.Dock = DockStyle.Top;
		labelPlace04.LabelStyle = LabelStyle.ItalicPanel;
		labelPlace04.Location = new Point(0, 89);
		labelPlace04.Margin = new Padding(0);
		labelPlace04.Name = "labelPlace04";
		labelPlace04.Size = new Size(41, 20);
		labelPlace04.TabIndex = 16;
		labelPlace04.ToolTipValues.Description = "Shows the record place no. 4.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelPlace04.ToolTipValues.EnableToolTips = true;
		labelPlace04.ToolTipValues.Heading = "Record place no. 4";
		labelPlace04.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelPlace04.Values.Text = "4";
		labelPlace04.Enter += Control_Enter;
		labelPlace04.Leave += Control_Leave;
		labelPlace04.MouseDown += Control_MouseDown;
		labelPlace04.MouseEnter += Control_Enter;
		labelPlace04.MouseLeave += Control_Leave;
		// 
		// labelPlace03
		// 
		labelPlace03.AccessibleDescription = "Shows the record place no. 3";
		labelPlace03.AccessibleName = "Record place no. 3";
		labelPlace03.AccessibleRole = AccessibleRole.StaticText;
		labelPlace03.ContextMenuStrip = contextMenuCopyToClipboard;
		labelPlace03.Dock = DockStyle.Top;
		labelPlace03.LabelStyle = LabelStyle.ItalicPanel;
		labelPlace03.Location = new Point(0, 66);
		labelPlace03.Margin = new Padding(0);
		labelPlace03.Name = "labelPlace03";
		labelPlace03.Size = new Size(41, 20);
		labelPlace03.TabIndex = 12;
		labelPlace03.ToolTipValues.Description = "Shows the record place no. 3.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelPlace03.ToolTipValues.EnableToolTips = true;
		labelPlace03.ToolTipValues.Heading = "Record place no. 3";
		labelPlace03.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelPlace03.Values.Text = "3";
		labelPlace03.Enter += Control_Enter;
		labelPlace03.Leave += Control_Leave;
		labelPlace03.MouseDown += Control_MouseDown;
		labelPlace03.MouseEnter += Control_Enter;
		labelPlace03.MouseLeave += Control_Leave;
		// 
		// labelPlace01
		// 
		labelPlace01.AccessibleDescription = "Shows the record place no.";
		labelPlace01.AccessibleName = "Record place no.";
		labelPlace01.AccessibleRole = AccessibleRole.StaticText;
		labelPlace01.ContextMenuStrip = contextMenuCopyToClipboard;
		labelPlace01.Dock = DockStyle.Top;
		labelPlace01.LabelStyle = LabelStyle.ItalicPanel;
		labelPlace01.Location = new Point(0, 20);
		labelPlace01.Margin = new Padding(0);
		labelPlace01.Name = "labelPlace01";
		labelPlace01.Size = new Size(41, 20);
		labelPlace01.TabIndex = 4;
		labelPlace01.ToolTipValues.Description = "Shows the record place no 1.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelPlace01.ToolTipValues.EnableToolTips = true;
		labelPlace01.ToolTipValues.Heading = "Record place no.";
		labelPlace01.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelPlace01.Values.Text = "1";
		labelPlace01.Enter += Control_Enter;
		labelPlace01.Leave += Control_Leave;
		labelPlace01.MouseDown += Control_MouseDown;
		labelPlace01.MouseEnter += Control_Enter;
		labelPlace01.MouseLeave += Control_Leave;
		// 
		// labelPlace02
		// 
		labelPlace02.AccessibleDescription = "Shows the record place no. 2";
		labelPlace02.AccessibleName = "Record place no. 2";
		labelPlace02.AccessibleRole = AccessibleRole.StaticText;
		labelPlace02.ContextMenuStrip = contextMenuCopyToClipboard;
		labelPlace02.Dock = DockStyle.Top;
		labelPlace02.LabelStyle = LabelStyle.ItalicPanel;
		labelPlace02.Location = new Point(0, 43);
		labelPlace02.Margin = new Padding(0);
		labelPlace02.Name = "labelPlace02";
		labelPlace02.Size = new Size(41, 20);
		labelPlace02.TabIndex = 8;
		labelPlace02.ToolTipValues.Description = "Shows the record place no. 2.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelPlace02.ToolTipValues.EnableToolTips = true;
		labelPlace02.ToolTipValues.Heading = "Record place no. 2";
		labelPlace02.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelPlace02.Values.Text = "2";
		labelPlace02.Enter += Control_Enter;
		labelPlace02.Leave += Control_Leave;
		labelPlace02.MouseDown += Control_MouseDown;
		labelPlace02.MouseEnter += Control_Enter;
		labelPlace02.MouseLeave += Control_Leave;
		// 
		// labelPlace06
		// 
		labelPlace06.AccessibleDescription = "Shows the record place no. 6";
		labelPlace06.AccessibleName = "Record place no. 6";
		labelPlace06.AccessibleRole = AccessibleRole.StaticText;
		labelPlace06.ContextMenuStrip = contextMenuCopyToClipboard;
		labelPlace06.Dock = DockStyle.Top;
		labelPlace06.LabelStyle = LabelStyle.ItalicPanel;
		labelPlace06.Location = new Point(0, 135);
		labelPlace06.Margin = new Padding(0);
		labelPlace06.Name = "labelPlace06";
		labelPlace06.Size = new Size(41, 20);
		labelPlace06.TabIndex = 24;
		labelPlace06.ToolTipValues.Description = "Shows the record place no. 6.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelPlace06.ToolTipValues.EnableToolTips = true;
		labelPlace06.ToolTipValues.Heading = "Record place no. 6";
		labelPlace06.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelPlace06.Values.Text = "6";
		labelPlace06.Enter += Control_Enter;
		labelPlace06.Leave += Control_Leave;
		labelPlace06.MouseDown += Control_MouseDown;
		labelPlace06.MouseEnter += Control_Enter;
		labelPlace06.MouseLeave += Control_Leave;
		// 
		// labelPlace07
		// 
		labelPlace07.AccessibleDescription = "Shows the record place no. 7";
		labelPlace07.AccessibleName = "Record place no. 7";
		labelPlace07.AccessibleRole = AccessibleRole.StaticText;
		labelPlace07.ContextMenuStrip = contextMenuCopyToClipboard;
		labelPlace07.Dock = DockStyle.Top;
		labelPlace07.LabelStyle = LabelStyle.ItalicPanel;
		labelPlace07.Location = new Point(0, 158);
		labelPlace07.Margin = new Padding(0);
		labelPlace07.Name = "labelPlace07";
		labelPlace07.Size = new Size(41, 20);
		labelPlace07.TabIndex = 28;
		labelPlace07.ToolTipValues.Description = "Shows the record place no. 7.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelPlace07.ToolTipValues.EnableToolTips = true;
		labelPlace07.ToolTipValues.Heading = "Record place no. 7";
		labelPlace07.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelPlace07.Values.Text = "7";
		labelPlace07.Enter += Control_Enter;
		labelPlace07.Leave += Control_Leave;
		labelPlace07.MouseDown += Control_MouseDown;
		labelPlace07.MouseEnter += Control_Enter;
		labelPlace07.MouseLeave += Control_Leave;
		// 
		// labelPlace08
		// 
		labelPlace08.AccessibleDescription = "Shows the record place no. 8";
		labelPlace08.AccessibleName = "Record place no. 8";
		labelPlace08.AccessibleRole = AccessibleRole.StaticText;
		labelPlace08.ContextMenuStrip = contextMenuCopyToClipboard;
		labelPlace08.Dock = DockStyle.Top;
		labelPlace08.LabelStyle = LabelStyle.ItalicPanel;
		labelPlace08.Location = new Point(0, 181);
		labelPlace08.Margin = new Padding(0);
		labelPlace08.Name = "labelPlace08";
		labelPlace08.Size = new Size(41, 20);
		labelPlace08.TabIndex = 32;
		labelPlace08.ToolTipValues.Description = "Shows the record place no. 8.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelPlace08.ToolTipValues.EnableToolTips = true;
		labelPlace08.ToolTipValues.Heading = "Record place no. 8";
		labelPlace08.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelPlace08.Values.Text = "8";
		labelPlace08.Enter += Control_Enter;
		labelPlace08.Leave += Control_Leave;
		labelPlace08.MouseDown += Control_MouseDown;
		labelPlace08.MouseEnter += Control_Enter;
		labelPlace08.MouseLeave += Control_Leave;
		// 
		// labelPlace09
		// 
		labelPlace09.AccessibleDescription = "Shows the record place no. 9";
		labelPlace09.AccessibleName = "Record place no. 9";
		labelPlace09.AccessibleRole = AccessibleRole.StaticText;
		labelPlace09.ContextMenuStrip = contextMenuCopyToClipboard;
		labelPlace09.Dock = DockStyle.Top;
		labelPlace09.LabelStyle = LabelStyle.ItalicPanel;
		labelPlace09.Location = new Point(0, 204);
		labelPlace09.Margin = new Padding(0);
		labelPlace09.Name = "labelPlace09";
		labelPlace09.Size = new Size(41, 20);
		labelPlace09.TabIndex = 36;
		labelPlace09.ToolTipValues.Description = "Shows the record place no. 9.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelPlace09.ToolTipValues.EnableToolTips = true;
		labelPlace09.ToolTipValues.Heading = "Record place no. 9";
		labelPlace09.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelPlace09.Values.Text = "9";
		labelPlace09.Enter += Control_Enter;
		labelPlace09.Leave += Control_Leave;
		labelPlace09.MouseDown += Control_MouseDown;
		labelPlace09.MouseEnter += Control_Enter;
		labelPlace09.MouseLeave += Control_Leave;
		// 
		// labelReadableDesignationHeader
		// 
		labelReadableDesignationHeader.AccessibleDescription = "Shows the readable designation header";
		labelReadableDesignationHeader.AccessibleName = "Readable designation header";
		labelReadableDesignationHeader.AccessibleRole = AccessibleRole.StaticText;
		labelReadableDesignationHeader.ContextMenuStrip = contextMenuCopyToClipboard;
		labelReadableDesignationHeader.Dock = DockStyle.Top;
		labelReadableDesignationHeader.LabelStyle = LabelStyle.BoldPanel;
		labelReadableDesignationHeader.Location = new Point(41, 0);
		labelReadableDesignationHeader.Margin = new Padding(0);
		labelReadableDesignationHeader.Name = "labelReadableDesignationHeader";
		labelReadableDesignationHeader.Size = new Size(136, 20);
		labelReadableDesignationHeader.TabIndex = 1;
		labelReadableDesignationHeader.ToolTipValues.Description = "Shows the readable designation header.";
		labelReadableDesignationHeader.ToolTipValues.EnableToolTips = true;
		labelReadableDesignationHeader.ToolTipValues.Heading = "Readable designation header";
		labelReadableDesignationHeader.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelReadableDesignationHeader.Values.Text = "Readable designation";
		labelReadableDesignationHeader.Enter += Control_Enter;
		labelReadableDesignationHeader.Leave += Control_Leave;
		labelReadableDesignationHeader.MouseDown += Control_MouseDown;
		labelReadableDesignationHeader.MouseEnter += Control_Enter;
		labelReadableDesignationHeader.MouseLeave += Control_Leave;
		// 
		// labelValueHeader
		// 
		labelValueHeader.AccessibleDescription = "Shows the value header";
		labelValueHeader.AccessibleName = "Value header";
		labelValueHeader.AccessibleRole = AccessibleRole.StaticText;
		labelValueHeader.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueHeader.Dock = DockStyle.Top;
		labelValueHeader.LabelStyle = LabelStyle.BoldPanel;
		labelValueHeader.Location = new Point(177, 0);
		labelValueHeader.Margin = new Padding(0);
		labelValueHeader.Name = "labelValueHeader";
		labelValueHeader.Size = new Size(43, 20);
		labelValueHeader.TabIndex = 2;
		labelValueHeader.ToolTipValues.Description = "Shows the value header.";
		labelValueHeader.ToolTipValues.EnableToolTips = true;
		labelValueHeader.ToolTipValues.Heading = "Value header";
		labelValueHeader.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueHeader.Values.Text = "Value";
		labelValueHeader.Enter += Control_Enter;
		labelValueHeader.Leave += Control_Leave;
		labelValueHeader.MouseDown += Control_MouseDown;
		labelValueHeader.MouseEnter += Control_Enter;
		labelValueHeader.MouseLeave += Control_Leave;
		// 
		// labelReadableDesignation01
		// 
		labelReadableDesignation01.AccessibleDescription = "Shows the readable designation no. 1";
		labelReadableDesignation01.AccessibleName = "Readable designation no. 1";
		labelReadableDesignation01.AccessibleRole = AccessibleRole.StaticText;
		labelReadableDesignation01.ContextMenuStrip = contextMenuCopyToClipboard;
		labelReadableDesignation01.Dock = DockStyle.Top;
		labelReadableDesignation01.Location = new Point(41, 20);
		labelReadableDesignation01.Margin = new Padding(0);
		labelReadableDesignation01.Name = "labelReadableDesignation01";
		labelReadableDesignation01.Size = new Size(136, 20);
		labelReadableDesignation01.TabIndex = 5;
		labelReadableDesignation01.ToolTipValues.Description = "Shows the readable designation of place no. 1.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelReadableDesignation01.ToolTipValues.EnableToolTips = true;
		labelReadableDesignation01.ToolTipValues.Heading = "Readable designation no. 1";
		labelReadableDesignation01.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelReadableDesignation01.Values.Text = "-";
		labelReadableDesignation01.DoubleClick += CopyToClipboard_DoubleClick;
		labelReadableDesignation01.Enter += Control_Enter;
		labelReadableDesignation01.Leave += Control_Leave;
		labelReadableDesignation01.MouseDown += Control_MouseDown;
		labelReadableDesignation01.MouseEnter += Control_Enter;
		labelReadableDesignation01.MouseLeave += Control_Leave;
		// 
		// labelReadableDesignation02
		// 
		labelReadableDesignation02.AccessibleDescription = "Shows the readable designation no. 2";
		labelReadableDesignation02.AccessibleName = "Readable designation no. 2";
		labelReadableDesignation02.AccessibleRole = AccessibleRole.StaticText;
		labelReadableDesignation02.ContextMenuStrip = contextMenuCopyToClipboard;
		labelReadableDesignation02.Dock = DockStyle.Top;
		labelReadableDesignation02.Location = new Point(41, 43);
		labelReadableDesignation02.Margin = new Padding(0);
		labelReadableDesignation02.Name = "labelReadableDesignation02";
		labelReadableDesignation02.Size = new Size(136, 20);
		labelReadableDesignation02.TabIndex = 9;
		labelReadableDesignation02.ToolTipValues.Description = "Shows the readable designation of place no. 2.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelReadableDesignation02.ToolTipValues.EnableToolTips = true;
		labelReadableDesignation02.ToolTipValues.Heading = "Readable designation no. 2";
		labelReadableDesignation02.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelReadableDesignation02.Values.Text = "-";
		labelReadableDesignation02.DoubleClick += CopyToClipboard_DoubleClick;
		labelReadableDesignation02.Enter += Control_Enter;
		labelReadableDesignation02.Leave += Control_Leave;
		labelReadableDesignation02.MouseDown += Control_MouseDown;
		labelReadableDesignation02.MouseEnter += Control_Enter;
		labelReadableDesignation02.MouseLeave += Control_Leave;
		// 
		// labelReadableDesignation03
		// 
		labelReadableDesignation03.AccessibleDescription = "Shows the readable designation no. 3";
		labelReadableDesignation03.AccessibleName = "Readable designation no. 3";
		labelReadableDesignation03.AccessibleRole = AccessibleRole.StaticText;
		labelReadableDesignation03.ContextMenuStrip = contextMenuCopyToClipboard;
		labelReadableDesignation03.Dock = DockStyle.Top;
		labelReadableDesignation03.Location = new Point(41, 66);
		labelReadableDesignation03.Margin = new Padding(0);
		labelReadableDesignation03.Name = "labelReadableDesignation03";
		labelReadableDesignation03.Size = new Size(136, 20);
		labelReadableDesignation03.TabIndex = 13;
		labelReadableDesignation03.ToolTipValues.Description = "Shows the readable designation of place no. 3.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelReadableDesignation03.ToolTipValues.EnableToolTips = true;
		labelReadableDesignation03.ToolTipValues.Heading = "Readable designation no. 3";
		labelReadableDesignation03.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelReadableDesignation03.Values.Text = "-";
		labelReadableDesignation03.DoubleClick += CopyToClipboard_DoubleClick;
		labelReadableDesignation03.Enter += Control_Enter;
		labelReadableDesignation03.Leave += Control_Leave;
		labelReadableDesignation03.MouseDown += Control_MouseDown;
		labelReadableDesignation03.MouseEnter += Control_Enter;
		labelReadableDesignation03.MouseLeave += Control_Leave;
		// 
		// labelReadableDesignation04
		// 
		labelReadableDesignation04.AccessibleDescription = "Shows the readable designation no. 4";
		labelReadableDesignation04.AccessibleName = "Readable designation no. 4";
		labelReadableDesignation04.AccessibleRole = AccessibleRole.StaticText;
		labelReadableDesignation04.ContextMenuStrip = contextMenuCopyToClipboard;
		labelReadableDesignation04.Dock = DockStyle.Top;
		labelReadableDesignation04.Location = new Point(41, 89);
		labelReadableDesignation04.Margin = new Padding(0);
		labelReadableDesignation04.Name = "labelReadableDesignation04";
		labelReadableDesignation04.Size = new Size(136, 20);
		labelReadableDesignation04.TabIndex = 17;
		labelReadableDesignation04.ToolTipValues.Description = "Shows the readable designation of place no. 4.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelReadableDesignation04.ToolTipValues.EnableToolTips = true;
		labelReadableDesignation04.ToolTipValues.Heading = "Readable designation no. 4";
		labelReadableDesignation04.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelReadableDesignation04.Values.Text = "-";
		labelReadableDesignation04.DoubleClick += CopyToClipboard_DoubleClick;
		labelReadableDesignation04.Enter += Control_Enter;
		labelReadableDesignation04.Leave += Control_Leave;
		labelReadableDesignation04.MouseDown += Control_MouseDown;
		labelReadableDesignation04.MouseEnter += Control_Enter;
		labelReadableDesignation04.MouseLeave += Control_Leave;
		// 
		// labelReadableDesignation05
		// 
		labelReadableDesignation05.AccessibleDescription = "Shows the readable designation no. 5";
		labelReadableDesignation05.AccessibleName = "Readable designation no. 5";
		labelReadableDesignation05.AccessibleRole = AccessibleRole.StaticText;
		labelReadableDesignation05.ContextMenuStrip = contextMenuCopyToClipboard;
		labelReadableDesignation05.Dock = DockStyle.Top;
		labelReadableDesignation05.Location = new Point(41, 112);
		labelReadableDesignation05.Margin = new Padding(0);
		labelReadableDesignation05.Name = "labelReadableDesignation05";
		labelReadableDesignation05.Size = new Size(136, 20);
		labelReadableDesignation05.TabIndex = 21;
		labelReadableDesignation05.ToolTipValues.Description = "Shows the readable designation of place no. 5.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelReadableDesignation05.ToolTipValues.EnableToolTips = true;
		labelReadableDesignation05.ToolTipValues.Heading = "Readable designation no. 5";
		labelReadableDesignation05.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelReadableDesignation05.Values.Text = "-";
		labelReadableDesignation05.DoubleClick += CopyToClipboard_DoubleClick;
		labelReadableDesignation05.Enter += Control_Enter;
		labelReadableDesignation05.Leave += Control_Leave;
		labelReadableDesignation05.MouseDown += Control_MouseDown;
		labelReadableDesignation05.MouseEnter += Control_Enter;
		labelReadableDesignation05.MouseLeave += Control_Leave;
		// 
		// labelReadableDesignation06
		// 
		labelReadableDesignation06.AccessibleDescription = "Shows the readable designation no. 6";
		labelReadableDesignation06.AccessibleName = "Readable designation no. 6";
		labelReadableDesignation06.AccessibleRole = AccessibleRole.StaticText;
		labelReadableDesignation06.ContextMenuStrip = contextMenuCopyToClipboard;
		labelReadableDesignation06.Dock = DockStyle.Top;
		labelReadableDesignation06.Location = new Point(41, 135);
		labelReadableDesignation06.Margin = new Padding(0);
		labelReadableDesignation06.Name = "labelReadableDesignation06";
		labelReadableDesignation06.Size = new Size(136, 20);
		labelReadableDesignation06.TabIndex = 25;
		labelReadableDesignation06.ToolTipValues.Description = "Shows the readable designation of place no. 6.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelReadableDesignation06.ToolTipValues.EnableToolTips = true;
		labelReadableDesignation06.ToolTipValues.Heading = "Readable designation no. 6";
		labelReadableDesignation06.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelReadableDesignation06.Values.Text = "-";
		labelReadableDesignation06.DoubleClick += CopyToClipboard_DoubleClick;
		labelReadableDesignation06.Enter += Control_Enter;
		labelReadableDesignation06.Leave += Control_Leave;
		labelReadableDesignation06.MouseDown += Control_MouseDown;
		labelReadableDesignation06.MouseEnter += Control_Enter;
		labelReadableDesignation06.MouseLeave += Control_Leave;
		// 
		// labelReadableDesignation07
		// 
		labelReadableDesignation07.AccessibleDescription = "Shows the readable designation no. 7";
		labelReadableDesignation07.AccessibleName = "Readable designation no. 7";
		labelReadableDesignation07.AccessibleRole = AccessibleRole.StaticText;
		labelReadableDesignation07.ContextMenuStrip = contextMenuCopyToClipboard;
		labelReadableDesignation07.Dock = DockStyle.Top;
		labelReadableDesignation07.Location = new Point(41, 158);
		labelReadableDesignation07.Margin = new Padding(0);
		labelReadableDesignation07.Name = "labelReadableDesignation07";
		labelReadableDesignation07.Size = new Size(136, 20);
		labelReadableDesignation07.TabIndex = 29;
		labelReadableDesignation07.ToolTipValues.Description = "Shows the readable designation of place no. 7.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelReadableDesignation07.ToolTipValues.EnableToolTips = true;
		labelReadableDesignation07.ToolTipValues.Heading = "Readable designation no. 7";
		labelReadableDesignation07.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelReadableDesignation07.Values.Text = "-";
		labelReadableDesignation07.DoubleClick += CopyToClipboard_DoubleClick;
		labelReadableDesignation07.Enter += Control_Enter;
		labelReadableDesignation07.Leave += Control_Leave;
		labelReadableDesignation07.MouseDown += Control_MouseDown;
		labelReadableDesignation07.MouseEnter += Control_Enter;
		labelReadableDesignation07.MouseLeave += Control_Leave;
		// 
		// labelReadableDesignation08
		// 
		labelReadableDesignation08.AccessibleDescription = "Shows the readable designation no. 8";
		labelReadableDesignation08.AccessibleName = "Readable designation no. 8";
		labelReadableDesignation08.AccessibleRole = AccessibleRole.StaticText;
		labelReadableDesignation08.ContextMenuStrip = contextMenuCopyToClipboard;
		labelReadableDesignation08.Dock = DockStyle.Top;
		labelReadableDesignation08.Location = new Point(41, 181);
		labelReadableDesignation08.Margin = new Padding(0);
		labelReadableDesignation08.Name = "labelReadableDesignation08";
		labelReadableDesignation08.Size = new Size(136, 20);
		labelReadableDesignation08.TabIndex = 33;
		labelReadableDesignation08.ToolTipValues.Description = "Shows the readable designation of place no. 8.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelReadableDesignation08.ToolTipValues.EnableToolTips = true;
		labelReadableDesignation08.ToolTipValues.Heading = "Readable designation no. 8";
		labelReadableDesignation08.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelReadableDesignation08.Values.Text = "-";
		labelReadableDesignation08.DoubleClick += CopyToClipboard_DoubleClick;
		labelReadableDesignation08.Enter += Control_Enter;
		labelReadableDesignation08.Leave += Control_Leave;
		labelReadableDesignation08.MouseDown += Control_MouseDown;
		labelReadableDesignation08.MouseEnter += Control_Enter;
		labelReadableDesignation08.MouseLeave += Control_Leave;
		// 
		// labelReadableDesignation09
		// 
		labelReadableDesignation09.AccessibleDescription = "Shows the readable designation no. 9";
		labelReadableDesignation09.AccessibleName = "Readable designation no. 9";
		labelReadableDesignation09.AccessibleRole = AccessibleRole.StaticText;
		labelReadableDesignation09.ContextMenuStrip = contextMenuCopyToClipboard;
		labelReadableDesignation09.Dock = DockStyle.Top;
		labelReadableDesignation09.Location = new Point(41, 204);
		labelReadableDesignation09.Margin = new Padding(0);
		labelReadableDesignation09.Name = "labelReadableDesignation09";
		labelReadableDesignation09.Size = new Size(136, 20);
		labelReadableDesignation09.TabIndex = 37;
		labelReadableDesignation09.ToolTipValues.Description = "Shows the readable designation of place no. 9.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelReadableDesignation09.ToolTipValues.EnableToolTips = true;
		labelReadableDesignation09.ToolTipValues.Heading = "Readable designation no. 9";
		labelReadableDesignation09.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelReadableDesignation09.Values.Text = "-";
		labelReadableDesignation09.DoubleClick += CopyToClipboard_DoubleClick;
		labelReadableDesignation09.Enter += Control_Enter;
		labelReadableDesignation09.Leave += Control_Leave;
		labelReadableDesignation09.MouseDown += Control_MouseDown;
		labelReadableDesignation09.MouseEnter += Control_Enter;
		labelReadableDesignation09.MouseLeave += Control_Leave;
		// 
		// labelReadableDesignation10
		// 
		labelReadableDesignation10.AccessibleDescription = "Shows the readable designation no. 10";
		labelReadableDesignation10.AccessibleName = "Readable designation no. 10";
		labelReadableDesignation10.AccessibleRole = AccessibleRole.StaticText;
		labelReadableDesignation10.ContextMenuStrip = contextMenuCopyToClipboard;
		labelReadableDesignation10.Dock = DockStyle.Top;
		labelReadableDesignation10.Location = new Point(41, 227);
		labelReadableDesignation10.Margin = new Padding(0);
		labelReadableDesignation10.Name = "labelReadableDesignation10";
		labelReadableDesignation10.Size = new Size(136, 20);
		labelReadableDesignation10.TabIndex = 41;
		labelReadableDesignation10.ToolTipValues.Description = "Shows the readable designation of place no. 10.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelReadableDesignation10.ToolTipValues.EnableToolTips = true;
		labelReadableDesignation10.ToolTipValues.Heading = "Readable designation no. 10";
		labelReadableDesignation10.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelReadableDesignation10.Values.Text = "-";
		labelReadableDesignation10.DoubleClick += CopyToClipboard_DoubleClick;
		labelReadableDesignation10.Enter += Control_Enter;
		labelReadableDesignation10.Leave += Control_Leave;
		labelReadableDesignation10.MouseDown += Control_MouseDown;
		labelReadableDesignation10.MouseEnter += Control_Enter;
		labelReadableDesignation10.MouseLeave += Control_Leave;
		// 
		// labelValue01
		// 
		labelValue01.AccessibleDescription = "Shows the value no. 1";
		labelValue01.AccessibleName = "Value no. 1";
		labelValue01.AccessibleRole = AccessibleRole.StaticText;
		labelValue01.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValue01.Dock = DockStyle.Top;
		labelValue01.Location = new Point(177, 20);
		labelValue01.Margin = new Padding(0);
		labelValue01.Name = "labelValue01";
		labelValue01.Size = new Size(43, 20);
		labelValue01.TabIndex = 6;
		labelValue01.ToolTipValues.Description = "Shows the value of place  no. 1.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValue01.ToolTipValues.EnableToolTips = true;
		labelValue01.ToolTipValues.Heading = "Value no. 1";
		labelValue01.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValue01.Values.Text = "-";
		labelValue01.DoubleClick += CopyToClipboard_DoubleClick;
		labelValue01.Enter += Control_Enter;
		labelValue01.Leave += Control_Leave;
		labelValue01.MouseDown += Control_MouseDown;
		labelValue01.MouseEnter += Control_Enter;
		labelValue01.MouseLeave += Control_Leave;
		// 
		// labelValue02
		// 
		labelValue02.AccessibleDescription = "Shows the value no. 2";
		labelValue02.AccessibleName = "Value no. 2";
		labelValue02.AccessibleRole = AccessibleRole.StaticText;
		labelValue02.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValue02.Dock = DockStyle.Top;
		labelValue02.Location = new Point(177, 43);
		labelValue02.Margin = new Padding(0);
		labelValue02.Name = "labelValue02";
		labelValue02.Size = new Size(43, 20);
		labelValue02.TabIndex = 10;
		labelValue02.ToolTipValues.Description = "Shows the value of place no. 2.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValue02.ToolTipValues.EnableToolTips = true;
		labelValue02.ToolTipValues.Heading = "Value no. 2";
		labelValue02.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValue02.Values.Text = "-";
		labelValue02.DoubleClick += CopyToClipboard_DoubleClick;
		labelValue02.Enter += Control_Enter;
		labelValue02.Leave += Control_Leave;
		labelValue02.MouseDown += Control_MouseDown;
		labelValue02.MouseEnter += Control_Enter;
		labelValue02.MouseLeave += Control_Leave;
		// 
		// labelValue03
		// 
		labelValue03.AccessibleDescription = "Shows the value no. 3";
		labelValue03.AccessibleName = "Value no. 3";
		labelValue03.AccessibleRole = AccessibleRole.StaticText;
		labelValue03.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValue03.Dock = DockStyle.Top;
		labelValue03.Location = new Point(177, 66);
		labelValue03.Margin = new Padding(0);
		labelValue03.Name = "labelValue03";
		labelValue03.Size = new Size(43, 20);
		labelValue03.TabIndex = 14;
		labelValue03.ToolTipValues.Description = "Shows the value of place no. 3.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValue03.ToolTipValues.EnableToolTips = true;
		labelValue03.ToolTipValues.Heading = "Value no. 3";
		labelValue03.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValue03.Values.Text = "-";
		labelValue03.DoubleClick += CopyToClipboard_DoubleClick;
		labelValue03.Enter += Control_Enter;
		labelValue03.Leave += Control_Leave;
		labelValue03.MouseDown += Control_MouseDown;
		labelValue03.MouseEnter += Control_Enter;
		labelValue03.MouseLeave += Control_Leave;
		// 
		// labelValue04
		// 
		labelValue04.AccessibleDescription = "Shows the value no. 4";
		labelValue04.AccessibleName = "Value no. 4";
		labelValue04.AccessibleRole = AccessibleRole.StaticText;
		labelValue04.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValue04.Dock = DockStyle.Top;
		labelValue04.Location = new Point(177, 89);
		labelValue04.Margin = new Padding(0);
		labelValue04.Name = "labelValue04";
		labelValue04.Size = new Size(43, 20);
		labelValue04.TabIndex = 18;
		labelValue04.ToolTipValues.Description = "Shows the value of place no. 4.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValue04.ToolTipValues.EnableToolTips = true;
		labelValue04.ToolTipValues.Heading = "Value no. 4";
		labelValue04.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValue04.Values.Text = "-";
		labelValue04.DoubleClick += CopyToClipboard_DoubleClick;
		labelValue04.Enter += Control_Enter;
		labelValue04.Leave += Control_Leave;
		labelValue04.MouseDown += Control_MouseDown;
		labelValue04.MouseEnter += Control_Enter;
		labelValue04.MouseLeave += Control_Leave;
		// 
		// labelValue05
		// 
		labelValue05.AccessibleDescription = "Shows the value no. 5";
		labelValue05.AccessibleName = "Value no. 5";
		labelValue05.AccessibleRole = AccessibleRole.StaticText;
		labelValue05.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValue05.Dock = DockStyle.Top;
		labelValue05.Location = new Point(177, 112);
		labelValue05.Margin = new Padding(0);
		labelValue05.Name = "labelValue05";
		labelValue05.Size = new Size(43, 20);
		labelValue05.TabIndex = 22;
		labelValue05.ToolTipValues.Description = "Shows the value of place no. 5.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValue05.ToolTipValues.EnableToolTips = true;
		labelValue05.ToolTipValues.Heading = "Value no. 5";
		labelValue05.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValue05.Values.Text = "-";
		labelValue05.DoubleClick += CopyToClipboard_DoubleClick;
		labelValue05.Enter += Control_Enter;
		labelValue05.Leave += Control_Leave;
		labelValue05.MouseDown += Control_MouseDown;
		labelValue05.MouseEnter += Control_Enter;
		labelValue05.MouseLeave += Control_Leave;
		// 
		// labelValue06
		// 
		labelValue06.AccessibleDescription = "Shows the value no. 6";
		labelValue06.AccessibleName = "Value no. 6";
		labelValue06.AccessibleRole = AccessibleRole.StaticText;
		labelValue06.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValue06.Dock = DockStyle.Top;
		labelValue06.Location = new Point(177, 135);
		labelValue06.Margin = new Padding(0);
		labelValue06.Name = "labelValue06";
		labelValue06.Size = new Size(43, 20);
		labelValue06.TabIndex = 26;
		labelValue06.ToolTipValues.Description = "Shows the value of place no. 6.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValue06.ToolTipValues.EnableToolTips = true;
		labelValue06.ToolTipValues.Heading = "Value no. 6";
		labelValue06.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValue06.Values.Text = "-";
		labelValue06.DoubleClick += CopyToClipboard_DoubleClick;
		labelValue06.Enter += Control_Enter;
		labelValue06.Leave += Control_Leave;
		labelValue06.MouseDown += Control_MouseDown;
		labelValue06.MouseEnter += Control_Enter;
		labelValue06.MouseLeave += Control_Leave;
		// 
		// labelValue07
		// 
		labelValue07.AccessibleDescription = "Shows the value no. 7";
		labelValue07.AccessibleName = "Value no. 7";
		labelValue07.AccessibleRole = AccessibleRole.StaticText;
		labelValue07.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValue07.Dock = DockStyle.Top;
		labelValue07.Location = new Point(177, 158);
		labelValue07.Margin = new Padding(0);
		labelValue07.Name = "labelValue07";
		labelValue07.Size = new Size(43, 20);
		labelValue07.TabIndex = 30;
		labelValue07.ToolTipValues.Description = "Shows the value of place no. 7.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValue07.ToolTipValues.EnableToolTips = true;
		labelValue07.ToolTipValues.Heading = "Value no. 7";
		labelValue07.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValue07.Values.Text = "-";
		labelValue07.DoubleClick += CopyToClipboard_DoubleClick;
		labelValue07.Enter += Control_Enter;
		labelValue07.Leave += Control_Leave;
		labelValue07.MouseDown += Control_MouseDown;
		labelValue07.MouseEnter += Control_Enter;
		labelValue07.MouseLeave += Control_Leave;
		// 
		// labelValue08
		// 
		labelValue08.AccessibleDescription = "Shows the value no. 8";
		labelValue08.AccessibleName = "Value no. 8";
		labelValue08.AccessibleRole = AccessibleRole.StaticText;
		labelValue08.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValue08.Dock = DockStyle.Top;
		labelValue08.Location = new Point(177, 181);
		labelValue08.Margin = new Padding(0);
		labelValue08.Name = "labelValue08";
		labelValue08.Size = new Size(43, 20);
		labelValue08.TabIndex = 34;
		labelValue08.ToolTipValues.Description = "Shows the value of place no. 8.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValue08.ToolTipValues.EnableToolTips = true;
		labelValue08.ToolTipValues.Heading = "Value no. 8";
		labelValue08.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValue08.Values.Text = "-";
		labelValue08.DoubleClick += CopyToClipboard_DoubleClick;
		labelValue08.Enter += Control_Enter;
		labelValue08.Leave += Control_Leave;
		labelValue08.MouseDown += Control_MouseDown;
		labelValue08.MouseEnter += Control_Enter;
		labelValue08.MouseLeave += Control_Leave;
		// 
		// labelValue09
		// 
		labelValue09.AccessibleDescription = "Shows the value no. 9";
		labelValue09.AccessibleName = "Value no. 9";
		labelValue09.AccessibleRole = AccessibleRole.StaticText;
		labelValue09.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValue09.Dock = DockStyle.Top;
		labelValue09.Location = new Point(177, 204);
		labelValue09.Margin = new Padding(0);
		labelValue09.Name = "labelValue09";
		labelValue09.Size = new Size(43, 20);
		labelValue09.TabIndex = 38;
		labelValue09.ToolTipValues.Description = "Shows the value of place no. 9.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValue09.ToolTipValues.EnableToolTips = true;
		labelValue09.ToolTipValues.Heading = "Value no. 9";
		labelValue09.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValue09.Values.Text = "-";
		labelValue09.DoubleClick += CopyToClipboard_DoubleClick;
		labelValue09.Enter += Control_Enter;
		labelValue09.Leave += Control_Leave;
		labelValue09.MouseDown += Control_MouseDown;
		labelValue09.MouseEnter += Control_Enter;
		labelValue09.MouseLeave += Control_Leave;
		// 
		// labelValue10
		// 
		labelValue10.AccessibleDescription = "Shows the value no. 10";
		labelValue10.AccessibleName = "Value no. 10";
		labelValue10.AccessibleRole = AccessibleRole.StaticText;
		labelValue10.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValue10.Dock = DockStyle.Top;
		labelValue10.Location = new Point(177, 227);
		labelValue10.Margin = new Padding(0);
		labelValue10.Name = "labelValue10";
		labelValue10.Size = new Size(43, 20);
		labelValue10.TabIndex = 42;
		labelValue10.ToolTipValues.Description = "Shows the value of place no. 10.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValue10.ToolTipValues.EnableToolTips = true;
		labelValue10.ToolTipValues.Heading = "Value no. 10";
		labelValue10.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValue10.Values.Text = "-";
		labelValue10.DoubleClick += CopyToClipboard_DoubleClick;
		labelValue10.Enter += Control_Enter;
		labelValue10.Leave += Control_Leave;
		labelValue10.MouseDown += Control_MouseDown;
		labelValue10.MouseEnter += Control_Enter;
		labelValue10.MouseLeave += Control_Leave;
		// 
		// buttonGoto10
		// 
		buttonGoto10.AccessibleDescription = "Goes to the element of the place no. 10";
		buttonGoto10.AccessibleName = "Go to the element of the place no. 10";
		buttonGoto10.AccessibleRole = AccessibleRole.PushButton;
		buttonGoto10.ButtonStyle = ButtonStyle.Form;
		buttonGoto10.Location = new Point(220, 227);
		buttonGoto10.Margin = new Padding(0);
		buttonGoto10.Name = "buttonGoto10";
		buttonGoto10.Size = new Size(69, 23);
		buttonGoto10.TabIndex = 43;
		buttonGoto10.ToolTipValues.Description = "Goes to the element of the place no. 10.";
		buttonGoto10.ToolTipValues.EnableToolTips = true;
		buttonGoto10.ToolTipValues.Heading = "Go to the element of the place no. 10";
		buttonGoto10.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		buttonGoto10.Values.Image = FatcowIcons16px.fatcow_bullet_go_16px;
		buttonGoto10.Values.Text = "Goto";
		buttonGoto10.Click += Goto10_Click;
		buttonGoto10.Enter += Control_Enter;
		buttonGoto10.Leave += Control_Leave;
		buttonGoto10.MouseEnter += Control_Enter;
		buttonGoto10.MouseLeave += Control_Leave;
		// 
		// buttonGoto01
		// 
		buttonGoto01.AccessibleDescription = "Goes to the element of the place no. 1";
		buttonGoto01.AccessibleName = "Go to the element of the place no. 1";
		buttonGoto01.AccessibleRole = AccessibleRole.PushButton;
		buttonGoto01.ButtonStyle = ButtonStyle.Form;
		buttonGoto01.Location = new Point(220, 20);
		buttonGoto01.Margin = new Padding(0);
		buttonGoto01.Name = "buttonGoto01";
		buttonGoto01.Size = new Size(69, 23);
		buttonGoto01.TabIndex = 7;
		buttonGoto01.ToolTipValues.Description = "Goes to the element of the place no. 1.";
		buttonGoto01.ToolTipValues.EnableToolTips = true;
		buttonGoto01.ToolTipValues.Heading = "Go to the element of the place no. 1";
		buttonGoto01.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		buttonGoto01.Values.Image = FatcowIcons16px.fatcow_bullet_go_16px;
		buttonGoto01.Values.Text = "Goto";
		buttonGoto01.Click += Goto01_Click;
		buttonGoto01.Enter += Control_Enter;
		buttonGoto01.Leave += Control_Leave;
		buttonGoto01.MouseEnter += Control_Enter;
		buttonGoto01.MouseLeave += Control_Leave;
		// 
		// statusStrip
		// 
		statusStrip.AccessibleDescription = "Shows some information";
		statusStrip.AccessibleName = "Status bar with some information";
		statusStrip.AccessibleRole = AccessibleRole.StatusBar;
		statusStrip.AllowClickThrough = true;
		statusStrip.AllowItemReorder = true;
		statusStrip.ContextMenuStrip = contextMenuCopyToClipboard;
		statusStrip.Dock = DockStyle.None;
		statusStrip.Font = new Font("Segoe UI", 9F);
		statusStrip.Items.AddRange(new ToolStripItem[] { labelInformation });
		statusStrip.Location = new Point(0, 0);
		statusStrip.Name = "statusStrip";
		statusStrip.Padding = new Padding(1, 0, 16, 0);
		statusStrip.RenderMode = ToolStripRenderMode.ManagerRenderMode;
		statusStrip.ShowItemToolTips = true;
		statusStrip.Size = new Size(706, 22);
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
		// kryptonManager
		// 
		kryptonManager.GlobalPaletteMode = PaletteMode.Global;
		// 
		// toolStripContainer
		// 
		// 
		// toolStripContainer.BottomToolStripPanel
		// 
		toolStripContainer.BottomToolStripPanel.Controls.Add(statusStrip);
		// 
		// toolStripContainer.ContentPanel
		// 
		toolStripContainer.ContentPanel.Controls.Add(panelMain);
		toolStripContainer.ContentPanel.Size = new Size(706, 253);
		toolStripContainer.Dock = DockStyle.Fill;
		toolStripContainer.Location = new Point(0, 0);
		toolStripContainer.Name = "toolStripContainer";
		toolStripContainer.Size = new Size(706, 325);
		toolStripContainer.TabIndex = 4;
		toolStripContainer.Text = "toolStripContainer";
		// 
		// toolStripContainer.TopToolStripPanel
		// 
		toolStripContainer.TopToolStripPanel.Controls.Add(toolStripGenerateList);
		toolStripContainer.TopToolStripPanel.Controls.Add(toolStripProgress);
		toolStripContainer.Enter += Control_Enter;
		toolStripContainer.Leave += Control_Leave;
		toolStripContainer.MouseEnter += Control_Enter;
		toolStripContainer.MouseLeave += Control_Leave;
		// 
		// toolStripGenerateList
		// 
		toolStripGenerateList.AccessibleDescription = "Toolbar of generating list";
		toolStripGenerateList.AccessibleName = "Toolbar of generating list";
		toolStripGenerateList.AccessibleRole = AccessibleRole.ToolBar;
		toolStripGenerateList.AllowClickThrough = true;
		toolStripGenerateList.AllowItemReorder = true;
		toolStripGenerateList.Dock = DockStyle.None;
		toolStripGenerateList.Font = new Font("Segoe UI", 9F);
		toolStripGenerateList.Items.AddRange(new ToolStripItem[] { buttonStart, buttonCancel, separator2, buttonSortOrderAscending, buttonSortOrderDescending, separator1, separator3, dropDownButtonSaveList });
		toolStripGenerateList.Location = new Point(0, 0);
		toolStripGenerateList.Name = "toolStripGenerateList";
		toolStripGenerateList.Size = new Size(706, 25);
		toolStripGenerateList.Stretch = true;
		toolStripGenerateList.TabIndex = 0;
		toolStripGenerateList.TabStop = true;
		toolStripGenerateList.Text = "Toolbar of generating list";
		toolStripGenerateList.Enter += Control_Enter;
		toolStripGenerateList.Leave += Control_Leave;
		toolStripGenerateList.MouseEnter += Control_Enter;
		toolStripGenerateList.MouseLeave += Control_Leave;
		// 
		// buttonStart
		// 
		buttonStart.AccessibleDescription = "Detects the records";
		buttonStart.AccessibleName = "Detect the records";
		buttonStart.AccessibleRole = AccessibleRole.PushButton;
		buttonStart.Image = FatcowIcons16px.fatcow_resultset_next_16px;
		buttonStart.ImageTransparentColor = Color.Magenta;
		buttonStart.Name = "buttonStart";
		buttonStart.Size = new Size(51, 22);
		buttonStart.Text = "&Start";
		buttonStart.Click += Start_Click;
		buttonStart.MouseEnter += Control_Enter;
		buttonStart.MouseLeave += Control_Leave;
		// 
		// buttonCancel
		// 
		buttonCancel.AccessibleDescription = "Cancels the record detection scan";
		buttonCancel.AccessibleName = "Cancel scan";
		buttonCancel.AccessibleRole = AccessibleRole.PushButton;
		buttonCancel.Image = FatcowIcons16px.fatcow_cancel_16px;
		buttonCancel.ImageTransparentColor = Color.Magenta;
		buttonCancel.Name = "buttonCancel";
		buttonCancel.Size = new Size(63, 22);
		buttonCancel.Text = "&Cancel";
		buttonCancel.Click += Cancel_Click;
		buttonCancel.MouseEnter += Control_Enter;
		buttonCancel.MouseLeave += Control_Leave;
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
		// buttonSortOrderAscending
		// 
		buttonSortOrderAscending.AccessibleDescription = "Selects the ascending sort order";
		buttonSortOrderAscending.AccessibleName = "Ascending sort order";
		buttonSortOrderAscending.AccessibleRole = AccessibleRole.PushButton;
		buttonSortOrderAscending.Checked = true;
		buttonSortOrderAscending.CheckOnClick = true;
		buttonSortOrderAscending.CheckState = CheckState.Checked;
		buttonSortOrderAscending.Image = FatcowIcons16px.fatcow_sort_ascending_16px;
		buttonSortOrderAscending.ImageTransparentColor = Color.Magenta;
		buttonSortOrderAscending.Name = "buttonSortOrderAscending";
		buttonSortOrderAscending.Size = new Size(83, 22);
		buttonSortOrderAscending.Text = "&Ascending";
		buttonSortOrderAscending.Click += SetAscendingSortOrder_Click;
		buttonSortOrderAscending.MouseEnter += Control_Enter;
		buttonSortOrderAscending.MouseLeave += Control_Leave;
		// 
		// buttonSortOrderDescending
		// 
		buttonSortOrderDescending.AccessibleDescription = "Selects the descending sort order";
		buttonSortOrderDescending.AccessibleName = "Descending sort order";
		buttonSortOrderDescending.AccessibleRole = AccessibleRole.PushButton;
		buttonSortOrderDescending.CheckOnClick = true;
		buttonSortOrderDescending.Image = FatcowIcons16px.fatcow_sort_descending_16px;
		buttonSortOrderDescending.ImageTransparentColor = Color.Magenta;
		buttonSortOrderDescending.Name = "buttonSortOrderDescending";
		buttonSortOrderDescending.Size = new Size(89, 22);
		buttonSortOrderDescending.Text = "&Descending";
		buttonSortOrderDescending.Click += SetDescendingSortOrder_Click;
		buttonSortOrderDescending.MouseEnter += Control_Enter;
		buttonSortOrderDescending.MouseLeave += Control_Leave;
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
		// separator3
		// 
		separator3.AccessibleDescription = "Just a separator";
		separator3.AccessibleName = "Just a separator";
		separator3.AccessibleRole = AccessibleRole.Separator;
		separator3.Name = "separator3";
		separator3.Size = new Size(6, 25);
		separator3.MouseEnter += Control_Enter;
		separator3.MouseLeave += Control_Leave;
		// 
		// toolStripProgress
		// 
		toolStripProgress.AccessibleDescription = "Toolbar of progress";
		toolStripProgress.AccessibleName = "Toolbar of progress";
		toolStripProgress.AccessibleRole = AccessibleRole.ToolBar;
		toolStripProgress.AllowClickThrough = true;
		toolStripProgress.AllowItemReorder = true;
		toolStripProgress.Dock = DockStyle.None;
		toolStripProgress.Font = new Font("Segoe UI", 9F);
		toolStripProgress.Items.AddRange(new ToolStripItem[] { labelProgress, progressBar });
		toolStripProgress.Location = new Point(0, 25);
		toolStripProgress.Name = "toolStripProgress";
		toolStripProgress.Size = new Size(706, 25);
		toolStripProgress.Stretch = true;
		toolStripProgress.TabIndex = 1;
		toolStripProgress.TabStop = true;
		toolStripProgress.Text = "Toolbar of progress";
		toolStripProgress.Enter += Control_Enter;
		toolStripProgress.Leave += Control_Leave;
		toolStripProgress.MouseEnter += Control_Enter;
		toolStripProgress.MouseLeave += Control_Leave;
		// 
		// labelProgress
		// 
		labelProgress.AccessibleDescription = "Shows the progress of of the record detection";
		labelProgress.AccessibleName = "Loading progress";
		labelProgress.AccessibleRole = AccessibleRole.StaticText;
		labelProgress.AutoToolTip = true;
		labelProgress.Name = "labelProgress";
		labelProgress.Size = new Size(52, 22);
		labelProgress.Text = "Pro&gress";
		labelProgress.MouseEnter += Control_Enter;
		labelProgress.MouseLeave += Control_Leave;
		// 
		// progressBar
		// 
		progressBar.AccessibleDescription = "Shows the progress status of the record detection";
		progressBar.AccessibleName = "Loading progress";
		progressBar.AccessibleRole = AccessibleRole.ProgressBar;
		progressBar.AutoToolTip = true;
		progressBar.Name = "progressBar";
		progressBar.Size = new Size(400, 22);
		progressBar.Enter += Control_Enter;
		progressBar.Leave += Control_Leave;
		progressBar.MouseEnter += Control_Enter;
		progressBar.MouseLeave += Control_Leave;
		progressBar.UseValueAsText = true;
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
		// RecordsTop10Form
		// 
		AccessibleDescription = "Shows the top ten records";
		AccessibleName = "Top ten records";
		AccessibleRole = AccessibleRole.Dialog;
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		AutoScroll = true;
		ClientSize = new Size(706, 325);
		Controls.Add(toolStripContainer);
		Icon = (Icon)resources.GetObject("$this.Icon");
		Margin = new Padding(4, 3, 4, 3);
		Name = "RecordsTop10Form";
		SizeGripStyle = SizeGripStyle.Hide;
		StartPosition = FormStartPosition.CenterScreen;
		Text = "Top ten records";
		FormClosing += RecordsTop10Form_FormClosing;
		Load += RecordsTop10Form_Load;
		Enter += Control_Enter;
		Leave += Control_Leave;
		MouseEnter += Control_Enter;
		MouseLeave += Control_Leave;
		((ISupportInitialize)panelMain).EndInit();
		panelMain.ResumeLayout(false);
		splitContainerMain.Panel1.ResumeLayout(false);
		splitContainerMain.Panel2.ResumeLayout(false);
		((ISupportInitialize)splitContainerMain).EndInit();
		splitContainerMain.ResumeLayout(false);
		((ISupportInitialize)panelSplitterContainerLeft).EndInit();
		panelSplitterContainerLeft.ResumeLayout(false);
		((ISupportInitialize)panelSplitterContainerRight).EndInit();
		panelSplitterContainerRight.ResumeLayout(false);
		tableLayoutPanel.ResumeLayout(false);
		tableLayoutPanel.PerformLayout();
		contextMenuSaveToFile.ResumeLayout(false);
		contextMenuCopyToClipboard.ResumeLayout(false);
		statusStrip.ResumeLayout(false);
		statusStrip.PerformLayout();
		toolStripContainer.BottomToolStripPanel.ResumeLayout(false);
		toolStripContainer.BottomToolStripPanel.PerformLayout();
		toolStripContainer.ContentPanel.ResumeLayout(false);
		toolStripContainer.TopToolStripPanel.ResumeLayout(false);
		toolStripContainer.TopToolStripPanel.PerformLayout();
		toolStripContainer.ResumeLayout(false);
		toolStripContainer.PerformLayout();
		toolStripGenerateList.ResumeLayout(false);
		toolStripGenerateList.PerformLayout();
		toolStripProgress.ResumeLayout(false);
		toolStripProgress.PerformLayout();
		contextMenuShowControlsInStatusBar.ResumeLayout(false);
		ResumeLayout(false);
	}

	#endregion

	/// <summary>Gets or sets the context menu for saving the file.</summary>
	/// <remarks>This field is used to represent the context menu that provides options for saving the list in various formats.</remarks>
	private ContextMenuStrip contextMenuSaveToFile;

	/// <summary>Gets or sets the context menu that controls which elements are shown in the status bar.</summary>
	/// <remarks>This field is used to represent the context menu that allows users to show or hide specific controls in the status bar.</remarks>
	private ContextMenuStrip contextMenuShowControlsInStatusBar;

	/// <summary>Provides a context menu for copying content to the clipboard.</summary>
	private ContextMenuStrip contextMenuCopyToClipboard;

	/// <summary>Represents the button that navigates to the tenth top 10 record.</summary>
	private KryptonButton buttonGoto10;

	/// <summary>Represents the button that navigates to the ninth top 10 record.</summary>
	private KryptonButton buttonGoto09;

	/// <summary>Represents the button that navigates to the eighth top 10 record.</summary>
	private KryptonButton buttonGoto08;

	/// <summary>Represents the button that navigates to the seventh top 10 record.</summary>
	private KryptonButton buttonGoto07;

	/// <summary>Represents the button that navigates to the sixth top 10 record.</summary>
	private KryptonButton buttonGoto06;

	/// <summary>Represents the button that navigates to the fifth top 10 record.</summary>
	private KryptonButton buttonGoto05;

	/// <summary>Represents the button that navigates to the fourth top 10 record.</summary>
	private KryptonButton buttonGoto04;

	/// <summary>Represents the button that navigates to the third top 10 record.</summary>
	private KryptonButton buttonGoto03;

	/// <summary>Represents the button that navigates to the second top 10 record.</summary>
	private KryptonButton buttonGoto02;

	/// <summary>Represents the button that navigates to the first top 10 record.</summary>
	private KryptonButton buttonGoto01;
	
	/// <summary>Gets or sets the label that displays the place header.</summary>
	private KryptonLabel labelPlaceHeader;
	
	/// <summary>Gets or sets the label that displays the go-to-object header.</summary>
	private KryptonLabel labelGoToObjectHeader;
	
	/// <summary>Represents the label for place 01.</summary>
	private KryptonLabel labelPlace01;

	/// <summary>Represents the label for place 02.</summary>
	private KryptonLabel labelPlace02;

	/// <summary>Represents the label for place 03.</summary>
	private KryptonLabel labelPlace03;

	/// <summary>Represents the label for place 04.</summary>
	private KryptonLabel labelPlace04;

	/// <summary>Represents the label for place 05.</summary>
	private KryptonLabel labelPlace05;

	/// <summary>Represents the label for place 06.</summary>
	private KryptonLabel labelPlace06;

	/// <summary>Represents the label for place 07.</summary>
	private KryptonLabel labelPlace07;

	/// <summary>Represents the label for place 08.</summary>
	private KryptonLabel labelPlace08;

	/// <summary>Represents the label for place 09.</summary>
	private KryptonLabel labelPlace09;

	/// <summary>Represents the label for place 10.</summary>
	private KryptonLabel labelPlace10;
	
	/// <summary>Gets or sets the label that displays the readable designation header.</summary>
	private KryptonLabel labelReadableDesignationHeader;
	
	/// <summary>Represents the label that displays the value header.</summary>
	private KryptonLabel labelValueHeader;
	
	/// <summary>Represents the label for the readable designation of the first record.</summary>
	private KryptonLabel labelReadableDesignation01;

	/// <summary>Represents the label for the readable designation of the second record.</summary>
	private KryptonLabel labelReadableDesignation02;

	/// <summary>Represents the label for the readable designation of the third record.</summary>
	private KryptonLabel labelReadableDesignation03;

	/// <summary>Represents the label for the readable designation of the four record.</summary>
	private KryptonLabel labelReadableDesignation04;

	/// <summary>Represents the label for the readable designation of the fifth record.</summary>
	private KryptonLabel labelReadableDesignation05;

	/// <summary>Represents the label for the readable designation of the sixth record.</summary>
	private KryptonLabel labelReadableDesignation06;

	/// <summary>Represents the label for the readable designation of the seventh record.</summary>
	private KryptonLabel labelReadableDesignation07;

	/// <summary>Represents the label for the readable designation of the eighth record.</summary>
	private KryptonLabel labelReadableDesignation08;

	/// <summary>Represents the label for the readable designation of the ninth record.</summary>
	private KryptonLabel labelReadableDesignation09;

	/// <summary>Represents the label for the readable designation of the tenth record.</summary>
	private KryptonLabel labelReadableDesignation10;

	/// <summary>Represents the label for the value of the first record.</summary>
	private KryptonLabel labelValue01;

	/// <summary>Represents the label for the value of the second record.</summary>
	private KryptonLabel labelValue02;

	/// <summary>Represents the label for the value of the third record.</summary>
	private KryptonLabel labelValue03;

	/// <summary>Represents the label for the value of the fourth record.</summary>
	private KryptonLabel labelValue04;

	/// <summary>Represents the label for the value of the fifth record.</summary>
	private KryptonLabel labelValue05;

	/// <summary>Represents the label for the value of the sixth record.</summary>
	private KryptonLabel labelValue06;

	/// <summary>Represents the label for the value of the seventh record.</summary>
	private KryptonLabel labelValue07;

	/// <summary>Represents the label for the value of the eighth record.</summary>
	private KryptonLabel labelValue08;

	/// <summary>Represents the label for the value of the ninth record.</summary>
	private KryptonLabel labelValue09;

	/// <summary>Represents the label for the value of the tenth record.</summary>
	private KryptonLabel labelValue10;
	
	/// <summary>Gets or sets the Krypton list box used to display records.</summary>
	private KryptonListBox listBox;
	
	/// <summary>Represents the Krypton panel used for the left splitter container.</summary>
	private KryptonPanel panelSplitterContainerLeft;

	/// <summary>Represents the Krypton panel used for the right splitter container.</summary>
	private KryptonPanel panelSplitterContainerRight;
	
	/// <summary>The main Krypton panel.</summary>
	private KryptonPanel panelMain;

	/// <summary>Manages Krypton theme and visual style settings for the form.</summary>
	/// <remarks>This field is used to represent the KryptonManager component that manages the visual style and theme of the form.</remarks>
	private KryptonManager kryptonManager;
	
	/// <summary>Represents the progress bar tool strip item.</summary>
	private KryptonProgressBarToolStripItem progressBar;

	/// <summary>The status strip displayed at the bottom of the form.</summary>
	/// <remarks>This field is used to represent the status strip that displays information and status messages at the bottom of the form.</remarks>
	private KryptonStatusStrip statusStrip;

	/// <summary>The table layout panel that arranges controls in the form.</summary>
	private KryptonTableLayoutPanel tableLayoutPanel;
	
	/// <summary>Represents the tool strip used to generate a list.</summary>
	private KryptonToolStrip toolStripGenerateList;
	
	/// <summary>Gets or sets the tool strip used to display progress.</summary>
	private KryptonToolStrip toolStripProgress;
	
	/// <summary>Represents the main split container for organizing the form's primary panes.</summary>
	private SplitContainer splitContainerMain;
	
	/// <summary>Gets or sets the button that starts the operation.</summary>
	private ToolStripButton buttonStart;
	
	/// <summary>Gets or sets the tool strip button that cancels the current operation.</summary>
	private ToolStripButton buttonCancel;
	
	/// <summary>Gets or sets the tool strip button used to sort records in ascending order.</summary>
	private ToolStripButton buttonSortOrderAscending;
	
	/// <summary>Represents the tool strip button that selects descending sort order.</summary>
	private ToolStripButton buttonSortOrderDescending;

	/// <summary>Gets or sets the container that provides tool strip layout and hosting.</summary>
	/// <remarks>This field is used to represent the container that hosts the tool strip and manages its layout.</remarks>
	private ToolStripContainer toolStripContainer;

	/// <summary>The drop-down button for saving lists in the toolbar.</summary>
	/// <remarks>This field is used to represent the drop-down button that provides options for saving the list in various formats.</remarks>
	private ToolStripDropDownButton dropDownButtonSaveList;
	
	/// <summary>Displays progress status in the application.</summary>
	private ToolStripLabel labelProgress;

	/// <summary>Gets or sets the menu item that copies the selected value to the clipboard from the context menu.</summary>
	private ToolStripMenuItem menuItemCopyToClipboardInContextMenu;

	/// <summary>Represents the menu item used to access text-file options.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to access options related to text files.</remarks>
	private ToolStripMenuItem menuItemTextFiles;

	/// <summary>Gets or sets the menu item used to save data in text format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in text format.</remarks>
	private ToolStripMenuItem menuItemSaveAsText;

	/// <summary>Gets or sets the menu item used to save data in LaTeX format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in LaTeX format.</remarks>
	private ToolStripMenuItem menuItemSaveAsLatex;

	/// <summary>Gets or sets the menu item used to save data in Markdown format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in Markdown format.</remarks>
	private ToolStripMenuItem menuItemSaveAsMarkdown;

	/// <summary>Gets or sets the menu item used to save data in Ascii format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in Ascii format.</remarks>
	private ToolStripMenuItem menuItemSaveAsAsciiDoc;

	/// <summary>Gets or sets the menu item used to save data in ReStructuredText format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in ReStructuredText format.</remarks>
	private ToolStripMenuItem menuItemSaveAsReStructuredText;

	/// <summary>Gets or sets the menu item used to save data in Textile format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in Textile format.</remarks>
	private ToolStripMenuItem menuItemSaveAsTextile;

	/// <summary>Gets or sets the menu item for writer documents.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to access options related to writer documents.</remarks>
	private ToolStripMenuItem menuItemWriterDocuments;

	/// <summary>Gets or sets the menu item used to save data in Word format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in Word format.</remarks>
	private ToolStripMenuItem menuItemSaveAsWord;
	/// <summary>Gets or sets the menu item used to save data in OpenDocumentText format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in OpenDocumentText format.</remarks>
	private ToolStripMenuItem menuItemSaveAsOdt;

	/// <summary>Gets or sets the menu item used to save data in RichTextFormat format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in RichTextFormat format.</remarks>
	private ToolStripMenuItem menuItemSaveAsRtf;

	/// <summary>Gets or sets the menu item used to save data in Abiword format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in Abiword format.</remarks>
	private ToolStripMenuItem menuItemSaveAsAbiword;

	/// <summary>Gets or sets the menu item used to save data in WPS format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in WPS format.</remarks>
	private ToolStripMenuItem menuItemSaveAsWps;

	/// <summary>The menu item for spreadsheet document actions.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to access options related to spreadsheet documents.</remarks>
	private ToolStripMenuItem menuItemSpreadsheetDocuments;

	/// <summary>Gets or sets the menu item used to save data in Excel format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in Excel format.</remarks>
	private ToolStripMenuItem menuItemSaveAsExcel;

	/// <summary>Gets or sets the menu item used to save data in OpenDocumentSpreadsheet format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in OpenDocumentSpreadsheet format.</remarks>
	private ToolStripMenuItem menuItemSaveAsOds;

	/// <summary>Gets or sets the menu item used to save data in CommaSeparatedValue format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in CommaSeparatedValue format.</remarks>
	private ToolStripMenuItem menuItemSaveAsCsv;

	/// <summary>Gets or sets the menu item used to save data in TabSeparatedValue format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in TabSeparatedValue format.</remarks>
	private ToolStripMenuItem menuItemSaveAsTsv;

	/// <summary>Gets or sets the menu item used to save data in PipeSeparatedValue format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in PipeSeparatedValue format.</remarks>
	private ToolStripMenuItem menuItemSaveAsPsv;

	/// <summary>Gets or sets the menu item used to save data in ET format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in ET format.</remarks>
	private ToolStripMenuItem menuItemSaveAsEt;

	/// <summary>Provides the menu item used to access XML documents.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to access options related to XML documents.</remarks>
	private ToolStripMenuItem menuItemXmlDocuments;

	/// <summary>Gets or sets the menu item used to save data in HTML format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in HTML format.</remarks>
	private ToolStripMenuItem menuItemSaveAsHtml;

	/// <summary>Gets or sets the menu item used to save data in XML format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in XML format.</remarks>
	private ToolStripMenuItem menuItemSaveAsXml;

	/// <summary>Gets or sets the menu item used to save data in DocBook format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in DocBook format.</remarks>
	private ToolStripMenuItem menuItemSaveAsDocBook;

	/// <summary>Gets or sets the menu item that provides access to configuration file operations.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to access options related to configuration files.</remarks>
	private ToolStripMenuItem menuItemConfigurationFiles;

	/// <summary>Gets or sets the menu item used to save data in JSON format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in JSON format.</remarks>
	private ToolStripMenuItem menuItemSaveAsJson;

	/// <summary>Gets or sets the menu item used to save data in Yaml format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in Yaml format.</remarks>
	private ToolStripMenuItem menuItemSaveAsYaml;

	/// <summary>Gets or sets the menu item used to save data in Toml format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in Toml format.</remarks>
	private ToolStripMenuItem menuItemSaveAsToml;

	/// <summary>Gets or sets the menu item used to access database script commands.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to access database script commands.</remarks>
	private ToolStripMenuItem menuItemDatabaseScripts;

	/// <summary>Gets or sets the menu item used to save data in SQL format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in SQL format.</remarks>
	private ToolStripMenuItem menuItemSaveAsSql;

	/// <summary>Gets or sets the menu item used to save data in SQLite format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in SQLite format.</remarks>
	private ToolStripMenuItem menuItemSaveAsSqlite;

	/// <summary>Represents the menu item for portable documents.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to access options related to portable documents.</remarks>
	private ToolStripMenuItem menuItemPortableDocuments;

	/// <summary>Gets or sets the menu item used to save data in PDF format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in PDF format.</remarks>
	private ToolStripMenuItem menuItemSaveAsPdf;

	/// <summary>Gets or sets the menu item used to save data in PostScript format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in PostScript format.</remarks>
	private ToolStripMenuItem menuItemSaveAsPostScript;

	/// <summary>Gets or sets the menu item used to save data in Epub format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in Epub format.</remarks>
	private ToolStripMenuItem menuItemSaveAsEpub;

	/// <summary>Gets or sets the menu item used to save data in Mobi format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in Mobi format.</remarks>
	private ToolStripMenuItem menuItemSaveAsMobi;

	/// <summary>Gets or sets the menu item used to save data in XPS format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in XPS format.</remarks>
	private ToolStripMenuItem menuItemSaveAsXps;

	/// <summary>Gets or sets the menu item used to save data in FictionBook2 format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in FictionBook2 format.</remarks>
	private ToolStripMenuItem menuItemSaveAsFictionBook2;

	/// <summary>Gets or sets the menu item used to save data in CHM format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in CHM format.</remarks>
	private ToolStripMenuItem menuItemSaveAsChm;

	/// <summary>Gets or sets the menu item used to save data in Typst format.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to save the planetary information in Typst format.</remarks>
	private ToolStripMenuItem menuItemSaveAsTypst;

	/// <summary>Gets or sets the menu item that toggles the visibility of the information label.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to toggle the visibility of the information label.</remarks>
	private ToolStripMenuItem menuItemShowInformationLabel;
	
	/// <summary>Separates adjacent toolbar items in the records top 10 toolbar.</summary>
	private ToolStripSeparator separator1;

	/// <summary>Separates adjacent toolbar items in the records top 10 toolbar.</summary>
	private ToolStripSeparator separator2;

	/// <summary>Separates adjacent toolbar items in the records top 10 toolbar.</summary>
	private ToolStripSeparator separator3;

	/// <summary>Gets or sets the status label that displays informational text.</summary>
	/// <remarks>This field is used to represent the status label that displays informational text.</remarks>
	private ToolStripStatusLabel labelInformation;
}
