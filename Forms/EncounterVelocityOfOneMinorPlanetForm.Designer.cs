/*
 * File:        EncounterParameterOfOneMinorPlanetForm.Designer.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Form for displaying the encounter velocity of a minor planet relative to each of the eight solar system planets.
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

namespace Planetoid_DB.Forms;

/// <summary>Displays a minor planet’s encounter velocities relative to the eight planets of the Solar System.</summary>
/// <remarks>Encounter velocity values are displayed in kilometers per second and can be copied to the clipboard or exported to a file.</remarks>
partial class EncounterVelocityOfOneMinorPlanetForm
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

	/// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
	private void InitializeComponent()
	{
		components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EncounterVelocityOfOneMinorPlanetForm));
		toolStripContainer = new ToolStripContainer();
		statusStrip = new KryptonStatusStrip();
		contextMenuShowControlsInStatusBar = new ContextMenuStrip(components);
		menuItemShowInformationLabel = new ToolStripMenuItem();
		labelInformation = new ToolStripStatusLabel();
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
		menuItemSaveAsYaml = new ToolStripMenuItem();
		menuItemSaveAsToml = new ToolStripMenuItem();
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
		dropDownButtonSaveToFile = new ToolStripDropDownButton();
		labelMercuryDesc = new KryptonLabel();
		contextMenuCopyToClipboard = new ContextMenuStrip(components);
		menuItemCopyToClipboard = new ToolStripMenuItem();
		labelMercuryData = new KryptonLabel();
		labelVenusDesc = new KryptonLabel();
		labelVenusData = new KryptonLabel();
		labelEarthDesc = new KryptonLabel();
		labelEarthData = new KryptonLabel();
		labelMarsDesc = new KryptonLabel();
		labelMarsData = new KryptonLabel();
		labelJupiterDesc = new KryptonLabel();
		labelJupiterData = new KryptonLabel();
		labelSaturnDesc = new KryptonLabel();
		labelSaturnData = new KryptonLabel();
		labelUranusDesc = new KryptonLabel();
		labelUranusData = new KryptonLabel();
		labelNeptuneDesc = new KryptonLabel();
		labelNeptuneData = new KryptonLabel();
		toolStripIcons = new ToolStrip();
		dropDownButtonCopyToClipboard = new ToolStripDropDownButton();
		contextMenuFullCopyToClipboard = new ContextMenuStrip(components);
		menuItemCopyToClipboardEncounterVelocityRelativeToMercury = new ToolStripMenuItem();
		menuItemCopyToClipboardEncounterVelocityRelativeToVenus = new ToolStripMenuItem();
		menuItemCopyToClipboardEncounterVelocityRelativeToEarth = new ToolStripMenuItem();
		menuItemCopyToClipboardEncounterVelocityRelativeToMars = new ToolStripMenuItem();
		menuItemCopyToClipboardEncounterVelocityRelativeToJupiter = new ToolStripMenuItem();
		menuItemCopyToClipboardEncounterVelocityRelativeToSaturn = new ToolStripMenuItem();
		menuItemCopyToClipboardEncounterVelocityRelativeToUranus = new ToolStripMenuItem();
		menuItemCopyToClipboardEncounterVelocityRelativeToNeptune = new ToolStripMenuItem();
		separator1 = new ToolStripSeparator();
		buttonInfo = new ToolStripButton();
		kryptonManager = new KryptonManager(components);
		toolStripContainer.BottomToolStripPanel.SuspendLayout();
		toolStripContainer.ContentPanel.SuspendLayout();
		toolStripContainer.TopToolStripPanel.SuspendLayout();
		toolStripContainer.SuspendLayout();
		statusStrip.SuspendLayout();
		contextMenuShowControlsInStatusBar.SuspendLayout();
		tableLayoutPanel.SuspendLayout();
		contextMenuSaveToFile.SuspendLayout();
		contextMenuCopyToClipboard.SuspendLayout();
		toolStripIcons.SuspendLayout();
		contextMenuFullCopyToClipboard.SuspendLayout();
		SuspendLayout();
		// 
		// toolStripContainer
		// 
		toolStripContainer.AccessibleDescription = "Container to arrange the toolbars";
		toolStripContainer.AccessibleName = "Container to arrange the toolbars";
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
		toolStripContainer.ContentPanel.Size = new Size(358, 164);
		toolStripContainer.Dock = DockStyle.Fill;
		// 
		// toolStripContainer.LeftToolStripPanel
		// 
		toolStripContainer.LeftToolStripPanel.AccessibleDescription = "Just a panel";
		toolStripContainer.LeftToolStripPanel.AccessibleName = "Left Panel";
		toolStripContainer.LeftToolStripPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.Location = new Point(0, 0);
		toolStripContainer.Name = "toolStripContainer";
		// 
		// toolStripContainer.RightToolStripPanel
		// 
		toolStripContainer.RightToolStripPanel.AccessibleDescription = "Just a panel";
		toolStripContainer.RightToolStripPanel.AccessibleName = "Right panel";
		toolStripContainer.RightToolStripPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.Size = new Size(358, 211);
		toolStripContainer.TabIndex = 1;
		toolStripContainer.Text = "toolStripContainer";
		// 
		// toolStripContainer.TopToolStripPanel
		// 
		toolStripContainer.TopToolStripPanel.AccessibleDescription = "Just a panel";
		toolStripContainer.TopToolStripPanel.AccessibleName = "Top panel";
		toolStripContainer.TopToolStripPanel.AccessibleRole = AccessibleRole.Pane;
		toolStripContainer.TopToolStripPanel.Controls.Add(toolStripIcons);
		toolStripContainer.Enter += Control_Enter;
		toolStripContainer.Leave += Control_Leave;
		toolStripContainer.MouseEnter += Control_Enter;
		toolStripContainer.MouseLeave += Control_Leave;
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
		statusStrip.Size = new Size(358, 22);
		statusStrip.TabIndex = 0;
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
		menuItemShowInformationLabel.Click += MenuItemShowInformationLabel_Click;
		menuItemShowInformationLabel.MouseEnter += Control_Enter;
		menuItemShowInformationLabel.MouseLeave += Control_Leave;
		// 
		// labelInformation
		// 
		labelInformation.AccessibleDescription = "Shows some information";
		labelInformation.AccessibleName = "Show some information";
		labelInformation.AccessibleRole = AccessibleRole.StaticText;
		labelInformation.AutoToolTip = true;
		labelInformation.Image = FatcowIcons16px.fatcow_lightbulb_16px;
		labelInformation.Name = "labelInformation";
		labelInformation.Size = new Size(144, 17);
		labelInformation.Text = "some information here";
		labelInformation.MouseEnter += Control_Enter;
		labelInformation.MouseLeave += Control_Leave;
		// 
		// tableLayoutPanel
		// 
		tableLayoutPanel.AccessibleDescription = "Table showing encounter velocity values per planet";
		tableLayoutPanel.AccessibleName = "Encounter velocity table";
		tableLayoutPanel.AccessibleRole = AccessibleRole.Grouping;
		tableLayoutPanel.AutoScroll = true;
		tableLayoutPanel.ColumnCount = 2;
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle());
		tableLayoutPanel.ContextMenuStrip = contextMenuSaveToFile;
		tableLayoutPanel.Controls.Add(labelMercuryDesc, 0, 0);
		tableLayoutPanel.Controls.Add(labelMercuryData, 1, 0);
		tableLayoutPanel.Controls.Add(labelVenusDesc, 0, 1);
		tableLayoutPanel.Controls.Add(labelVenusData, 1, 1);
		tableLayoutPanel.Controls.Add(labelEarthDesc, 0, 2);
		tableLayoutPanel.Controls.Add(labelEarthData, 1, 2);
		tableLayoutPanel.Controls.Add(labelMarsDesc, 0, 3);
		tableLayoutPanel.Controls.Add(labelMarsData, 1, 3);
		tableLayoutPanel.Controls.Add(labelJupiterDesc, 0, 4);
		tableLayoutPanel.Controls.Add(labelJupiterData, 1, 4);
		tableLayoutPanel.Controls.Add(labelSaturnDesc, 0, 5);
		tableLayoutPanel.Controls.Add(labelSaturnData, 1, 5);
		tableLayoutPanel.Controls.Add(labelUranusDesc, 0, 6);
		tableLayoutPanel.Controls.Add(labelUranusData, 1, 6);
		tableLayoutPanel.Controls.Add(labelNeptuneDesc, 0, 7);
		tableLayoutPanel.Controls.Add(labelNeptuneData, 1, 7);
		tableLayoutPanel.Dock = DockStyle.Fill;
		tableLayoutPanel.Location = new Point(0, 0);
		tableLayoutPanel.Name = "tableLayoutPanel";
		tableLayoutPanel.PanelBackStyle = PaletteBackStyle.FormMain;
		tableLayoutPanel.RowCount = 8;
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.RowStyles.Add(new RowStyle());
		tableLayoutPanel.Size = new Size(358, 164);
		tableLayoutPanel.TabIndex = 0;
		tableLayoutPanel.TabStop = true;
		// 
		// contextMenuSaveToFile
		// 
		contextMenuSaveToFile.AccessibleDescription = "Save the encounter velocity data as file";
		contextMenuSaveToFile.AccessibleName = "Save encounter velocity data";
		contextMenuSaveToFile.AccessibleRole = AccessibleRole.MenuPopup;
		contextMenuSaveToFile.AllowClickThrough = true;
		contextMenuSaveToFile.Font = new Font("Segoe UI", 9F);
		contextMenuSaveToFile.Items.AddRange(new ToolStripItem[] { menuItemTextFiles, menuItemWriterDocuments, menuItemSpreadsheetDocuments, menuItemXmlDocuments, menuItemConfigurationFiles, menuItemDatabaseScripts, menuItemPortableDocuments });
		contextMenuSaveToFile.Name = "contextMenuSaveToFile";
		contextMenuSaveToFile.OwnerItem = dropDownButtonSaveToFile;
		contextMenuSaveToFile.Size = new Size(202, 158);
		contextMenuSaveToFile.TabStop = true;
		contextMenuSaveToFile.Text = "&Save encounter velocity data";
		contextMenuSaveToFile.MouseEnter += Control_Enter;
		contextMenuSaveToFile.MouseLeave += Control_Leave;
		// 
		// menuItemTextFiles
		// 
		menuItemTextFiles.AccessibleDescription = "Saves the data as text file";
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
		menuItemSaveAsText.AccessibleDescription = "Saves the data as text file";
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
		menuItemSaveAsLatex.AccessibleDescription = "Saves the data as LaTeX file";
		menuItemSaveAsLatex.AccessibleName = "Save as LaTeX";
		menuItemSaveAsLatex.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsLatex.AutoToolTip = true;
		menuItemSaveAsLatex.Image = FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsLatex.Name = "menuItemSaveAsLatex";
		menuItemSaveAsLatex.Size = new Size(201, 22);
		menuItemSaveAsLatex.Text = "Save as &LaTeX";
		menuItemSaveAsLatex.Click += SaveAsLatex_Click;
		menuItemSaveAsLatex.MouseEnter += Control_Enter;
		menuItemSaveAsLatex.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsMarkdown
		// 
		menuItemSaveAsMarkdown.AccessibleDescription = "Saves the data as Markdown file";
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
		menuItemSaveAsAsciiDoc.AccessibleDescription = "Saves the data as AsciiDoc file";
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
		menuItemSaveAsReStructuredText.AccessibleDescription = "Saves the data as reStructuredText file";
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
		menuItemSaveAsTextile.AccessibleDescription = "Saves the data as Textile file";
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
		menuItemSaveAsTypst.AccessibleDescription = "Saves the data as Typst file";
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
		menuItemWriterDocuments.AccessibleDescription = "Saves the data as writer document";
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
		menuItemSaveAsWord.AccessibleDescription = "Saves the data as Word file";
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
		menuItemSaveAsOdt.AccessibleDescription = "Saves the data as ODT file";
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
		menuItemSaveAsRtf.AccessibleDescription = "Saves the data as RTF file";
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
		menuItemSaveAsAbiword.AccessibleDescription = "Saves the data as Abiword file";
		menuItemSaveAsAbiword.AccessibleName = "Save as Abiword";
		menuItemSaveAsAbiword.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsAbiword.AutoToolTip = true;
		menuItemSaveAsAbiword.Image = FatcowIcons16px.fatcow_page_white_word_16px;
		menuItemSaveAsAbiword.Name = "menuItemSaveAsAbiword";
		menuItemSaveAsAbiword.Size = new Size(257, 22);
		menuItemSaveAsAbiword.Text = "Save as &Abiword (ABW)";
		menuItemSaveAsAbiword.Click += SaveAsAbiword_Click;
		menuItemSaveAsAbiword.MouseEnter += Control_Enter;
		menuItemSaveAsAbiword.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsWps
		// 
		menuItemSaveAsWps.AccessibleDescription = "Saves the data as WPS file";
		menuItemSaveAsWps.AccessibleName = "Save as WPS";
		menuItemSaveAsWps.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsWps.AutoToolTip = true;
		menuItemSaveAsWps.Image = FatcowIcons16px.fatcow_page_white_word_16px;
		menuItemSaveAsWps.Name = "menuItemSaveAsWps";
		menuItemSaveAsWps.Size = new Size(257, 22);
		menuItemSaveAsWps.Text = "Save as WPS &Writer (WPS)";
		menuItemSaveAsWps.Click += SaveAsWps_Click;
		menuItemSaveAsWps.MouseEnter += Control_Enter;
		menuItemSaveAsWps.MouseLeave += Control_Leave;
		// 
		// menuItemSpreadsheetDocuments
		// 
		menuItemSpreadsheetDocuments.AccessibleDescription = "Saves the data as spreadsheet document";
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
		menuItemSaveAsExcel.AccessibleDescription = "Saves the data as Excel file";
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
		menuItemSaveAsOds.AccessibleDescription = "Saves the data as ODS file";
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
		menuItemSaveAsCsv.AccessibleDescription = "Saves the data as CSV file";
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
		menuItemSaveAsTsv.AccessibleDescription = "Saves the data as TSV file";
		menuItemSaveAsTsv.AccessibleName = "Save as TSV";
		menuItemSaveAsTsv.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsTsv.AutoToolTip = true;
		menuItemSaveAsTsv.Image = FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsTsv.Name = "menuItemSaveAsTsv";
		menuItemSaveAsTsv.Size = new Size(301, 22);
		menuItemSaveAsTsv.Text = "Save as &Tab separated value (TSV)";
		menuItemSaveAsTsv.Click += SaveAsTsv_Click;
		menuItemSaveAsTsv.MouseEnter += Control_Enter;
		menuItemSaveAsTsv.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsPsv
		// 
		menuItemSaveAsPsv.AccessibleDescription = "Saves the data as PSV file";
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
		menuItemSaveAsEt.AccessibleDescription = "Saves the data as ET file";
		menuItemSaveAsEt.AccessibleName = "Save as ET";
		menuItemSaveAsEt.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsEt.AutoToolTip = true;
		menuItemSaveAsEt.Image = FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsEt.Name = "menuItemSaveAsEt";
		menuItemSaveAsEt.Size = new Size(301, 22);
		menuItemSaveAsEt.Text = "Save as WPS &ET Spreadsheet (ET)";
		menuItemSaveAsEt.Click += SaveAsEt_Click;
		menuItemSaveAsEt.MouseEnter += Control_Enter;
		menuItemSaveAsEt.MouseLeave += Control_Leave;
		// 
		// menuItemXmlDocuments
		// 
		menuItemXmlDocuments.AccessibleDescription = "Saves the data as XML document";
		menuItemXmlDocuments.AccessibleName = "Save as XML document";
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
		menuItemSaveAsHtml.AccessibleDescription = "Saves the data as HTML file";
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
		menuItemSaveAsXml.AccessibleDescription = "Saves the data as XML file";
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
		menuItemSaveAsDocBook.AccessibleDescription = "Saves the data as DocBook file";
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
		menuItemConfigurationFiles.AccessibleDescription = "Saves the data as configuration file";
		menuItemConfigurationFiles.AccessibleName = "Save as configuration file";
		menuItemConfigurationFiles.AccessibleRole = AccessibleRole.MenuItem;
		menuItemConfigurationFiles.AutoToolTip = true;
		menuItemConfigurationFiles.DropDownItems.AddRange(new ToolStripItem[] { menuItemSaveAsJson, menuItemSaveAsYaml, menuItemSaveAsToml });
		menuItemConfigurationFiles.Image = FatcowIcons16px.fatcow_file_extension_dll_16px;
		menuItemConfigurationFiles.Name = "menuItemConfigurationFiles";
		menuItemConfigurationFiles.Size = new Size(201, 22);
		menuItemConfigurationFiles.Text = "&Configuration files";
		menuItemConfigurationFiles.MouseEnter += Control_Enter;
		menuItemConfigurationFiles.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsJson
		// 
		menuItemSaveAsJson.AccessibleDescription = "Saves the data as JSON file";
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
		// menuItemSaveAsYaml
		// 
		menuItemSaveAsYaml.AccessibleDescription = "Saves the data as YAML file";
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
		// menuItemSaveAsToml
		// 
		menuItemSaveAsToml.AccessibleDescription = "Saves the data as TOML file";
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
		// menuItemDatabaseScripts
		// 
		menuItemDatabaseScripts.AccessibleDescription = "Saves the data as database script";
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
		menuItemSaveAsSql.AccessibleDescription = "Saves the data as SQL file";
		menuItemSaveAsSql.AccessibleName = "Save as SQL";
		menuItemSaveAsSql.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsSql.AutoToolTip = true;
		menuItemSaveAsSql.Image = FatcowIcons16px.fatcow_page_white_database_16px;
		menuItemSaveAsSql.Name = "menuItemSaveAsSql";
		menuItemSaveAsSql.Size = new Size(149, 22);
		menuItemSaveAsSql.Text = "Save as &SQL";
		menuItemSaveAsSql.Click += SaveAsSql_Click;
		menuItemSaveAsSql.MouseEnter += Control_Enter;
		menuItemSaveAsSql.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsSqlite
		// 
		menuItemSaveAsSqlite.AccessibleDescription = "Saves the data as SQLite file";
		menuItemSaveAsSqlite.AccessibleName = "Save as SQLite";
		menuItemSaveAsSqlite.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsSqlite.AutoToolTip = true;
		menuItemSaveAsSqlite.Image = FatcowIcons16px.fatcow_page_white_database_16px;
		menuItemSaveAsSqlite.Name = "menuItemSaveAsSqlite";
		menuItemSaveAsSqlite.Size = new Size(149, 22);
		menuItemSaveAsSqlite.Text = "Save as S&QLite";
		menuItemSaveAsSqlite.Click += SaveAsSqlite_Click;
		menuItemSaveAsSqlite.MouseEnter += Control_Enter;
		menuItemSaveAsSqlite.MouseLeave += Control_Leave;
		// 
		// menuItemPortableDocuments
		// 
		menuItemPortableDocuments.AccessibleDescription = "Saves the data as portable document";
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
		menuItemSaveAsPdf.AccessibleDescription = "Saves the data as PDF file";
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
		menuItemSaveAsPostScript.AccessibleDescription = "Saves the data as PostScript file";
		menuItemSaveAsPostScript.AccessibleName = "Save as PostScript";
		menuItemSaveAsPostScript.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsPostScript.AutoToolTip = true;
		menuItemSaveAsPostScript.Image = FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsPostScript.Name = "menuItemSaveAsPostScript";
		menuItemSaveAsPostScript.Size = new Size(214, 22);
		menuItemSaveAsPostScript.Text = "Save as &PostScript (PS)";
		menuItemSaveAsPostScript.Click += SaveAsPostScript_Click;
		menuItemSaveAsPostScript.MouseEnter += Control_Enter;
		menuItemSaveAsPostScript.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsEpub
		// 
		menuItemSaveAsEpub.AccessibleDescription = "Saves the data as EPUB file";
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
		menuItemSaveAsMobi.AccessibleDescription = "Saves the data as MOBI file";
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
		menuItemSaveAsXps.AccessibleDescription = "Saves the data as XPS file";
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
		menuItemSaveAsFictionBook2.AccessibleDescription = "Saves the data as FictionBook2 file";
		menuItemSaveAsFictionBook2.AccessibleName = "Save as FictionBook2";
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
		menuItemSaveAsChm.AccessibleDescription = "Saves the data as CHM file";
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
		// dropDownButtonSaveToFile
		// 
		dropDownButtonSaveToFile.AccessibleDescription = "Saves information to file";
		dropDownButtonSaveToFile.AccessibleName = "Save to file";
		dropDownButtonSaveToFile.AccessibleRole = AccessibleRole.ButtonDropDown;
		dropDownButtonSaveToFile.DropDown = contextMenuSaveToFile;
		dropDownButtonSaveToFile.Image = FatcowIcons16px.fatcow_diskette_16px;
		dropDownButtonSaveToFile.ImageTransparentColor = Color.Magenta;
		dropDownButtonSaveToFile.Name = "dropDownButtonSaveToFile";
		dropDownButtonSaveToFile.Size = new Size(93, 22);
		dropDownButtonSaveToFile.Text = "&Save to file";
		dropDownButtonSaveToFile.MouseEnter += Control_Enter;
		dropDownButtonSaveToFile.MouseLeave += Control_Leave;
		// 
		// labelMercuryDesc
		// 
		labelMercuryDesc.AccessibleDescription = "Shows the name of the planet Mercury";
		labelMercuryDesc.AccessibleName = "Mercury";
		labelMercuryDesc.AccessibleRole = AccessibleRole.StaticText;
		labelMercuryDesc.ContextMenuStrip = contextMenuCopyToClipboard;
		labelMercuryDesc.Dock = DockStyle.Top;
		labelMercuryDesc.LabelStyle = LabelStyle.BoldPanel;
		labelMercuryDesc.Location = new Point(0, 0);
		labelMercuryDesc.Margin = new Padding(0);
		labelMercuryDesc.Name = "labelMercuryDesc";
		labelMercuryDesc.Size = new Size(93, 20);
		labelMercuryDesc.TabIndex = 0;
		labelMercuryDesc.ToolTipValues.Description = "Encounter velocity of the minor planet relative to Mercury.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelMercuryDesc.ToolTipValues.EnableToolTips = true;
		labelMercuryDesc.ToolTipValues.Heading = "Encounter velocity relative to Mercury";
		labelMercuryDesc.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelMercuryDesc.Values.ExtraText = "km/s";
		labelMercuryDesc.Values.Text = "Mercury";
		labelMercuryDesc.DoubleClick += CopyToClipboard_DoubleClick;
		labelMercuryDesc.Enter += Control_Enter;
		labelMercuryDesc.Leave += Control_Leave;
		labelMercuryDesc.MouseDown += Control_MouseDown;
		labelMercuryDesc.MouseEnter += Control_Enter;
		labelMercuryDesc.MouseLeave += Control_Leave;
		// 
		// contextMenuCopyToClipboard
		// 
		contextMenuCopyToClipboard.AccessibleDescription = "Shows the context menu for copying the Tisserand parameter value to the clipboard";
		contextMenuCopyToClipboard.AccessibleName = "Context menu for copying to the clipboard";
		contextMenuCopyToClipboard.AccessibleRole = AccessibleRole.MenuPopup;
		contextMenuCopyToClipboard.AllowClickThrough = true;
		contextMenuCopyToClipboard.Font = new Font("Segoe UI", 9F);
		contextMenuCopyToClipboard.Items.AddRange(new ToolStripItem[] { menuItemCopyToClipboard });
		contextMenuCopyToClipboard.Name = "contextMenuCopyToClipboard";
		contextMenuCopyToClipboard.Size = new Size(214, 26);
		contextMenuCopyToClipboard.TabStop = true;
		contextMenuCopyToClipboard.Text = "Copy to clipboard";
		contextMenuCopyToClipboard.MouseEnter += Control_Enter;
		contextMenuCopyToClipboard.MouseLeave += Control_Leave;
		// 
		// menuItemCopyToClipboard
		// 
		menuItemCopyToClipboard.AccessibleDescription = "Copies the Tisserand parameter value to the clipboard";
		menuItemCopyToClipboard.AccessibleName = "Copy to clipboard";
		menuItemCopyToClipboard.AccessibleRole = AccessibleRole.MenuItem;
		menuItemCopyToClipboard.AutoToolTip = true;
		menuItemCopyToClipboard.Image = FatcowIcons16px.fatcow_page_copy_16px;
		menuItemCopyToClipboard.Name = "menuItemCopyToClipboard";
		menuItemCopyToClipboard.ShortcutKeyDisplayString = "Strg+C";
		menuItemCopyToClipboard.ShortcutKeys = Keys.Control | Keys.C;
		menuItemCopyToClipboard.Size = new Size(213, 22);
		menuItemCopyToClipboard.Text = "&Copy to clipboard";
		// 
		// labelMercuryData
		// 
		labelMercuryData.AccessibleDescription = "Shows the encounter velocity relative to Mercury in kilometers per second";
		labelMercuryData.AccessibleName = "Encounter velocity relative to Mercury";
		labelMercuryData.AccessibleRole = AccessibleRole.StaticText;
		labelMercuryData.ContextMenuStrip = contextMenuCopyToClipboard;
		labelMercuryData.Dock = DockStyle.Top;
		labelMercuryData.Location = new Point(93, 0);
		labelMercuryData.Margin = new Padding(0);
		labelMercuryData.Name = "labelMercuryData";
		labelMercuryData.Size = new Size(265, 20);
		labelMercuryData.TabIndex = 1;
		labelMercuryData.ToolTipValues.Description = "Shows the encounter velocity relative to Mercury in kilometers per second.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelMercuryData.ToolTipValues.EnableToolTips = true;
		labelMercuryData.ToolTipValues.Heading = "Encounter velocity relative to Mercury";
		labelMercuryData.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelMercuryData.Values.Text = "..................";
		labelMercuryData.DoubleClick += CopyToClipboard_DoubleClick;
		labelMercuryData.Enter += Control_Enter;
		labelMercuryData.Leave += Control_Leave;
		labelMercuryData.MouseDown += Control_MouseDown;
		labelMercuryData.MouseEnter += Control_Enter;
		labelMercuryData.MouseLeave += Control_Leave;
		// 
		// labelVenusDesc
		// 
		labelVenusDesc.AccessibleDescription = "Shows the name of the planet Venus";
		labelVenusDesc.AccessibleName = "Venus";
		labelVenusDesc.AccessibleRole = AccessibleRole.StaticText;
		labelVenusDesc.ContextMenuStrip = contextMenuCopyToClipboard;
		labelVenusDesc.Dock = DockStyle.Top;
		labelVenusDesc.LabelStyle = LabelStyle.BoldPanel;
		labelVenusDesc.Location = new Point(0, 20);
		labelVenusDesc.Margin = new Padding(0);
		labelVenusDesc.Name = "labelVenusDesc";
		labelVenusDesc.Size = new Size(93, 20);
		labelVenusDesc.TabIndex = 2;
		labelVenusDesc.ToolTipValues.Description = "Encounter velocity of the minor planet relative to Venus.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelVenusDesc.ToolTipValues.EnableToolTips = true;
		labelVenusDesc.ToolTipValues.Heading = "Encounter velocity relative to Venus";
		labelVenusDesc.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelVenusDesc.Values.ExtraText = "km/s";
		labelVenusDesc.Values.Text = "Venus";
		labelVenusDesc.DoubleClick += CopyToClipboard_DoubleClick;
		labelVenusDesc.Enter += Control_Enter;
		labelVenusDesc.Leave += Control_Leave;
		labelVenusDesc.MouseDown += Control_MouseDown;
		labelVenusDesc.MouseEnter += Control_Enter;
		labelVenusDesc.MouseLeave += Control_Leave;
		// 
		// labelVenusData
		// 
		labelVenusData.AccessibleDescription = "Shows the encounter velocity relative to Venus in kilometers per second";
		labelVenusData.AccessibleName = "Encounter velocity relative to Venus";
		labelVenusData.AccessibleRole = AccessibleRole.StaticText;
		labelVenusData.ContextMenuStrip = contextMenuCopyToClipboard;
		labelVenusData.Dock = DockStyle.Top;
		labelVenusData.Location = new Point(93, 20);
		labelVenusData.Margin = new Padding(0);
		labelVenusData.Name = "labelVenusData";
		labelVenusData.Size = new Size(265, 20);
		labelVenusData.TabIndex = 3;
		labelVenusData.ToolTipValues.Description = "Shows the encounter velocity relative to Venus in kilometers per second.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelVenusData.ToolTipValues.EnableToolTips = true;
		labelVenusData.ToolTipValues.Heading = "Encounter velocity relative to Venus";
		labelVenusData.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelVenusData.Values.Text = "..................";
		labelVenusData.DoubleClick += CopyToClipboard_DoubleClick;
		labelVenusData.Enter += Control_Enter;
		labelVenusData.Leave += Control_Leave;
		labelVenusData.MouseDown += Control_MouseDown;
		labelVenusData.MouseEnter += Control_Enter;
		labelVenusData.MouseLeave += Control_Leave;
		// 
		// labelEarthDesc
		// 
		labelEarthDesc.AccessibleDescription = "Shows the name of the planet Earth";
		labelEarthDesc.AccessibleName = "Earth";
		labelEarthDesc.AccessibleRole = AccessibleRole.StaticText;
		labelEarthDesc.ContextMenuStrip = contextMenuCopyToClipboard;
		labelEarthDesc.Dock = DockStyle.Top;
		labelEarthDesc.LabelStyle = LabelStyle.BoldPanel;
		labelEarthDesc.Location = new Point(0, 40);
		labelEarthDesc.Margin = new Padding(0);
		labelEarthDesc.Name = "labelEarthDesc";
		labelEarthDesc.Size = new Size(93, 20);
		labelEarthDesc.TabIndex = 4;
		labelEarthDesc.ToolTipValues.Description = "Encounter velocity of the minor planet relative to Earth.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelEarthDesc.ToolTipValues.EnableToolTips = true;
		labelEarthDesc.ToolTipValues.Heading = "Encounter velocity relative to Earth";
		labelEarthDesc.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelEarthDesc.Values.ExtraText = "km/s";
		labelEarthDesc.Values.Text = "Earth";
		labelEarthDesc.DoubleClick += CopyToClipboard_DoubleClick;
		labelEarthDesc.Enter += Control_Enter;
		labelEarthDesc.Leave += Control_Leave;
		labelEarthDesc.MouseDown += Control_MouseDown;
		labelEarthDesc.MouseEnter += Control_Enter;
		labelEarthDesc.MouseLeave += Control_Leave;
		// 
		// labelEarthData
		// 
		labelEarthData.AccessibleDescription = "Shows the encounter velocity relative to Earth in kilometers per second";
		labelEarthData.AccessibleName = "Encounter velocity relative to Earth";
		labelEarthData.AccessibleRole = AccessibleRole.StaticText;
		labelEarthData.ContextMenuStrip = contextMenuCopyToClipboard;
		labelEarthData.Dock = DockStyle.Top;
		labelEarthData.Location = new Point(93, 40);
		labelEarthData.Margin = new Padding(0);
		labelEarthData.Name = "labelEarthData";
		labelEarthData.Size = new Size(265, 20);
		labelEarthData.TabIndex = 5;
		labelEarthData.ToolTipValues.Description = "Shows the encounter velocity relative to Earth in kilometers per second.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelEarthData.ToolTipValues.EnableToolTips = true;
		labelEarthData.ToolTipValues.Heading = "Encounter velocity relative to Earth";
		labelEarthData.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelEarthData.Values.Text = "..................";
		labelEarthData.DoubleClick += CopyToClipboard_DoubleClick;
		labelEarthData.Enter += Control_Enter;
		labelEarthData.Leave += Control_Leave;
		labelEarthData.MouseDown += Control_MouseDown;
		labelEarthData.MouseEnter += Control_Enter;
		labelEarthData.MouseLeave += Control_Leave;
		// 
		// labelMarsDesc
		// 
		labelMarsDesc.AccessibleDescription = "Shows the name of the planet Mars";
		labelMarsDesc.AccessibleName = "Mars";
		labelMarsDesc.AccessibleRole = AccessibleRole.StaticText;
		labelMarsDesc.ContextMenuStrip = contextMenuCopyToClipboard;
		labelMarsDesc.Dock = DockStyle.Top;
		labelMarsDesc.LabelStyle = LabelStyle.BoldPanel;
		labelMarsDesc.Location = new Point(0, 60);
		labelMarsDesc.Margin = new Padding(0);
		labelMarsDesc.Name = "labelMarsDesc";
		labelMarsDesc.Size = new Size(93, 20);
		labelMarsDesc.TabIndex = 6;
		labelMarsDesc.ToolTipValues.Description = "Encounter velocity of the minor planet relative to Mars.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelMarsDesc.ToolTipValues.EnableToolTips = true;
		labelMarsDesc.ToolTipValues.Heading = "Encounter velocity relative to Mars";
		labelMarsDesc.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelMarsDesc.Values.ExtraText = "km/s";
		labelMarsDesc.Values.Text = "Mars";
		labelMarsDesc.DoubleClick += CopyToClipboard_DoubleClick;
		labelMarsDesc.Enter += Control_Enter;
		labelMarsDesc.Leave += Control_Leave;
		labelMarsDesc.MouseDown += Control_MouseDown;
		labelMarsDesc.MouseEnter += Control_Enter;
		labelMarsDesc.MouseLeave += Control_Leave;
		// 
		// labelMarsData
		// 
		labelMarsData.AccessibleDescription = "Shows the encounter velocity relative to Mars in kilometers per second";
		labelMarsData.AccessibleName = "Encounter velocity relative to Mars";
		labelMarsData.AccessibleRole = AccessibleRole.StaticText;
		labelMarsData.ContextMenuStrip = contextMenuCopyToClipboard;
		labelMarsData.Dock = DockStyle.Top;
		labelMarsData.Location = new Point(93, 60);
		labelMarsData.Margin = new Padding(0);
		labelMarsData.Name = "labelMarsData";
		labelMarsData.Size = new Size(265, 20);
		labelMarsData.TabIndex = 7;
		labelMarsData.ToolTipValues.Description = "Shows the encounter velocity relative to Mars in kilometers per second.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelMarsData.ToolTipValues.EnableToolTips = true;
		labelMarsData.ToolTipValues.Heading = "Encounter velocity relative to Mars";
		labelMarsData.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelMarsData.Values.Text = "..................";
		labelMarsData.DoubleClick += CopyToClipboard_DoubleClick;
		labelMarsData.Enter += Control_Enter;
		labelMarsData.Leave += Control_Leave;
		labelMarsData.MouseDown += Control_MouseDown;
		labelMarsData.MouseEnter += Control_Enter;
		labelMarsData.MouseLeave += Control_Leave;
		// 
		// labelJupiterDesc
		// 
		labelJupiterDesc.AccessibleDescription = "Shows the name of the planet Jupiter";
		labelJupiterDesc.AccessibleName = "Jupiter";
		labelJupiterDesc.AccessibleRole = AccessibleRole.StaticText;
		labelJupiterDesc.ContextMenuStrip = contextMenuCopyToClipboard;
		labelJupiterDesc.Dock = DockStyle.Top;
		labelJupiterDesc.LabelStyle = LabelStyle.BoldPanel;
		labelJupiterDesc.Location = new Point(0, 80);
		labelJupiterDesc.Margin = new Padding(0);
		labelJupiterDesc.Name = "labelJupiterDesc";
		labelJupiterDesc.Size = new Size(93, 20);
		labelJupiterDesc.TabIndex = 8;
		labelJupiterDesc.ToolTipValues.Description = "Encounter velocity of the minor planet relative to Jupiter.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelJupiterDesc.ToolTipValues.EnableToolTips = true;
		labelJupiterDesc.ToolTipValues.Heading = "Encounter velocity relative to Jupiter";
		labelJupiterDesc.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelJupiterDesc.Values.ExtraText = "km/s";
		labelJupiterDesc.Values.Text = "Jupiter";
		labelJupiterDesc.DoubleClick += CopyToClipboard_DoubleClick;
		labelJupiterDesc.Enter += Control_Enter;
		labelJupiterDesc.Leave += Control_Leave;
		labelJupiterDesc.MouseDown += Control_MouseDown;
		labelJupiterDesc.MouseEnter += Control_Enter;
		labelJupiterDesc.MouseLeave += Control_Leave;
		// 
		// labelJupiterData
		// 
		labelJupiterData.AccessibleDescription = "Shows the encounter velocity relative to Jupiter in kilometers per second";
		labelJupiterData.AccessibleName = "Encounter velocity relative to Jupiter";
		labelJupiterData.AccessibleRole = AccessibleRole.StaticText;
		labelJupiterData.ContextMenuStrip = contextMenuCopyToClipboard;
		labelJupiterData.Dock = DockStyle.Top;
		labelJupiterData.Location = new Point(93, 80);
		labelJupiterData.Margin = new Padding(0);
		labelJupiterData.Name = "labelJupiterData";
		labelJupiterData.Size = new Size(265, 20);
		labelJupiterData.TabIndex = 9;
		labelJupiterData.ToolTipValues.Description = "Shows the encounter velocity relative to Jupiter in kilometers per second.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelJupiterData.ToolTipValues.EnableToolTips = true;
		labelJupiterData.ToolTipValues.Heading = "Encounter velocity relative to Jupiter";
		labelJupiterData.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelJupiterData.Values.Text = "..................";
		labelJupiterData.DoubleClick += CopyToClipboard_DoubleClick;
		labelJupiterData.Enter += Control_Enter;
		labelJupiterData.Leave += Control_Leave;
		labelJupiterData.MouseDown += Control_MouseDown;
		labelJupiterData.MouseEnter += Control_Enter;
		labelJupiterData.MouseLeave += Control_Leave;
		// 
		// labelSaturnDesc
		// 
		labelSaturnDesc.AccessibleDescription = "Shows the name of the planet Saturn";
		labelSaturnDesc.AccessibleName = "Saturn";
		labelSaturnDesc.AccessibleRole = AccessibleRole.StaticText;
		labelSaturnDesc.ContextMenuStrip = contextMenuCopyToClipboard;
		labelSaturnDesc.Dock = DockStyle.Top;
		labelSaturnDesc.LabelStyle = LabelStyle.BoldPanel;
		labelSaturnDesc.Location = new Point(0, 100);
		labelSaturnDesc.Margin = new Padding(0);
		labelSaturnDesc.Name = "labelSaturnDesc";
		labelSaturnDesc.Size = new Size(93, 20);
		labelSaturnDesc.TabIndex = 10;
		labelSaturnDesc.ToolTipValues.Description = "Encounter velocity of the minor planet relative to Saturn.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelSaturnDesc.ToolTipValues.EnableToolTips = true;
		labelSaturnDesc.ToolTipValues.Heading = "Encounter velocity relative to Saturn";
		labelSaturnDesc.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelSaturnDesc.Values.ExtraText = "km/s";
		labelSaturnDesc.Values.Text = "Saturn";
		labelSaturnDesc.DoubleClick += CopyToClipboard_DoubleClick;
		labelSaturnDesc.Enter += Control_Enter;
		labelSaturnDesc.Leave += Control_Leave;
		labelSaturnDesc.MouseDown += Control_MouseDown;
		labelSaturnDesc.MouseEnter += Control_Enter;
		labelSaturnDesc.MouseLeave += Control_Leave;
		// 
		// labelSaturnData
		// 
		labelSaturnData.AccessibleDescription = "Shows the encounter velocity relative to Saturn in kilometers per second";
		labelSaturnData.AccessibleName = "Encounter velocity relative to Saturn";
		labelSaturnData.AccessibleRole = AccessibleRole.StaticText;
		labelSaturnData.ContextMenuStrip = contextMenuCopyToClipboard;
		labelSaturnData.Dock = DockStyle.Top;
		labelSaturnData.Location = new Point(93, 100);
		labelSaturnData.Margin = new Padding(0);
		labelSaturnData.Name = "labelSaturnData";
		labelSaturnData.Size = new Size(265, 20);
		labelSaturnData.TabIndex = 11;
		labelSaturnData.ToolTipValues.Description = "Shows the encounter velocity relative to Saturn in kilometers per second.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelSaturnData.ToolTipValues.EnableToolTips = true;
		labelSaturnData.ToolTipValues.Heading = "Encounter velocity relative to Saturn";
		labelSaturnData.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelSaturnData.Values.Text = "..................";
		labelSaturnData.DoubleClick += CopyToClipboard_DoubleClick;
		labelSaturnData.Enter += Control_Enter;
		labelSaturnData.Leave += Control_Leave;
		labelSaturnData.MouseDown += Control_MouseDown;
		labelSaturnData.MouseEnter += Control_Enter;
		labelSaturnData.MouseLeave += Control_Leave;
		// 
		// labelUranusDesc
		// 
		labelUranusDesc.AccessibleDescription = "Shows the name of the planet Uranus";
		labelUranusDesc.AccessibleName = "Uranus";
		labelUranusDesc.AccessibleRole = AccessibleRole.StaticText;
		labelUranusDesc.ContextMenuStrip = contextMenuCopyToClipboard;
		labelUranusDesc.Dock = DockStyle.Top;
		labelUranusDesc.LabelStyle = LabelStyle.BoldPanel;
		labelUranusDesc.Location = new Point(0, 120);
		labelUranusDesc.Margin = new Padding(0);
		labelUranusDesc.Name = "labelUranusDesc";
		labelUranusDesc.Size = new Size(93, 20);
		labelUranusDesc.TabIndex = 12;
		labelUranusDesc.ToolTipValues.Description = "Encounter velocity of the minor planet relative to Uranus.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelUranusDesc.ToolTipValues.EnableToolTips = true;
		labelUranusDesc.ToolTipValues.Heading = "Encounter velocity relative to Uranus";
		labelUranusDesc.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelUranusDesc.Values.ExtraText = "km/s";
		labelUranusDesc.Values.Text = "Uranus";
		labelUranusDesc.DoubleClick += CopyToClipboard_DoubleClick;
		labelUranusDesc.Enter += Control_Enter;
		labelUranusDesc.Leave += Control_Leave;
		labelUranusDesc.MouseDown += Control_MouseDown;
		labelUranusDesc.MouseEnter += Control_Enter;
		labelUranusDesc.MouseLeave += Control_Leave;
		// 
		// labelUranusData
		// 
		labelUranusData.AccessibleDescription = "Shows the encounter velocity relative to Uranus in kilometers per second";
		labelUranusData.AccessibleName = "Encounter velocity relative to Uranus";
		labelUranusData.AccessibleRole = AccessibleRole.StaticText;
		labelUranusData.ContextMenuStrip = contextMenuCopyToClipboard;
		labelUranusData.Dock = DockStyle.Top;
		labelUranusData.Location = new Point(93, 120);
		labelUranusData.Margin = new Padding(0);
		labelUranusData.Name = "labelUranusData";
		labelUranusData.Size = new Size(265, 20);
		labelUranusData.TabIndex = 13;
		labelUranusData.ToolTipValues.Description = "Shows the encounter velocity relative to Uranus in kilometers per second.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelUranusData.ToolTipValues.EnableToolTips = true;
		labelUranusData.ToolTipValues.Heading = "Encounter velocity relative to Uranus";
		labelUranusData.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelUranusData.Values.Text = "..................";
		labelUranusData.DoubleClick += CopyToClipboard_DoubleClick;
		labelUranusData.Enter += Control_Enter;
		labelUranusData.Leave += Control_Leave;
		labelUranusData.MouseDown += Control_MouseDown;
		labelUranusData.MouseEnter += Control_Enter;
		labelUranusData.MouseLeave += Control_Leave;
		// 
		// labelNeptuneDesc
		// 
		labelNeptuneDesc.AccessibleDescription = "Shows the name of the planet Neptune";
		labelNeptuneDesc.AccessibleName = "Neptune";
		labelNeptuneDesc.AccessibleRole = AccessibleRole.StaticText;
		labelNeptuneDesc.ContextMenuStrip = contextMenuCopyToClipboard;
		labelNeptuneDesc.Dock = DockStyle.Top;
		labelNeptuneDesc.LabelStyle = LabelStyle.BoldPanel;
		labelNeptuneDesc.Location = new Point(0, 140);
		labelNeptuneDesc.Margin = new Padding(0);
		labelNeptuneDesc.Name = "labelNeptuneDesc";
		labelNeptuneDesc.Size = new Size(93, 20);
		labelNeptuneDesc.TabIndex = 14;
		labelNeptuneDesc.ToolTipValues.Description = "Encounter velocity of the minor planet relative to Neptune.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelNeptuneDesc.ToolTipValues.EnableToolTips = true;
		labelNeptuneDesc.ToolTipValues.Heading = "Encounter velocity relative to Neptune";
		labelNeptuneDesc.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelNeptuneDesc.Values.ExtraText = "km/s";
		labelNeptuneDesc.Values.Text = "Neptune";
		labelNeptuneDesc.DoubleClick += CopyToClipboard_DoubleClick;
		labelNeptuneDesc.Enter += Control_Enter;
		labelNeptuneDesc.Leave += Control_Leave;
		labelNeptuneDesc.MouseDown += Control_MouseDown;
		labelNeptuneDesc.MouseEnter += Control_Enter;
		labelNeptuneDesc.MouseLeave += Control_Leave;
		// 
		// labelNeptuneData
		// 
		labelNeptuneData.AccessibleDescription = "Shows the encounter velocity relative to Neptune in kilometers per second";
		labelNeptuneData.AccessibleName = "Encounter velocity relative to Neptune";
		labelNeptuneData.AccessibleRole = AccessibleRole.StaticText;
		labelNeptuneData.ContextMenuStrip = contextMenuCopyToClipboard;
		labelNeptuneData.Dock = DockStyle.Top;
		labelNeptuneData.Location = new Point(93, 140);
		labelNeptuneData.Margin = new Padding(0);
		labelNeptuneData.Name = "labelNeptuneData";
		labelNeptuneData.Size = new Size(265, 20);
		labelNeptuneData.TabIndex = 15;
		labelNeptuneData.ToolTipValues.Description = "Shows the Encounter velocity relative to Neptune in kilometers per second.\r\nDouble-click or right-click to copy the value to the clipboard.";
		labelNeptuneData.ToolTipValues.EnableToolTips = true;
		labelNeptuneData.ToolTipValues.Heading = "Encounter velocity relative to Neptune";
		labelNeptuneData.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		labelNeptuneData.Values.Text = "..................";
		labelNeptuneData.DoubleClick += CopyToClipboard_DoubleClick;
		labelNeptuneData.Enter += Control_Enter;
		labelNeptuneData.Leave += Control_Leave;
		labelNeptuneData.MouseDown += Control_MouseDown;
		labelNeptuneData.MouseEnter += Control_Enter;
		labelNeptuneData.MouseLeave += Control_Leave;
		// 
		// toolStripIcons
		// 
		toolStripIcons.AccessibleDescription = "Toolbar for exporting data";
		toolStripIcons.AccessibleName = "Toolbar for exporting data";
		toolStripIcons.AccessibleRole = AccessibleRole.ToolBar;
		toolStripIcons.AllowClickThrough = true;
		toolStripIcons.AllowItemReorder = true;
		toolStripIcons.BackColor = Color.Transparent;
		toolStripIcons.Dock = DockStyle.None;
		toolStripIcons.Font = new Font("Segoe UI", 9F);
		toolStripIcons.Items.AddRange(new ToolStripItem[] { dropDownButtonSaveToFile, dropDownButtonCopyToClipboard, separator1, buttonInfo });
		toolStripIcons.Location = new Point(0, 0);
		toolStripIcons.Name = "toolStripIcons";
		toolStripIcons.Size = new Size(358, 25);
		toolStripIcons.Stretch = true;
		toolStripIcons.TabIndex = 0;
		toolStripIcons.TabStop = true;
		toolStripIcons.Text = "Toolbar for exporting data";
		toolStripIcons.Enter += Control_Enter;
		toolStripIcons.Leave += Control_Leave;
		toolStripIcons.MouseEnter += Control_Enter;
		toolStripIcons.MouseLeave += Control_Leave;
		// 
		// dropDownButtonCopyToClipboard
		// 
		dropDownButtonCopyToClipboard.AccessibleDescription = "Copies information to clipboard";
		dropDownButtonCopyToClipboard.AccessibleName = "Copy to clipboard";
		dropDownButtonCopyToClipboard.AccessibleRole = AccessibleRole.ButtonDropDown;
		dropDownButtonCopyToClipboard.DropDown = contextMenuFullCopyToClipboard;
		dropDownButtonCopyToClipboard.Image = FatcowIcons16px.fatcow_page_copy_16px;
		dropDownButtonCopyToClipboard.ImageTransparentColor = Color.Magenta;
		dropDownButtonCopyToClipboard.Name = "dropDownButtonCopyToClipboard";
		dropDownButtonCopyToClipboard.Size = new Size(131, 22);
		dropDownButtonCopyToClipboard.Text = "&Copy to clipboard";
		dropDownButtonCopyToClipboard.MouseEnter += Control_Enter;
		dropDownButtonCopyToClipboard.MouseLeave += Control_Leave;
		// 
		// contextMenuFullCopyToClipboard
		// 
		contextMenuFullCopyToClipboard.AccessibleDescription = "Shows the context menu for copying Tisserand parameters to the clipboard";
		contextMenuFullCopyToClipboard.AccessibleName = "Context menu for copying Tisserand parameters to the clipboard";
		contextMenuFullCopyToClipboard.AccessibleRole = AccessibleRole.MenuPopup;
		contextMenuFullCopyToClipboard.Font = new Font("Segoe UI", 9F);
		contextMenuFullCopyToClipboard.Items.AddRange(new ToolStripItem[] { menuItemCopyToClipboardEncounterVelocityRelativeToMercury, menuItemCopyToClipboardEncounterVelocityRelativeToVenus, menuItemCopyToClipboardEncounterVelocityRelativeToEarth, menuItemCopyToClipboardEncounterVelocityRelativeToMars, menuItemCopyToClipboardEncounterVelocityRelativeToJupiter, menuItemCopyToClipboardEncounterVelocityRelativeToSaturn, menuItemCopyToClipboardEncounterVelocityRelativeToUranus, menuItemCopyToClipboardEncounterVelocityRelativeToNeptune });
		contextMenuFullCopyToClipboard.Name = "Context menu for copying Tisserand parameters to the clipboard";
		contextMenuFullCopyToClipboard.OwnerItem = dropDownButtonCopyToClipboard;
		contextMenuFullCopyToClipboard.Size = new Size(121, 180);
		contextMenuFullCopyToClipboard.Text = "Copy to clipboard";
		contextMenuFullCopyToClipboard.MouseEnter += Control_Enter;
		contextMenuFullCopyToClipboard.MouseLeave += Control_Leave;
		// 
		// menuItemCopyToClipboardEncounterVelocityRelativeToMercury
		// 
		menuItemCopyToClipboardEncounterVelocityRelativeToMercury.AccessibleDescription = "Copies to clipboard: Encounter velocity relative to Mercury";
		menuItemCopyToClipboardEncounterVelocityRelativeToMercury.AccessibleName = "Copy to clipboard: Encounter velocity relative to Mercury";
		menuItemCopyToClipboardEncounterVelocityRelativeToMercury.AccessibleRole = AccessibleRole.MenuItem;
		menuItemCopyToClipboardEncounterVelocityRelativeToMercury.AutoToolTip = true;
		menuItemCopyToClipboardEncounterVelocityRelativeToMercury.Image = FatcowIcons16px.fatcow_page_copy_16px;
		menuItemCopyToClipboardEncounterVelocityRelativeToMercury.Name = "menuItemCopyToClipboardEncounterVelocityRelativeToMercury";
		menuItemCopyToClipboardEncounterVelocityRelativeToMercury.Size = new Size(120, 22);
		menuItemCopyToClipboardEncounterVelocityRelativeToMercury.Text = "&Mercury";
		menuItemCopyToClipboardEncounterVelocityRelativeToMercury.Click += MenuItemCopyToClipboardEncounterVelocityRelativeToMercury_Click;
		menuItemCopyToClipboardEncounterVelocityRelativeToMercury.MouseEnter += Control_Enter;
		menuItemCopyToClipboardEncounterVelocityRelativeToMercury.MouseLeave += Control_Leave;
		// 
		// menuItemCopyToClipboardEncounterVelocityRelativeToVenus
		// 
		menuItemCopyToClipboardEncounterVelocityRelativeToVenus.AccessibleDescription = "Copies to clipboard: Encounter velocity relative to Venus";
		menuItemCopyToClipboardEncounterVelocityRelativeToVenus.AccessibleName = "Copy to clipboard: Encounter velocity relative to Venus";
		menuItemCopyToClipboardEncounterVelocityRelativeToVenus.AccessibleRole = AccessibleRole.MenuItem;
		menuItemCopyToClipboardEncounterVelocityRelativeToVenus.AutoToolTip = true;
		menuItemCopyToClipboardEncounterVelocityRelativeToVenus.Image = FatcowIcons16px.fatcow_page_copy_16px;
		menuItemCopyToClipboardEncounterVelocityRelativeToVenus.Name = "menuItemCopyToClipboardEncounterVelocityRelativeToVenus";
		menuItemCopyToClipboardEncounterVelocityRelativeToVenus.Size = new Size(120, 22);
		menuItemCopyToClipboardEncounterVelocityRelativeToVenus.Text = "&Venus";
		menuItemCopyToClipboardEncounterVelocityRelativeToVenus.Click += MenuItemCopyToClipboardEncounterVelocityRelativeToVenus_Click;
		menuItemCopyToClipboardEncounterVelocityRelativeToVenus.MouseEnter += Control_Enter;
		menuItemCopyToClipboardEncounterVelocityRelativeToVenus.MouseLeave += Control_Leave;
		// 
		// menuItemCopyToClipboardEncounterVelocityRelativeToEarth
		// 
		menuItemCopyToClipboardEncounterVelocityRelativeToEarth.AccessibleDescription = "Copies to clipboard: Encounter velocity relative to Earth";
		menuItemCopyToClipboardEncounterVelocityRelativeToEarth.AccessibleName = "Copy to clipboard: Encounter velocity relative to Earth";
		menuItemCopyToClipboardEncounterVelocityRelativeToEarth.AccessibleRole = AccessibleRole.MenuItem;
		menuItemCopyToClipboardEncounterVelocityRelativeToEarth.AutoToolTip = true;
		menuItemCopyToClipboardEncounterVelocityRelativeToEarth.Image = FatcowIcons16px.fatcow_page_copy_16px;
		menuItemCopyToClipboardEncounterVelocityRelativeToEarth.Name = "menuItemCopyToClipboardEncounterVelocityRelativeToEarth";
		menuItemCopyToClipboardEncounterVelocityRelativeToEarth.Size = new Size(120, 22);
		menuItemCopyToClipboardEncounterVelocityRelativeToEarth.Text = "&Earth";
		menuItemCopyToClipboardEncounterVelocityRelativeToEarth.Click += MenuItemCopyToClipboardEncounterVelocityRelativeToEarth_Click;
		menuItemCopyToClipboardEncounterVelocityRelativeToEarth.MouseEnter += Control_Enter;
		menuItemCopyToClipboardEncounterVelocityRelativeToEarth.MouseLeave += Control_Leave;
		// 
		// menuItemCopyToClipboardEncounterVelocityRelativeToMars
		// 
		menuItemCopyToClipboardEncounterVelocityRelativeToMars.AccessibleDescription = "Copies to clipboard: Encounter velocity relative to Mars";
		menuItemCopyToClipboardEncounterVelocityRelativeToMars.AccessibleName = "Copy to clipboard: Encounter velocity relative to Mars";
		menuItemCopyToClipboardEncounterVelocityRelativeToMars.AccessibleRole = AccessibleRole.MenuItem;
		menuItemCopyToClipboardEncounterVelocityRelativeToMars.AutoToolTip = true;
		menuItemCopyToClipboardEncounterVelocityRelativeToMars.Image = FatcowIcons16px.fatcow_page_copy_16px;
		menuItemCopyToClipboardEncounterVelocityRelativeToMars.Name = "menuItemCopyToClipboardEncounterVelocityRelativeToMars";
		menuItemCopyToClipboardEncounterVelocityRelativeToMars.Size = new Size(120, 22);
		menuItemCopyToClipboardEncounterVelocityRelativeToMars.Text = "M&ars";
		menuItemCopyToClipboardEncounterVelocityRelativeToMars.Click += MenuItemCopyToClipboardEncounterVelocityRelativeToMars_Click;
		menuItemCopyToClipboardEncounterVelocityRelativeToMars.MouseEnter += Control_Enter;
		menuItemCopyToClipboardEncounterVelocityRelativeToMars.MouseLeave += Control_Leave;
		// 
		// menuItemCopyToClipboardEncounterVelocityRelativeToJupiter
		// 
		menuItemCopyToClipboardEncounterVelocityRelativeToJupiter.AccessibleDescription = "Copies to clipboard: Encounter velocity relative to Jupiter";
		menuItemCopyToClipboardEncounterVelocityRelativeToJupiter.AccessibleName = "Copy to clipboard: Encounter velocity relative to Jupiter";
		menuItemCopyToClipboardEncounterVelocityRelativeToJupiter.AccessibleRole = AccessibleRole.MenuItem;
		menuItemCopyToClipboardEncounterVelocityRelativeToJupiter.AutoToolTip = true;
		menuItemCopyToClipboardEncounterVelocityRelativeToJupiter.Image = FatcowIcons16px.fatcow_page_copy_16px;
		menuItemCopyToClipboardEncounterVelocityRelativeToJupiter.Name = "menuItemCopyToClipboardEncounterVelocityRelativeToJupiter";
		menuItemCopyToClipboardEncounterVelocityRelativeToJupiter.Size = new Size(120, 22);
		menuItemCopyToClipboardEncounterVelocityRelativeToJupiter.Text = "&Jupiter";
		menuItemCopyToClipboardEncounterVelocityRelativeToJupiter.Click += MenuItemCopyToClipboardEncounterVelocityRelativeToJupiter_Click;
		menuItemCopyToClipboardEncounterVelocityRelativeToJupiter.MouseEnter += Control_Enter;
		menuItemCopyToClipboardEncounterVelocityRelativeToJupiter.MouseLeave += Control_Leave;
		// 
		// menuItemCopyToClipboardEncounterVelocityRelativeToSaturn
		// 
		menuItemCopyToClipboardEncounterVelocityRelativeToSaturn.AccessibleDescription = "Copies to clipboard: Encounter velocity relative to Saturn";
		menuItemCopyToClipboardEncounterVelocityRelativeToSaturn.AccessibleName = "Copy to clipboard: Encounter velocity relative to Saturn";
		menuItemCopyToClipboardEncounterVelocityRelativeToSaturn.AccessibleRole = AccessibleRole.MenuItem;
		menuItemCopyToClipboardEncounterVelocityRelativeToSaturn.AutoToolTip = true;
		menuItemCopyToClipboardEncounterVelocityRelativeToSaturn.Image = FatcowIcons16px.fatcow_page_copy_16px;
		menuItemCopyToClipboardEncounterVelocityRelativeToSaturn.Name = "menuItemCopyToClipboardEncounterVelocityRelativeToSaturn";
		menuItemCopyToClipboardEncounterVelocityRelativeToSaturn.Size = new Size(120, 22);
		menuItemCopyToClipboardEncounterVelocityRelativeToSaturn.Text = "&Saturn";
		menuItemCopyToClipboardEncounterVelocityRelativeToSaturn.Click += MenuItemCopyToClipboardEncounterVelocityRelativeToSaturn_Click;
		menuItemCopyToClipboardEncounterVelocityRelativeToSaturn.MouseEnter += Control_Enter;
		menuItemCopyToClipboardEncounterVelocityRelativeToSaturn.MouseLeave += Control_Leave;
		// 
		// menuItemCopyToClipboardEncounterVelocityRelativeToUranus
		// 
		menuItemCopyToClipboardEncounterVelocityRelativeToUranus.AccessibleDescription = "Copies to clipboard: Encounter velocity relative to Uranus";
		menuItemCopyToClipboardEncounterVelocityRelativeToUranus.AccessibleName = "Copy to clipboard: Encounter velocity relative to Uranus";
		menuItemCopyToClipboardEncounterVelocityRelativeToUranus.AccessibleRole = AccessibleRole.MenuItem;
		menuItemCopyToClipboardEncounterVelocityRelativeToUranus.AutoToolTip = true;
		menuItemCopyToClipboardEncounterVelocityRelativeToUranus.Image = FatcowIcons16px.fatcow_page_copy_16px;
		menuItemCopyToClipboardEncounterVelocityRelativeToUranus.Name = "menuItemCopyToClipboardEncounterVelocityRelativeToUranus";
		menuItemCopyToClipboardEncounterVelocityRelativeToUranus.Size = new Size(120, 22);
		menuItemCopyToClipboardEncounterVelocityRelativeToUranus.Text = "&Uranus";
		menuItemCopyToClipboardEncounterVelocityRelativeToUranus.Click += MenuItemCopyToClipboardEncounterVelocityRelativeToUranus_Click;
		menuItemCopyToClipboardEncounterVelocityRelativeToUranus.MouseEnter += Control_Enter;
		menuItemCopyToClipboardEncounterVelocityRelativeToUranus.MouseLeave += Control_Leave;
		// 
		// menuItemCopyToClipboardEncounterVelocityRelativeToNeptune
		// 
		menuItemCopyToClipboardEncounterVelocityRelativeToNeptune.AccessibleDescription = "Copies to clipboard: Encounter velocity relative to Neptune";
		menuItemCopyToClipboardEncounterVelocityRelativeToNeptune.AccessibleName = "Copy to clipboard: Encounter velocity relative to Neptune";
		menuItemCopyToClipboardEncounterVelocityRelativeToNeptune.AccessibleRole = AccessibleRole.MenuItem;
		menuItemCopyToClipboardEncounterVelocityRelativeToNeptune.AutoToolTip = true;
		menuItemCopyToClipboardEncounterVelocityRelativeToNeptune.Image = FatcowIcons16px.fatcow_page_copy_16px;
		menuItemCopyToClipboardEncounterVelocityRelativeToNeptune.Name = "menuItemCopyToClipboardEncounterVelocityRelativeToNeptune";
		menuItemCopyToClipboardEncounterVelocityRelativeToNeptune.Size = new Size(120, 22);
		menuItemCopyToClipboardEncounterVelocityRelativeToNeptune.Text = "&Neptune";
		menuItemCopyToClipboardEncounterVelocityRelativeToNeptune.Click += MenuItemCopyToClipboardEncounterVelocityRelativeToNeptune_Click;
		menuItemCopyToClipboardEncounterVelocityRelativeToNeptune.MouseEnter += Control_Enter;
		menuItemCopyToClipboardEncounterVelocityRelativeToNeptune.MouseLeave += Control_Leave;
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
		// buttonInfo
		// 
		buttonInfo.AccessibleDescription = "Shows some information about the encounter velocity";
		buttonInfo.AccessibleName = "Info";
		buttonInfo.AccessibleRole = AccessibleRole.MenuItem;
		buttonInfo.Image = FatcowIcons16px.fatcow_information_16px;
		buttonInfo.ImageTransparentColor = Color.Magenta;
		buttonInfo.Name = "buttonInfo";
		buttonInfo.Size = new Size(90, 22);
		buttonInfo.Text = "Information";
		buttonInfo.Click += ButtonInfo_Click;
		buttonInfo.MouseEnter += Control_Enter;
		buttonInfo.MouseLeave += Control_Leave;
		// 
		// kryptonManager
		// 
		kryptonManager.GlobalPaletteMode = PaletteMode.Global;
		// 
		// EncounterVelocityOfOneMinorPlanetForm
		// 
		AccessibleDescription = "Shows the encounter velocities values of a minor planet relative to the eight solar system planets";
		AccessibleName = "Encounter velocities of a minor planet";
		AccessibleRole = AccessibleRole.Window;
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(358, 211);
		Controls.Add(toolStripContainer);
		Icon = (Icon)resources.GetObject("$this.Icon");
		Name = "EncounterVelocityOfOneMinorPlanetForm";
		SizeGripStyle = SizeGripStyle.Hide;
		StartPosition = FormStartPosition.CenterScreen;
		Text = "Encounter velocities of a minor planet";
		FormClosing += EncounterVelocityOfOneMinorPlanetForm_FormClosing;
		Load += EncounterVelocityOfOneMinorPlanetForm_Load;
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
		contextMenuSaveToFile.ResumeLayout(false);
		contextMenuCopyToClipboard.ResumeLayout(false);
		toolStripIcons.ResumeLayout(false);
		toolStripIcons.PerformLayout();
		contextMenuFullCopyToClipboard.ResumeLayout(false);
		ResumeLayout(false);
	}

	#endregion


	/// <summary>Gets or sets the context menu for saving the file.</summary>
	/// <remarks>This field is used to represent the context menu that provides options for saving the list in various formats.</remarks>
	private ContextMenuStrip contextMenuSaveToFile;
	
	/// <summary>Provides a context menu for copying content to the clipboard.</summary>
	private ContextMenuStrip contextMenuCopyToClipboard;

	/// <summary>Provides the context menu for copying the full content to the clipboard.</summary>
	private ContextMenuStrip contextMenuFullCopyToClipboard;

	/// <summary>Gets or sets the context menu that controls which elements are shown in the status bar.</summary>
	/// <remarks>This field is used to represent the context menu that allows users to show or hide specific controls in the status bar.</remarks>
	private ContextMenuStrip contextMenuShowControlsInStatusBar;
	
	/// <summary>Displays descriptive information about Mercury.</summary>
	private KryptonLabel labelMercuryDesc;
	
	/// <summary>Gets or sets the label that displays Mercury encounter velocity data.</summary>
	private KryptonLabel labelMercuryData;

	/// <summary>Displays descriptive information about Venus.</summary>
	private KryptonLabel labelVenusDesc;

	/// <summary>Gets or sets the label that displays Venus encounter velocity data.</summary>
	private KryptonLabel labelVenusData;

	/// <summary>Displays descriptive information about Earth.</summary>
	private KryptonLabel labelEarthDesc;

	/// <summary>Gets or sets the label that displays Earth encounter velocity data.</summary>
	private KryptonLabel labelEarthData;

	/// <summary>Displays descriptive information about Mars.</summary>
	private KryptonLabel labelMarsDesc;

	/// <summary>Gets or sets the label that displays Mars encounter velocity data.</summary>
	private KryptonLabel labelMarsData;

	/// <summary>Displays descriptive information about Jupiter.</summary>
	private KryptonLabel labelJupiterDesc;

	/// <summary>Gets or sets the label that displays Jupiter encounter velocity data.</summary>
	private KryptonLabel labelJupiterData;

	/// <summary>Displays descriptive information about Saturn.</summary>
	private KryptonLabel labelSaturnDesc;

	/// <summary>Gets or sets the label that displays Saturn encounter velocity data.</summary>
	private KryptonLabel labelSaturnData;

	/// <summary>Displays descriptive information about Uranus.</summary>
	private KryptonLabel labelUranusDesc;

	/// <summary>Gets or sets the label that displays Uranus encounter velocity data.</summary>
	private KryptonLabel labelUranusData;

	/// <summary>Displays descriptive information about Neptune.</summary>
	private KryptonLabel labelNeptuneDesc;

	/// <summary>Gets or sets the label that displays Neptune encounter velocity data.</summary>
	private KryptonLabel labelNeptuneData;
	/// <summary>Manages Krypton theme and visual style settings for the form.</summary>
	/// <remarks>This field is used to represent the KryptonManager component that manages the visual style and theme of the form.</remarks>
	private KryptonManager kryptonManager;

	/// <summary>The status strip displayed at the bottom of the form.</summary>
	/// <remarks>This field is used to represent the status strip that displays information and status messages at the bottom of the form.</remarks>
	private KryptonStatusStrip statusStrip;

	/// <summary>The table layout panel that arranges controls in the form.</summary>
	private KryptonTableLayoutPanel tableLayoutPanel;

	/// <summary>Gets or sets the tool strip that contains the application icons.</summary>
	private ToolStrip toolStripIcons;

	/// <summary>Represents the information toolbar button.</summary>
	private ToolStripButton buttonInfo;
	/// <summary>Gets or sets the container that provides tool strip layout and hosting.</summary>
	/// <remarks>This field is used to represent the container that hosts the tool strip and manages its layout.</remarks>
	private ToolStripContainer toolStripContainer;

	/// <summary>The drop-down button for saving lists in the toolbar.</summary>
	/// <remarks>This field is used to represent the drop-down button that provides options for saving the list in various formats.</remarks>
	private ToolStripDropDownButton dropDownButtonSaveToFile;

	/// <summary>The drop-down button that provides copy-to-clipboard actions.</summary>
	/// <remarks>This field is used to represent the drop-down button that provides options for copying planetary information to the clipboard.</remarks>
	private ToolStripDropDownButton dropDownButtonCopyToClipboard;

	/// <summary>The menu item that copies content to the clipboard.</summary>
	private ToolStripMenuItem menuItemCopyToClipboard;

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

	/// <summary>Menu item that copies encounter velocity relative to Mercury to the clipboard.</summary>
	private ToolStripMenuItem menuItemCopyToClipboardEncounterVelocityRelativeToMercury;

	/// <summary>Menu item that copies encounter velocity relative to Venus to the clipboard.</summary>
	private ToolStripMenuItem menuItemCopyToClipboardEncounterVelocityRelativeToVenus;

	/// <summary>Menu item that copies encounter velocity relative to Earth to the clipboard.</summary>
	private ToolStripMenuItem menuItemCopyToClipboardEncounterVelocityRelativeToEarth;

	/// <summary>Menu item that copies encounter velocity relative to Mars to the clipboard.</summary>
	private ToolStripMenuItem menuItemCopyToClipboardEncounterVelocityRelativeToMars;

	/// <summary>Menu item that copies encounter velocity relative to Jupiter to the clipboard.</summary>
	private ToolStripMenuItem menuItemCopyToClipboardEncounterVelocityRelativeToJupiter;

	/// <summary>Menu item that copies encounter velocity relative to Saturn to the clipboard.</summary>
	private ToolStripMenuItem menuItemCopyToClipboardEncounterVelocityRelativeToSaturn;

	/// <summary>Menu item that copies encounter velocity relative to Uranus to the clipboard.</summary>
	private ToolStripMenuItem menuItemCopyToClipboardEncounterVelocityRelativeToUranus;

	/// <summary>Menu item that copies encounter velocity relative to Neptune to the clipboard.</summary>
	private ToolStripMenuItem menuItemCopyToClipboardEncounterVelocityRelativeToNeptune;

	/// <summary>Gets or sets the menu item that toggles the visibility of the information label.</summary>
	/// <remarks>This field is used to represent the menu item that allows users to toggle the visibility of the information label.</remarks>
	private ToolStripMenuItem menuItemShowInformationLabel;

	/// <summary>Separates related menu items or toolbar controls.</summary>
	private ToolStripSeparator separator1;

	/// <summary>Gets or sets the status label that displays informational text.</summary>
	/// <remarks>This field is used to represent the status label that displays informational text.</remarks>
	private ToolStripStatusLabel labelInformation;

}
