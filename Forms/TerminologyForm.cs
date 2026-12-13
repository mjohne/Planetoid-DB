/*
 * File:        TerminologyForm.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Represents a form that displays terminology information.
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

using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;

namespace Planetoid_DB.Forms;

/// <summary>Represents a form that displays terminology information.</summary>
/// <remarks>This form provides a user interface for viewing and managing terminology information.</remarks>
// You can customize the debugger display for this class by providing a property that returns a string representation of the instance, which will be shown in the debugger when you inspect an object of this class. In this case, the DebuggerDisplay property is used to return a string representation of the instance, and the DebuggerDisplay attribute is applied to the class to specify that this property should be used for the debugger display.
[DebuggerDisplay(value: $"{{{nameof(DebuggerDisplay)},nq}}")]
internal partial class TerminologyForm : BaseKryptonForm
{
	#region Fields

	/// <summary>NLog logger instance.</summary>
	/// <remarks>This logger is used throughout the form to log important events and errors.</remarks>
	private static readonly Logger logger = LogManager.GetCurrentClassLogger();

	#endregion

	#region Pritected override properties

	/// <summary>Gets the status label to be used for displaying information.</summary>
	/// <remarks>Derived classes should override this property to provide the specific label.</remarks>
	protected override ToolStripStatusLabel? StatusLabel => labelInformation;

	#endregion

	#region Constructor

	/// <summary>Initializes a new instance of the <see cref="TerminologyForm"/> class.</summary>
	/// <remarks>This constructor initializes the form components. </remarks>
	public TerminologyForm()
	{
		// Log the initialization of the form
		logger.Info(message: "Initializing TerminologyForm...");
		// Initialize the form components
		InitializeComponent();
		// Log that the form has been initialized successfully
		logger.Info(message: "TerminologyForm initialized.");
	}

	#endregion

	#region Helper methods

	/// <summary>Returns a short debugger display string for this instance.</summary>
	/// <returns>A string representation of the current instance for use in the debugger.</returns>
	/// <remarks>This method is used to provide a visual representation of the object in the debugger.</remarks>
	private string DebuggerDisplay => ToString() ?? string.Empty;

	/// <summary>Updates the content displayed in the web browser control.</summary>
	/// <remarks>This method is used to update the web browser content based on the selected terminology element.</remarks>
	private void UpdateBrowserContent()
	{
		// Construct the resource key based on the selected element
		string resourceKey = $"terminology_{SelectedElement}";
		// Attempt to retrieve the corresponding string from the resource manager
		string? text = I18nStrings.ResourceManager.GetString(name: resourceKey, culture: CultureInfo.CurrentUICulture);
		// Fallback to IndexNumber if not found to avoid empty screen
		webBrowser.DocumentText = text ?? I18nStrings.terminology_IndexNumber;
	}

	/// <summary>Retrieves or sets the currently selected terminology element. Automatically updates the display when set.</summary>
	/// <value>The currently selected terminology element.</value>
	/// <remarks>This property is configured for code serialization.</remarks>
	[DesignerSerializationVisibility(visibility: DesignerSerializationVisibility.Visible)]
	public TerminologyElement SelectedElement
	{
		// Gets or sets the currently selected terminology element. Automatically updates the display when set.
		get;
		set
		{
			// Guard Clause: Prevents unnecessary updates if the selected element is already set to the specified value.
			if (field == value)
			{
				return;
			}
			// Update the selected element and refresh the browser content
			field = value;
			UpdateBrowserContent();
			// Update the list box selection to reflect the new selected element
			int newIndex = (int)value;
			if (newIndex >= 0 && newIndex < listBox.Items.Count && listBox.SelectedIndex != newIndex)
			{
				listBox.SelectedIndex = newIndex;
			}
		}
	} = TerminologyElement.IndexNumber;

	#endregion

	#region Form event handlers

	/// <summary>Fired when the form has finished loading. Initializes the displayed content (sets the active terminology element) and clears the status bar.</summary>
	/// <param name="sender">The event source (the form).</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This event is triggered when the form has finished loading.</remarks>
	private void TerminologyForm_Load(object sender, EventArgs e)
	{
		// Log that the form has loaded
		logger.Info(message: "TerminologyForm loaded.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Play the open sound in the background to indicate that the form has been opened
		AudioPlayback.PlayOpenSound();
		// Initial update of the browser content
		UpdateBrowserContent();
		// Clear the status bar text
		ClearStatusBar(label: labelInformation);
	}

	/// <summary>Handles the form closing event by logging the shutdown and playing the close sound.</summary>
	/// <param name="sender">The event source (the form).</param>
	/// <param name="e">The <see cref="FormClosingEventArgs"/> instance that contains the event data.</param>
	/// <remarks>This event is triggered when the form is about to close.</remarks>
	private void TerminologyForm_FormClosing(object sender, FormClosingEventArgs e)
	{
		// Log that the form is closing
		logger.Info(message: "TerminologyForm is closing.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Play the close sound in the background to indicate that the form is closing
		AudioPlayback.PlayCloseSound();
	}

	#endregion

	#region SelectedValueChanged event handler

	/// <summary>Handles the list box SelectedValueChanged event. Updates the current <see cref="TerminologyElement"/> based on the selected index and refreshes the displayed content in the embedded web browser.</summary>
	/// <param name="sender">The event source (expected to be the terminology list box).</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This event is triggered when the selected value in the list box changes.</remarks>
	private void ListBox_SelectedValueChanged(object sender, EventArgs e)
	{
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Guard Clause: Prevents errors when the selection is cleared.
		if (listBox.SelectedIndex == -1)
		{
			return;
		}
		// Get the selected element from the list box
		SelectedElement = (TerminologyElement)listBox.SelectedIndex;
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
}
