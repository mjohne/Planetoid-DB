/*
 * File:        RecordsForm.Designer.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Represents a form that displays and manages orbital element records, allowing users to view record values and associated designations for various orbital elements.
 * Remarks:     This file contains the Windows Forms designer-generated code for the RecordsForm. Do not modify this file manually.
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

/// <summary>Represents a form that displays and manages orbital element records, allowing users to view record values and associated designations for various orbital elements.</summary>
/// <remarks>The RecordsForm provides an interactive interface for viewing record values across multiple orbital elements, including controls for starting and canceling record detection scans. Progress and status information are displayed to assist users during scanning operations. The form is intended to be used as a modal dialog and is not shown in the taskbar. Accessibility features are included to support assistive technologies.</remarks>
partial class RecordsForm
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
		ComponentResourceManager resources = new ComponentResourceManager(typeof(RecordsForm));
		panelMain = new KryptonPanel();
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
		labelElementHeader = new KryptonLabel();
		contextMenuCopyToClipboard = new ContextMenuStrip(components);
		menuItemCopyToClipboardInContextMenu = new ToolStripMenuItem();
		labelDesignationHeader = new KryptonLabel();
		labelValueHeader = new KryptonLabel();
		labelElementMeanAnomalyAtTheEpoch = new KryptonLabel();
		labelDesignationMeanAnomalyAtTheEpoch = new KryptonLabel();
		labelValueMeanAnomalyAtTheEpoch = new KryptonLabel();
		labelElementArgumentOfThePerihelion = new KryptonLabel();
		labelDesignationArgumentOfThePerihelion = new KryptonLabel();
		labelValueArgumentOfThePerihelion = new KryptonLabel();
		labelElementLongitudeOfTheAscendingNodeDesc = new KryptonLabel();
		labelDesignationLongitudeOfTheAscendingNode = new KryptonLabel();
		labelValueLongitudeOfTheAscendingNode = new KryptonLabel();
		labelElementInclinationToTheEcliptic = new KryptonLabel();
		labelDesignationInclinationToTheEcliptic = new KryptonLabel();
		labelValueInclinationToTheEcliptic = new KryptonLabel();
		labelElementOrbitalEccentricity = new KryptonLabel();
		labelDesignationOrbitalEccentricity = new KryptonLabel();
		labelValueOrbitalEccentricity = new KryptonLabel();
		labelElementMeanDailyMotion = new KryptonLabel();
		labelDesignationMeanDailyMotion = new KryptonLabel();
		labelValueMeanDailyMotion = new KryptonLabel();
		labelElementSemiMajorAxis = new KryptonLabel();
		labelDesignationSemiMajorAxis = new KryptonLabel();
		labelValueSemiMajorAxis = new KryptonLabel();
		labelElementAbsoluteMagnitude = new KryptonLabel();
		labelDesignationAbsoluteMagnitude = new KryptonLabel();
		labelValueAbsoluteMagnitude = new KryptonLabel();
		labelElementSlopeParameter = new KryptonLabel();
		labelDesignationSlopeParameter = new KryptonLabel();
		labelValueSlopeParameter = new KryptonLabel();
		labelElementNumberOfOppositions = new KryptonLabel();
		labelDesignationNumberOfOppositions = new KryptonLabel();
		labelValueNumberOfOppositions = new KryptonLabel();
		labelElementNumberOfObservations = new KryptonLabel();
		labelDesignationNumberOfObservations = new KryptonLabel();
		labelValueNumberOfObservations = new KryptonLabel();
		labelElementRmsResidual = new KryptonLabel();
		labelDesignationRmsResidual = new KryptonLabel();
		labelValueRmsResidual = new KryptonLabel();
		statusStrip = new KryptonStatusStrip();
		labelInformation = new ToolStripStatusLabel();
		kryptonManager = new KryptonManager(components);
		backgroundWorker = new BackgroundWorker();
		toolStripContainer = new ToolStripContainer();
		toolStripGenerateList = new KryptonToolStrip();
		buttonStart = new ToolStripButton();
		buttonCancel = new ToolStripButton();
		separator2 = new ToolStripSeparator();
		buttonSortOrderAscending = new ToolStripButton();
		buttonSortOrderDescending = new ToolStripButton();
		separator1 = new ToolStripSeparator();
		dropDownButtonTopTenRecords = new ToolStripDropDownButton();
		contextMenuTopTenRecords = new ContextMenuStrip(components);
		menuItemRecordsMeanAnomalyAtTheEpoch = new ToolStripMenuItem();
		menuItemRecordsArgumentOfThePerihelion = new ToolStripMenuItem();
		menuItemRecordsLongitudeOfTheAscendingNode = new ToolStripMenuItem();
		menuItemRecordsInclinationToTheEcliptic = new ToolStripMenuItem();
		menuItemRecordsOrbitalEccentricity = new ToolStripMenuItem();
		menuItemRecordsMeanDailyMotion = new ToolStripMenuItem();
		menuItemRecordsSemiMajorAxis = new ToolStripMenuItem();
		menuItemRecordsAbsoluteMagnitude = new ToolStripMenuItem();
		menuItemRecordsSlopeParameter = new ToolStripMenuItem();
		menuItemRecordsNumberOfOppositions = new ToolStripMenuItem();
		menuItemRecordsNumberOfObservations = new ToolStripMenuItem();
		menuItemRecordsRmsResidual = new ToolStripMenuItem();
		separator3 = new ToolStripSeparator();
		toolStripProgress = new KryptonToolStrip();
		labelProgress = new ToolStripLabel();
		progressBar = new KryptonProgressBarToolStripItem();
		contextMenuShowControlsInStatusBar = new ContextMenuStrip(components);
		menuItemShowInformationLabel = new ToolStripMenuItem();
		((ISupportInitialize)panelMain).BeginInit();
		panelMain.SuspendLayout();
		tableLayoutPanel.SuspendLayout();
		contextMenuSaveToFile.SuspendLayout();
		contextMenuCopyToClipboard.SuspendLayout();
		statusStrip.SuspendLayout();
		toolStripContainer.BottomToolStripPanel.SuspendLayout();
		toolStripContainer.ContentPanel.SuspendLayout();
		toolStripContainer.TopToolStripPanel.SuspendLayout();
		toolStripContainer.SuspendLayout();
		toolStripGenerateList.SuspendLayout();
		contextMenuTopTenRecords.SuspendLayout();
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
		panelMain.Controls.Add(tableLayoutPanel);
		panelMain.Dock = DockStyle.Fill;
		panelMain.Location = new Point(0, 0);
		panelMain.Name = "panelMain";
		panelMain.PanelBackStyle = PaletteBackStyle.FormMain;
		panelMain.Size = new Size(542, 263);
		panelMain.TabIndex = 0;
		panelMain.TabStop = true;
		panelMain.Text = "Main panel";
		panelMain.Enter += Control_Enter;
		panelMain.Leave += Control_Leave;
		panelMain.MouseEnter += Control_Enter;
		panelMain.MouseLeave += Control_Leave;
		// 
		// tableLayoutPanelEncounterVelocity
		// 
		tableLayoutPanel.AccessibleDescription = "Table showing record data per orbital element";
		tableLayoutPanel.AccessibleName = "Records table";
		tableLayoutPanel.AccessibleRole = AccessibleRole.Grouping;
		tableLayoutPanel.AutoScroll = true;
		tableLayoutPanel.ColumnCount = 3;
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ContextMenuStrip = contextMenuSaveToFile;
		tableLayoutPanel.Controls.Add(labelElementHeader, 0, 0);
		tableLayoutPanel.Controls.Add(labelDesignationHeader, 1, 0);
		tableLayoutPanel.Controls.Add(labelValueHeader, 2, 0);
		tableLayoutPanel.Controls.Add(labelElementMeanAnomalyAtTheEpoch, 0, 1);
		tableLayoutPanel.Controls.Add(labelDesignationMeanAnomalyAtTheEpoch, 1, 1);
		tableLayoutPanel.Controls.Add(labelValueMeanAnomalyAtTheEpoch, 2, 1);
		tableLayoutPanel.Controls.Add(labelElementArgumentOfThePerihelion, 0, 2);
		tableLayoutPanel.Controls.Add(labelDesignationArgumentOfThePerihelion, 1, 2);
		tableLayoutPanel.Controls.Add(labelValueArgumentOfThePerihelion, 2, 2);
		tableLayoutPanel.Controls.Add(labelElementLongitudeOfTheAscendingNodeDesc, 0, 3);
		tableLayoutPanel.Controls.Add(labelDesignationLongitudeOfTheAscendingNode, 1, 3);
		tableLayoutPanel.Controls.Add(labelValueLongitudeOfTheAscendingNode, 2, 3);
		tableLayoutPanel.Controls.Add(labelElementInclinationToTheEcliptic, 0, 4);
		tableLayoutPanel.Controls.Add(labelDesignationInclinationToTheEcliptic, 1, 4);
		tableLayoutPanel.Controls.Add(labelValueInclinationToTheEcliptic, 2, 4);
		tableLayoutPanel.Controls.Add(labelElementOrbitalEccentricity, 0, 5);
		tableLayoutPanel.Controls.Add(labelDesignationOrbitalEccentricity, 1, 5);
		tableLayoutPanel.Controls.Add(labelValueOrbitalEccentricity, 2, 5);
		tableLayoutPanel.Controls.Add(labelElementMeanDailyMotion, 0, 6);
		tableLayoutPanel.Controls.Add(labelDesignationMeanDailyMotion, 1, 6);
		tableLayoutPanel.Controls.Add(labelValueMeanDailyMotion, 2, 6);
		tableLayoutPanel.Controls.Add(labelElementSemiMajorAxis, 0, 7);
		tableLayoutPanel.Controls.Add(labelDesignationSemiMajorAxis, 1, 7);
		tableLayoutPanel.Controls.Add(labelValueSemiMajorAxis, 2, 7);
		tableLayoutPanel.Controls.Add(labelElementAbsoluteMagnitude, 0, 8);
		tableLayoutPanel.Controls.Add(labelDesignationAbsoluteMagnitude, 1, 8);
		tableLayoutPanel.Controls.Add(labelValueAbsoluteMagnitude, 2, 8);
		tableLayoutPanel.Controls.Add(labelElementSlopeParameter, 0, 9);
		tableLayoutPanel.Controls.Add(labelDesignationSlopeParameter, 1, 9);
		tableLayoutPanel.Controls.Add(labelValueSlopeParameter, 2, 9);
		tableLayoutPanel.Controls.Add(labelElementNumberOfOppositions, 0, 10);
		tableLayoutPanel.Controls.Add(labelDesignationNumberOfOppositions, 1, 10);
		tableLayoutPanel.Controls.Add(labelValueNumberOfOppositions, 2, 10);
		tableLayoutPanel.Controls.Add(labelElementNumberOfObservations, 0, 11);
		tableLayoutPanel.Controls.Add(labelDesignationNumberOfObservations, 1, 11);
		tableLayoutPanel.Controls.Add(labelValueNumberOfObservations, 2, 11);
		tableLayoutPanel.Controls.Add(labelElementRmsResidual, 0, 12);
		tableLayoutPanel.Controls.Add(labelDesignationRmsResidual, 1, 12);
		tableLayoutPanel.Controls.Add(labelValueRmsResidual, 2, 12);
		tableLayoutPanel.Dock = DockStyle.Fill;
		tableLayoutPanel.Location = new Point(0, 0);
		tableLayoutPanel.Name = "tableLayoutPanelEncounterVelocity";
		tableLayoutPanel.RowCount = 13;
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
		tableLayoutPanel.Size = new Size(542, 263);
		tableLayoutPanel.TabIndex = 1;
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
		// labelElementHeader
		// 
		labelElementHeader.AccessibleDescription = "Column header for orbital element names";
		labelElementHeader.AccessibleName = "Orbital element header";
		labelElementHeader.AccessibleRole = AccessibleRole.StaticText;
		labelElementHeader.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementHeader.Dock = DockStyle.Top;
		labelElementHeader.LabelStyle = LabelStyle.BoldPanel;
		labelElementHeader.Location = new Point(0, 0);
		labelElementHeader.Margin = new Padding(0);
		labelElementHeader.Name = "labelElementHeader";
		labelElementHeader.Size = new Size(191, 20);
		labelElementHeader.TabIndex = 0;
		labelElementHeader.Values.Text = "Orbital element";
		labelElementHeader.Enter += Control_Enter;
		labelElementHeader.Leave += Control_Leave;
		labelElementHeader.MouseDown += Control_MouseDown;
		labelElementHeader.MouseEnter += Control_Enter;
		labelElementHeader.MouseLeave += Control_Leave;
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
		// labelDesignationHeader
		// 
		labelDesignationHeader.AccessibleDescription = "Column header for readable designations";
		labelDesignationHeader.AccessibleName = "Readable designation header";
		labelDesignationHeader.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationHeader.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationHeader.Dock = DockStyle.Top;
		labelDesignationHeader.LabelStyle = LabelStyle.BoldPanel;
		labelDesignationHeader.Location = new Point(191, 0);
		labelDesignationHeader.Margin = new Padding(0);
		labelDesignationHeader.Name = "labelDesignationHeader";
		labelDesignationHeader.Size = new Size(136, 20);
		labelDesignationHeader.TabIndex = 1;
		labelDesignationHeader.Values.Text = "Readable designation";
		labelDesignationHeader.Enter += Control_Enter;
		labelDesignationHeader.Leave += Control_Leave;
		labelDesignationHeader.MouseDown += Control_MouseDown;
		labelDesignationHeader.MouseEnter += Control_Enter;
		labelDesignationHeader.MouseLeave += Control_Leave;
		// 
		// labelValueHeader
		// 
		labelValueHeader.AccessibleDescription = "Column header for record values";
		labelValueHeader.AccessibleName = "Value header";
		labelValueHeader.AccessibleRole = AccessibleRole.StaticText;
		labelValueHeader.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueHeader.Dock = DockStyle.Top;
		labelValueHeader.LabelStyle = LabelStyle.BoldPanel;
		labelValueHeader.Location = new Point(327, 0);
		labelValueHeader.Margin = new Padding(0);
		labelValueHeader.Name = "labelValueHeader";
		labelValueHeader.Size = new Size(215, 20);
		labelValueHeader.TabIndex = 2;
		labelValueHeader.Values.Text = "Value";
		labelValueHeader.Enter += Control_Enter;
		labelValueHeader.Leave += Control_Leave;
		labelValueHeader.MouseDown += Control_MouseDown;
		labelValueHeader.MouseEnter += Control_Enter;
		labelValueHeader.MouseLeave += Control_Leave;
		// 
		// labelElementMeanAnomalyAtTheEpoch
		// 
		labelElementMeanAnomalyAtTheEpoch.AccessibleDescription = "Orbital element: mean anomaly at the epoch";
		labelElementMeanAnomalyAtTheEpoch.AccessibleName = "Mean anomaly at the epoch";
		labelElementMeanAnomalyAtTheEpoch.AccessibleRole = AccessibleRole.StaticText;
		labelElementMeanAnomalyAtTheEpoch.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementMeanAnomalyAtTheEpoch.Dock = DockStyle.Top;
		labelElementMeanAnomalyAtTheEpoch.Location = new Point(0, 20);
		labelElementMeanAnomalyAtTheEpoch.Margin = new Padding(0);
		labelElementMeanAnomalyAtTheEpoch.Name = "labelElementMeanAnomalyAtTheEpoch";
		labelElementMeanAnomalyAtTheEpoch.Size = new Size(191, 20);
		labelElementMeanAnomalyAtTheEpoch.TabIndex = 3;
		labelElementMeanAnomalyAtTheEpoch.ToolTipValues.Description = "Mean anomaly at the epoch";
		labelElementMeanAnomalyAtTheEpoch.ToolTipValues.EnableToolTips = true;
		labelElementMeanAnomalyAtTheEpoch.ToolTipValues.Heading = "Mean anomaly at the epoch";
		labelElementMeanAnomalyAtTheEpoch.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelElementMeanAnomalyAtTheEpoch.Values.Text = "Mean anomaly at the epoch";
		labelElementMeanAnomalyAtTheEpoch.Enter += Control_Enter;
		labelElementMeanAnomalyAtTheEpoch.Leave += Control_Leave;
		labelElementMeanAnomalyAtTheEpoch.MouseDown += Control_MouseDown;
		labelElementMeanAnomalyAtTheEpoch.MouseEnter += Control_Enter;
		labelElementMeanAnomalyAtTheEpoch.MouseLeave += Control_Leave;
		// 
		// labelDesignationMeanAnomalyAtTheEpoch
		// 
		labelDesignationMeanAnomalyAtTheEpoch.AccessibleDescription = "Shows the readable designation for the mean anomaly record";
		labelDesignationMeanAnomalyAtTheEpoch.AccessibleName = "Readable designation for the mean anomaly";
		labelDesignationMeanAnomalyAtTheEpoch.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationMeanAnomalyAtTheEpoch.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationMeanAnomalyAtTheEpoch.Dock = DockStyle.Top;
		labelDesignationMeanAnomalyAtTheEpoch.Location = new Point(191, 20);
		labelDesignationMeanAnomalyAtTheEpoch.Margin = new Padding(0);
		labelDesignationMeanAnomalyAtTheEpoch.Name = "labelDesignationMeanAnomalyAtTheEpoch";
		labelDesignationMeanAnomalyAtTheEpoch.Size = new Size(136, 20);
		labelDesignationMeanAnomalyAtTheEpoch.TabIndex = 4;
		labelDesignationMeanAnomalyAtTheEpoch.ToolTipValues.Description = "Shows the readable designation of the asteroid with the record value for the mean anomaly at the epoch.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelDesignationMeanAnomalyAtTheEpoch.ToolTipValues.EnableToolTips = true;
		labelDesignationMeanAnomalyAtTheEpoch.ToolTipValues.Heading = "Readable designation for the mean anomaly";
		labelDesignationMeanAnomalyAtTheEpoch.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelDesignationMeanAnomalyAtTheEpoch.Values.Text = "-";
		labelDesignationMeanAnomalyAtTheEpoch.DoubleClick += CopyToClipboard_DoubleClick;
		labelDesignationMeanAnomalyAtTheEpoch.Enter += Control_Enter;
		labelDesignationMeanAnomalyAtTheEpoch.Leave += Control_Leave;
		labelDesignationMeanAnomalyAtTheEpoch.MouseDown += Control_MouseDown;
		labelDesignationMeanAnomalyAtTheEpoch.MouseEnter += Control_Enter;
		labelDesignationMeanAnomalyAtTheEpoch.MouseLeave += Control_Leave;
		// 
		// labelValueMeanAnomalyAtTheEpoch
		// 
		labelValueMeanAnomalyAtTheEpoch.AccessibleDescription = "Shows the record value for the mean anomaly at the epoch";
		labelValueMeanAnomalyAtTheEpoch.AccessibleName = "Record value for the mean anomaly at the epoch";
		labelValueMeanAnomalyAtTheEpoch.AccessibleRole = AccessibleRole.StaticText;
		labelValueMeanAnomalyAtTheEpoch.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueMeanAnomalyAtTheEpoch.Dock = DockStyle.Top;
		labelValueMeanAnomalyAtTheEpoch.Location = new Point(327, 20);
		labelValueMeanAnomalyAtTheEpoch.Margin = new Padding(0);
		labelValueMeanAnomalyAtTheEpoch.Name = "labelValueMeanAnomalyAtTheEpoch";
		labelValueMeanAnomalyAtTheEpoch.Size = new Size(215, 20);
		labelValueMeanAnomalyAtTheEpoch.TabIndex = 5;
		labelValueMeanAnomalyAtTheEpoch.ToolTipValues.Description = "Shows the record value for the mean anomaly at the epoch.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValueMeanAnomalyAtTheEpoch.ToolTipValues.EnableToolTips = true;
		labelValueMeanAnomalyAtTheEpoch.ToolTipValues.Heading = "Record value for the mean anomaly at the epoch";
		labelValueMeanAnomalyAtTheEpoch.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueMeanAnomalyAtTheEpoch.Values.Text = "-";
		labelValueMeanAnomalyAtTheEpoch.DoubleClick += CopyToClipboard_DoubleClick;
		labelValueMeanAnomalyAtTheEpoch.Enter += Control_Enter;
		labelValueMeanAnomalyAtTheEpoch.Leave += Control_Leave;
		labelValueMeanAnomalyAtTheEpoch.MouseDown += Control_MouseDown;
		labelValueMeanAnomalyAtTheEpoch.MouseEnter += Control_Enter;
		labelValueMeanAnomalyAtTheEpoch.MouseLeave += Control_Leave;
		// 
		// labelElementArgumentOfThePerihelion
		// 
		labelElementArgumentOfThePerihelion.AccessibleDescription = "Orbital element: Argument of the perihelion";
		labelElementArgumentOfThePerihelion.AccessibleName = "Argument of the perihelion";
		labelElementArgumentOfThePerihelion.AccessibleRole = AccessibleRole.StaticText;
		labelElementArgumentOfThePerihelion.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementArgumentOfThePerihelion.Dock = DockStyle.Top;
		labelElementArgumentOfThePerihelion.Location = new Point(0, 40);
		labelElementArgumentOfThePerihelion.Margin = new Padding(0);
		labelElementArgumentOfThePerihelion.Name = "labelElementArgumentOfThePerihelion";
		labelElementArgumentOfThePerihelion.Size = new Size(191, 20);
		labelElementArgumentOfThePerihelion.TabIndex = 6;
		labelElementArgumentOfThePerihelion.ToolTipValues.Description = "Argument of the perihelion";
		labelElementArgumentOfThePerihelion.ToolTipValues.EnableToolTips = true;
		labelElementArgumentOfThePerihelion.ToolTipValues.Heading = "Argument of the perihelion";
		labelElementArgumentOfThePerihelion.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelElementArgumentOfThePerihelion.Values.Text = "Argument of the perihelion";
		labelElementArgumentOfThePerihelion.Enter += Control_Enter;
		labelElementArgumentOfThePerihelion.Leave += Control_Leave;
		labelElementArgumentOfThePerihelion.MouseDown += Control_MouseDown;
		labelElementArgumentOfThePerihelion.MouseEnter += Control_Enter;
		labelElementArgumentOfThePerihelion.MouseLeave += Control_Leave;
		// 
		// labelDesignationArgumentOfThePerihelion
		// 
		labelDesignationArgumentOfThePerihelion.AccessibleDescription = "Shows the readable designation for the argument of the perihelion record";
		labelDesignationArgumentOfThePerihelion.AccessibleName = "Readable designation for the argument of the perihelion";
		labelDesignationArgumentOfThePerihelion.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationArgumentOfThePerihelion.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationArgumentOfThePerihelion.Dock = DockStyle.Top;
		labelDesignationArgumentOfThePerihelion.Location = new Point(191, 40);
		labelDesignationArgumentOfThePerihelion.Margin = new Padding(0);
		labelDesignationArgumentOfThePerihelion.Name = "labelDesignationArgumentOfThePerihelion";
		labelDesignationArgumentOfThePerihelion.Size = new Size(136, 20);
		labelDesignationArgumentOfThePerihelion.TabIndex = 7;
		labelDesignationArgumentOfThePerihelion.ToolTipValues.Description = "Shows the readable designation of the asteroid with the record value for the argument of the perihelion.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelDesignationArgumentOfThePerihelion.ToolTipValues.EnableToolTips = true;
		labelDesignationArgumentOfThePerihelion.ToolTipValues.Heading = "Readable designation for the argument of the perihelion";
		labelDesignationArgumentOfThePerihelion.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelDesignationArgumentOfThePerihelion.Values.Text = "-";
		labelDesignationArgumentOfThePerihelion.DoubleClick += CopyToClipboard_DoubleClick;
		labelDesignationArgumentOfThePerihelion.Enter += Control_Enter;
		labelDesignationArgumentOfThePerihelion.Leave += Control_Leave;
		labelDesignationArgumentOfThePerihelion.MouseDown += Control_MouseDown;
		labelDesignationArgumentOfThePerihelion.MouseEnter += Control_Enter;
		labelDesignationArgumentOfThePerihelion.MouseLeave += Control_Leave;
		// 
		// labelValueArgumentOfThePerihelion
		// 
		labelValueArgumentOfThePerihelion.AccessibleDescription = "Shows the record value for the argument of the perihelion";
		labelValueArgumentOfThePerihelion.AccessibleName = "Record value for the argument of the perihelion";
		labelValueArgumentOfThePerihelion.AccessibleRole = AccessibleRole.StaticText;
		labelValueArgumentOfThePerihelion.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueArgumentOfThePerihelion.Dock = DockStyle.Top;
		labelValueArgumentOfThePerihelion.Location = new Point(327, 40);
		labelValueArgumentOfThePerihelion.Margin = new Padding(0);
		labelValueArgumentOfThePerihelion.Name = "labelValueArgumentOfThePerihelion";
		labelValueArgumentOfThePerihelion.Size = new Size(215, 20);
		labelValueArgumentOfThePerihelion.TabIndex = 8;
		labelValueArgumentOfThePerihelion.ToolTipValues.Description = "Shows the record value for the argument of the perihelion.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValueArgumentOfThePerihelion.ToolTipValues.EnableToolTips = true;
		labelValueArgumentOfThePerihelion.ToolTipValues.Heading = "Record value for the argument of the perihelion";
		labelValueArgumentOfThePerihelion.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueArgumentOfThePerihelion.Values.Text = "-";
		labelValueArgumentOfThePerihelion.DoubleClick += CopyToClipboard_DoubleClick;
		labelValueArgumentOfThePerihelion.Enter += Control_Enter;
		labelValueArgumentOfThePerihelion.Leave += Control_Leave;
		labelValueArgumentOfThePerihelion.MouseDown += Control_MouseDown;
		labelValueArgumentOfThePerihelion.MouseEnter += Control_Enter;
		labelValueArgumentOfThePerihelion.MouseLeave += Control_Leave;
		// 
		// labelElementLongitudeOfTheAscendingNodeDesc
		// 
		labelElementLongitudeOfTheAscendingNodeDesc.AccessibleDescription = "Orbital element: Longitude of the ascending node";
		labelElementLongitudeOfTheAscendingNodeDesc.AccessibleName = "Longitude of the ascending node";
		labelElementLongitudeOfTheAscendingNodeDesc.AccessibleRole = AccessibleRole.StaticText;
		labelElementLongitudeOfTheAscendingNodeDesc.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementLongitudeOfTheAscendingNodeDesc.Dock = DockStyle.Top;
		labelElementLongitudeOfTheAscendingNodeDesc.Location = new Point(0, 60);
		labelElementLongitudeOfTheAscendingNodeDesc.Margin = new Padding(0);
		labelElementLongitudeOfTheAscendingNodeDesc.Name = "labelElementLongitudeOfTheAscendingNodeDesc";
		labelElementLongitudeOfTheAscendingNodeDesc.Size = new Size(191, 20);
		labelElementLongitudeOfTheAscendingNodeDesc.TabIndex = 9;
		labelElementLongitudeOfTheAscendingNodeDesc.ToolTipValues.Description = "Longitude of the ascending node";
		labelElementLongitudeOfTheAscendingNodeDesc.ToolTipValues.EnableToolTips = true;
		labelElementLongitudeOfTheAscendingNodeDesc.ToolTipValues.Heading = "Longitude of the ascending node";
		labelElementLongitudeOfTheAscendingNodeDesc.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelElementLongitudeOfTheAscendingNodeDesc.Values.Text = "Longitude of the ascending node";
		labelElementLongitudeOfTheAscendingNodeDesc.Enter += Control_Enter;
		labelElementLongitudeOfTheAscendingNodeDesc.Leave += Control_Leave;
		labelElementLongitudeOfTheAscendingNodeDesc.MouseDown += Control_MouseDown;
		labelElementLongitudeOfTheAscendingNodeDesc.MouseEnter += Control_Enter;
		labelElementLongitudeOfTheAscendingNodeDesc.MouseLeave += Control_Leave;
		// 
		// labelDesignationLongitudeOfTheAscendingNode
		// 
		labelDesignationLongitudeOfTheAscendingNode.AccessibleDescription = "Shows the readable designation for Longitude of the ascending node record";
		labelDesignationLongitudeOfTheAscendingNode.AccessibleName = "Readable designation for the longitude of the ascending node";
		labelDesignationLongitudeOfTheAscendingNode.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationLongitudeOfTheAscendingNode.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationLongitudeOfTheAscendingNode.Dock = DockStyle.Top;
		labelDesignationLongitudeOfTheAscendingNode.Location = new Point(191, 60);
		labelDesignationLongitudeOfTheAscendingNode.Margin = new Padding(0);
		labelDesignationLongitudeOfTheAscendingNode.Name = "labelDesignationLongitudeOfTheAscendingNode";
		labelDesignationLongitudeOfTheAscendingNode.Size = new Size(136, 20);
		labelDesignationLongitudeOfTheAscendingNode.TabIndex = 10;
		labelDesignationLongitudeOfTheAscendingNode.ToolTipValues.Description = "Shows the readable designation of the asteroid with the record value for the longitude of the ascending node.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelDesignationLongitudeOfTheAscendingNode.ToolTipValues.EnableToolTips = true;
		labelDesignationLongitudeOfTheAscendingNode.ToolTipValues.Heading = "Readable designation for the longitude of the ascending node";
		labelDesignationLongitudeOfTheAscendingNode.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelDesignationLongitudeOfTheAscendingNode.Values.Text = "-";
		labelDesignationLongitudeOfTheAscendingNode.DoubleClick += CopyToClipboard_DoubleClick;
		labelDesignationLongitudeOfTheAscendingNode.Enter += Control_Enter;
		labelDesignationLongitudeOfTheAscendingNode.Leave += Control_Leave;
		labelDesignationLongitudeOfTheAscendingNode.MouseDown += Control_MouseDown;
		labelDesignationLongitudeOfTheAscendingNode.MouseEnter += Control_Enter;
		labelDesignationLongitudeOfTheAscendingNode.MouseLeave += Control_Leave;
		// 
		// labelValueLongitudeOfTheAscendingNode
		// 
		labelValueLongitudeOfTheAscendingNode.AccessibleDescription = "Shows the record value for the longitude of the ascending node";
		labelValueLongitudeOfTheAscendingNode.AccessibleName = "Record value for the longitude of the ascending node";
		labelValueLongitudeOfTheAscendingNode.AccessibleRole = AccessibleRole.StaticText;
		labelValueLongitudeOfTheAscendingNode.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueLongitudeOfTheAscendingNode.Dock = DockStyle.Top;
		labelValueLongitudeOfTheAscendingNode.Location = new Point(327, 60);
		labelValueLongitudeOfTheAscendingNode.Margin = new Padding(0);
		labelValueLongitudeOfTheAscendingNode.Name = "labelValueLongitudeOfTheAscendingNode";
		labelValueLongitudeOfTheAscendingNode.Size = new Size(215, 20);
		labelValueLongitudeOfTheAscendingNode.TabIndex = 11;
		labelValueLongitudeOfTheAscendingNode.ToolTipValues.Description = "Shows the record value for the longitude of the ascending node.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValueLongitudeOfTheAscendingNode.ToolTipValues.EnableToolTips = true;
		labelValueLongitudeOfTheAscendingNode.ToolTipValues.Heading = "Record value for the longitude of the ascending node";
		labelValueLongitudeOfTheAscendingNode.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueLongitudeOfTheAscendingNode.Values.Text = "-";
		labelValueLongitudeOfTheAscendingNode.DoubleClick += CopyToClipboard_DoubleClick;
		labelValueLongitudeOfTheAscendingNode.Enter += Control_Enter;
		labelValueLongitudeOfTheAscendingNode.Leave += Control_Leave;
		labelValueLongitudeOfTheAscendingNode.MouseDown += Control_MouseDown;
		labelValueLongitudeOfTheAscendingNode.MouseEnter += Control_Enter;
		labelValueLongitudeOfTheAscendingNode.MouseLeave += Control_Leave;
		// 
		// labelElementInclinationToTheEcliptic
		// 
		labelElementInclinationToTheEcliptic.AccessibleDescription = "Orbital element: Inclination to the ecliptic";
		labelElementInclinationToTheEcliptic.AccessibleName = "Inclination to the ecliptic";
		labelElementInclinationToTheEcliptic.AccessibleRole = AccessibleRole.StaticText;
		labelElementInclinationToTheEcliptic.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementInclinationToTheEcliptic.Dock = DockStyle.Top;
		labelElementInclinationToTheEcliptic.Location = new Point(0, 80);
		labelElementInclinationToTheEcliptic.Margin = new Padding(0);
		labelElementInclinationToTheEcliptic.Name = "labelElementInclinationToTheEcliptic";
		labelElementInclinationToTheEcliptic.Size = new Size(191, 20);
		labelElementInclinationToTheEcliptic.TabIndex = 12;
		labelElementInclinationToTheEcliptic.ToolTipValues.Description = "Inclination to the ecliptic";
		labelElementInclinationToTheEcliptic.ToolTipValues.EnableToolTips = true;
		labelElementInclinationToTheEcliptic.ToolTipValues.Heading = "Inclination to the ecliptic";
		labelElementInclinationToTheEcliptic.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelElementInclinationToTheEcliptic.Values.Text = "Inclination to the ecliptic";
		labelElementInclinationToTheEcliptic.Enter += Control_Enter;
		labelElementInclinationToTheEcliptic.Leave += Control_Leave;
		labelElementInclinationToTheEcliptic.MouseDown += Control_MouseDown;
		labelElementInclinationToTheEcliptic.MouseEnter += Control_Enter;
		labelElementInclinationToTheEcliptic.MouseLeave += Control_Leave;
		// 
		// labelDesignationInclinationToTheEcliptic
		// 
		labelDesignationInclinationToTheEcliptic.AccessibleDescription = "Shows the readable designation for the inclination to the ecliptic record";
		labelDesignationInclinationToTheEcliptic.AccessibleName = "Readable designation for the inclination to the ecliptic";
		labelDesignationInclinationToTheEcliptic.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationInclinationToTheEcliptic.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationInclinationToTheEcliptic.Dock = DockStyle.Top;
		labelDesignationInclinationToTheEcliptic.Location = new Point(191, 80);
		labelDesignationInclinationToTheEcliptic.Margin = new Padding(0);
		labelDesignationInclinationToTheEcliptic.Name = "labelDesignationInclinationToTheEcliptic";
		labelDesignationInclinationToTheEcliptic.Size = new Size(136, 20);
		labelDesignationInclinationToTheEcliptic.TabIndex = 13;
		labelDesignationInclinationToTheEcliptic.ToolTipValues.Description = "Shows the readable designation of the asteroid with the record value for the inclination to the ecliptic.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelDesignationInclinationToTheEcliptic.ToolTipValues.EnableToolTips = true;
		labelDesignationInclinationToTheEcliptic.ToolTipValues.Heading = "Readable designation for the inclination to the ecliptic";
		labelDesignationInclinationToTheEcliptic.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelDesignationInclinationToTheEcliptic.Values.Text = "-";
		labelDesignationInclinationToTheEcliptic.DoubleClick += CopyToClipboard_DoubleClick;
		labelDesignationInclinationToTheEcliptic.Enter += Control_Enter;
		labelDesignationInclinationToTheEcliptic.Leave += Control_Leave;
		labelDesignationInclinationToTheEcliptic.MouseDown += Control_MouseDown;
		labelDesignationInclinationToTheEcliptic.MouseEnter += Control_Enter;
		labelDesignationInclinationToTheEcliptic.MouseLeave += Control_Leave;
		// 
		// labelValueInclinationToTheEcliptic
		// 
		labelValueInclinationToTheEcliptic.AccessibleDescription = "Shows the record value for the inclination to the ecliptic";
		labelValueInclinationToTheEcliptic.AccessibleName = "Record value for the inclination to the ecliptic";
		labelValueInclinationToTheEcliptic.AccessibleRole = AccessibleRole.StaticText;
		labelValueInclinationToTheEcliptic.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueInclinationToTheEcliptic.Dock = DockStyle.Top;
		labelValueInclinationToTheEcliptic.Location = new Point(327, 80);
		labelValueInclinationToTheEcliptic.Margin = new Padding(0);
		labelValueInclinationToTheEcliptic.Name = "labelValueInclinationToTheEcliptic";
		labelValueInclinationToTheEcliptic.Size = new Size(215, 20);
		labelValueInclinationToTheEcliptic.TabIndex = 14;
		labelValueInclinationToTheEcliptic.ToolTipValues.Description = "Shows the record value for the inclination to the ecliptic.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValueInclinationToTheEcliptic.ToolTipValues.EnableToolTips = true;
		labelValueInclinationToTheEcliptic.ToolTipValues.Heading = "Record value for the inclination to the ecliptic";
		labelValueInclinationToTheEcliptic.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueInclinationToTheEcliptic.Values.Text = "-";
		labelValueInclinationToTheEcliptic.DoubleClick += CopyToClipboard_DoubleClick;
		labelValueInclinationToTheEcliptic.Enter += Control_Enter;
		labelValueInclinationToTheEcliptic.Leave += Control_Leave;
		labelValueInclinationToTheEcliptic.MouseDown += Control_MouseDown;
		labelValueInclinationToTheEcliptic.MouseEnter += Control_Enter;
		labelValueInclinationToTheEcliptic.MouseLeave += Control_Leave;
		// 
		// labelElementOrbitalEccentricity
		// 
		labelElementOrbitalEccentricity.AccessibleDescription = "Orbital element: Orbital eccentricity";
		labelElementOrbitalEccentricity.AccessibleName = "Orbital eccentricity";
		labelElementOrbitalEccentricity.AccessibleRole = AccessibleRole.StaticText;
		labelElementOrbitalEccentricity.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementOrbitalEccentricity.Dock = DockStyle.Top;
		labelElementOrbitalEccentricity.Location = new Point(0, 100);
		labelElementOrbitalEccentricity.Margin = new Padding(0);
		labelElementOrbitalEccentricity.Name = "labelElementOrbitalEccentricity";
		labelElementOrbitalEccentricity.Size = new Size(191, 20);
		labelElementOrbitalEccentricity.TabIndex = 15;
		labelElementOrbitalEccentricity.ToolTipValues.Description = "Orbital eccentricity";
		labelElementOrbitalEccentricity.ToolTipValues.EnableToolTips = true;
		labelElementOrbitalEccentricity.ToolTipValues.Heading = "Orbital eccentricity";
		labelElementOrbitalEccentricity.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelElementOrbitalEccentricity.Values.Text = "Orbital eccentricity";
		labelElementOrbitalEccentricity.Enter += Control_Enter;
		labelElementOrbitalEccentricity.Leave += Control_Leave;
		labelElementOrbitalEccentricity.MouseDown += Control_MouseDown;
		labelElementOrbitalEccentricity.MouseEnter += Control_Enter;
		labelElementOrbitalEccentricity.MouseLeave += Control_Leave;
		// 
		// labelDesignationOrbitalEccentricity
		// 
		labelDesignationOrbitalEccentricity.AccessibleDescription = "Shows the readable designation for orbital eccentricity record";
		labelDesignationOrbitalEccentricity.AccessibleName = "Readable designation for orbital eccentricity";
		labelDesignationOrbitalEccentricity.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationOrbitalEccentricity.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationOrbitalEccentricity.Dock = DockStyle.Top;
		labelDesignationOrbitalEccentricity.Location = new Point(191, 100);
		labelDesignationOrbitalEccentricity.Margin = new Padding(0);
		labelDesignationOrbitalEccentricity.Name = "labelDesignationOrbitalEccentricity";
		labelDesignationOrbitalEccentricity.Size = new Size(136, 20);
		labelDesignationOrbitalEccentricity.TabIndex = 16;
		labelDesignationOrbitalEccentricity.ToolTipValues.Description = "Shows the readable designation of the asteroid with the record value for the orbital eccentricity.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelDesignationOrbitalEccentricity.ToolTipValues.EnableToolTips = true;
		labelDesignationOrbitalEccentricity.ToolTipValues.Heading = "Readable designation for the orbital eccentricity";
		labelDesignationOrbitalEccentricity.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelDesignationOrbitalEccentricity.Values.Text = "-";
		labelDesignationOrbitalEccentricity.DoubleClick += CopyToClipboard_DoubleClick;
		labelDesignationOrbitalEccentricity.Enter += Control_Enter;
		labelDesignationOrbitalEccentricity.Leave += Control_Leave;
		labelDesignationOrbitalEccentricity.MouseDown += Control_MouseDown;
		labelDesignationOrbitalEccentricity.MouseEnter += Control_Enter;
		labelDesignationOrbitalEccentricity.MouseLeave += Control_Leave;
		// 
		// labelValueOrbitalEccentricity
		// 
		labelValueOrbitalEccentricity.AccessibleDescription = "Shows the record value for the orbital eccentricity";
		labelValueOrbitalEccentricity.AccessibleName = "Record value for the orbital eccentricity";
		labelValueOrbitalEccentricity.AccessibleRole = AccessibleRole.StaticText;
		labelValueOrbitalEccentricity.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueOrbitalEccentricity.Dock = DockStyle.Top;
		labelValueOrbitalEccentricity.Location = new Point(327, 100);
		labelValueOrbitalEccentricity.Margin = new Padding(0);
		labelValueOrbitalEccentricity.Name = "labelValueOrbitalEccentricity";
		labelValueOrbitalEccentricity.Size = new Size(215, 20);
		labelValueOrbitalEccentricity.TabIndex = 17;
		labelValueOrbitalEccentricity.ToolTipValues.Description = "Shows the record value for the orbital eccentricity.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValueOrbitalEccentricity.ToolTipValues.EnableToolTips = true;
		labelValueOrbitalEccentricity.ToolTipValues.Heading = "Record value for the orbital eccentricity";
		labelValueOrbitalEccentricity.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueOrbitalEccentricity.Values.Text = "-";
		labelValueOrbitalEccentricity.DoubleClick += CopyToClipboard_DoubleClick;
		labelValueOrbitalEccentricity.Enter += Control_Enter;
		labelValueOrbitalEccentricity.Leave += Control_Leave;
		labelValueOrbitalEccentricity.MouseDown += Control_MouseDown;
		labelValueOrbitalEccentricity.MouseEnter += Control_Enter;
		labelValueOrbitalEccentricity.MouseLeave += Control_Leave;
		// 
		// labelElementMeanDailyMotion
		// 
		labelElementMeanDailyMotion.AccessibleDescription = "Orbital element: Mean daily motion";
		labelElementMeanDailyMotion.AccessibleName = "Mean daily motion";
		labelElementMeanDailyMotion.AccessibleRole = AccessibleRole.StaticText;
		labelElementMeanDailyMotion.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementMeanDailyMotion.Dock = DockStyle.Top;
		labelElementMeanDailyMotion.Location = new Point(0, 120);
		labelElementMeanDailyMotion.Margin = new Padding(0);
		labelElementMeanDailyMotion.Name = "labelElementMeanDailyMotion";
		labelElementMeanDailyMotion.Size = new Size(191, 20);
		labelElementMeanDailyMotion.TabIndex = 18;
		labelElementMeanDailyMotion.ToolTipValues.Description = "Mean daily motion";
		labelElementMeanDailyMotion.ToolTipValues.EnableToolTips = true;
		labelElementMeanDailyMotion.ToolTipValues.Heading = "Mean daily motion";
		labelElementMeanDailyMotion.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelElementMeanDailyMotion.Values.Text = "Mean daily motion";
		labelElementMeanDailyMotion.Enter += Control_Enter;
		labelElementMeanDailyMotion.Leave += Control_Leave;
		labelElementMeanDailyMotion.MouseDown += Control_MouseDown;
		labelElementMeanDailyMotion.MouseEnter += Control_Enter;
		labelElementMeanDailyMotion.MouseLeave += Control_Leave;
		// 
		// labelDesignationMeanDailyMotion
		// 
		labelDesignationMeanDailyMotion.AccessibleDescription = "Shows the readable designation for the mean daily motion record";
		labelDesignationMeanDailyMotion.AccessibleName = "Readable designation for the mean daily motion";
		labelDesignationMeanDailyMotion.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationMeanDailyMotion.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationMeanDailyMotion.Dock = DockStyle.Top;
		labelDesignationMeanDailyMotion.Location = new Point(191, 120);
		labelDesignationMeanDailyMotion.Margin = new Padding(0);
		labelDesignationMeanDailyMotion.Name = "labelDesignationMeanDailyMotion";
		labelDesignationMeanDailyMotion.Size = new Size(136, 20);
		labelDesignationMeanDailyMotion.TabIndex = 19;
		labelDesignationMeanDailyMotion.ToolTipValues.Description = "Shows the readable designation of the asteroid with the record value for the mean daily motion.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelDesignationMeanDailyMotion.ToolTipValues.EnableToolTips = true;
		labelDesignationMeanDailyMotion.ToolTipValues.Heading = "Readable designation for the mean daily motion";
		labelDesignationMeanDailyMotion.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelDesignationMeanDailyMotion.Values.Text = "-";
		labelDesignationMeanDailyMotion.DoubleClick += CopyToClipboard_DoubleClick;
		labelDesignationMeanDailyMotion.Enter += Control_Enter;
		labelDesignationMeanDailyMotion.Leave += Control_Leave;
		labelDesignationMeanDailyMotion.MouseDown += Control_MouseDown;
		labelDesignationMeanDailyMotion.MouseEnter += Control_Enter;
		labelDesignationMeanDailyMotion.MouseLeave += Control_Leave;
		// 
		// labelValueMeanDailyMotion
		// 
		labelValueMeanDailyMotion.AccessibleDescription = "Shows the record value for mean daily motion";
		labelValueMeanDailyMotion.AccessibleName = "Record value for the mean daily motion";
		labelValueMeanDailyMotion.AccessibleRole = AccessibleRole.StaticText;
		labelValueMeanDailyMotion.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueMeanDailyMotion.Dock = DockStyle.Top;
		labelValueMeanDailyMotion.Location = new Point(327, 120);
		labelValueMeanDailyMotion.Margin = new Padding(0);
		labelValueMeanDailyMotion.Name = "labelValueMeanDailyMotion";
		labelValueMeanDailyMotion.Size = new Size(215, 20);
		labelValueMeanDailyMotion.TabIndex = 20;
		labelValueMeanDailyMotion.ToolTipValues.Description = "Shows the record value for the mean daily motion.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValueMeanDailyMotion.ToolTipValues.EnableToolTips = true;
		labelValueMeanDailyMotion.ToolTipValues.Heading = "Record value for mean daily motion";
		labelValueMeanDailyMotion.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueMeanDailyMotion.Values.Text = "-";
		labelValueMeanDailyMotion.DoubleClick += CopyToClipboard_DoubleClick;
		labelValueMeanDailyMotion.Enter += Control_Enter;
		labelValueMeanDailyMotion.Leave += Control_Leave;
		labelValueMeanDailyMotion.MouseDown += Control_MouseDown;
		labelValueMeanDailyMotion.MouseEnter += Control_Enter;
		labelValueMeanDailyMotion.MouseLeave += Control_Leave;
		// 
		// labelElementSemiMajorAxis
		// 
		labelElementSemiMajorAxis.AccessibleDescription = "Orbital element: Semi-major axis";
		labelElementSemiMajorAxis.AccessibleName = "Semi-major axis";
		labelElementSemiMajorAxis.AccessibleRole = AccessibleRole.StaticText;
		labelElementSemiMajorAxis.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementSemiMajorAxis.Dock = DockStyle.Top;
		labelElementSemiMajorAxis.Location = new Point(0, 140);
		labelElementSemiMajorAxis.Margin = new Padding(0);
		labelElementSemiMajorAxis.Name = "labelElementSemiMajorAxis";
		labelElementSemiMajorAxis.Size = new Size(191, 20);
		labelElementSemiMajorAxis.TabIndex = 21;
		labelElementSemiMajorAxis.ToolTipValues.Description = "Semi-major axis";
		labelElementSemiMajorAxis.ToolTipValues.EnableToolTips = true;
		labelElementSemiMajorAxis.ToolTipValues.Heading = "Semi-major axis";
		labelElementSemiMajorAxis.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelElementSemiMajorAxis.Values.Text = "Semi-major axis";
		labelElementSemiMajorAxis.Enter += Control_Enter;
		labelElementSemiMajorAxis.Leave += Control_Leave;
		labelElementSemiMajorAxis.MouseDown += Control_MouseDown;
		labelElementSemiMajorAxis.MouseEnter += Control_Enter;
		labelElementSemiMajorAxis.MouseLeave += Control_Leave;
		// 
		// labelDesignationSemiMajorAxis
		// 
		labelDesignationSemiMajorAxis.AccessibleDescription = "Shows the readable designation for the semi-major axis record";
		labelDesignationSemiMajorAxis.AccessibleName = "Readable designation for the semi-major axis";
		labelDesignationSemiMajorAxis.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationSemiMajorAxis.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationSemiMajorAxis.Dock = DockStyle.Top;
		labelDesignationSemiMajorAxis.Location = new Point(191, 140);
		labelDesignationSemiMajorAxis.Margin = new Padding(0);
		labelDesignationSemiMajorAxis.Name = "labelDesignationSemiMajorAxis";
		labelDesignationSemiMajorAxis.Size = new Size(136, 20);
		labelDesignationSemiMajorAxis.TabIndex = 22;
		labelDesignationSemiMajorAxis.ToolTipValues.Description = "Shows the readable designation of the asteroid with the record value for the semi-major axis.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelDesignationSemiMajorAxis.ToolTipValues.EnableToolTips = true;
		labelDesignationSemiMajorAxis.ToolTipValues.Heading = "Readable designation for semi-major axis";
		labelDesignationSemiMajorAxis.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelDesignationSemiMajorAxis.Values.Text = "-";
		labelDesignationSemiMajorAxis.DoubleClick += CopyToClipboard_DoubleClick;
		labelDesignationSemiMajorAxis.Enter += Control_Enter;
		labelDesignationSemiMajorAxis.Leave += Control_Leave;
		labelDesignationSemiMajorAxis.MouseDown += Control_MouseDown;
		labelDesignationSemiMajorAxis.MouseEnter += Control_Enter;
		labelDesignationSemiMajorAxis.MouseLeave += Control_Leave;
		// 
		// labelValueSemiMajorAxis
		// 
		labelValueSemiMajorAxis.AccessibleDescription = "Shows the record value for the semi-major axis";
		labelValueSemiMajorAxis.AccessibleName = "Record value for the semi-major axis";
		labelValueSemiMajorAxis.AccessibleRole = AccessibleRole.StaticText;
		labelValueSemiMajorAxis.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueSemiMajorAxis.Dock = DockStyle.Top;
		labelValueSemiMajorAxis.Location = new Point(327, 140);
		labelValueSemiMajorAxis.Margin = new Padding(0);
		labelValueSemiMajorAxis.Name = "labelValueSemiMajorAxis";
		labelValueSemiMajorAxis.Size = new Size(215, 20);
		labelValueSemiMajorAxis.TabIndex = 23;
		labelValueSemiMajorAxis.ToolTipValues.Description = "Shows the record value for the semi-major axis.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValueSemiMajorAxis.ToolTipValues.EnableToolTips = true;
		labelValueSemiMajorAxis.ToolTipValues.Heading = "Record value for the semi-major axis";
		labelValueSemiMajorAxis.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueSemiMajorAxis.Values.Text = "-";
		labelValueSemiMajorAxis.DoubleClick += CopyToClipboard_DoubleClick;
		labelValueSemiMajorAxis.Enter += Control_Enter;
		labelValueSemiMajorAxis.Leave += Control_Leave;
		labelValueSemiMajorAxis.MouseDown += Control_MouseDown;
		labelValueSemiMajorAxis.MouseEnter += Control_Enter;
		labelValueSemiMajorAxis.MouseLeave += Control_Leave;
		// 
		// labelElementAbsoluteMagnitude
		// 
		labelElementAbsoluteMagnitude.AccessibleDescription = "Orbital element: Absolute magnitude (H)";
		labelElementAbsoluteMagnitude.AccessibleName = "Absolute magnitude";
		labelElementAbsoluteMagnitude.AccessibleRole = AccessibleRole.StaticText;
		labelElementAbsoluteMagnitude.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementAbsoluteMagnitude.Dock = DockStyle.Top;
		labelElementAbsoluteMagnitude.Location = new Point(0, 160);
		labelElementAbsoluteMagnitude.Margin = new Padding(0);
		labelElementAbsoluteMagnitude.Name = "labelElementAbsoluteMagnitude";
		labelElementAbsoluteMagnitude.Size = new Size(191, 20);
		labelElementAbsoluteMagnitude.TabIndex = 24;
		labelElementAbsoluteMagnitude.ToolTipValues.Description = "Absolute magnitude (H)";
		labelElementAbsoluteMagnitude.ToolTipValues.EnableToolTips = true;
		labelElementAbsoluteMagnitude.ToolTipValues.Heading = "Absolute magnitude (H)";
		labelElementAbsoluteMagnitude.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelElementAbsoluteMagnitude.Values.Text = "Absolute magnitude (H)";
		labelElementAbsoluteMagnitude.Enter += Control_Enter;
		labelElementAbsoluteMagnitude.Leave += Control_Leave;
		labelElementAbsoluteMagnitude.MouseDown += Control_MouseDown;
		labelElementAbsoluteMagnitude.MouseEnter += Control_Enter;
		labelElementAbsoluteMagnitude.MouseLeave += Control_Leave;
		// 
		// labelDesignationAbsoluteMagnitude
		// 
		labelDesignationAbsoluteMagnitude.AccessibleDescription = "Shows the readable designation for the absolute magnitude record";
		labelDesignationAbsoluteMagnitude.AccessibleName = "Readable designation for the absolute magnitude";
		labelDesignationAbsoluteMagnitude.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationAbsoluteMagnitude.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationAbsoluteMagnitude.Dock = DockStyle.Top;
		labelDesignationAbsoluteMagnitude.Location = new Point(191, 160);
		labelDesignationAbsoluteMagnitude.Margin = new Padding(0);
		labelDesignationAbsoluteMagnitude.Name = "labelDesignationAbsoluteMagnitude";
		labelDesignationAbsoluteMagnitude.Size = new Size(136, 20);
		labelDesignationAbsoluteMagnitude.TabIndex = 25;
		labelDesignationAbsoluteMagnitude.ToolTipValues.Description = "Shows the readable designation of the asteroid with the record value for the absolute magnitude.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelDesignationAbsoluteMagnitude.ToolTipValues.EnableToolTips = true;
		labelDesignationAbsoluteMagnitude.ToolTipValues.Heading = "Readable designation for the absolute magnitude";
		labelDesignationAbsoluteMagnitude.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelDesignationAbsoluteMagnitude.Values.Text = "-";
		labelDesignationAbsoluteMagnitude.DoubleClick += CopyToClipboard_DoubleClick;
		labelDesignationAbsoluteMagnitude.Enter += Control_Enter;
		labelDesignationAbsoluteMagnitude.Leave += Control_Leave;
		labelDesignationAbsoluteMagnitude.MouseDown += Control_MouseDown;
		labelDesignationAbsoluteMagnitude.MouseEnter += Control_Enter;
		labelDesignationAbsoluteMagnitude.MouseLeave += Control_Leave;
		// 
		// labelValueAbsoluteMagnitude
		// 
		labelValueAbsoluteMagnitude.AccessibleDescription = "Shows the record value for the absolute magnitude";
		labelValueAbsoluteMagnitude.AccessibleName = "Record value for the absolute magnitude";
		labelValueAbsoluteMagnitude.AccessibleRole = AccessibleRole.StaticText;
		labelValueAbsoluteMagnitude.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueAbsoluteMagnitude.Dock = DockStyle.Top;
		labelValueAbsoluteMagnitude.Location = new Point(327, 160);
		labelValueAbsoluteMagnitude.Margin = new Padding(0);
		labelValueAbsoluteMagnitude.Name = "labelValueAbsoluteMagnitude";
		labelValueAbsoluteMagnitude.Size = new Size(215, 20);
		labelValueAbsoluteMagnitude.TabIndex = 26;
		labelValueAbsoluteMagnitude.ToolTipValues.Description = "Shows the record value for the absolute magnitude.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValueAbsoluteMagnitude.ToolTipValues.EnableToolTips = true;
		labelValueAbsoluteMagnitude.ToolTipValues.Heading = "Record value for the absolute magnitude";
		labelValueAbsoluteMagnitude.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueAbsoluteMagnitude.Values.Text = "-";
		labelValueAbsoluteMagnitude.DoubleClick += CopyToClipboard_DoubleClick;
		labelValueAbsoluteMagnitude.Enter += Control_Enter;
		labelValueAbsoluteMagnitude.Leave += Control_Leave;
		labelValueAbsoluteMagnitude.MouseDown += Control_MouseDown;
		labelValueAbsoluteMagnitude.MouseEnter += Control_Enter;
		labelValueAbsoluteMagnitude.MouseLeave += Control_Leave;
		// 
		// labelElementSlopeParameter
		// 
		labelElementSlopeParameter.AccessibleDescription = "Orbital element: Slope parameter (G)";
		labelElementSlopeParameter.AccessibleName = "Slope parameter";
		labelElementSlopeParameter.AccessibleRole = AccessibleRole.StaticText;
		labelElementSlopeParameter.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementSlopeParameter.Dock = DockStyle.Top;
		labelElementSlopeParameter.Location = new Point(0, 180);
		labelElementSlopeParameter.Margin = new Padding(0);
		labelElementSlopeParameter.Name = "labelElementSlopeParameter";
		labelElementSlopeParameter.Size = new Size(191, 20);
		labelElementSlopeParameter.TabIndex = 27;
		labelElementSlopeParameter.ToolTipValues.Description = "Slope parameter (G)";
		labelElementSlopeParameter.ToolTipValues.EnableToolTips = true;
		labelElementSlopeParameter.ToolTipValues.Heading = "Slope parameter (G)";
		labelElementSlopeParameter.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelElementSlopeParameter.Values.Text = "Slope parameter (G)";
		labelElementSlopeParameter.Enter += Control_Enter;
		labelElementSlopeParameter.Leave += Control_Leave;
		labelElementSlopeParameter.MouseDown += Control_MouseDown;
		labelElementSlopeParameter.MouseEnter += Control_Enter;
		labelElementSlopeParameter.MouseLeave += Control_Leave;
		// 
		// labelDesignationSlopeParameter
		// 
		labelDesignationSlopeParameter.AccessibleDescription = "Shows the readable designation for the slope parameter record";
		labelDesignationSlopeParameter.AccessibleName = "Readable designation for the slope parameter";
		labelDesignationSlopeParameter.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationSlopeParameter.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationSlopeParameter.Dock = DockStyle.Top;
		labelDesignationSlopeParameter.Location = new Point(191, 180);
		labelDesignationSlopeParameter.Margin = new Padding(0);
		labelDesignationSlopeParameter.Name = "labelDesignationSlopeParameter";
		labelDesignationSlopeParameter.Size = new Size(136, 20);
		labelDesignationSlopeParameter.TabIndex = 28;
		labelDesignationSlopeParameter.ToolTipValues.Description = "Shows the readable designation of the asteroid with the record value for the slope parameter.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelDesignationSlopeParameter.ToolTipValues.EnableToolTips = true;
		labelDesignationSlopeParameter.ToolTipValues.Heading = "Readable designation for the slope parameter";
		labelDesignationSlopeParameter.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelDesignationSlopeParameter.Values.Text = "-";
		labelDesignationSlopeParameter.DoubleClick += CopyToClipboard_DoubleClick;
		labelDesignationSlopeParameter.Enter += Control_Enter;
		labelDesignationSlopeParameter.Leave += Control_Leave;
		labelDesignationSlopeParameter.MouseDown += Control_MouseDown;
		labelDesignationSlopeParameter.MouseEnter += Control_Enter;
		labelDesignationSlopeParameter.MouseLeave += Control_Leave;
		// 
		// labelValueSlopeParameter
		// 
		labelValueSlopeParameter.AccessibleDescription = "Shows the record value for the slope parameter";
		labelValueSlopeParameter.AccessibleName = "Record value for the slope parameter";
		labelValueSlopeParameter.AccessibleRole = AccessibleRole.StaticText;
		labelValueSlopeParameter.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueSlopeParameter.Dock = DockStyle.Top;
		labelValueSlopeParameter.Location = new Point(327, 180);
		labelValueSlopeParameter.Margin = new Padding(0);
		labelValueSlopeParameter.Name = "labelValueSlopeParameter";
		labelValueSlopeParameter.Size = new Size(215, 20);
		labelValueSlopeParameter.TabIndex = 29;
		labelValueSlopeParameter.ToolTipValues.Description = "Shows the record value for the slope parameter.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValueSlopeParameter.ToolTipValues.EnableToolTips = true;
		labelValueSlopeParameter.ToolTipValues.Heading = "Record value for the slope parameter";
		labelValueSlopeParameter.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueSlopeParameter.Values.Text = "-";
		labelValueSlopeParameter.DoubleClick += CopyToClipboard_DoubleClick;
		labelValueSlopeParameter.Enter += Control_Enter;
		labelValueSlopeParameter.Leave += Control_Leave;
		labelValueSlopeParameter.MouseDown += Control_MouseDown;
		labelValueSlopeParameter.MouseEnter += Control_Enter;
		labelValueSlopeParameter.MouseLeave += Control_Leave;
		// 
		// labelElementNumberOfOppositions
		// 
		labelElementNumberOfOppositions.AccessibleDescription = "Orbital element: Number of oppositions";
		labelElementNumberOfOppositions.AccessibleName = "Number of oppositions";
		labelElementNumberOfOppositions.AccessibleRole = AccessibleRole.StaticText;
		labelElementNumberOfOppositions.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementNumberOfOppositions.Dock = DockStyle.Top;
		labelElementNumberOfOppositions.Location = new Point(0, 200);
		labelElementNumberOfOppositions.Margin = new Padding(0);
		labelElementNumberOfOppositions.Name = "labelElementNumberOfOppositions";
		labelElementNumberOfOppositions.Size = new Size(191, 20);
		labelElementNumberOfOppositions.TabIndex = 30;
		labelElementNumberOfOppositions.ToolTipValues.Description = "Number of oppositions";
		labelElementNumberOfOppositions.ToolTipValues.EnableToolTips = true;
		labelElementNumberOfOppositions.ToolTipValues.Heading = "Number of oppositions";
		labelElementNumberOfOppositions.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelElementNumberOfOppositions.Values.Text = "Number of oppositions";
		labelElementNumberOfOppositions.Enter += Control_Enter;
		labelElementNumberOfOppositions.Leave += Control_Leave;
		labelElementNumberOfOppositions.MouseDown += Control_MouseDown;
		labelElementNumberOfOppositions.MouseEnter += Control_Enter;
		labelElementNumberOfOppositions.MouseLeave += Control_Leave;
		// 
		// labelDesignationNumberOfOppositions
		// 
		labelDesignationNumberOfOppositions.AccessibleDescription = "Shows the readable designation for the number of oppositions record";
		labelDesignationNumberOfOppositions.AccessibleName = "Readable designation for the number of oppositions";
		labelDesignationNumberOfOppositions.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationNumberOfOppositions.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationNumberOfOppositions.Dock = DockStyle.Top;
		labelDesignationNumberOfOppositions.Location = new Point(191, 200);
		labelDesignationNumberOfOppositions.Margin = new Padding(0);
		labelDesignationNumberOfOppositions.Name = "labelDesignationNumberOfOppositions";
		labelDesignationNumberOfOppositions.Size = new Size(136, 20);
		labelDesignationNumberOfOppositions.TabIndex = 31;
		labelDesignationNumberOfOppositions.ToolTipValues.Description = "Shows the readable designation of the asteroid with the record value for the number of oppositions.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelDesignationNumberOfOppositions.ToolTipValues.EnableToolTips = true;
		labelDesignationNumberOfOppositions.ToolTipValues.Heading = "Readable designation for the number of oppositions";
		labelDesignationNumberOfOppositions.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelDesignationNumberOfOppositions.Values.Text = "-";
		labelDesignationNumberOfOppositions.DoubleClick += CopyToClipboard_DoubleClick;
		labelDesignationNumberOfOppositions.Enter += Control_Enter;
		labelDesignationNumberOfOppositions.Leave += Control_Leave;
		labelDesignationNumberOfOppositions.MouseDown += Control_MouseDown;
		labelDesignationNumberOfOppositions.MouseEnter += Control_Enter;
		labelDesignationNumberOfOppositions.MouseLeave += Control_Leave;
		// 
		// labelValueNumberOfOppositions
		// 
		labelValueNumberOfOppositions.AccessibleDescription = "Shows the record value for the number of oppositions";
		labelValueNumberOfOppositions.AccessibleName = "Record value for the number of oppositions";
		labelValueNumberOfOppositions.AccessibleRole = AccessibleRole.StaticText;
		labelValueNumberOfOppositions.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueNumberOfOppositions.Dock = DockStyle.Top;
		labelValueNumberOfOppositions.Location = new Point(327, 200);
		labelValueNumberOfOppositions.Margin = new Padding(0);
		labelValueNumberOfOppositions.Name = "labelValueNumberOfOppositions";
		labelValueNumberOfOppositions.Size = new Size(215, 20);
		labelValueNumberOfOppositions.TabIndex = 32;
		labelValueNumberOfOppositions.ToolTipValues.Description = "Shows the record value for the number of oppositions.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValueNumberOfOppositions.ToolTipValues.EnableToolTips = true;
		labelValueNumberOfOppositions.ToolTipValues.Heading = "Record value for the number of oppositions";
		labelValueNumberOfOppositions.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueNumberOfOppositions.Values.Text = "-";
		labelValueNumberOfOppositions.DoubleClick += CopyToClipboard_DoubleClick;
		labelValueNumberOfOppositions.Enter += Control_Enter;
		labelValueNumberOfOppositions.Leave += Control_Leave;
		labelValueNumberOfOppositions.MouseDown += Control_MouseDown;
		labelValueNumberOfOppositions.MouseEnter += Control_Enter;
		labelValueNumberOfOppositions.MouseLeave += Control_Leave;
		// 
		// labelElementNumberOfObservations
		// 
		labelElementNumberOfObservations.AccessibleDescription = "Orbital element: Number of observations";
		labelElementNumberOfObservations.AccessibleName = "Number of observations";
		labelElementNumberOfObservations.AccessibleRole = AccessibleRole.StaticText;
		labelElementNumberOfObservations.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementNumberOfObservations.Dock = DockStyle.Top;
		labelElementNumberOfObservations.Location = new Point(0, 220);
		labelElementNumberOfObservations.Margin = new Padding(0);
		labelElementNumberOfObservations.Name = "labelElementNumberOfObservations";
		labelElementNumberOfObservations.Size = new Size(191, 20);
		labelElementNumberOfObservations.TabIndex = 33;
		labelElementNumberOfObservations.ToolTipValues.Description = "Number of observations";
		labelElementNumberOfObservations.ToolTipValues.EnableToolTips = true;
		labelElementNumberOfObservations.ToolTipValues.Heading = "Number of observations";
		labelElementNumberOfObservations.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelElementNumberOfObservations.Values.Text = "Number of observations";
		labelElementNumberOfObservations.Enter += Control_Enter;
		labelElementNumberOfObservations.Leave += Control_Leave;
		labelElementNumberOfObservations.MouseDown += Control_MouseDown;
		labelElementNumberOfObservations.MouseEnter += Control_Enter;
		labelElementNumberOfObservations.MouseLeave += Control_Leave;
		// 
		// labelDesignationNumberOfObservations
		// 
		labelDesignationNumberOfObservations.AccessibleDescription = "Shows the readable designation for the number of the observations record";
		labelDesignationNumberOfObservations.AccessibleName = "Readable designation for the number of the observations";
		labelDesignationNumberOfObservations.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationNumberOfObservations.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationNumberOfObservations.Dock = DockStyle.Top;
		labelDesignationNumberOfObservations.Location = new Point(191, 220);
		labelDesignationNumberOfObservations.Margin = new Padding(0);
		labelDesignationNumberOfObservations.Name = "labelDesignationNumberOfObservations";
		labelDesignationNumberOfObservations.Size = new Size(136, 20);
		labelDesignationNumberOfObservations.TabIndex = 34;
		labelDesignationNumberOfObservations.ToolTipValues.Description = "Shows the readable designation of the asteroid with the record value for the number of the observations.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelDesignationNumberOfObservations.ToolTipValues.EnableToolTips = true;
		labelDesignationNumberOfObservations.ToolTipValues.Heading = "Readable designation for the number of the observations";
		labelDesignationNumberOfObservations.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelDesignationNumberOfObservations.Values.Text = "-";
		labelDesignationNumberOfObservations.DoubleClick += CopyToClipboard_DoubleClick;
		labelDesignationNumberOfObservations.Enter += Control_Enter;
		labelDesignationNumberOfObservations.Leave += Control_Leave;
		labelDesignationNumberOfObservations.MouseDown += Control_MouseDown;
		labelDesignationNumberOfObservations.MouseEnter += Control_Enter;
		labelDesignationNumberOfObservations.MouseLeave += Control_Leave;
		// 
		// labelValueNumberOfObservations
		// 
		labelValueNumberOfObservations.AccessibleDescription = "Shows the record value for the number of the observations";
		labelValueNumberOfObservations.AccessibleName = "Record value for the number of the observations";
		labelValueNumberOfObservations.AccessibleRole = AccessibleRole.StaticText;
		labelValueNumberOfObservations.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueNumberOfObservations.Dock = DockStyle.Top;
		labelValueNumberOfObservations.Location = new Point(327, 220);
		labelValueNumberOfObservations.Margin = new Padding(0);
		labelValueNumberOfObservations.Name = "labelValueNumberOfObservations";
		labelValueNumberOfObservations.Size = new Size(215, 20);
		labelValueNumberOfObservations.TabIndex = 35;
		labelValueNumberOfObservations.ToolTipValues.Description = "Shows the record value for the number of the observations.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValueNumberOfObservations.ToolTipValues.EnableToolTips = true;
		labelValueNumberOfObservations.ToolTipValues.Heading = "Record value for the number of the observations";
		labelValueNumberOfObservations.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueNumberOfObservations.Values.Text = "-";
		labelValueNumberOfObservations.DoubleClick += CopyToClipboard_DoubleClick;
		labelValueNumberOfObservations.Enter += Control_Enter;
		labelValueNumberOfObservations.Leave += Control_Leave;
		labelValueNumberOfObservations.MouseDown += Control_MouseDown;
		labelValueNumberOfObservations.MouseEnter += Control_Enter;
		labelValueNumberOfObservations.MouseLeave += Control_Leave;
		// 
		// labelElementRmsResidual
		// 
		labelElementRmsResidual.AccessibleDescription = "Orbital element: RMS residual";
		labelElementRmsResidual.AccessibleName = "RMS residual";
		labelElementRmsResidual.AccessibleRole = AccessibleRole.StaticText;
		labelElementRmsResidual.ContextMenuStrip = contextMenuCopyToClipboard;
		labelElementRmsResidual.Dock = DockStyle.Top;
		labelElementRmsResidual.Location = new Point(0, 240);
		labelElementRmsResidual.Margin = new Padding(0);
		labelElementRmsResidual.Name = "labelElementRmsResidual";
		labelElementRmsResidual.Size = new Size(191, 20);
		labelElementRmsResidual.TabIndex = 39;
		labelElementRmsResidual.ToolTipValues.Description = "RMS residual";
		labelElementRmsResidual.ToolTipValues.EnableToolTips = true;
		labelElementRmsResidual.ToolTipValues.Heading = "RMS residual";
		labelElementRmsResidual.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelElementRmsResidual.Values.Text = "RMS residual";
		labelElementRmsResidual.Enter += Control_Enter;
		labelElementRmsResidual.Leave += Control_Leave;
		labelElementRmsResidual.MouseDown += Control_MouseDown;
		labelElementRmsResidual.MouseEnter += Control_Enter;
		labelElementRmsResidual.MouseLeave += Control_Leave;
		// 
		// labelDesignationRmsResidual
		// 
		labelDesignationRmsResidual.AccessibleDescription = "Shows the readable designation for the RMS residual record";
		labelDesignationRmsResidual.AccessibleName = "Readable designation for the RMS residual";
		labelDesignationRmsResidual.AccessibleRole = AccessibleRole.StaticText;
		labelDesignationRmsResidual.ContextMenuStrip = contextMenuCopyToClipboard;
		labelDesignationRmsResidual.Dock = DockStyle.Top;
		labelDesignationRmsResidual.Location = new Point(191, 240);
		labelDesignationRmsResidual.Margin = new Padding(0);
		labelDesignationRmsResidual.Name = "labelDesignationRmsResidual";
		labelDesignationRmsResidual.Size = new Size(136, 20);
		labelDesignationRmsResidual.TabIndex = 40;
		labelDesignationRmsResidual.ToolTipValues.Description = "Shows the readable designation of the asteroid with the record value for the RMS residual.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelDesignationRmsResidual.ToolTipValues.EnableToolTips = true;
		labelDesignationRmsResidual.ToolTipValues.Heading = "Readable designation for the RMS residual";
		labelDesignationRmsResidual.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelDesignationRmsResidual.Values.Text = "-";
		labelDesignationRmsResidual.DoubleClick += CopyToClipboard_DoubleClick;
		labelDesignationRmsResidual.Enter += Control_Enter;
		labelDesignationRmsResidual.Leave += Control_Leave;
		labelDesignationRmsResidual.MouseDown += Control_MouseDown;
		labelDesignationRmsResidual.MouseEnter += Control_Enter;
		labelDesignationRmsResidual.MouseLeave += Control_Leave;
		// 
		// labelValueRmsResidual
		// 
		labelValueRmsResidual.AccessibleDescription = "Shows the record value for the RMS residual";
		labelValueRmsResidual.AccessibleName = "Record value for the RMS residual";
		labelValueRmsResidual.AccessibleRole = AccessibleRole.StaticText;
		labelValueRmsResidual.ContextMenuStrip = contextMenuCopyToClipboard;
		labelValueRmsResidual.Dock = DockStyle.Top;
		labelValueRmsResidual.Location = new Point(327, 240);
		labelValueRmsResidual.Margin = new Padding(0);
		labelValueRmsResidual.Name = "labelValueRmsResidual";
		labelValueRmsResidual.Size = new Size(215, 20);
		labelValueRmsResidual.TabIndex = 41;
		labelValueRmsResidual.ToolTipValues.Description = "Shows the record value for the RMS residual.\r\nDouble-click or right-click to copy the information to the clipboard.";
		labelValueRmsResidual.ToolTipValues.EnableToolTips = true;
		labelValueRmsResidual.ToolTipValues.Heading = "Record value for the RMS residual";
		labelValueRmsResidual.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelValueRmsResidual.Values.Text = "-";
		labelValueRmsResidual.DoubleClick += CopyToClipboard_DoubleClick;
		labelValueRmsResidual.Enter += Control_Enter;
		labelValueRmsResidual.Leave += Control_Leave;
		labelValueRmsResidual.MouseDown += Control_MouseDown;
		labelValueRmsResidual.MouseEnter += Control_Enter;
		labelValueRmsResidual.MouseLeave += Control_Leave;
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
		statusStrip.Size = new Size(542, 22);
		statusStrip.TabIndex = 6;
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
		// backgroundWorker
		// 
		backgroundWorker.WorkerReportsProgress = true;
		backgroundWorker.WorkerSupportsCancellation = true;
		// 
		// toolStripContainer
		// 
		toolStripContainer.AccessibleDescription = "Container";
		toolStripContainer.AccessibleName = "Container";
		toolStripContainer.AccessibleRole = AccessibleRole.Pane;
		// 
		// toolStripContainer.BottomToolStripPanel
		// 
		toolStripContainer.BottomToolStripPanel.AccessibleDescription = "Bottom panel";
		toolStripContainer.BottomToolStripPanel.AccessibleName = "Bottom panel";
		toolStripContainer.BottomToolStripPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.BottomToolStripPanel.Controls.Add(statusStrip);
		// 
		// toolStripContainer.ContentPanel
		// 
		toolStripContainer.ContentPanel.AccessibleDescription = "Content panel";
		toolStripContainer.ContentPanel.AccessibleName = "Content panel";
		toolStripContainer.ContentPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.ContentPanel.Controls.Add(panelMain);
		toolStripContainer.ContentPanel.Size = new Size(542, 263);
		toolStripContainer.Dock = DockStyle.Fill;
		// 
		// toolStripContainer.LeftToolStripPanel
		// 
		toolStripContainer.LeftToolStripPanel.AccessibleDescription = "Left panel";
		toolStripContainer.LeftToolStripPanel.AccessibleName = "Left panel";
		toolStripContainer.LeftToolStripPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.Location = new Point(0, 0);
		toolStripContainer.Name = "toolStripContainer";
		// 
		// toolStripContainer.RightToolStripPanel
		// 
		toolStripContainer.RightToolStripPanel.AccessibleDescription = "Right panel";
		toolStripContainer.RightToolStripPanel.AccessibleName = "Right panel";
		toolStripContainer.RightToolStripPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.Size = new Size(542, 335);
		toolStripContainer.TabIndex = 8;
		toolStripContainer.Text = "toolStripContainer";
		// 
		// toolStripContainer.TopToolStripPanel
		// 
		toolStripContainer.TopToolStripPanel.AccessibleDescription = "Top panel";
		toolStripContainer.TopToolStripPanel.AccessibleName = "Top panel";
		toolStripContainer.TopToolStripPanel.AccessibleRole = AccessibleRole.Pane;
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
		toolStripGenerateList.Items.AddRange(new ToolStripItem[] { buttonStart, buttonCancel, separator2, buttonSortOrderAscending, buttonSortOrderDescending, separator1, dropDownButtonTopTenRecords, separator3, dropDownButtonSaveList });
		toolStripGenerateList.Location = new Point(0, 0);
		toolStripGenerateList.Name = "toolStripGenerateList";
		toolStripGenerateList.Size = new Size(542, 25);
		toolStripGenerateList.Stretch = true;
		toolStripGenerateList.TabIndex = 1;
		toolStripGenerateList.TabStop = true;
		toolStripGenerateList.Text = "Toolbar of generating list";
		toolStripGenerateList.Enter += Control_Enter;
		toolStripGenerateList.Leave += Control_Leave;
		toolStripGenerateList.MouseEnter += Control_Enter;
		toolStripGenerateList.MouseLeave += Control_Leave;
		// 
		// buttonStart
		// 
		buttonStart.AccessibleDescription = "Starts the record detection scan";
		buttonStart.AccessibleName = "Start scan";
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
		// dropDownButtonTopTenRecords
		// 
		dropDownButtonTopTenRecords.AccessibleDescription = "Shows the top ten records";
		dropDownButtonTopTenRecords.AccessibleName = "Top ten records";
		dropDownButtonTopTenRecords.AccessibleRole = AccessibleRole.DropList;
		dropDownButtonTopTenRecords.DropDown = contextMenuTopTenRecords;
		dropDownButtonTopTenRecords.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		dropDownButtonTopTenRecords.ImageTransparentColor = Color.Magenta;
		dropDownButtonTopTenRecords.Name = "dropDownButtonTopTenRecords";
		dropDownButtonTopTenRecords.Size = new Size(117, 22);
		dropDownButtonTopTenRecords.Text = "&Top ten records";
		dropDownButtonTopTenRecords.MouseEnter += Control_Enter;
		dropDownButtonTopTenRecords.MouseLeave += Control_Leave;
		// 
		// contextMenuTopTenRecords
		// 
		contextMenuTopTenRecords.AccessibleDescription = "Shows the context menu of the top ten records";
		contextMenuTopTenRecords.AccessibleName = "context menu of the top ten records";
		contextMenuTopTenRecords.AccessibleRole = AccessibleRole.MenuPopup;
		contextMenuTopTenRecords.AllowClickThrough = true;
		contextMenuTopTenRecords.Font = new Font("Segoe UI", 9F);
		contextMenuTopTenRecords.Items.AddRange(new ToolStripItem[] { menuItemRecordsMeanAnomalyAtTheEpoch, menuItemRecordsArgumentOfThePerihelion, menuItemRecordsLongitudeOfTheAscendingNode, menuItemRecordsInclinationToTheEcliptic, menuItemRecordsOrbitalEccentricity, menuItemRecordsMeanDailyMotion, menuItemRecordsSemiMajorAxis, menuItemRecordsAbsoluteMagnitude, menuItemRecordsSlopeParameter, menuItemRecordsNumberOfOppositions, menuItemRecordsNumberOfObservations, menuItemRecordsRmsResidual });
		contextMenuTopTenRecords.Name = "contextMenuTopTenRecords";
		contextMenuTopTenRecords.OwnerItem = dropDownButtonTopTenRecords;
		contextMenuTopTenRecords.Size = new Size(250, 268);
		contextMenuTopTenRecords.TabStop = true;
		contextMenuTopTenRecords.Text = "Top ten records";
		contextMenuTopTenRecords.Enter += Control_Enter;
		contextMenuTopTenRecords.Leave += Control_Leave;
		contextMenuTopTenRecords.MouseEnter += Control_Enter;
		contextMenuTopTenRecords.MouseLeave += Control_Leave;
		// 
		// menuItemRecordsMeanAnomalyAtTheEpoch
		// 
		menuItemRecordsMeanAnomalyAtTheEpoch.AccessibleDescription = "Shows the record of the mean anomaly at the epoch";
		menuItemRecordsMeanAnomalyAtTheEpoch.AccessibleName = "Record of the mean anomaly at the epoch";
		menuItemRecordsMeanAnomalyAtTheEpoch.AccessibleRole = AccessibleRole.MenuItem;
		menuItemRecordsMeanAnomalyAtTheEpoch.AutoToolTip = true;
		menuItemRecordsMeanAnomalyAtTheEpoch.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		menuItemRecordsMeanAnomalyAtTheEpoch.Name = "menuItemRecordsMeanAnomalyAtTheEpoch";
		menuItemRecordsMeanAnomalyAtTheEpoch.Size = new Size(249, 22);
		menuItemRecordsMeanAnomalyAtTheEpoch.Text = "Mean anomaly at the epoch";
		menuItemRecordsMeanAnomalyAtTheEpoch.Click += RecordsMeanAnomalyAtTheEpoch_Click;
		menuItemRecordsMeanAnomalyAtTheEpoch.MouseEnter += Control_Enter;
		menuItemRecordsMeanAnomalyAtTheEpoch.MouseLeave += Control_Leave;
		// 
		// menuItemRecordsArgumentOfThePerihelion
		// 
		menuItemRecordsArgumentOfThePerihelion.AccessibleDescription = "Shows the record of the argument of the perihelion";
		menuItemRecordsArgumentOfThePerihelion.AccessibleName = "Record of the argument of the perihelion";
		menuItemRecordsArgumentOfThePerihelion.AccessibleRole = AccessibleRole.MenuItem;
		menuItemRecordsArgumentOfThePerihelion.AutoToolTip = true;
		menuItemRecordsArgumentOfThePerihelion.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		menuItemRecordsArgumentOfThePerihelion.Name = "menuItemRecordsArgumentOfThePerihelion";
		menuItemRecordsArgumentOfThePerihelion.Size = new Size(249, 22);
		menuItemRecordsArgumentOfThePerihelion.Text = "Argument of perihelion";
		menuItemRecordsArgumentOfThePerihelion.Click += RecordsArgumentOfThePerihelion_Click;
		menuItemRecordsArgumentOfThePerihelion.MouseEnter += Control_Enter;
		menuItemRecordsArgumentOfThePerihelion.MouseLeave += Control_Leave;
		// 
		// menuItemRecordsLongitudeOfTheAscendingNode
		// 
		menuItemRecordsLongitudeOfTheAscendingNode.AccessibleDescription = "Shows the record of the longitude of the ascending node";
		menuItemRecordsLongitudeOfTheAscendingNode.AccessibleName = "Record of the longitude of the ascending node";
		menuItemRecordsLongitudeOfTheAscendingNode.AccessibleRole = AccessibleRole.MenuItem;
		menuItemRecordsLongitudeOfTheAscendingNode.AutoToolTip = true;
		menuItemRecordsLongitudeOfTheAscendingNode.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		menuItemRecordsLongitudeOfTheAscendingNode.Name = "menuItemRecordsLongitudeOfTheAscendingNode";
		menuItemRecordsLongitudeOfTheAscendingNode.Size = new Size(249, 22);
		menuItemRecordsLongitudeOfTheAscendingNode.Text = "Longitude of the ascending node";
		menuItemRecordsLongitudeOfTheAscendingNode.Click += RecordsLongitudeOfTheAscendingNode_Click;
		menuItemRecordsLongitudeOfTheAscendingNode.MouseEnter += Control_Enter;
		menuItemRecordsLongitudeOfTheAscendingNode.MouseLeave += Control_Leave;
		// 
		// menuItemRecordsInclinationToTheEcliptic
		// 
		menuItemRecordsInclinationToTheEcliptic.AccessibleDescription = "Shows the record of the inclination to the ecliptic";
		menuItemRecordsInclinationToTheEcliptic.AccessibleName = "Record of the inclination to the ecliptic";
		menuItemRecordsInclinationToTheEcliptic.AccessibleRole = AccessibleRole.MenuItem;
		menuItemRecordsInclinationToTheEcliptic.AutoToolTip = true;
		menuItemRecordsInclinationToTheEcliptic.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		menuItemRecordsInclinationToTheEcliptic.Name = "menuItemRecordsInclinationToTheEcliptic";
		menuItemRecordsInclinationToTheEcliptic.Size = new Size(249, 22);
		menuItemRecordsInclinationToTheEcliptic.Text = "Inclination to the ecliptic";
		menuItemRecordsInclinationToTheEcliptic.Click += RecordsInclination_Click;
		menuItemRecordsInclinationToTheEcliptic.MouseEnter += Control_Enter;
		menuItemRecordsInclinationToTheEcliptic.MouseLeave += Control_Leave;
		// 
		// menuItemRecordsOrbitalEccentricity
		// 
		menuItemRecordsOrbitalEccentricity.AccessibleDescription = "Shows the record of the orbital eccentricity";
		menuItemRecordsOrbitalEccentricity.AccessibleName = "Record of the orbital eccentricity";
		menuItemRecordsOrbitalEccentricity.AccessibleRole = AccessibleRole.MenuItem;
		menuItemRecordsOrbitalEccentricity.AutoToolTip = true;
		menuItemRecordsOrbitalEccentricity.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		menuItemRecordsOrbitalEccentricity.Name = "menuItemRecordsOrbitalEccentricity";
		menuItemRecordsOrbitalEccentricity.Size = new Size(249, 22);
		menuItemRecordsOrbitalEccentricity.Text = "Orbital eccentricity";
		menuItemRecordsOrbitalEccentricity.Click += RecordsOrbitalEccentricity_Click;
		menuItemRecordsOrbitalEccentricity.MouseEnter += Control_Enter;
		menuItemRecordsOrbitalEccentricity.MouseLeave += Control_Leave;
		// 
		// menuItemRecordsMeanDailyMotion
		// 
		menuItemRecordsMeanDailyMotion.AccessibleDescription = "Shows the record of the mean daily motion";
		menuItemRecordsMeanDailyMotion.AccessibleName = "Record of the mean daily motion";
		menuItemRecordsMeanDailyMotion.AccessibleRole = AccessibleRole.MenuItem;
		menuItemRecordsMeanDailyMotion.AutoToolTip = true;
		menuItemRecordsMeanDailyMotion.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		menuItemRecordsMeanDailyMotion.Name = "menuItemRecordsMeanDailyMotion";
		menuItemRecordsMeanDailyMotion.Size = new Size(249, 22);
		menuItemRecordsMeanDailyMotion.Text = "Mean daily motion";
		menuItemRecordsMeanDailyMotion.Click += RecordsMeanDailyMotion_Click;
		menuItemRecordsMeanDailyMotion.MouseEnter += Control_Enter;
		menuItemRecordsMeanDailyMotion.MouseLeave += Control_Leave;
		// 
		// menuItemRecordsSemiMajorAxis
		// 
		menuItemRecordsSemiMajorAxis.AccessibleDescription = "Shows the record of the semi-major axis";
		menuItemRecordsSemiMajorAxis.AccessibleName = "Record of the semi-major axis";
		menuItemRecordsSemiMajorAxis.AccessibleRole = AccessibleRole.MenuItem;
		menuItemRecordsSemiMajorAxis.AutoToolTip = true;
		menuItemRecordsSemiMajorAxis.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		menuItemRecordsSemiMajorAxis.Name = "menuItemRecordsSemiMajorAxis";
		menuItemRecordsSemiMajorAxis.Size = new Size(249, 22);
		menuItemRecordsSemiMajorAxis.Text = "Semi-major axis";
		menuItemRecordsSemiMajorAxis.Click += RecordsSemiMajorAxis_Click;
		menuItemRecordsSemiMajorAxis.MouseEnter += Control_Enter;
		menuItemRecordsSemiMajorAxis.MouseLeave += Control_Leave;
		// 
		// menuItemRecordsAbsoluteMagnitude
		// 
		menuItemRecordsAbsoluteMagnitude.AccessibleDescription = "Shows the record of the absolute magnitude";
		menuItemRecordsAbsoluteMagnitude.AccessibleName = "Record of the absolute magnitude";
		menuItemRecordsAbsoluteMagnitude.AccessibleRole = AccessibleRole.MenuItem;
		menuItemRecordsAbsoluteMagnitude.AutoToolTip = true;
		menuItemRecordsAbsoluteMagnitude.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		menuItemRecordsAbsoluteMagnitude.Name = "menuItemRecordsAbsoluteMagnitude";
		menuItemRecordsAbsoluteMagnitude.Size = new Size(249, 22);
		menuItemRecordsAbsoluteMagnitude.Text = "Absolute magnitude";
		menuItemRecordsAbsoluteMagnitude.Click += RecordsAbsoluteMagnitude_Click;
		menuItemRecordsAbsoluteMagnitude.MouseEnter += Control_Enter;
		menuItemRecordsAbsoluteMagnitude.MouseLeave += Control_Leave;
		// 
		// menuItemRecordsSlopeParameter
		// 
		menuItemRecordsSlopeParameter.AccessibleDescription = "Shows the record of the slope parameter";
		menuItemRecordsSlopeParameter.AccessibleName = "Record of the slope parameter";
		menuItemRecordsSlopeParameter.AccessibleRole = AccessibleRole.MenuItem;
		menuItemRecordsSlopeParameter.AutoToolTip = true;
		menuItemRecordsSlopeParameter.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		menuItemRecordsSlopeParameter.Name = "menuItemRecordsSlopeParameter";
		menuItemRecordsSlopeParameter.Size = new Size(249, 22);
		menuItemRecordsSlopeParameter.Text = "Slope parameter";
		menuItemRecordsSlopeParameter.Click += RecordsSlopeParameter_Click;
		menuItemRecordsSlopeParameter.MouseEnter += Control_Enter;
		menuItemRecordsSlopeParameter.MouseLeave += Control_Leave;
		// 
		// menuItemRecordsNumberOfOppositions
		// 
		menuItemRecordsNumberOfOppositions.AccessibleDescription = "Shows the record of the number of oppositions";
		menuItemRecordsNumberOfOppositions.AccessibleName = "Record of the number of oppositions";
		menuItemRecordsNumberOfOppositions.AccessibleRole = AccessibleRole.MenuItem;
		menuItemRecordsNumberOfOppositions.AutoToolTip = true;
		menuItemRecordsNumberOfOppositions.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		menuItemRecordsNumberOfOppositions.Name = "menuItemRecordsNumberOfOppositions";
		menuItemRecordsNumberOfOppositions.Size = new Size(249, 22);
		menuItemRecordsNumberOfOppositions.Text = "Number of oppositions";
		menuItemRecordsNumberOfOppositions.Click += RecordsNumberOfOppositions_Click;
		menuItemRecordsNumberOfOppositions.MouseEnter += Control_Enter;
		menuItemRecordsNumberOfOppositions.MouseLeave += Control_Leave;
		// 
		// menuItemRecordsNumberOfObservations
		// 
		menuItemRecordsNumberOfObservations.AccessibleDescription = "Shows the record of the number of observations";
		menuItemRecordsNumberOfObservations.AccessibleName = "Record of the number of observations";
		menuItemRecordsNumberOfObservations.AccessibleRole = AccessibleRole.MenuItem;
		menuItemRecordsNumberOfObservations.AutoToolTip = true;
		menuItemRecordsNumberOfObservations.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		menuItemRecordsNumberOfObservations.Name = "menuItemRecordsNumberOfObservations";
		menuItemRecordsNumberOfObservations.Size = new Size(249, 22);
		menuItemRecordsNumberOfObservations.Text = "Number of observations";
		menuItemRecordsNumberOfObservations.Click += RecordsNumberOfObservations_Click;
		menuItemRecordsNumberOfObservations.MouseEnter += Control_Enter;
		menuItemRecordsNumberOfObservations.MouseLeave += Control_Leave;
		// 
		// menuItemRecordsRmsResidual
		// 
		menuItemRecordsRmsResidual.AccessibleDescription = "Shows the record of the r.m.s. residual";
		menuItemRecordsRmsResidual.AccessibleName = "Record of the r.m.s. residual";
		menuItemRecordsRmsResidual.AccessibleRole = AccessibleRole.MenuItem;
		menuItemRecordsRmsResidual.AutoToolTip = true;
		menuItemRecordsRmsResidual.Image = FatcowIcons16px.fatcow_text_list_numbers_16px;
		menuItemRecordsRmsResidual.Name = "menuItemRecordsRmsResidual";
		menuItemRecordsRmsResidual.Size = new Size(249, 22);
		menuItemRecordsRmsResidual.Text = "r.m.s. residual";
		menuItemRecordsRmsResidual.Click += RecordsRmsResidual_Click;
		menuItemRecordsRmsResidual.MouseEnter += Control_Enter;
		menuItemRecordsRmsResidual.MouseLeave += Control_Leave;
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
		toolStripProgress.Size = new Size(542, 25);
		toolStripProgress.Stretch = true;
		toolStripProgress.TabIndex = 2;
		toolStripProgress.TabStop = true;
		toolStripProgress.Text = "Toolbar of progress";
		toolStripProgress.Enter += Control_Enter;
		toolStripProgress.Leave += Control_Leave;
		toolStripProgress.MouseEnter += Control_Enter;
		toolStripProgress.MouseLeave += Control_Leave;
		// 
		// labelProgress
		// 
		labelProgress.AccessibleDescription = "Shows the progress of generating";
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
		progressBar.AccessibleDescription = "Shows the progress of generating";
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
		// RecordsForm
		// 
		AccessibleDescription = "Shows the record values for all orbital elements";
		AccessibleName = "Records";
		AccessibleRole = AccessibleRole.Dialog;
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		AutoScroll = true;
		ClientSize = new Size(542, 335);
		Controls.Add(toolStripContainer);
		Icon = (Icon)resources.GetObject("$this.Icon");
		Margin = new Padding(4, 3, 4, 3);
		Name = "RecordsForm";
		SizeGripStyle = SizeGripStyle.Hide;
		StartPosition = FormStartPosition.CenterScreen;
		Text = "Records";
		FormClosing += RecordsForm_FormClosing;
		Load += RecordsForm_Load;
		Enter += Control_Enter;
		Leave += Control_Leave;
		MouseEnter += Control_Enter;
		MouseLeave += Control_Leave;
		((ISupportInitialize)panelMain).EndInit();
		panelMain.ResumeLayout(false);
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
		contextMenuTopTenRecords.ResumeLayout(false);
		toolStripProgress.ResumeLayout(false);
		toolStripProgress.PerformLayout();
		contextMenuShowControlsInStatusBar.ResumeLayout(false);
		ResumeLayout(false);
	}

	#endregion

	/// <summary>Provides the BackgroundWorker component used to perform asynchronous operations.</summary>
	private BackgroundWorker backgroundWorker;

	/// <summary>Gets or sets the context menu for saving the file.</summary>
	/// <remarks>This field is used to represent the context menu that provides options for saving the list in various formats.</remarks>
	private ContextMenuStrip contextMenuSaveToFile;

	/// <summary>Provides a context menu for copying content to the clipboard.</summary>
	private ContextMenuStrip contextMenuCopyToClipboard;

	/// <summary>Gets or sets the shortcut menu for the top ten records.</summary>
	private ContextMenuStrip contextMenuTopTenRecords;

	/// <summary>Gets or sets the context menu that controls which elements are shown in the status bar.</summary>
	/// <remarks>This field is used to represent the context menu that allows users to show or hide specific controls in the status bar.</remarks>
	private ContextMenuStrip contextMenuShowControlsInStatusBar;

	/// <summary>Represents the label that displays the element header.</summary>
	private KryptonLabel labelElementHeader;

	/// <summary>Represents the label for the designation header.</summary>
	private KryptonLabel labelDesignationHeader;

	/// <summary>Gets or sets the label that displays the value header.</summary>
	private KryptonLabel labelValueHeader;

	/// <summary>Gets or sets the label that displays the mean anomaly at the epoch.</summary>
	private KryptonLabel labelElementMeanAnomalyAtTheEpoch;

	/// <summary>Gets or sets the label that displays the Argument of the perihelion.</summary>
	private KryptonLabel labelElementArgumentOfThePerihelion;

	/// <summary>Gets or sets the label that displays the mean Longitude of the ascending node.</summary>
	private KryptonLabel labelElementLongitudeOfTheAscendingNodeDesc;

	/// <summary>Gets or sets the label that displays the inclination to the ecliptic.</summary>
	private KryptonLabel labelElementInclinationToTheEcliptic;

	/// <summary>Gets or sets the label that displays the orbital eccentricity.</summary>
	private KryptonLabel labelElementOrbitalEccentricity;

	/// <summary>Gets or sets the label that displays the mean daily motion.</summary>
	private KryptonLabel labelElementMeanDailyMotion;

	/// <summary>Gets or sets the label that displays the semi-major axis.</summary>
	private KryptonLabel labelElementSemiMajorAxis;

	/// <summary>Gets or sets the label that displays the absolute magnitude.</summary>
	private KryptonLabel labelElementAbsoluteMagnitude;

	/// <summary>Gets or sets the label that displays the slope parameter.</summary>
	private KryptonLabel labelElementSlopeParameter;

	/// <summary>Gets or sets the label that displays the number of oppositions.</summary>
	private KryptonLabel labelElementNumberOfOppositions;

	/// <summary>Gets or sets the label that displays the number of observations.</summary>
	private KryptonLabel labelElementNumberOfObservations;

	/// <summary>Gets or sets the label that displays the rms residual.</summary>
	private KryptonLabel labelElementRmsResidual;

	/// <summary>Represents the label for the designation mean anomaly at the epoch.</summary>
	private KryptonLabel labelDesignationMeanAnomalyAtTheEpoch;

	/// <summary>Represents the label for the designation argument of the perihelion.</summary>
	private KryptonLabel labelDesignationArgumentOfThePerihelion;

	/// <summary>Represents the label for the designation argument of the perihelion.</summary>
	private KryptonLabel labelDesignationLongitudeOfTheAscendingNode;

	/// <summary>Represents the label for the designation longitude of the ascending node.</summary>
	private KryptonLabel labelDesignationInclinationToTheEcliptic;

	/// <summary>Represents the label for the designation inclination to the ecliptic.</summary>
	private KryptonLabel labelDesignationOrbitalEccentricity;

	/// <summary>Represents the label for the designation mean daily motion.</summary>
	private KryptonLabel labelDesignationMeanDailyMotion;

	/// <summary>Represents the label for the designation semi-major axis.</summary>
	private KryptonLabel labelDesignationSemiMajorAxis;

	/// <summary>Represents the label for the designation absolute magnitude.</summary>
	private KryptonLabel labelDesignationAbsoluteMagnitude;

	/// <summary>Represents the label for the designation slope parameter.</summary>
	private KryptonLabel labelDesignationSlopeParameter;

	/// <summary>Represents the label for the designation number of the oppositions.</summary>
	private KryptonLabel labelDesignationNumberOfOppositions;

	/// <summary>Represents the label for the designation number of the observations.</summary>
	private KryptonLabel labelDesignationNumberOfObservations;

	/// <summary>Represents the label for the designation rms residual.</summary>
	private KryptonLabel labelDesignationRmsResidual;

	/// <summary>Represents the label that displays the mean anomaly at the epoch.</summary>
	private KryptonLabel labelValueMeanAnomalyAtTheEpoch;

	/// <summary>Represents the label that displays the argument of th perihelion.</summary>
	private KryptonLabel labelValueArgumentOfThePerihelion;

	/// <summary>Represents the label that displays the longitude of the ascending node.</summary>
	private KryptonLabel labelValueLongitudeOfTheAscendingNode;

	/// <summary>Represents the label that displays the inclination to the ecliptic.</summary>
	private KryptonLabel labelValueInclinationToTheEcliptic;

	/// <summary>Represents the label that displays the orbital eccentricity.</summary>
	private KryptonLabel labelValueOrbitalEccentricity;

	/// <summary>Represents the label that displays the mean daily motion.</summary>
	private KryptonLabel labelValueMeanDailyMotion;

	/// <summary>Represents the label that displays the semi-major axis.</summary>
	private KryptonLabel labelValueSemiMajorAxis;

	/// <summary>Represents the label that displays the absolute magnitude.</summary>
	private KryptonLabel labelValueAbsoluteMagnitude;

	/// <summary>Represents the label that displays the slope parameter.</summary>
	private KryptonLabel labelValueSlopeParameter;

	/// <summary>Represents the label that displays the number of oppositions.</summary>
	private KryptonLabel labelValueNumberOfOppositions;

	/// <summary>Represents the label that displays the number of observations.</summary>
	private KryptonLabel labelValueNumberOfObservations;

	/// <summary>Represents the label that displays the rms residual.</summary>
	private KryptonLabel labelValueRmsResidual;

	/// <summary>Manages Krypton theme and visual style settings for the form.</summary>
	/// <remarks>This field is used to represent the KryptonManager component that manages the visual style and theme of the form.</remarks>
	private KryptonManager kryptonManager;

	/// <summary>Gets or sets the main panel of the form.</summary>
	private KryptonPanel panelMain;

	/// <summary>Represents the progress bar displayed in a Krypton tool strip.</summary>
	private KryptonProgressBarToolStripItem progressBar;

	/// <summary>The status strip displayed at the bottom of the form.</summary>
	/// <remarks>This field is used to represent the status strip that displays information and status messages at the bottom of the form.</remarks>
	private KryptonStatusStrip statusStrip;

	/// <summary>The table layout panel that arranges controls in the form.</summary>
	private KryptonTableLayoutPanel tableLayoutPanel;

	/// <summary>Represents the tool strip used to generate a list.</summary>
	private KryptonToolStrip toolStripGenerateList;

	/// <summary>Represents the tool strip used to display progress information.</summary>
	private KryptonToolStrip toolStripProgress;

	/// <summary>Gets or sets the tool strip button that starts the operation.</summary>
	private ToolStripButton buttonStart;

	/// <summary>Gets or sets the cancel action button.</summary>
	private ToolStripButton buttonCancel;

	/// <summary>Gets or sets the tool strip button that selects ascending sort order.</summary>
	private ToolStripButton buttonSortOrderAscending;

	/// <summary>A tool strip button that selects descending sort order.</summary>
	private ToolStripButton buttonSortOrderDescending;

	/// <summary>Gets or sets the container that provides tool strip layout and hosting.</summary>
	/// <remarks>This field is used to represent the container that hosts the tool strip and manages its layout.</remarks>
	private ToolStripContainer toolStripContainer;

	/// <summary>Gets or sets the drop-down button for saving list operations.</summary>
	private ToolStripDropDownButton dropDownButtonSaveList;

	/// <summary>Represents the drop-down button used to display or select top-ten record options.</summary>
	private ToolStripDropDownButton dropDownButtonTopTenRecords;

	/// <summary>Displays progress information.</summary>
	private ToolStripLabel labelProgress;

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

	/// <summary>Represents the menu item that copies the selected record to the clipboard from the context menu.</summary>
	private ToolStripMenuItem menuItemCopyToClipboardInContextMenu;

	/// <summary>Menu item for displaying the mean anomaly at the epoch.</summary>
	private ToolStripMenuItem menuItemRecordsMeanAnomalyAtTheEpoch;

	/// <summary>Menu item for displaying the mean anomaly at the epoch.</summary>
	private ToolStripMenuItem menuItemRecordsArgumentOfThePerihelion;

	/// <summary>Menu item for displaying the Argument of the perihelion.</summary>
	private ToolStripMenuItem menuItemRecordsLongitudeOfTheAscendingNode;

	/// <summary>Menu item for displaying the inclination to the ecliptic.</summary>
	private ToolStripMenuItem menuItemRecordsInclinationToTheEcliptic;

	/// <summary>Menu item for displaying the orbital eccentricity.</summary>
	private ToolStripMenuItem menuItemRecordsOrbitalEccentricity;

	/// <summary>Menu item for displaying the mean daily motion.</summary>
	private ToolStripMenuItem menuItemRecordsMeanDailyMotion;

	/// <summary>Menu item for displaying the semi-major axis.</summary>
	private ToolStripMenuItem menuItemRecordsSemiMajorAxis;

	/// <summary>Menu item for displaying the absolute magnitude.</summary>
	private ToolStripMenuItem menuItemRecordsAbsoluteMagnitude;

	/// <summary>Menu item for displaying the slope parameter.</summary>
	private ToolStripMenuItem menuItemRecordsSlopeParameter;

	/// <summary>Menu item for displaying the number of oppositions.</summary>
	private ToolStripMenuItem menuItemRecordsNumberOfOppositions;

	/// <summary>Menu item for displaying the number of observations.</summary>
	private ToolStripMenuItem menuItemRecordsNumberOfObservations;

	/// <summary>Menu item for displaying the rms residual.</summary>
	private ToolStripMenuItem menuItemRecordsRmsResidual;

	/// <summary>Gets or sets the menu item that toggles the visibility of the information label.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to toggle the visibility of the information label.</remarks>
	private ToolStripMenuItem menuItemShowInformationLabel;

	/// <summary>Separates adjacent toolbar or menu items.</summary>
	private ToolStripSeparator separator1;

	/// <summary>Separates adjacent toolbar or menu items.</summary>
	private ToolStripSeparator separator2;

	/// <summary>Separates adjacent toolbar or menu items.</summary>
	private ToolStripSeparator separator3;

	/// <summary>Gets or sets the status label that displays informational text.</summary>
	/// <remarks>This field is used to represent the status label that displays informational text.</remarks>
	private ToolStripStatusLabel labelInformation;
}
