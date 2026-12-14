/*
 * File:        DerivedDataForm.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Form for displaying derived orbit elements.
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

using NLog;

using Planetoid_DB.Helpers;
using Planetoid_DB.Resources;

using System.Diagnostics;

using static Planetoid_DB.Forms.TerminologyForm;

namespace Planetoid_DB.Forms;

/// <summary>Form for displaying derived orbit elements.</summary>
/// <remarks>This form provides a user interface for displaying derived orbit elements.</remarks>
// You can customize the debugger display for this class by providing a property that returns a string representation of the instance, which will be shown in the debugger when you inspect an object of this class. In this case, the DebuggerDisplay property is used to return a string representation of the instance, and the DebuggerDisplay attribute is applied to the class to specify that this property should be used for the debugger display.
[DebuggerDisplay(value: $"{{{nameof(DebuggerDisplay)},nq}}")]
internal partial class DerivedDataForm : BaseKryptonForm
{
	#region Export override properties

	/// <summary>Gets the ListView control used for export operations.</summary>
	/// <remarks>Overrides the base export source to use this form's results list.</remarks>
	protected override KryptonListView? ExportKryptonListView => listView;

	/// <summary>Gets the title used for exported data.</summary>
	/// <remarks>Overrides the base export title for this form's content.</remarks>
	protected override string ExportTitle => "Derived data";

	/// <summary>Gets the file name prefix used for exported files.</summary>
	/// <remarks>Overrides the default export file prefix for this form.</remarks>
	protected override string ExportFilePrefix => "Derived-Data";

	#endregion

	#region Fields

	/// <summary>NLog logger instance for the class.</summary>
	/// <remarks>This logger is used to log messages for the form.</remarks>
	private static readonly Logger logger = LogManager.GetCurrentClassLogger();

	/// <summary>Stores the index of the currently sorted column.</summary>
	/// <remarks>This field stores the index of the currently sorted column.</remarks>
	private int sortColumn = -1;

	/// <summary>The value indicates how items in the currently sorted column are ordered:
	/// <list type="bullet">
	/// <item><description><see cref="SortOrder.None"/>: No sorting is applied.</description></item>
	/// <item><description><see cref="SortOrder.Ascending"/>: Items are sorted in ascending order.</description></item>
	/// <item><description><see cref="SortOrder.Descending"/>: Items are sorted in descending order.</description></item>
	/// </list>
	/// This field is typically updated when the user clicks a column header in the list view to toggle the sort order.</summary>
	/// <remarks>This field stores the current sort order of the list view.</remarks>
	private SortOrder sortOrder = SortOrder.None;

	#endregion

	#region Protected override properties

	/// <summary>Gets the status label to be used for displaying information.</summary>
	/// <remarks>Derived classes should override this property to provide the specific label.</remarks>
	protected override ToolStripStatusLabel? StatusLabel => labelInformation;

	#endregion

	#region constructor

	/// <summary>Initializes a new instance of the <see cref="DerivedDataForm"/> class.</summary>
	/// <remarks>This constructor initializes the form components.</remarks>
	public DerivedDataForm()
	{
		// Log the initialization of the form for debugging purposes
		logger.Info(message: "Initializing DerivedDataForm...");
		// Initialize the form components
		InitializeComponent();
		//Log the number of labels mapped to derived orbit elements for debugging purposes
		logger.Info(message: $"DerivedDataForm initialized with {listView.Items.Count} labels mapped to derived data.");
	}

	#endregion

	#region Helper methods

	/// <summary>Returns a short debugger display string for this instance.</summary>
	/// <returns>A string representation of the current instance for use in the debugger.</returns>
	/// <remarks>This property is used to provide a visual representation of the object in the debugger.</remarks>
	private string DebuggerDisplay => ToString() ?? string.Empty;

	/// <summary>Tries to parse an integer from the input string.</summary>
	/// <param name="input">The input string to parse.</param>
	/// <param name="value">The parsed integer value if successful.</param>
	/// <param name="errorMessage">An error message if parsing fails.</param>
	/// <returns>True if parsing was successful; otherwise, false.</returns>
	/// <remarks>This method is used to parse an integer from the input string.</remarks>
	public static bool TryParseInt(string input, out int value, out string errorMessage)
	{
		// Initialize output parameters
		value = 0;
		errorMessage = string.Empty;
		// Check if the input is null or whitespace
		if (string.IsNullOrWhiteSpace(value: input))
		{
			// Set the error message and return false
			errorMessage = "The entered text is empty or consists only of spaces.";
			return false;
		}
		// Try to parse the integer
		// If parsing fails, set the error message
		if (!int.TryParse(s: input, result: out value))
		{
			// Set the error message and return false
			errorMessage = $"The value \"{input}\" is not a valid integer.";
			return false;
		}
		// Parsing was successful
		return true;
	}

	/// <summary>Opens the terminology dialog for a specific derived orbit element. The <paramref name="index"/> selects which terminology entry to show. Values outside the supported range are normalized to the default (index 0).</summary>
	/// <param name="index">Zero-based index selecting the terminology topic (valid range: 0..38).</param>
	/// <remarks>This method is used to open the terminology dialog for a specific derived orbit element.</remarks>
	private void OpenTerminology(uint index)
	{
		// Direct cast replaces the 40-line switch statement, assuming the enum values correspond to the indices.
		// If out of range, fallback to 0 (IndexNumber).
		TerminologyElement element = Enum.IsDefined(enumType: typeof(TerminologyElement), value: (int)index) ? (TerminologyElement)index : TerminologyElement.IndexNumber;
		// Create and show the terminology form
		using TerminologyForm formTerminology = new()
		{
			SelectedElement = element,
			TopMost = TopMost
		};
		// Show the form as a dialog
		_ = formTerminology.ShowDialog(owner: this);
	}

	/// <summary>Populates the ListView with a copy of the derived orbital elements.</summary>
	/// <param name="items">The items to add to the ListView.</param>
	public void SetDerivedData(IEnumerable<ListViewItem> items)
	{
		ArgumentNullException.ThrowIfNull(argument: items);
		listView.BeginUpdate();
		try
		{
			listView.Items.Clear();
			foreach (ListViewItem item in items)
			{
				_ = listView.Items.Add(value: item);
			}
		}
		finally
		{
			listView.EndUpdate();
		}
	}

	/// <summary>Builds the derived-data context menu with an item for each list-view entry to copy its value to the clipboard.</summary>
	/// <remarks>Replaces the existing menu items and assigns the menu to the derived-data copy menu item.</remarks>
	private void BuildDerivedDataContextMenuFromListView()
	{
		// Log the building of the derived-data context menu
		logger.Info(message: "Building the derived-data context menu with an item for each list-view entry to copy its value to the clipboard...");
		// Clear existing items in the context menu to avoid duplicates
		contextMenuCopyToClipboardDerivedData.Items.Clear();
		// Iterate through each item in the derived-data list view to create corresponding context menu items
		for (int i = 0; i < listView.Items.Count; i++)
		{
			// Get the text of the current list view item to use as the menu item text
			string elementName = listView.Items[index: i].Text;
			// Sanitize the element name to create a valid menu item name by removing non-alphanumeric characters
			string sanitizedName = $"menuItemCopyToClipboardDerivedData{new string(value: [.. elementName.Where(predicate: char.IsLetterOrDigit)])}";
			// Create a new ToolStripMenuItem for the context menu with the sanitized name and appropriate properties
			ToolStripMenuItem item = new()
			{
				Name = sanitizedName,
				Text = elementName,
				Tag = i,
				Image = FatcowIcons16px.fatcow_page_copy_16px,
				AutoToolTip = true,
				AccessibleRole = AccessibleRole.MenuItem,
				AccessibleName = $"Copy to clipboard: {elementName}",
				AccessibleDescription = $"Copies to clipboard: {elementName}"
			};
			// Assign a click event handler to copy the corresponding list view item's value to the clipboard when the menu item is clicked
			item.Click += (s, _) =>
			{
				// Log the click event for the context menu item
				logger.Info(message: $"Click event triggered for context menu item: {item.Text}");
				// Check if the sender is a ToolStripMenuItem with a valid row index and copy the corresponding value to the clipboard
				if (s is ToolStripMenuItem { Tag: int rowIndex } && rowIndex < listView.Items.Count)
				{
					// Log the row index and the corresponding value being copied to the clipboard
					logger.Info(message: $"Copying value from row index {rowIndex} to clipboard.");
					// Retrieve the value from the list view's subitem at index 2 (the third column) for the specified row index
					string value = listView.Items[index: rowIndex].SubItems[index: 2].Text;
					// Log the value being copied to the clipboard
					logger.Info(message: $"Value to copy: {value}");
					// Copy the value to the clipboard
					CopyToClipboard(text: value);
				}
				// Validate that the event argument is not null
				ArgumentNullException.ThrowIfNull(argument: _);
			};
			// Register mouse-enter, mouse-leave, and mouse-move event handlers for the menu item to update the status bar with relevant information
			item.MouseEnter += Control_Enter;
			item.MouseLeave += Control_Leave;
			// Add the configured menu item to the context menu
			_ = contextMenuCopyToClipboardDerivedData.Items.Add(value: item);
		}
		// Assign the constructed context menu to the derived-data copy menu item
		menuItemCopySpecificValuesInDerivedDataListView.DropDown = contextMenuCopyToClipboardDerivedData;
		// Log the completion of building the derived-data context menu
		logger.Info(message: "Built the derived-data context menu.");
	}

	#endregion

	#region Form event handlers

	/// <summary>Fired when the derived orbit elements form is loaded. Clears the status area, validates the provided derived-element data and populates the UI labels with the corresponding values. If the provided data is invalid an error is logged and shown to the user.</summary>
	/// <param name="sender">Event source (the form).</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is called when the form is loaded.</remarks>
	private void DerivedDataForm_Load(object sender, EventArgs e)
	{
		// Set the status bar text
		ClearStatusBar(label: labelInformation);
		// Log the form load event for debugging purposes
		logger.Info(message: "DerivedDataForm loaded");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Play the open sound in the background to indicate that the form has been opened
		AudioPlayback.PlayOpenSound();
		BuildDerivedDataContextMenuFromListView();
	}

	/// <summary>Handles the form-closing event for the derived orbit elements form.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data for the form-closing event.</param>
	/// <remarks>This method is called when the form is closing and logs the event, as well as plays a close sound.</remarks>
	private void DerivedDataForm_FormClosing(object sender, FormClosingEventArgs e)
	{
		// Log that the form is closing
		logger.Info(message: "DerivedDataForm is closing.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Play the close sound in the background to indicate that the form is closing
		AudioPlayback.PlayCloseSound();
	}

	#endregion

	#region Click event handlers

	/// <summary>Shows or hides the information label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemShowInformationLabel_Click(object sender, EventArgs e)
	{
		// Log the action of clicking of ToolStripMenuItemShowInformationLabel
		logger.Info(message: $"ToolStripMenuItemShowInformationLabel clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		labelInformation.Visible = menuItemShowInformationLabel.Checked;
		// Log the new state of the visibility of the information label
		logger.Info(message: $"Set the visibility of the information label to {labelInformation.Visible}.");
	}

	/// <summary>Handles the Click event for the listView control. Shows a message box with the text of the first cell of the selected row.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method displays the content of the first column (sub-item 0) for the currently selected item in the list view.</remarks>
	private void ListView_Click(object sender, EventArgs e)
	{
		// Log the action of clicking on the listView control
		logger.Info(message: "ListView clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Check if any item in the ListView is selected
		if (listView.SelectedItems.Count > 0)
		{
			// Get the first cell of the selected row; element
			string firstCellText = listView.SelectedItems[index: 0].SubItems[index: 0].Text;
			// Get the second cell of the selected row; unit
			string secondCellText = listView.SelectedItems[index: 0].SubItems[index: 1].Text;
			// Get the third cell of the selected row; value
			string thirdCellText = listView.SelectedItems[index: 0].SubItems[index: 2].Text;
			// Log the click action
			logger.Info(message: $"listView clicked. Cells content: {firstCellText}/{secondCellText}/{thirdCellText}/");
			// Set the status bar with the information of the selected position
			labelInformation.Text = $"{firstCellText}: {thirdCellText} {secondCellText}";
		}
	}

	/// <summary>Copies the derived data value from the selected list view row to the clipboard.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>If no row is selected, the operation has no effect.</remarks>
	private void CopyListViewDerivedDataValue_Click(object sender, EventArgs e)
	{
		// Log the action of copying the derived data value for the selected row
		logger.Info(message: "Context menu: Copying derived data value from selected row...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (listView.SelectedIndices.Count > 0)
		{
			// Get the third cell of the selected row; value
			string text = listView.SelectedItems[index: 0].SubItems[index: 2].Text;
			logger.Info(message: $"Context menu: Copied derived data value from selected row with content \"{text}\".");
			CopyToClipboard(text: text);
		}
	}

	/// <summary>Copies the formatted overview of the first selected derived-data row to the clipboard.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>Copies the element, unit, and value columns separated by tab characters when a row is selected.</remarks>
	private void CopyListViewDerivedDataFormattedOverview_Click(object sender, EventArgs e)
	{
		// Log the action of copying the formatted overview from the selected row
		logger.Info(message: "Context menu: Copying formatted overview from selected row...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (listView.SelectedIndices.Count > 0)
		{
			// Get the first cell of the selected row; element
			string firstCellText = listView.SelectedItems[index: 0].SubItems[index: 0].Text;
			// Get the second cell of the selected row; unit
			string secondCellText = listView.SelectedItems[index: 0].SubItems[index: 1].Text;
			// Get the third cell of the selected row; value
			string thirdCellText = listView.SelectedItems[index: 0].SubItems[index: 2].Text;
			string formattedText = $"{firstCellText}\t{secondCellText}\t{thirdCellText}";
			logger.Info(message: $"Context menu: Copied formatted row overview for index \"{formattedText}\".");
			CopyToClipboard(text: formattedText);
		}
	}


	#endregion

	#region DoubleClick event handlers

	/// <summary>Handles double-click events on the control to open the terminology dialog.</summary>
	/// <param name="sender">Event source (the control).</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method attempts to parse the current tag text as an integer and opens the terminology dialog for the corresponding entry if successful.</remarks>
	private void OpenTerminology_DoubleClick(object sender, EventArgs e)
	{
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Safe casting from sender directly to evaluate the exact control being interacted with
		if (sender is Control control && control.Tag != null)
		{
			// Retrieve the tag text, ensuring it's not null
			string tagText = control.Tag.ToString() ?? string.Empty;
			// Attempt to parse the tag text as an integer
			if (TryParseInt(input: tagText, value: out int index, errorMessage: out string errorMessage))
			{
				// Open the terminology dialog for the parsed index
				OpenTerminology(index: (uint)index);
				return;
			}
			// Log the error and show an error message
			logger.Error(message: $"Failed to parse index from tag text '{tagText}': {errorMessage}");
			ShowErrorMessage(message: $"Failed to parse index from tag text '{tagText}': {errorMessage}");
		}
	}

	#endregion

	#region ColumnClick event handler

	/// <summary>Handles the ColumnClick event for the ListView to sort columns alphanumerically.</summary>
	/// <param name="sender">Event source (the ListView).</param>
	/// <param name="e">The <see cref="ColumnClickEventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method determines the sort order and initiates the sorting process for the selected column.</remarks>
	private void ListView_ColumnClick(object sender, ColumnClickEventArgs e)
	{
		logger.Info(message: "Column on listView clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// If there are no items, do not attempt to sort
		if (listView.Items.Count == 0)
		{
			// No items to sort, ignore the request.
			logger.Debug(message: "Column click ignored because the ListView is empty.");
			// No items to sort, exit the method
			return;
		}
		// Determine the new sort order based on the clicked column
		if (e.Column == sortColumn)
		{
			// Toggle sort order if the same column is clicked
			sortOrder = sortOrder == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
		}
		else
		{
			// Set new sort column and default to ascending order
			sortColumn = e.Column;
			sortOrder = SortOrder.Ascending;
		}
		// Update column headers with sort indicators
		for (int i = 0; i < listView.Columns.Count; i++)
		{
			// Remove existing sort indicators from the header text
			string headerText = listView.Columns[index: i].Text;
			// Check for existing indicators and remove them
			if (headerText.StartsWith(value: "▲ ", comparisonType: StringComparison.CurrentCulture) || headerText.StartsWith(value: "▼ ", comparisonType: StringComparison.CurrentCulture))
			{
				headerText = headerText[2..];
			}
			// Add the new sort indicator to the currently sorted column
			if (i == sortColumn)
			{
				string indicator = sortOrder == SortOrder.Ascending ? "▲" : "▼";
				listView.Columns[index: i].Text = $"{indicator} {headerText}";
			}
			// For other columns, just update the text without indicators
			else
			{
				listView.Columns[index: i].Text = headerText;
			}
		}
		// Apply the sort using a standard IComparer
		listView.ListViewItemSorter = new ListViewItemComparer(column: e.Column, order: sortOrder);
		listView.Sort();
		BuildDerivedDataContextMenuFromListView();
		logger.Info(message: "ListView sorted.");
	}


	#endregion
}
