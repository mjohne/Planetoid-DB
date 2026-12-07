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

using NLog;

using Planetoid_DB.Helpers;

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
	protected override ListView? ExportListView => listView;

	/// <summary>Gets the title used for exported data.</summary>
	/// <remarks>Overrides the base export title for this form's content.</remarks>
	protected override string ExportTitle => "Derived Orbit Elements";

	/// <summary>Gets the file name prefix used for exported files.</summary>
	/// <remarks>Overrides the default export file prefix for this form.</remarks>
	protected override string ExportFilePrefix => "Derived-Orbit-Elements";

	#endregion

	/// <summary>NLog logger instance for the class.</summary>
	/// <remarks>This logger is used to log messages for the form.</remarks>
	private static readonly Logger logger = LogManager.GetCurrentClassLogger();

	/// <summary>Gets the status label to be used for displaying information.</summary>
	/// <remarks>Derived classes should override this property to provide the specific label.</remarks>
	protected override ToolStripStatusLabel? StatusLabel => labelInformation;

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
}
