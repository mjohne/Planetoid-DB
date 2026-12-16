/*
 * File:        SearchForm.Designer.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Represents a form that provides a user interface for searching within the MPCORB.DAT file.
 * Remarks:     This file contains the Windows Forms designer-generated code for the SearchForm. Do not modify this file manually.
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

/// <summary>Represents a form that provides a user interface for searching within the MPCORB.DAT file.</summary>
/// <remarks>The form enables users to input search criteria, select orbital elements, and view search results. It includes options for full-text search and displays results in a list format. Use this form to facilitate advanced and customizable searches of the MPCORB.DAT dataset.</remarks>
partial class SearchForm
	{
		/// <summary>Required designer variable.</summary>
		/// <remarks>This field stores the components used by the form.</remarks>
		private System.ComponentModel.IContainer components = null;

		/// <summary>Clean up any resources being used.</summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		/// <remarks>This method disposes of the resources used by the form.</remarks>
		protected override void Dispose(bool disposing)
		{
		if (disposing)
		{
			_cancellationTokenSource?.Cancel();
			_cancellationTokenSource?.Dispose();
			_cancellationTokenSource = null;
			components?.Dispose();
		}
		base.Dispose(disposing: disposing);
	}

	#region Windows Form Designer generated code

	/// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
	/// <remarks>This method initializes the components of the form.</remarks>
	private void InitializeComponent()
	{
		components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchForm));
		panelMain = new KryptonPanel();
		splitContainer = new SplitContainer();
		checkedListBoxElements = new KryptonCheckedListBox();
		contextMenuStripMark = new ContextMenuStrip(components);
		menuItemMarkAll = new ToolStripMenuItem();
		menuItemUnmarkAll = new ToolStripMenuItem();
		listViewResults = new ListView();
		columnHeaderIndex = new ColumnHeader();
		columnHeaderDesignation = new ColumnHeader();
		columnHeaderElement = new ColumnHeader();
		columnHeaderValue = new ColumnHeader();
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
		toolStripContainer = new ToolStripContainer();
		statusStrip = new KryptonStatusStrip();
		labelInformation = new ToolStripStatusLabel();
		toolStripIcons = new KryptonToolStrip();
		labelSearch = new ToolStripLabel();
		textBoxSearch = new ToolStripTextBox();
		buttonFullText = new ToolStripButton();
		separator2 = new ToolStripSeparator();
		buttonSearch = new ToolStripButton();
		buttonCancel = new ToolStripButton();
		separator1 = new ToolStripSeparator();
		labelProgress = new ToolStripLabel();
		progressBar = new KryptonProgressBarToolStripItem();
		separator3 = new ToolStripSeparator();
		buttonGoToObject = new ToolStripButton();
		contextMenuShowControlsInStatusBar = new ContextMenuStrip(components);
		menuItemShowInformationLabel = new ToolStripMenuItem();
		kryptonManager = new KryptonManager(components);
		((System.ComponentModel.ISupportInitialize)panelMain).BeginInit();
		panelMain.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
		splitContainer.Panel1.SuspendLayout();
		splitContainer.Panel2.SuspendLayout();
		splitContainer.SuspendLayout();
		contextMenuStripMark.SuspendLayout();
		contextMenuSaveToFile.SuspendLayout();
		toolStripContainer.BottomToolStripPanel.SuspendLayout();
		toolStripContainer.ContentPanel.SuspendLayout();
		toolStripContainer.TopToolStripPanel.SuspendLayout();
		toolStripContainer.SuspendLayout();
		statusStrip.SuspendLayout();
		toolStripIcons.SuspendLayout();
		contextMenuShowControlsInStatusBar.SuspendLayout();
		SuspendLayout();
		// 
		// panelMain
		// 
		panelMain.AccessibleDescription = "Groups the data";
		panelMain.AccessibleName = "Panel";
		panelMain.AccessibleRole = AccessibleRole.Pane;
		panelMain.AutoScroll = true;
		panelMain.Controls.Add(splitContainer);
		panelMain.Dock = DockStyle.Fill;
		panelMain.Location = new Point(0, 0);
		panelMain.Name = "panelMain";
		panelMain.Size = new Size(851, 426);
		panelMain.TabIndex = 0;
		panelMain.TabStop = true;
		panelMain.Text = "Main panel";
		panelMain.Enter += Control_Enter;
		panelMain.Leave += Control_Leave;
		panelMain.MouseEnter += Control_Enter;
		panelMain.MouseLeave += Control_Leave;
		// 
		// splitContainer
		// 
		splitContainer.AccessibleDescription = "Splits the content of the dialog";
		splitContainer.AccessibleName = "Content splitter";
		splitContainer.AccessibleRole = AccessibleRole.Grouping;
		splitContainer.Dock = DockStyle.Fill;
		splitContainer.FixedPanel = FixedPanel.Panel1;
		splitContainer.Location = new Point(0, 0);
		splitContainer.Name = "splitContainer";
		// 
		// splitContainer.Panel1
		// 
		splitContainer.Panel1.Controls.Add(checkedListBoxElements);
		// 
		// splitContainer.Panel2
		// 
		splitContainer.Panel2.Controls.Add(listViewResults);
		splitContainer.Size = new Size(851, 426);
		splitContainer.SplitterDistance = 207;
		splitContainer.TabIndex = 8;
		splitContainer.Enter += Control_Enter;
		splitContainer.Leave += Control_Leave;
		splitContainer.MouseEnter += Control_Enter;
		splitContainer.MouseLeave += Control_Leave;
		// 
		// checkedListBoxElements
		// 
		checkedListBoxElements.AccessibleDescription = "Shows the list of selectable elements";
		checkedListBoxElements.AccessibleName = "List of selectable elements";
		checkedListBoxElements.AccessibleRole = AccessibleRole.List;
		checkedListBoxElements.CheckOnClick = true;
		checkedListBoxElements.ContextMenuStrip = contextMenuStripMark;
		checkedListBoxElements.Dock = DockStyle.Fill;
		checkedListBoxElements.HorizontalScrollbar = true;
		checkedListBoxElements.Location = new Point(0, 0);
		checkedListBoxElements.Name = "checkedListBoxElements";
		checkedListBoxElements.Size = new Size(207, 426);
		checkedListBoxElements.TabIndex = 0;
		checkedListBoxElements.ToolTipValues.Description = "Shows the list of selectable elements";
		checkedListBoxElements.ToolTipValues.EnableToolTips = true;
		checkedListBoxElements.ToolTipValues.Heading = "List of selectable elements";
		checkedListBoxElements.ToolTipValues.Image = Resources.FatcowIcons16px.fatcow_information_16px;
		checkedListBoxElements.Enter += Control_Enter;
		checkedListBoxElements.Leave += Control_Leave;
		checkedListBoxElements.MouseEnter += Control_Enter;
		checkedListBoxElements.MouseLeave += Control_Leave;
		// 
		// contextMenuStripMark
		// 
		contextMenuStripMark.AllowClickThrough = true;
		contextMenuStripMark.Font = new Font("Segoe UI", 9F);
		contextMenuStripMark.Items.AddRange(new ToolStripItem[] { menuItemMarkAll, menuItemUnmarkAll });
		contextMenuStripMark.Name = "contextMenuStripMark";
		contextMenuStripMark.Size = new Size(132, 48);
		contextMenuStripMark.TabStop = true;
		contextMenuStripMark.Enter += Control_Enter;
		contextMenuStripMark.Leave += Control_Leave;
		contextMenuStripMark.MouseEnter += Control_Enter;
		contextMenuStripMark.MouseLeave += Control_Leave;
		// 
		// menuItemMarkAll
		// 
		menuItemMarkAll.AccessibleDescription = "Marks all selectable elements";
		menuItemMarkAll.AccessibleName = "Mark all";
		menuItemMarkAll.AccessibleRole = AccessibleRole.MenuItem;
		menuItemMarkAll.AutoToolTip = true;
		menuItemMarkAll.Image = Resources.FatcowIcons16px.fatcow_check_box_16px;
		menuItemMarkAll.Name = "menuItemMarkAll";
		menuItemMarkAll.Size = new Size(131, 22);
		menuItemMarkAll.Text = "&Mark all";
		menuItemMarkAll.Click += MenuItemMarkAll_Click;
		menuItemMarkAll.MouseEnter += Control_Enter;
		menuItemMarkAll.MouseLeave += Control_Leave;
		// 
		// menuItemUnmarkAll
		// 
		menuItemUnmarkAll.AccessibleDescription = "Unmarks all selectable elements";
		menuItemUnmarkAll.AccessibleName = "Unmark all";
		menuItemUnmarkAll.AccessibleRole = AccessibleRole.MenuItem;
		menuItemUnmarkAll.AutoToolTip = true;
		menuItemUnmarkAll.Image = Resources.FatcowIcons16px.fatcow_check_box_uncheck_16px;
		menuItemUnmarkAll.Name = "menuItemUnmarkAll";
		menuItemUnmarkAll.Size = new Size(131, 22);
		menuItemUnmarkAll.Text = "&Unmark all";
		menuItemUnmarkAll.Click += MenuItemUnmarkAll_Click;
		menuItemUnmarkAll.MouseEnter += Control_Enter;
		menuItemUnmarkAll.MouseLeave += Control_Leave;
		// 
		// listViewResults
		// 
		listViewResults.AccessibleDescription = "Lists the results";
		listViewResults.AccessibleName = "Results";
		listViewResults.AccessibleRole = AccessibleRole.List;
		listViewResults.AllowColumnReorder = true;
		listViewResults.Columns.AddRange(new ColumnHeader[] { columnHeaderIndex, columnHeaderDesignation, columnHeaderElement, columnHeaderValue });
		listViewResults.ContextMenuStrip = contextMenuSaveToFile;
		listViewResults.Dock = DockStyle.Fill;
		listViewResults.FullRowSelect = true;
		listViewResults.GridLines = true;
		listViewResults.Location = new Point(0, 0);
		listViewResults.MultiSelect = false;
		listViewResults.Name = "listViewResults";
		listViewResults.ShowItemToolTips = true;
		listViewResults.Size = new Size(640, 426);
		listViewResults.TabIndex = 0;
		listViewResults.UseCompatibleStateImageBehavior = false;
		listViewResults.View = View.Details;
		listViewResults.VirtualMode = true;
		listViewResults.ColumnClick += ListView_ColumnClick;
		listViewResults.RetrieveVirtualItem += ListViewResults_RetrieveVirtualItem;
		listViewResults.SelectedIndexChanged += ListViewResults_SelectedIndexChanged;
		listViewResults.DoubleClick += ListViewResults_DoubleClick;
		listViewResults.Enter += Control_Enter;
		listViewResults.Leave += Control_Leave;
		listViewResults.MouseEnter += Control_Enter;
		listViewResults.MouseLeave += Control_Leave;
		// 
		// columnHeaderIndex
		// 
		columnHeaderIndex.Text = "Index No.";
		columnHeaderIndex.Width = 90;
		// 
		// columnHeaderDesignation
		// 
		columnHeaderDesignation.Text = "Readable designation";
		columnHeaderDesignation.Width = 150;
		// 
		// columnHeaderElement
		// 
		columnHeaderElement.Text = "Orbital Element";
		columnHeaderElement.Width = 200;
		// 
		// columnHeaderValue
		// 
		columnHeaderValue.Text = "Value";
		columnHeaderValue.Width = 170;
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
		menuItemTextFiles.Image = Resources.FatcowIcons16px.fatcow_file_extension_txt_16px;
		menuItemTextFiles.Name = "menuItemTextFiles";
		menuItemTextFiles.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsText.Image = Resources.FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsText.Name = "menuItemSaveAsText";
		menuItemSaveAsText.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsLatex.Image = Resources.FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsLatex.Name = "menuItemSaveAsLatex";
		menuItemSaveAsLatex.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsMarkdown.Image = Resources.FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsMarkdown.Name = "menuItemSaveAsMarkdown";
		menuItemSaveAsMarkdown.ShortcutKeyDisplayString = "";
		menuItemSaveAsMarkdown.Size = new Size(201, 22);
		menuItemSaveAsMarkdown.Text = "Save as &Markdown";
		menuItemSaveAsMarkdown.Click += SaveAsMarkdown_Click;
		menuItemSaveAsMarkdown.MouseEnter += Control_Enter;
		menuItemSaveAsMarkdown.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsAsciiDoc
		// 
		menuItemSaveAsAsciiDoc.AccessibleDescription = "Save list as AsciiDoc file";
		menuItemSaveAsAsciiDoc.AccessibleName = "Save as AsciiDoc";
		menuItemSaveAsAsciiDoc.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsAsciiDoc.AutoToolTip = true;
		menuItemSaveAsAsciiDoc.Image = Resources.FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsAsciiDoc.Name = "menuItemSaveAsAsciiDoc";
		menuItemSaveAsAsciiDoc.Size = new Size(201, 22);
		menuItemSaveAsAsciiDoc.Text = "Save as &AsciiDoc";
		menuItemSaveAsAsciiDoc.Click += SaveAsAsciiDoc_Click;
		menuItemSaveAsAsciiDoc.MouseEnter += Control_Enter;
		menuItemSaveAsAsciiDoc.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsReStructuredText
		// 
		menuItemSaveAsReStructuredText.AccessibleDescription = "Save list as reStructuredText file";
		menuItemSaveAsReStructuredText.AccessibleName = "Save as reStructuredText";
		menuItemSaveAsReStructuredText.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsReStructuredText.AutoToolTip = true;
		menuItemSaveAsReStructuredText.Image = Resources.FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsReStructuredText.Name = "menuItemSaveAsReStructuredText";
		menuItemSaveAsReStructuredText.Size = new Size(201, 22);
		menuItemSaveAsReStructuredText.Text = "Save as &reStructuredText";
		menuItemSaveAsReStructuredText.Click += SaveAsReStructuredText_Click;
		menuItemSaveAsReStructuredText.MouseEnter += Control_Enter;
		menuItemSaveAsReStructuredText.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsTextile
		// 
		menuItemSaveAsTextile.AccessibleDescription = "Save list as Textile file";
		menuItemSaveAsTextile.AccessibleName = "Save as Textile";
		menuItemSaveAsTextile.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsTextile.AutoToolTip = true;
		menuItemSaveAsTextile.Image = Resources.FatcowIcons16px.fatcow_page_white_text_16px;
		menuItemSaveAsTextile.Name = "menuItemSaveAsTextile";
		menuItemSaveAsTextile.Size = new Size(201, 22);
		menuItemSaveAsTextile.Text = "Save as Te&xtile";
		menuItemSaveAsTextile.Click += SaveAsTextile_Click;
		menuItemSaveAsTextile.MouseEnter += Control_Enter;
		menuItemSaveAsTextile.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsTypst
		// 
		menuItemSaveAsTypst.AccessibleDescription = "Save list as Typst file";
		menuItemSaveAsTypst.AccessibleName = "Save as Typst";
		menuItemSaveAsTypst.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsTypst.AutoToolTip = true;
		menuItemSaveAsTypst.Image = Resources.FatcowIcons16px.fatcow_page_white_text_16px;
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
		menuItemWriterDocuments.Image = Resources.FatcowIcons16px.fatcow_file_extension_doc_16px;
		menuItemWriterDocuments.Name = "menuItemWriterDocuments";
		menuItemWriterDocuments.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsWord.Image = Resources.FatcowIcons16px.fatcow_page_white_word_16px;
		menuItemSaveAsWord.Name = "menuItemSaveAsWord";
		menuItemSaveAsWord.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsOdt.Image = Resources.FatcowIcons16px.fatcow_page_white_word_16px;
		menuItemSaveAsOdt.Name = "menuItemSaveAsOdt";
		menuItemSaveAsOdt.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsRtf.Image = Resources.FatcowIcons16px.fatcow_page_white_word_16px;
		menuItemSaveAsRtf.Name = "menuItemSaveAsRtf";
		menuItemSaveAsRtf.ShortcutKeyDisplayString = "";
		menuItemSaveAsRtf.Size = new Size(257, 22);
		menuItemSaveAsRtf.Text = "Save as &Rich Text Format (RTF)";
		menuItemSaveAsRtf.Click += SaveAsRtf_Click;
		menuItemSaveAsRtf.MouseEnter += Control_Enter;
		menuItemSaveAsRtf.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsAbiword
		// 
		menuItemSaveAsAbiword.AccessibleDescription = "Saves the list as Abiword file";
		menuItemSaveAsAbiword.AccessibleName = "Save as Abiword file";
		menuItemSaveAsAbiword.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsAbiword.AutoToolTip = true;
		menuItemSaveAsAbiword.Image = Resources.FatcowIcons16px.fatcow_page_white_word_16px;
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
		menuItemSaveAsWps.Image = Resources.FatcowIcons16px.fatcow_page_white_word_16px;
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
		menuItemSpreadsheetDocuments.Image = Resources.FatcowIcons16px.fatcow_file_extension_xls_16px;
		menuItemSpreadsheetDocuments.Name = "menuItemSpreadsheetDocuments";
		menuItemSpreadsheetDocuments.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsExcel.Image = Resources.FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsExcel.Name = "menuItemSaveAsExcel";
		menuItemSaveAsExcel.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsOds.Image = Resources.FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsOds.Name = "menuItemSaveAsOds";
		menuItemSaveAsOds.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsCsv.Image = Resources.FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsCsv.Name = "menuItemSaveAsCsv";
		menuItemSaveAsCsv.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsTsv.Image = Resources.FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsTsv.Name = "menuItemSaveAsTsv";
		menuItemSaveAsTsv.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsPsv.Image = Resources.FatcowIcons16px.fatcow_page_white_excel_16px;
		menuItemSaveAsPsv.Name = "menuItemSaveAsPsv";
		menuItemSaveAsPsv.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsEt.Image = Resources.FatcowIcons16px.fatcow_page_white_excel_16px;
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
		menuItemXmlDocuments.Image = Resources.FatcowIcons16px.fatcow_file_extension_bin_16px;
		menuItemXmlDocuments.Name = "menuItemXmlDocuments";
		menuItemXmlDocuments.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsHtml.Image = Resources.FatcowIcons16px.fatcow_page_white_code_16px;
		menuItemSaveAsHtml.Name = "menuItemSaveAsHtml";
		menuItemSaveAsHtml.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsXml.Image = Resources.FatcowIcons16px.fatcow_page_white_code_16px;
		menuItemSaveAsXml.Name = "menuItemSaveAsXml";
		menuItemSaveAsXml.ShortcutKeyDisplayString = "";
		menuItemSaveAsXml.Size = new Size(163, 22);
		menuItemSaveAsXml.Text = "Save as &XML";
		menuItemSaveAsXml.Click += SaveAsXml_Click;
		menuItemSaveAsXml.MouseEnter += Control_Enter;
		menuItemSaveAsXml.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsDocBook
		// 
		menuItemSaveAsDocBook.AccessibleDescription = "Saves the list as DocBook";
		menuItemSaveAsDocBook.AccessibleName = "Save as DocBook";
		menuItemSaveAsDocBook.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsDocBook.AutoToolTip = true;
		menuItemSaveAsDocBook.Image = Resources.FatcowIcons16px.fatcow_page_white_code_16px;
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
		menuItemConfigurationFiles.DropDownItems.AddRange(new ToolStripItem[] { menuItemSaveAsJson, menuItemSaveAsYaml, menuItemSaveAsToml });
		menuItemConfigurationFiles.Image = Resources.FatcowIcons16px.fatcow_file_extension_dll_16px;
		menuItemConfigurationFiles.Name = "menuItemConfigurationFiles";
		menuItemConfigurationFiles.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsJson.Image = Resources.FatcowIcons16px.fatcow_page_white_code_red_16px;
		menuItemSaveAsJson.Name = "menuItemSaveAsJson";
		menuItemSaveAsJson.ShortcutKeyDisplayString = "";
		menuItemSaveAsJson.Size = new Size(146, 22);
		menuItemSaveAsJson.Text = "Save as &JSON";
		menuItemSaveAsJson.Click += SaveAsJson_Click;
		menuItemSaveAsJson.MouseEnter += Control_Enter;
		menuItemSaveAsJson.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsYaml
		// 
		menuItemSaveAsYaml.AccessibleDescription = "Saves the list as YAML file";
		menuItemSaveAsYaml.AccessibleName = "Save as YAML";
		menuItemSaveAsYaml.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsYaml.AutoToolTip = true;
		menuItemSaveAsYaml.Image = Resources.FatcowIcons16px.fatcow_page_white_code_red_16px;
		menuItemSaveAsYaml.Name = "menuItemSaveAsYaml";
		menuItemSaveAsYaml.ShortcutKeyDisplayString = "";
		menuItemSaveAsYaml.Size = new Size(146, 22);
		menuItemSaveAsYaml.Text = "Save as &YAML";
		menuItemSaveAsYaml.Click += SaveAsYaml_Click;
		menuItemSaveAsYaml.MouseEnter += Control_Enter;
		menuItemSaveAsYaml.MouseLeave += Control_Leave;
		// 
		// menuItemSaveAsToml
		// 
		menuItemSaveAsToml.AccessibleDescription = "Saves the list as TOML file";
		menuItemSaveAsToml.AccessibleName = "Save as TOML";
		menuItemSaveAsToml.AccessibleRole = AccessibleRole.MenuItem;
		menuItemSaveAsToml.AutoToolTip = true;
		menuItemSaveAsToml.Image = Resources.FatcowIcons16px.fatcow_page_white_code_red_16px;
		menuItemSaveAsToml.Name = "menuItemSaveAsToml";
		menuItemSaveAsToml.Size = new Size(146, 22);
		menuItemSaveAsToml.Text = "Save as &TOML";
		menuItemSaveAsToml.Click += SaveAsToml_Click;
		menuItemSaveAsToml.MouseEnter += Control_Enter;
		menuItemSaveAsToml.MouseLeave += Control_Leave;
		// 
		// menuItemDatabaseScripts
		// 
		menuItemDatabaseScripts.AccessibleDescription = "Saves the list as database script";
		menuItemDatabaseScripts.AccessibleName = "Save as database script";
		menuItemDatabaseScripts.AccessibleRole = AccessibleRole.MenuItem;
		menuItemDatabaseScripts.AutoToolTip = true;
		menuItemDatabaseScripts.DropDownItems.AddRange(new ToolStripItem[] { menuItemSaveAsSql, menuItemSaveAsSqlite });
		menuItemDatabaseScripts.Image = Resources.FatcowIcons16px.fatcow_file_extension_ptb_16px;
		menuItemDatabaseScripts.Name = "menuItemDatabaseScripts";
		menuItemDatabaseScripts.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsSql.Image = Resources.FatcowIcons16px.fatcow_page_white_database_16px;
		menuItemSaveAsSql.Name = "menuItemSaveAsSql";
		menuItemSaveAsSql.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsSqlite.Image = Resources.FatcowIcons16px.fatcow_page_white_database_16px;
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
		menuItemPortableDocuments.Image = Resources.FatcowIcons16px.fatcow_file_extension_pdf_16px;
		menuItemPortableDocuments.Name = "menuItemPortableDocuments";
		menuItemPortableDocuments.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsPdf.Image = Resources.FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsPdf.Name = "menuItemSaveAsPdf";
		menuItemSaveAsPdf.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsPostScript.Image = Resources.FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsPostScript.Name = "menuItemSaveAsPostScript";
		menuItemSaveAsPostScript.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsEpub.Image = Resources.FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsEpub.Name = "menuItemSaveAsEpub";
		menuItemSaveAsEpub.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsMobi.Image = Resources.FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsMobi.Name = "menuItemSaveAsMobi";
		menuItemSaveAsMobi.ShortcutKeyDisplayString = "";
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
		menuItemSaveAsXps.Image = Resources.FatcowIcons16px.fatcow_page_white_acrobat_16px;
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
		menuItemSaveAsFictionBook2.Image = Resources.FatcowIcons16px.fatcow_page_white_acrobat_16px;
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
		menuItemSaveAsChm.Image = Resources.FatcowIcons16px.fatcow_page_white_acrobat_16px;
		menuItemSaveAsChm.Name = "menuItemSaveAsChm";
		menuItemSaveAsChm.Size = new Size(214, 22);
		menuItemSaveAsChm.Text = "Save as &CHM";
		menuItemSaveAsChm.Click += SaveAsChm_Click;
		menuItemSaveAsChm.MouseEnter += Control_Enter;
		menuItemSaveAsChm.MouseLeave += Control_Leave;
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
		toolStripContainer.ContentPanel.Controls.Add(panelMain);
		toolStripContainer.ContentPanel.Size = new Size(851, 426);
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
		toolStripContainer.Size = new Size(851, 473);
		toolStripContainer.TabIndex = 3;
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
		statusStrip.ContextMenuStrip = contextMenuSaveToFile;
		statusStrip.Dock = DockStyle.None;
		statusStrip.Font = new Font("Segoe UI", 9F);
		statusStrip.Items.AddRange(new ToolStripItem[] { labelInformation });
		statusStrip.Location = new Point(0, 0);
		statusStrip.Name = "statusStrip";
		statusStrip.RenderMode = ToolStripRenderMode.ManagerRenderMode;
		statusStrip.ShowItemToolTips = true;
		statusStrip.Size = new Size(851, 22);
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
		labelInformation.Image = Resources.FatcowIcons16px.fatcow_lightbulb_16px;
		labelInformation.Name = "labelInformation";
		labelInformation.Size = new Size(144, 17);
		labelInformation.Text = "some information here";
		labelInformation.MouseEnter += Control_Enter;
		labelInformation.MouseLeave += Control_Leave;
		// 
		// toolStripIcons
		// 
		toolStripIcons.AccessibleDescription = "Toolbar of comparing";
		toolStripIcons.AccessibleName = "Toolbar of comparing";
		toolStripIcons.AccessibleRole = AccessibleRole.ToolBar;
		toolStripIcons.AllowClickThrough = true;
		toolStripIcons.AllowItemReorder = true;
		toolStripIcons.Dock = DockStyle.None;
		toolStripIcons.Font = new Font("Segoe UI", 9F);
		toolStripIcons.Items.AddRange(new ToolStripItem[] { labelSearch, textBoxSearch, buttonFullText, separator2, buttonSearch, buttonCancel, separator1, labelProgress, progressBar, separator3, buttonGoToObject });
		toolStripIcons.Location = new Point(0, 0);
		toolStripIcons.Name = "toolStripIcons";
		toolStripIcons.Size = new Size(851, 25);
		toolStripIcons.Stretch = true;
		toolStripIcons.TabIndex = 0;
		toolStripIcons.TabStop = true;
		toolStripIcons.Enter += Control_Enter;
		toolStripIcons.Leave += Control_Leave;
		toolStripIcons.MouseEnter += Control_Enter;
		toolStripIcons.MouseLeave += Control_Leave;
		// 
		// labelSearch
		// 
		labelSearch.AccessibleDescription = "Indicates the search term";
		labelSearch.AccessibleName = "Search term";
		labelSearch.AccessibleRole = AccessibleRole.StaticText;
		labelSearch.AutoToolTip = true;
		labelSearch.Name = "labelSearch";
		labelSearch.Size = new Size(70, 22);
		labelSearch.Text = "Search &term";
		labelSearch.MouseEnter += Control_Enter;
		labelSearch.MouseLeave += Control_Leave;
		// 
		// textBoxSearch
		// 
		textBoxSearch.AccessibleDescription = "Contains the search term";
		textBoxSearch.AccessibleName = "Search term";
		textBoxSearch.AccessibleRole = AccessibleRole.Text;
		textBoxSearch.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
		textBoxSearch.AutoCompleteSource = AutoCompleteSource.AllSystemSources;
		textBoxSearch.AutoToolTip = true;
		textBoxSearch.Name = "textBoxSearch";
		textBoxSearch.Size = new Size(150, 25);
		textBoxSearch.MouseEnter += Control_Enter;
		textBoxSearch.MouseLeave += Control_Leave;
		// 
		// buttonFullText
		// 
		buttonFullText.AccessibleDescription = "Checks if only full text is searchable";
		buttonFullText.AccessibleName = "Full text only";
		buttonFullText.AccessibleRole = AccessibleRole.PushButton;
		buttonFullText.CheckOnClick = true;
		buttonFullText.Image = Resources.FatcowIcons16px.fatcow_check_boxes_16px;
		buttonFullText.ImageTransparentColor = Color.Magenta;
		buttonFullText.Name = "buttonFullText";
		buttonFullText.Size = new Size(95, 22);
		buttonFullText.Text = "&Full text only";
		buttonFullText.MouseEnter += Control_Enter;
		buttonFullText.MouseLeave += Control_Leave;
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
		// buttonSearch
		// 
		buttonSearch.AccessibleDescription = "Searches the term";
		buttonSearch.AccessibleName = "Search";
		buttonSearch.AccessibleRole = AccessibleRole.PushButton;
		buttonSearch.Image = Resources.FatcowIcons16px.fatcow_zoom_16px;
		buttonSearch.ImageTransparentColor = Color.Magenta;
		buttonSearch.Name = "buttonSearch";
		buttonSearch.Size = new Size(62, 22);
		buttonSearch.Text = "&Search";
		buttonSearch.Click += ButtonSearch_Click;
		buttonSearch.MouseEnter += Control_Enter;
		buttonSearch.MouseLeave += Control_Leave;
		// 
		// buttonCancel
		// 
		buttonCancel.AccessibleDescription = "Cancels the search";
		buttonCancel.AccessibleName = "Cancel";
		buttonCancel.AccessibleRole = AccessibleRole.PushButton;
		buttonCancel.Image = Resources.FatcowIcons16px.fatcow_cancel_16px;
		buttonCancel.ImageTransparentColor = Color.Magenta;
		buttonCancel.Name = "buttonCancel";
		buttonCancel.Size = new Size(63, 22);
		buttonCancel.Text = "C&ancel";
		buttonCancel.Click += ButtonCancel_Click;
		buttonCancel.MouseEnter += Control_Enter;
		buttonCancel.MouseLeave += Control_Leave;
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
		// labelProgress
		// 
		labelProgress.AccessibleDescription = "Shows the progress of the search";
		labelProgress.AccessibleName = "Progress";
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
		progressBar.AccessibleDescription = "Shows the progress of the search";
		progressBar.AccessibleName = "Comparison progress";
		progressBar.AccessibleRole = AccessibleRole.ProgressBar;
		progressBar.AutoToolTip = true;
		progressBar.Name = "progressBar";
		progressBar.Size = new Size(220, 22);
		progressBar.Enter += Control_Enter;
		progressBar.Leave += Control_Leave;
		progressBar.MouseEnter += Control_Enter;
		progressBar.MouseLeave += Control_Leave;
		progressBar.UseValueAsText = true;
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
		// buttonGoToObject
		// 
		buttonGoToObject.AccessibleDescription = "Goes to the selected planetoid";
		buttonGoToObject.AccessibleName = "Go to object";
		buttonGoToObject.AccessibleRole = AccessibleRole.PushButton;
		buttonGoToObject.Enabled = false;
		buttonGoToObject.Image = Resources.FatcowIcons16px.fatcow_application_go_16px;
		buttonGoToObject.ImageTransparentColor = Color.Magenta;
		buttonGoToObject.Name = "buttonGoToObject";
		buttonGoToObject.Size = new Size(92, 22);
		buttonGoToObject.Text = "&Go to object";
		buttonGoToObject.Click += ButtonGoToObject_Click;
		buttonGoToObject.MouseEnter += Control_Enter;
		buttonGoToObject.MouseLeave += Control_Leave;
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
		// kryptonManager
		// 
		kryptonManager.GlobalPaletteMode = PaletteMode.Global;
		// 
		// SearchForm
		// 
		AccessibleDescription = "Dialog to search a word, a keyword or a number";
		AccessibleName = "Search";
		AccessibleRole = AccessibleRole.Dialog;
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(851, 473);
		Controls.Add(toolStripContainer);
		Icon = (Icon)resources.GetObject("$this.Icon");
		Margin = new Padding(4, 3, 4, 3);
		Name = "SearchForm";
		SizeGripStyle = SizeGripStyle.Hide;
		StartPosition = FormStartPosition.CenterScreen;
		Text = "Search";
		FormClosing += SearchForm_FormClosing;
		Load += Search2Form_Load;
		((System.ComponentModel.ISupportInitialize)panelMain).EndInit();
		panelMain.ResumeLayout(false);
		splitContainer.Panel1.ResumeLayout(false);
		splitContainer.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
		splitContainer.ResumeLayout(false);
		contextMenuStripMark.ResumeLayout(false);
		contextMenuSaveToFile.ResumeLayout(false);
		toolStripContainer.BottomToolStripPanel.ResumeLayout(false);
		toolStripContainer.BottomToolStripPanel.PerformLayout();
		toolStripContainer.ContentPanel.ResumeLayout(false);
		toolStripContainer.TopToolStripPanel.ResumeLayout(false);
		toolStripContainer.TopToolStripPanel.PerformLayout();
		toolStripContainer.ResumeLayout(false);
		toolStripContainer.PerformLayout();
		statusStrip.ResumeLayout(false);
		statusStrip.PerformLayout();
		toolStripIcons.ResumeLayout(false);
		toolStripIcons.PerformLayout();
		contextMenuShowControlsInStatusBar.ResumeLayout(false);
		ResumeLayout(false);

	}

	#endregion


	/// <summary>Represents the column header for the index.</summary>
	private ColumnHeader columnHeaderIndex;
	
	/// <summary>The column header for the designation field.</summary>
	private ColumnHeader columnHeaderDesignation;

	/// <summary>Represents the column header element for the search form.</summary>
	private ColumnHeader columnHeaderElement;
	
	/// <summary>Specifies the column header used to display values.</summary>
	private ColumnHeader columnHeaderValue;
	
	/// <summary>Gets or sets the shortcut menu used to mark items.</summary>
	private ContextMenuStrip contextMenuStripMark;

	/// <summary>Gets or sets the context menu for saving the file.</summary>
	/// <remarks>This field is used to represent the context menu that provides options for saving the list in various formats.</remarks>
	private ContextMenuStrip contextMenuSaveToFile;

	/// <summary>Gets or sets the context menu that controls which elements are shown in the status bar.</summary>
	/// <remarks>This field is used to represent the context menu that allows users to show or hide specific controls in the status bar.</remarks>
	private ContextMenuStrip contextMenuShowControlsInStatusBar;
	
	/// <summary>The checked list box that displays database elements.</summary>
	private KryptonCheckedListBox checkedListBoxElements;

	/// <summary>Manages Krypton theme and visual style settings for the form.</summary>
	/// <remarks>This field is used to represent the KryptonManager component that manages the visual style and theme of the form.</remarks>
	private KryptonManager kryptonManager;

	/// <summary>The main panel that contains the form's primary controls.</summary>
	private KryptonPanel panelMain;
	
	/// <summary>Displays search progress in the tool strip.</summary>
	private KryptonProgressBarToolStripItem progressBar;

	/// <summary>The status strip displayed at the bottom of the form.</summary>
	/// <remarks>This field is used to represent the status strip that displays information and status messages at the bottom of the form.</remarks>
	private KryptonStatusStrip statusStrip;

	/// <summary>Gets or sets the tool strip that contains the application icons.</summary>
	private KryptonToolStrip toolStripIcons;
	
	/// <summary>Gets or sets the ListView control used to display search results.</summary>
	private ListView listViewResults;
	
	/// <summary>Contains the two resizable panes used by the search form.</summary>
	private SplitContainer splitContainer;

	/// <summary>Gets or sets the container that provides tool strip layout and hosting.</summary>
	/// <remarks>This field is used to represent the container that hosts the tool strip and manages its layout.</remarks>
	private ToolStripContainer toolStripContainer;
	
	/// <summary>Gets or sets the tool strip button that initiates a search.</summary>
	private ToolStripButton buttonSearch;
	
	/// <summary>The toolbar button used to cancel the current operation.</summary>
	private ToolStripButton buttonCancel;
	
	/// <summary>Represents the toolbar button used to navigate to an object.</summary>
	private ToolStripButton buttonGoToObject;
	
	/// <summary>Gets or sets the button that toggles full-text search.</summary>
	private ToolStripButton buttonFullText;
	
	/// <summary>Gets or sets the label that displays progress information.</summary>
	private ToolStripLabel labelProgress;
	
	/// <summary>The label that displays search-related text.</summary>
	private ToolStripLabel labelSearch;
	
	/// <summary>Represents the menu item used to mark all items.</summary>
	private ToolStripMenuItem menuItemMarkAll;
	
	/// <summary>The menu item used to unmark all selected items.</summary>
	private ToolStripMenuItem menuItemUnmarkAll;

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

	/// <summary>Gets or sets the status label that displays informational text.</summary>
	/// <remarks>This field is used to represent the status label that displays informational text.</remarks>
	private ToolStripStatusLabel labelInformation;

	/// <summary>The first separator in the control.</summary>
	private ToolStripSeparator separator1;

	/// <summary>The second separator in the control.</summary>
	private ToolStripSeparator separator2;

	/// <summary>The third separator in the control.</summary>
	private ToolStripSeparator separator3;
	
	/// <summary>The text box used to enter search criteria.</summary>
	private ToolStripTextBox textBoxSearch;
}
