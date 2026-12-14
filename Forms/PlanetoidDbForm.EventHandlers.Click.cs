/*
 * File:        PlanetoidDbForm.EventHandlers.Click.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Partial class containing Click event handler methods for the PlanetoidDbForm.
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
using Planetoid_DB.Properties;

using System.Diagnostics;
using System.Globalization;

namespace Planetoid_DB.Forms;

/// <summary>Partial class containing event handler methods for the <see cref="PlanetoidDbForm"/>.</summary>
/// <remarks>This file contains all Click event handlers.</remarks>
public partial class PlanetoidDbForm
{
	#region Application Lifecycle

	/// <summary>Handles the click event for the MenuItemExit. Closes the application.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to close the application.</remarks>
	private void Exit_Click(object sender, EventArgs e)
	{
		// Log the action of exiting the application
		logger.Info(message: "Exiting application");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		Close();
	}

	/// <summary>Handles the click event for the MenuItemRestart. Restarts the application.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to restart the application.</remarks>
	private void Restart_Click(object sender, EventArgs e)
	{
		// Log the action of restarting the application
		logger.Info(message: "Restarting application");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		Restart();
	}

	#endregion

	#region Help and Information

	/// <summary>Handles the click event for the MenuItemArchive. Opens the archive.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the archive.</remarks>
	private void Archive_Click(object sender, EventArgs e)
	{
		// Log the action of showing the archive form
		logger.Info(message: "Showing archive form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowArchive();
	}

	/// <summary>Handles the click event for the ButtonAbout. Shows the application information form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the application information form.</remarks>
	private void About_Click(object sender, EventArgs e)
	{
		// Log the action of showing the application information form
		logger.Info(message: "Showing application information form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowAppInfo();
	}

	/// <summary>Handles the click event for the ButtonLicense. Opens the license.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the license.</remarks>
	private void License_Click(object sender, EventArgs e)
	{
		// Log the action of showing the license
		logger.Info(message: "Showing license");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowLicense();
	}

	/// <summary>Handles the click event for the MenuAcknowledgements. Opens the acknowledgements.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the acknowledgements.</remarks>
	private void MenuItemAcknowledgements_Click(object sender, EventArgs e)
	{
		// Log the action of clicking on MenuItemAcknowledgements
		logger.Info(message: "Showing acknowledgements");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowAcknowledgements();
	}

	#endregion

	#region Database Navigation

	/// <summary>Handles the click event for the ButtonGoToIndex. Navigates to the specified index in the data.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	///	<remarks>This method is used to navigate to a specific index in the data.</remarks>
	private void GoToIndex_Click(object? sender, EventArgs? e)
	{
		// Log the navigation action with the specified index
		logger.Info(message: $"Navigating to index: {textBoxGoToIndex.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Initialize the position variable to store the parsed index
		int pos = 0;
		// Try to parse the index from the TextBoxGotoIndex
		try
		{
			// Parse the index from the text box
			pos = int.Parse(s: textBoxGoToIndex.Text, provider: CultureInfo.CurrentCulture);
		}
		// Catch any exceptions that occur during parsing
		catch (Exception ex)
		{
			// Log the error message
			logger.Error(exception: ex, message: $"Error parsing index: {ex.Message}");
			// Show an error message box with the exception message
			ShowErrorMessage(message: $"{nameof(GoToIndex_Click)}  {ex.Message}");
		}
		// If the parsed index is out of range, show an error message. Otherwise, navigate to the specified index
		if (pos <= 0 || pos >= planetoidsDatabase.Count + 1)
		{
			// Log the error message
			logger.Error(message: "Index out of range");
			// Show an error message if the index is out of range
			ShowErrorMessage(message: $"{I18nStrings.IndexOutOfRange}");
		}
		else
		{
			// Log the navigation action with the specified index
			logger.Info(message: $"Navigating to index: {pos}");
			// Record the current position in the navigation history before navigating
			PushNavigationHistory(previousPosition: currentMpcorbPosition);
			// Navigate to the specified index
			currentMpcorbPosition = pos - 1;
			GotoCurrentMpcorbPosition(position: currentMpcorbPosition);
			currentAstorbPosition = currentMpcorbPosition;
			GotoCurrentAstorbPosition(position: currentAstorbPosition);
			currentMpcorbJsonPosition = currentMpcorbPosition;
			GotoCurrentMpcorbJsonPosition(position: currentMpcorbJsonPosition);
			currentAllnumCatPosition = currentMpcorbPosition;
			GotoCurrentAllnumCatPosition(position: currentAllnumCatPosition);
			currentSingoppCatPosition = currentMpcorbPosition;
			GotoCurrentSingoppCatPosition(position: currentSingoppCatPosition);
			currentUfitobsCatPosition = currentMpcorbPosition;
			GotoCurrentUfitobsCatPosition(position: currentUfitobsCatPosition);
		}
	}

	/// <summary>Handles the click event for the MenuItem10. Sets the navigation step to 10 and updates the menu item checked state.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to navigate to a specific index in the data.</remarks>
	private void NavigateStep10_Click(object sender, EventArgs e)
	{
		// Log the navigation action with the specified step
		logger.Info(message: "Navigating to step 10");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Set the step position to 10
		stepPosition = 10;
		// Clear the checked state of all other menu items
		MenuItem_Clear();
		// Set the checked state of the menu item to true
		menuItemNavigateStep10.Checked = true;
	}

	/// <summary>Handles the click event for the MenuItem100. Sets the navigation step to 100 and updates the menu item checked state.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to navigate to a specific index in the data.</remarks>
	private void NavigateStep100_Click(object sender, EventArgs e)
	{
		// Log the navigation action with the specified step
		logger.Info(message: "Navigating to step 100");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Set the step position to 100
		stepPosition = 100;
		// Clear the checked state of all other menu items
		MenuItem_Clear();
		// Set the checked state of the menu item to true
		menuItemNavigateStep100.Checked = true;
	}

	/// <summary>Handles the click event for the MenuItem1000. Sets the navigation step to 1000 and updates the menu item checked state.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to navigate to a specific index in the data.</remarks>
	private void NavigateStep1000_Click(object sender, EventArgs e)
	{
		// Log the navigation action with the specified step
		logger.Info(message: "Navigating to step 1000");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Set the step position to 1000
		stepPosition = 1000;
		// Clear the checked state of all other menu items
		MenuItem_Clear();
		// Set the checked state of the menu item to true
		menuItemNavigateStep1000.Checked = true;
	}

	/// <summary>Handles the click event for the MenuItem10000. Sets the navigation step to 10000 and updates the menu item checked state.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to navigate to a specific index in the data.</remarks>
	private void NavigateStep10000_Click(object sender, EventArgs e)
	{
		// Log the navigation action with the specified step
		logger.Info(message: "Navigating to step 10000");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Set the step position to 10000
		stepPosition = 10000;
		// Clear the checked state of all other menu items
		MenuItem_Clear();
		// Set the checked state of the menu item to true
		menuItemNavigateStep10000.Checked = true;
	}

	/// <summary>Handles the click event for the MenuItem100000. Sets the navigation step to 100000 and updates the menu item checked state.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to navigate to a specific index in the data.</remarks>
	private void NavigateStep100000_Click(object sender, EventArgs e)
	{
		// Log the navigation action with the specified step
		logger.Info(message: "Navigating to step 100000");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Set the step position to 100000
		stepPosition = 100000;
		// Clear the checked state of all other menu items
		MenuItem_Clear();
		// Set the checked state of the menu item to true
		menuItemNavigateStep100000.Checked = true;
	}

	/// <summary>Handles the click event for the ButtonLoadRandomMinorPlanet. Loads a random minor planet from the database.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to load a random minor planet from the database.</remarks>
	private void LoadRandomMinorPlanet_Click(object sender, EventArgs e)
	{
		// Log the action of loading a random minor planet from the database
		logger.Info(message: "Loading a random minor planet from the database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		LoadRandomMinorPlanet();
	}

	/// <summary>Handles the click event for the MenuItemNavigateToTheBegin. Navigates to the beginning of the data.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to navigate to the beginning of the data.</remarks>
	private void NavigateToTheBegin_Click(object sender, EventArgs e)
	{
		// Log the action of navigating to the beginning of the data
		logger.Info(message: "Navigating to the beginning of the data");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		NavigateToTheBeginOfTheData();
	}

	/// <summary>Handles the click event for the MenuItemNavigateSomeDataBackward. Navigates backward by a specified step in the data.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to navigate backward by a specified step in the data.</remarks>
	private void NavigateSomeDataBackward_Click(object sender, EventArgs e)
	{
		// Log the action of navigating backward by a specified step in the data
		logger.Info(message: "Navigating backward by a specified step in the data");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		NavigateSomeDataBackward();
	}

	/// <summary>Handles the click event for the MenuItemNavigateToThePreviousData. Navigates to the previous data entry.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to navigate to the previous data entry.</remarks>
	private void NavigateToThePreviousData_Click(object sender, EventArgs e)
	{
		// Log the action of navigating to the previous data entry
		logger.Info(message: "Navigating to the previous data entry");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		NavigateToThePreviousData();
	}

	/// <summary>Handles the click event for the MenuItemNavigateToTheNextData. Navigates to the next data entry.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to navigate to the next data entry.</remarks>
	private void NavigateToTheNextData_Click(object sender, EventArgs e)
	{
		// Log the action of navigating to the next data entry
		logger.Info(message: "Navigating to the next data entry");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		NavigateToTheNextData();
	}

	/// <summary>Handles the click event for the MenuItemNavigateSomeDataForward. Navigates forward by a specified step in the data.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to navigate forward by a specified step in the data.</remarks>
	private void NavigateSomeDataForward_Click(object sender, EventArgs e)
	{
		// Log the action of navigating forward by a specified step in the data
		logger.Info(message: "Navigating forward by a specified step in the data");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		NavigateSomeDataForward();
	}

	/// <summary>Handles the click event for the MenuItemNavigateToTheEnd. Navigates to the end of the data.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to navigate to the end of the data.</remarks>
	private void NavigateToTheEnd_Click(object sender, EventArgs e)
	{
		// Log the action of navigating to the end of the data
		logger.Info(message: "Navigating to the end of the data");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		NavigateToTheEndOfTheData();
	}

	#endregion

	#region Database Management

	/// <summary>Handles the click event for the toolbar button that opens a local MPCORB.DAT file. Opens a file dialog to select a local MPCORB.DAT file, and if a valid file is selected, restarts the application with the selected file path as a command-line argument.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method allows the user to select a custom local MPCORB.DAT file instead of using the default one.</remarks>
	private void OpenLocalMpcorbDat_Click(object sender, EventArgs e)
	{
		// Log the action of opening a local MPCORB.DAT file
		logger.Info(message: "Opening local MPCORB.DAT file");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		OpenLocalMpcorbDat();
	}

	/// <summary>Handles the click event for the Compare Databases menu item and initiates the process to compare database archives.</summary>
	/// <remarks>This method is intended to be used as an event handler for a menu item click event. It delegates the comparison operation to the ShowCompareArchives method.</remarks>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	private void CompareDatabases_Click(object sender, EventArgs e)
	{
		// Log the action of comparing database archives
		logger.Info(message: "Comparing database archives");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowCompareArchives();
	}

	/// <summary>Handles the click event for the ButtonDatabaseInformation. Shows the database information form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	///	<remarks>This method is used to show the database information form.</remarks>
	private void DatabaseInformation_Click(object sender, EventArgs e)
	{
		// Log the action of showing the database information form
		logger.Info(message: "Showing database information form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowDatabaseInformation();
	}

	/// <summary>Handles the click event for the MenuItemSearch. Shows the search form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the search form.</remarks>
	private void Search_Click(object sender, EventArgs e)
	{
		// Log the action of showing the search form
		logger.Info(message: "Showing search form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowSearch();
	}

	/// <summary>Handles the click event for the ButtonFilter. Shows the filter form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the filter form.</remarks>
	private void Filter_Click(object sender, EventArgs e)
	{
		// Log the action of showing the filter form
		logger.Info(message: "Showing filter form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowFilter();
	}

	/// <summary>Handles the click event for the ButtonFilterReset. Resets the filter and restores the original database.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to reset the filter and restore the original database.</remarks>
	private void FilterReset_Click(object sender, EventArgs e)
	{
		// Log the action of resetting the filter and restoring the original database
		logger.Info(message: "Resetting filter and restoring original database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Replace the current database with the backup
		planetoidsDatabase.Clear();
		planetoidsDatabase.AddRange(collection: planetoidsDatabaseBackup);
		// Navigate to the first record of the backup database
		currentMpcorbPosition = 0;
		GotoCurrentMpcorbPosition(position: currentMpcorbPosition);
		currentAstorbPosition = 0;
		GotoCurrentAstorbPosition(position: currentAstorbPosition);
		currentMpcorbJsonPosition = 0;
		GotoCurrentMpcorbJsonPosition(position: currentMpcorbJsonPosition);
		currentAllnumCatPosition = 0;
		GotoCurrentAllnumCatPosition(position: currentAllnumCatPosition);
		currentSingoppCatPosition = 0;
		GotoCurrentSingoppCatPosition(position: currentSingoppCatPosition);
		currentUfitobsCatPosition = 0;
		GotoCurrentUfitobsCatPosition(position: currentUfitobsCatPosition);
		logger.Info(message: $"Filter reset: database now contains {planetoidsDatabase.Count} records.");
	}

	#endregion

	#region Database Downloads and Updates

	#region Database Download Handlers

	/// <summary>Handles the click event for the MenuItemDownloadMpcorbDat. Shows the downloader form for the MPCORB.DAT database.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the downloader form for the MPCORB.DAT database.</remarks>
	private void DownloadMpcorbDat_Click(object sender, EventArgs e)
	{
		// Log the action of showing the downloader form for the MPCORB.DAT database
		logger.Info(message: "Showing downloader form for MPCORB.DAT database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowMpcorbDatDownloader();
	}

	/// <summary>Handles the click event for the MenuItemDownloadMpcorbJson. Shows the downloader form for the MPCORB.JSON database.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the downloader form for the MPCORB.JSON database.</remarks>
	private void DownloadMpcorbJson_Click(object sender, EventArgs e)
	{
		// Log the action of showing the downloader form for the MPCORB.JSON database
		logger.Info(message: "Showing downloader form for MPCORB.JSON database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowMpcorbJsonDownloader();
	}

	/// <summary>Handles the click event for the MenuItemDownloadAstorbDat. Shows the downloader form for the ASTORB.DAT database.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the downloader form for the ASTORB.DAT database.</remarks>
	private void DownloadAstorbDat_Click(object sender, EventArgs e)
	{
		// Log the action of showing the downloader form for the ASTORB.DAT database
		logger.Info(message: "Showing downloader form for ASTORB.DAT database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowAstorbDatDownloader();
	}

	/// <summary>Handles the click event for the MenuItemDownloadAllnumCat. Shows the downloader form for the ALLNUM.CAT database.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the downloader form for the ALLNUM.CAT database.</remarks>
	private void DownloadAllnumCat_Click(object sender, EventArgs e)
	{
		// Log the action of showing the downloader form for the ALLNUM.CAT database
		logger.Info(message: "Showing downloader form for ALLNUM.CAT database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowAllnumCatDownloader();
	}

	/// <summary>Handles the click event for the MenuItemDownloadUfitobsCat. Shows the downloader form for the UFITOBS.CAT database.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the downloader form for the UFITOBS.CAT database.</remarks>
	private void DownloadUfitobsCat_Click(object sender, EventArgs e)
	{
		// Log the action of showing the downloader form for the UFITOBS.CAT database
		logger.Info(message: "Showing downloader form for UFITOBS.CAT database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowUfitobsCatDownloader();
	}

	/// <summary>Handles the click event for the MenuItemDownloadSingoppCat. Shows the downloader form for the SINGOPP.CAT database.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the downloader form for the SINGOPP.CAT database.</remarks>
	private void DownloadSingoppCat_Click(object sender, EventArgs e)
	{
		//	Log the action of showing the downloader form for the SINGOPP.CAT database
		logger.Info(message: "Showing downloader form for SINGOPP.CAT database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowSingoppCatDownloader();
	}

	/// <summary>Handles the click event for the MenuItemBulkObservationDataDownloader_Click. Shows the bulk observations data downloader form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the bulk observations data downloader form.</remarks>
	private void BulkObservationDataDownloader_Click(object sender, EventArgs e)
	{
		// Log the action of showing the bulk observations data downloader form
		logger.Info(message: "Showing bulk observations data downloader form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowBulkObservationDataDownloader();
	}

	/// <summary>Opens the angle measure form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method logs the action and opens the <see cref="DistanceConversionForm"/> as a modal dialog.</remarks>
	private void NeaLists_Click(object sender, EventArgs e)
	{
		// Log the action of opening the NeaListDownloadForm
		logger.Info(message: "Opening NeaListDownloadForm...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Open the NeaListDownloadForm as a modal dialog
		using NeaListDownloadForm form = new();
		_ = form.ShowDialog(owner: this);
	}

	#endregion

	#region Database Update Check Handlers

	/// <summary>Handles the click event for the ButtonCheckMpcorbDatUpdate. Shows the MPCORB.DAT data check form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	///	<remarks>
	///	This method is used to show the MPCORB.DAT data check form.</remarks>
	private void CheckMpcorbDatUpdate_Click(object sender, EventArgs e)
	{
		// Log the action of showing the data check form for the MPCORB.DAT database
		logger.Info(message: "Showing data check form for MPCORB.DAT database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowMpcorbDatUpdateCheck();
	}

	/// <summary>Handles the click event for the ButtonCheckMpcorbJsonUpdate. Shows the MPCORB.JSON data check form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	///	<remarks>This method is used to show the MPCORB.JSON data check form.</remarks>
	private void CheckMpcorbJsonUpdate_Click(object sender, EventArgs e)
	{
		// Log the action of showing the data check form for the MPCORB.JSON database
		logger.Info(message: "Showing data check form for MPCORB.JSON database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowMpcorbJsonUpdateCheck();
	}

	/// <summary>Handles the click event for the MenuItemCheckAstorbDat. Shows the ASTORB.DAT data check form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the ASTORB.DAT data check form.</remarks>
	private void CheckAstorbDatUpdate_Click(object sender, EventArgs e)
	{
		// Log the action of showing the data check form for the ASTORB.DAT database
		logger.Info(message: "Showing data check form for ASTORB.DAT database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowAstorbDatUpdateCheck();
	}

	/// <summary>Handles the click event for the MenuItemCheckAllnumCat. Shows the ALLNUM.CAT data check form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the ALLNUM.CAT data check form.</remarks>
	private void CheckAllnumCatUpdate_Click(object sender, EventArgs e)
	{
		// Log the action of showing the data check form for the ALLNUM.CAT database
		logger.Info(message: "Showing data check form for ALLNUM.CAT database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowAllnumCatUpdateCheck();
	}

	/// <summary>Handles the click event for the MenuItemCheckUfitobsCat. Shows the UFITOBS.CAT data check form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the UFITOBS.CAT data check form.</remarks>
	private void CheckUfitobsCatUpdate_Click(object sender, EventArgs e)
	{
		// Log the action of showing the data check form for the UFITOBS.CAT database
		logger.Info(message: "Showing data check form for UFITOBS.CAT database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowUfitobsCatUpdateCheck();
	}

	/// <summary>Handles the click event for the MenuItemCheckSingoppCat. Shows the SINGOPP.CAT data check form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the SINGOPP.CAT data check form.</remarks>
	private void CheckSingoppCatUpdate_Click(object sender, EventArgs e)
	{
		// Log the action of showing the data check form for the SINGOPP.CAT database
		logger.Info(message: "Showing data check form for SINGOPP.CAT database");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowSingoppCatUpdateCheck();
	}

	#endregion

	#endregion

	#region Data Export, Printing and Record Lists

	/// <summary>Handles the click event for the MenuItemPrint. Shows the print data sheet form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the print data sheet form.</remarks>
	private void PrintDataSheet_Click(object sender, EventArgs e)
	{
		// Log the action of showing the print data sheet form
		logger.Info(message: "Showing print data sheet form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		PrintDataSheet();
	}

	/// <summary>Handles the click event for the ButtonExport. Exports the data sheet.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to export the data sheet.</remarks>
	private void Export_Click(object sender, EventArgs e)
	{
		// Log the action of exporting the data sheet
		logger.Info(message: "Exporting data sheet");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ExportDataSheet();
	}

	/// <summary>Handles the click event for the MenuItemListReadableDesignations. Lists readable designations.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the distribution form for the selected parameter.</remarks>
	private void ListReadableDesignations_Click(object sender, EventArgs e)
	{
		// Log the action of listing readable designations
		logger.Info(message: "Listing readable designations");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ListReadableDesignations();
	}

	/// <summary>Handles the button click event for the SplitButtonTopTenRecords. Shows the records main form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the records main form.</remarks>
	private void Records_Click(object sender, EventArgs e)
	{
		// Log the action of showing the records main form
		logger.Info(message: "Showing records main form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowRecords();
	}

	/// <summary>Handles the click event for the MenuItemRecordsMeanAnomalyAtTheEpoch. Shows the top ten records form for mean anomaly at the epoch.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the top ten records form for mean anomaly at the epoch.</remarks>
	private void RecordsMeanAnomalyAtTheEpoch_Click(object sender, EventArgs e)
	{
		// Log the action of showing the top ten records form for mean anomaly at the epoch
		logger.Info(message: "Showing top ten records form for mean anomaly at the epoch");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the top ten records form for mean anomaly at the epoch
		ShowRecordsTop10(selectedElement: "Mean anomaly at the epoch");
	}

	/// <summary>Handles the click event for the MenuItemRecordsArgumentOfThePerihelion. Shows the top ten records form for the argument of the perihelion.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the top ten records form for the argument of the perihelion.</remarks>
	private void RecordsArgumentOfThePerihelion_Click(object sender, EventArgs e)
	{
		// Log the action of showing the top ten records form for the argument of the perihelion
		logger.Info(message: "Showing top ten records form for argument of the perihelion");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the top ten records form for the argument of the perihelion
		ShowRecordsTop10(selectedElement: "Argument of the perihelion");
	}

	/// <summary>Handles the click event for the MenuItemRecordsLongitudeOfTheAscendingNode. Shows the top ten records form for the longitude of the ascending node.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the top ten records form for the longitude of the ascending node.</remarks>
	private void RecordsLongitudeOfTheAscendingNode_Click(object sender, EventArgs e)
	{
		// Log the action of showing the top ten records form for the longitude of the ascending node
		logger.Info(message: "Showing top ten records form for longitude of the ascending node");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the top ten records form for the longitude of the ascending node
		ShowRecordsTop10(selectedElement: "Longitude of the ascending node");
	}

	/// <summary>Handles the click event for the MenuItemRecordsInclination. Shows the top ten records form for inclination.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the top ten records form for inclination.</remarks>
	private void RecordsInclination_Click(object sender, EventArgs e)
	{
		// Log the action of showing the top ten records form for inclination
		logger.Info(message: "Showing top ten records form for inclination");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the top ten records form for inclination
		ShowRecordsTop10(selectedElement: "Inclination");
	}

	/// <summary>Handles the click event for the MenuItemRecordsOrbitalEccentricity. Shows the top ten records form for orbital eccentricity.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the top ten records form for orbital eccentricity.</remarks>
	private void RecordsOrbitalEccentricity_Click(object sender, EventArgs e)
	{
		// Log the action of showing the top ten records form for orbital eccentricity
		logger.Info(message: "Showing top ten records form for orbital eccentricity");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the top ten records form for orbital eccentricity
		ShowRecordsTop10(selectedElement: "Orbital eccentricity");
	}

	/// <summary>Handles the click event for the MenuItemRecordsMeanDailyMotion. Shows the top ten records form for mean daily motion.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the top ten records form for mean daily motion.</remarks>
	private void RecordsMeanDailyMotion_Click(object sender, EventArgs e)
	{
		// Log the action of showing the top ten records form for mean daily motion
		logger.Info(message: "Showing top ten records form for mean daily motion");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the top ten records form for mean daily motion
		ShowRecordsTop10(selectedElement: "Mean daily motion");
	}

	/// <summary>Handles the click event for the MenuItemRecordsSemiMajorAxis. Shows the top ten records form for semi-major axis.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the top ten records form for semi-major axis.</remarks>
	private void RecordsSemiMajorAxis_Click(object sender, EventArgs e)
	{
		// Log the action of showing the top ten records form for semi-major axis
		logger.Info(message: "Showing top ten records form for semi-major axis");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the top ten records form for semi-major axis
		ShowRecordsTop10(selectedElement: "Semi-major axis");
	}

	/// <summary>Handles the click event for the MenuItemRecordsAbsoluteMagnitude. Shows the top ten records form for absolute magnitude.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the top ten records form for absolute magnitude.</remarks>
	private void RecordsAbsoluteMagnitude_Click(object sender, EventArgs e)
	{
		// Log the action of showing the top ten records form for absolute magnitude
		logger.Info(message: "Showing top ten records form for absolute magnitude");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the top ten records form for absolute magnitude
		ShowRecordsTop10(selectedElement: "Absolute magnitude");
	}

	/// <summary>Handles the click event for the MenuItemRecordsSlopeParameter. Shows the top ten records form for slope parameter.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the top ten records form for slope parameter.</remarks>
	private void RecordsSlopeParameter_Click(object sender, EventArgs e)
	{
		// Log the action of showing the top ten records form for slope parameter
		logger.Info(message: "Showing top ten records form for slope parameter");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the top ten records form for slope parameter
		ShowRecordsTop10(selectedElement: "Slope parameter");
	}

	/// <summary>Handles the click event for the MenuItemRecordsNumberOfOppositions. Shows the top ten records form for number of oppositions.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the top ten records form for number of oppositions.</remarks>
	private void RecordsNumberOfOppositions_Click(object sender, EventArgs e)
	{
		// Log the action of showing the top ten records form for number of oppositions
		logger.Info(message: "Showing top ten records form for number of oppositions");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the top ten records form for number of oppositions
		ShowRecordsTop10(selectedElement: "Number of oppositions");
	}

	/// <summary>Handles the click event for the MenuItemRecordsNumberOfObservations. Shows the top ten records form for number of observations.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the top ten records form for number of observations.</remarks>
	private void RecordsNumberOfObservations_Click(object sender, EventArgs e)
	{
		// Log the action of showing the top ten records form for number of observations
		logger.Info(message: "Showing top ten records form for number of observations");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the top ten records form for number of observations
		ShowRecordsTop10(selectedElement: "Number of observations");
	}

	/// <summary>Handles the click event for the MenuItemRecordsRmsResidual. Shows the top ten records form for RMS residual.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the top ten records form for RMS residual.</remarks>
	private void RecordsRmsResidual_Click(object sender, EventArgs e)
	{
		// Log the action of showing the top ten records form for RMS residual
		logger.Info(message: "Showing top ten records form for RMS residual");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the top ten records form for RMS residual
		ShowRecordsTop10(selectedElement: "r.m.s. residual");
	}

	#endregion

	#region Clipboard Operations

	/// <summary>Handles the click event for the MenuIndexNumberCopyToClipboard_Click. Copies the index number to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the index number to the clipboard.</remarks>
	private void CopyToClipboardIndexNumber_Click(object sender, EventArgs e)
	{
		// Log the action of copying the index number to the clipboard
		logger.Info(message: $"Copying index number to clipboard: {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbIndexData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardReadableDesignation. Copies the readable designation to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the readable designation to the clipboard.</remarks>
	private void CopyToClipboardReadableDesignation_Click(object sender, EventArgs e)
	{
		// Log the action of copying the readable designation to the clipboard
		logger.Info(message: $"Copying readable designation to clipboard: {labelMpcorbReadableDesignationData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbReadableDesignationData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardEpoch. Copies the epoch to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the epoch to the clipboard.</remarks>
	private void CopyToClipboardEpoch_Click(object sender, EventArgs e)
	{
		// Log the action of copying the epoch to the clipboard
		logger.Info(message: $"Copying epoch to clipboard: {labelMpcorbEpochData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbEpochData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardMeanAnomaly. Copies the mean anomaly to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the mean anomaly to the clipboard.</remarks>
	private void CopyToClipboardMeanAnomaly_Click(object sender, EventArgs e)
	{
		// Log the action of copying the mean anomaly to the clipboard
		logger.Info(message: $"Copying mean anomaly to clipboard: {labelMpcorbMeanAnomalyAtTheEpochData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbMeanAnomalyAtTheEpochData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardArgumentOfThePerihelion. Copies the argument of perihelion to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the argument of perihelion to the clipboard.</remarks>
	private void CopyToClipboardArgumentOfThePerihelion_Click(object sender, EventArgs e)
	{
		// Log the action of copying the argument of perihelion to the clipboard
		logger.Info(message: $"Copying argument of perihelion to clipboard: {labelMpcorbArgumentOfThePerihelionData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbArgumentOfThePerihelionData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardLongitudeOfTheAscendingNode. Copies the longitude of the ascending node to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the longitude of the ascending node to the clipboard.</remarks>
	private void CopyToClipboardLongitudeOfTheAscendingNode_Click(object sender, EventArgs e)
	{
		// Log the action of copying the longitude of the ascending node to the clipboard
		logger.Info(message: $"Copying longitude of the ascending node to clipboard: {labelMpcorbLongitudeOfTheAscendingNodeData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbLongitudeOfTheAscendingNodeData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardInclinationToTheEcliptic. Copies the inclination to the ecliptic data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the inclination to the ecliptic data to the clipboard.</remarks>
	private void CopyToClipboardInclinationToTheEcliptic_Click(object sender, EventArgs e)
	{
		// Log the action of copying the inclination to the ecliptic data to the clipboard
		logger.Info(message: $"Copying inclination to the ecliptic to clipboard: {labelMpcorbInclinationToTheEclipticData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbInclinationToTheEclipticData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardOrbitalEccentricity. Copies the orbital eccentricity data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the orbital eccentricity data to the clipboard.</remarks>
	private void CopyToClipboardOrbitalEccentricity_Click(object sender, EventArgs e)
	{
		// Log the action of copying the orbital eccentricity data to the clipboard
		logger.Info(message: $"Copying orbital eccentricity to clipboard: {labelMpcorbOrbitalEccentricityData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbOrbitalEccentricityData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardMeanDailyMotion. Copies the mean daily motion data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the mean daily motion data to the clipboard.</remarks>
	private void CopyToClipboardMeanDailyMotion_Click(object sender, EventArgs e)
	{
		// Log the action of copying the mean daily motion data to the clipboard
		logger.Info(message: $"Copying mean daily motion to clipboard: {labelMpcorbMeanDailyMotionData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbMeanDailyMotionData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardSemiMajorAxis. Copies the semi-major axis data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the semi-major axis data to the clipboard.</remarks>
	private void CopyToClipboardSemiMajorAxis_Click(object sender, EventArgs e)
	{
		// Log the action of copying the semi-major axis data to the clipboard
		logger.Info(message: $"Copying semi-major axis to clipboard: {labelMpcorbSemiMajorAxisData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbSemiMajorAxisData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardAbsoluteMagnitude. Copies the absolute magnitude data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the absolute magnitude data to the clipboard.</remarks>
	private void CopyToClipboardAbsoluteMagnitude_Click(object sender, EventArgs e)
	{
		// Log the action of copying the absolute magnitude data to the clipboard
		logger.Info(message: $"Copying absolute magnitude to clipboard: {labelMpcorbAbsoluteMagnitudeData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbAbsoluteMagnitudeData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardSlopeParameter. Copies the slope parameter data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the slope parameter data to the clipboard.</remarks>
	private void CopyToClipboardSlopeParameter_Click(object sender, EventArgs e)
	{
		// Log the action of copying the slope parameter data to the clipboard
		logger.Info(message: $"Copying slope parameter to clipboard: {labelMpcorbSlopeParameterData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbSlopeParameterData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardReference. Copies the reference data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the reference data to the clipboard.</remarks>
	private void CopyToClipboardReference_Click(object sender, EventArgs e)
	{
		// Log the action of copying the reference data to the clipboard
		logger.Info(message: $"Copying reference to clipboard: {labelMpcorbReferenceData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbReferenceData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardNumberOfOppositions. Copies the number of oppositions data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the number of oppositions data to the clipboard.</remarks>
	private void CopyToClipboardNumberOfOppositions_Click(object sender, EventArgs e)
	{
		// Log the action of copying the number of oppositions data to the clipboard
		logger.Info(message: $"Copying number of oppositions to clipboard: {labelMpcorbNumberOfOppositionsData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbNumberOfOppositionsData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardNumberOfObservations. Copies the number of observations data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the number of observations data to the clipboard.</remarks>
	private void CopyToClipboardNumberOfObservations_Click(object sender, EventArgs e)
	{
		// Log the action of copying the number of observations data to the clipboard
		logger.Info(message: $"Copying number of observations to clipboard: {labelMpcorbNumberOfObservationsData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbNumberOfObservationsData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardObservationSpan. Copies the observation span data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the observation span data to the clipboard.</remarks>
	private void CopyToClipboardObservationSpan_Click(object sender, EventArgs e)
	{
		// Log the action of copying the observation span data to the clipboard
		logger.Info(message: $"Copying observation span to clipboard: {labelMpcorbObservationSpanData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbObservationSpanData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardRmsResidual. Copies the RMS residual data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the RMS residual data to the clipboard.</remarks>
	private void CopyToClipboardRmsResidual_Click(object sender, EventArgs e)
	{
		// Log the action of copying the RMS residual data to the clipboard
		logger.Info(message: $"Copying RMS residual to clipboard: {labelMpcorbRmsResidualData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbRmsResidualData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardComputerName. Copies the computer name data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the computer name data to the clipboard.</remarks>
	private void CopyToClipboardComputerName_Click(object sender, EventArgs e)
	{
		// Log the action of copying the computer name data to the clipboard
		logger.Info(message: $"Copying computer name to clipboard: {labelMpcorbComputerNameData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbComputerNameData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardDateOfLastObservation. Copies the date of last observation data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the date of last observation data to the clipboard.</remarks>
	private void CopyToClipboardDateOfLastObservation_Click(object sender, EventArgs e)
	{
		// Log the action of copying the date of last observation data to the clipboard
		logger.Info(message: $"Copying date of last observation to clipboard: {labelMpcorbDateLastObservationData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbDateLastObservationData.Text);
	}

	/// <summary>Handles the click event for the MenuItemCopyToClipboardFlags. Copies the flags data to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to copy the flags data to the clipboard.</remarks>
	private void CopyToClipboardFlags_Click(object sender, EventArgs e)
	{
		// Log the action of copying the flags data to the clipboard
		logger.Info(message: $"Copying flags to clipboard: {labelMpcorbFlagsData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CopyToClipboard(text: labelMpcorbFlagsData.Text);
	}


	#endregion

	#region MPCORB Record Decoding

	/// <summary>Handles the Click event for the label that displays MPCORB flag data and initiates decoding of the flags.</summary>
	/// <param name="sender">The source of the event, typically the label control that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This method decodes the MPCORB flags when the label is clicked.</remarks>
	private void LabelFlagsData_Click(object sender, EventArgs e)
	{
		// Log the action of decoding MPCORB flags for the selected object
		logger.Info(message: $"Decoding MPCORB flags for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		DecodeMpcorbFlags();
	}

	/// <summary>Handles the Click event for the label that displays MPCORB reference data and initiates decoding of the reference.</summary>
	/// <param name="sender">The source of the event, typically the label control that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This method decodes the MPCORB reference when the label is clicked.</remarks>
	private void LabelReferenceData_Click(object sender, EventArgs e)
	{
		// Log the action of decoding MPCORB reference for the selected object
		logger.Info(message: $"Decoding MPCORB reference for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		DecodeMpcorbReference();
	}

	/// <summary>Handles the DoubleClick event for the label that displays the packed epoch and initiates decoding of the epoch.</summary>
	/// <param name="sender">The source of the event, typically the label control that was double-clicked.</param>
	/// <param name="e">An <see cref="EventArgs"/> object that contains the event data.</param>
	/// <remarks>This method decodes the packed epoch when the label is double-clicked.</remarks>
	private void LabelEpochData_Click(object sender, EventArgs e)
	{
		// Log the action of decoding packed epoch for the selected object
		logger.Info(message: $"Decoding packed epoch for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		DecodePackedEpoch();
	}

	/// <summary>Handles the DoubleClick event for the label that displays the readable designation and initiates decoding of the designation.</summary>
	/// <param name="sender">The source of the event, typically the label control that was double-clicked.</param>
	/// <param name="e">An <see cref="EventArgs"/> object that contains the event data.</param>
	/// <remarks>This method decodes the packed readable designation when the label is double-clicked.</remarks>
	private void LabelReadableDesignationData_Click(object sender, EventArgs e)
	{
		// Log the action of decoding readable designation for the selected object
		logger.Info(message: $"Decoding readable designation for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		DecodeReadableDesignation();
	}

	/// <summary>Handles the DoubleClick event for the label that displays the readable date of last observation and initiates decoding of the date.</summary>
	/// <param name="sender">The source of the event, typically the label control that was double-clicked.</param>
	/// <param name="e">An <see cref="EventArgs"/> object that contains the event data.</param>
	/// <remarks>This method decodes the packed readable date of last observation when the label is double-clicked.</remarks>
	private void LabelDateOfLastObservation_Click(object sender, EventArgs e)
	{
		// Log the action of decoding readable date of last observation for the selected object
		logger.Info(message: $"Decoding readable date of last observation for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		DecodeDateOfLastObservation();
	}

	#endregion

	#region Orbital Analysis

	/// <summary>Handles the click event for the ButtonDerivedOrbitElements. Shows the derived orbit elements form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the derived orbit elements form.</remarks>
	private void DerivedOrbitElements_Click(object sender, EventArgs e)
	{
		// Log the action of showing the derived orbit elements form
		logger.Info(message: "Showing derived orbit elements form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowDerivedData();
	}

	/// <summary>Handles the click event for the MenuItemOrbitalResonances. Shows the orbital resonances form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the orbital resonances form.</remarks>
	private void OrbitalResonances_Click(object sender, EventArgs e)
	{
		// Log the action of showing the orbital resonances form
		logger.Info(message: "Showing orbital resonances form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowOrbitalResonances();
	}

	/// <summary>Handles the Click event of the ButtonObservations. Shows the observations form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the observations form.</remarks>
	private void Observations_Click(object sender, EventArgs e)
	{
		// Log the action of showing the observations form
		logger.Info(message: "Showing observations form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowObservations();
	}

	/// <summary>Handles the click event for the MenuItemOrbitElementsGrouping. Shows the orbit elements grouping form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the orbit elements grouping form.</remarks>
	private void OrbitElementsGrouping_Click(object sender, EventArgs e)
	{
		// Log the action of showing the orbit elements grouping form
		logger.Info(message: "Showing orbit elements grouping form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowOrbitElementsGrouping();
	}

	/// <summary>Handles the click event for the MenuItemAsteroidFamiliesDetection. Shows the asteroid families form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the asteroid families form.</remarks>
	private void AsteroidFamiliesDetection_Click(object sender, EventArgs e)
	{
		// Log the action of showing the asteroid families form
		logger.Info(message: "Showing asteroid families form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowAsteroidFamiliesDetection();
	}

	/// <summary>Handles the click event for the MenuItemOrbitalResonancesOfAllMinorPlanets. Shows the orbital resonances of all minor planets form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the orbital resonances of all minor planets form.</remarks>
	private void OrbitalResonancesOfAllMinorPlanets_Click(object sender, EventArgs e)
	{
		// Log the action of showing the orbital resonances of all minor planets form
		logger.Info(message: "Showing orbital resonances of all minor planets form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowOrbitalResonancesOfAllMinorPlanets();
	}

	/// <summary>Handles the click event for the MenuItemMoids. Shows the MOIDs form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the MOIDs form for the currently selected minor planet.</remarks>
	private void Moids_Click(object sender, EventArgs e)
	{
		// Log the action of showing the MOIDs form
		logger.Info(message: "Showing MOIDs form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowMoids();
	}

	/// <summary>Handles the click event for the MenuItemMaxoids. Shows the MAXOIDs form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the MAXOIDs form for the currently selected minor planet.</remarks>
	private void Maxoids_Click(object sender, EventArgs e)
	{
		// Log the action of showing the MAXOIDs form
		logger.Info(message: "Showing MAXOIDs form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowMaxoids();
	}

	/// <summary>Handles the click event for the MenuItemMoidsAndMaxoids. Shows the MOIDs and MAXOIDs form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the MOIDs and MAXOIDs form for the currently selected minor planet.</remarks>
	private void MoidsAndMaxoids_Click(object sender, EventArgs e)
	{
		// Log the action of showing the MOIDs and MAXOIDs form
		logger.Info(message: "Showing MOIDs and MAXOIDs form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowMoidsAndMaxoids();
	}

	/// <summary>Handles the click event for the MenuItemMoidsOfAllMinorPlanets. Shows the MOIDs of all minor planets form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the MOIDs of all minor planets form.</remarks>
	private void MoidsOfAllMinorPlanets_Click(object sender, EventArgs e)
	{
		// Log the action of showing the MOIDs of all minor planets form
		logger.Info(message: "Showing MOIDs of all minor planets form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowMoidsOfAllMinorPlanets();
	}

	/// <summary>Handles the click event for the MenuItemMaxoidsOfAllMinorPlanets. Shows the MAXOIDs of all minor planets form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the MAXOIDs of all minor planets form.</remarks>
	private void MaxoidsOfAllMinorPlanets_Click(object sender, EventArgs e)
	{
		// Log the action of showing the MAXOIDs of all minor planets form
		logger.Info(message: "Showing MAXOIDs of all minor planets form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowMaxoidsOfAllMinorPlanets();
	}

	/// <summary>Handles the click event for the menuItemTisserandParameterOfOneMinorPlanet. Shows the Tisserand parameters form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the Tisserand parameters form for the currently selected minor planet.</remarks>
	private void TisserandParameters_Click(object sender, EventArgs e)
	{
		// Log the action of showing the Tisserand parameters form
		logger.Info(message: "Showing Tisserand parameters of one minor planet form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowTisserandParameters();
	}

	/// <summary>Handles the click event for the MenuItemTisserandParametersOfAllMinorPlanets. Shows the Tisserand parameters of all minor planets form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the Tisserand parameters of all minor planets form.</remarks>
	private void TisserandParametersOfAllMinorPlanets_Click(object sender, EventArgs e)
	{
		// Log the action of showing the Tisserand parameters of all minor planets form
		logger.Info(message: "Showing Tisserand parameters of all minor planets form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowTisserandParametersOfAllMinorPlanets();
	}

	/// <summary>Handles the click event for the menuItemEncounterVelocityOfOneMinorPlanet. Shows the encounter velocities form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the encounter velocities form for the currently selected minor planet.</remarks>
	private void EncounterVelocity_Click(object sender, EventArgs e)
	{
		// Log the action of showing the encounter velocities of one minor planet form
		logger.Info(message: "Showing encounter velocities of one minor planet form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowEncounterVelocities();
	}

	/// <summary>Handles the click event for the MenuItemEncounterVelocitiesOfAllMinorPlanets. Shows the encounter velocities of all minor planets form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the encounter velocities of all minor planets form.</remarks>
	private void EncounterVelocitiesOfAllMinorPlanets_Click(object sender, EventArgs e)
	{
		// Log the action of showing the encounter velocities of all minor planets form
		logger.Info(message: "Showing encounter velocities of all minor planets form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowEncounterVelocitiesOfAllMinorPlanets();
	}

	/// <summary>Handles the click event for the MenuItemEphemerides. Shows the ephemerides form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the ephemerides form for the currently selected minor planet.</remarks>
	private void Ephemerides_Click(object sender, EventArgs e)
	{
		// Log the action of showing the ephemerides form
		logger.Info(message: "Showing ephemerides form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowEphemerides();
	}

	/// <summary>Handles the click event for the MenuItemMoidsRelativeToMinorPlanets. Shows the MOIDs relative to minor planets form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method opens the form for calculating the MOID between two user-selected minor planets.</remarks>
	private void MoidsRelativeToMinorPlanets_Click(object sender, EventArgs e)
	{
		// Log the action of showing the MOIDs relative to minor planets form
		logger.Info(message: "Showing MOIDs relative to minor planets form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowMoidsRelativeToMinorPlanets();
	}

	/// <summary>Handles the click event for the MenuItemMaxoidsRelativeToMinorPlanets. Shows the MAXOIDs relative to minor planets form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method opens the form for calculating the MAXOID between two user-selected minor planets.</remarks>
	private void MaxoidsRelativeToMinorPlanets_Click(object sender, EventArgs e)
	{
		// Log the action of showing the MAXOIDs relative to minor planets form
		logger.Info(message: "Showing MAXOIDs relative to minor planets form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowMaxoidsRelativeToMinorPlanets();
	}

	/// <summary>Opens the geometric albedo-adjusted diameter form as a modal dialog.</summary>
	/// <param name="sender">The object that raised the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>Matches the form's topmost setting to the current form.</remarks>
	private void MenuItemGeometricAlbedoAdjustedDiameter_Click(object sender, EventArgs e)
	{
		// Log the action of opening the GeometricAlbedoAdjustedDiameterForm
		logger.Info(message: "Opening GeometricAlbedoAdjustedDiameterForm...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		string textMag = labelMpcorbAbsoluteMagnitudeData.Text;
		_ = double.TryParse(s: textMag, NumberStyles.Any, CultureInfo.InvariantCulture, result: out double resultMag);
		// Create a new instance of the GeometricAlbedoAdjustedDiameterForm
		using GeometricAlbedoAdjustedDiameterForm formGeometricAlbedoAdjustedDiameter = new(mag: resultMag);
		// Set the TopMost property to match the current form's TopMost value to maintain consistent window layering
		formGeometricAlbedoAdjustedDiameter.TopMost = TopMost;
		// Show the GeometricAlbedoAdjustedDiameterForm as a modal dialog
		_ = formGeometricAlbedoAdjustedDiameter.ShowDialog(owner: this);
	}

	#endregion

	#region Data Visualization

	/// <summary>Handles the click event for the TableMode button. Opens the table mode form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to open the table mode form.</remarks>
	private void TableMode_Click(object sender, EventArgs e)
	{
		// Log the action of opening the table mode form
		logger.Info(message: "Opening table mode form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		OpenTableMode();
	}

	/// <summary>Handles the click event for the histogram menu item or button. Shows the histogram form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	///	<remarks>This method is used to show the histogram form for the selected parameter.</remarks>
	private void Distributions_Click(object sender, EventArgs e)
	{
		// Log the action of showing the histogram form for the selected parameter
		logger.Info(message: "Showing histogram form for the selected parameter");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the histogram form for the selected parameter
		ShowHistogram();
	}

	/// <summary>Handles the click event for the scatter plot menu item or button. Shows the scatter plot form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	///	<remarks>This method is used to show the scatter plot form for the selected parameter.</remarks>
	private void ScatterPlots_Click(object sender, EventArgs e)
	{
		//	Log the action of showing the scatter plot form for the selected parameter
		logger.Info(message: "Showing scatter plot form for the selected parameter");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show the scatter plot form for the selected parameter
		ShowScatterPlot();
	}

	/// <summary>Handles the click event by opening a modal dialog displaying a 3D diagram of planetoids.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">An EventArgs that contains the event data.</param>
	/// <remarks>This method is used to show the 3D diagram form for the selected parameter.</remarks>
	private void AEIDiagram3D_Click(object sender, EventArgs e)
	{
		// Log the action of showing the 3D diagram form for the selected parameter
		logger.Info(message: "Showing 3D diagram form for the selected parameter");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		using AEIDiagram3DForm formAEIDiagram = new(planetoids: planetoidsDatabase);
		formAEIDiagram.TopMost = TopMost;
		_ = formAEIDiagram.ShowDialog(owner: this);
	}

	/// <summary>Handles the click event by opening a modal dialog displaying the animated orrery of all planetoids and planets.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">An EventArgs that contains the event data.</param>
	/// <remarks>This method shows the orrery form, passing the full planetoid database so that all objects can be visualized.</remarks>
	private void Orrery_Click(object sender, EventArgs e)
	{
		// Log the action of showing the orrery form
		logger.Info(message: "Showing orrery form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		using OrreryForm formOrrery = new(planetoids: planetoidsDatabase);
		formOrrery.TopMost = TopMost;
		_ = formOrrery.ShowDialog(owner: this);
	}

	/// <summary>Handles the click event by opening a modal dialog displaying planetary orbital and physical properties.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
	/// <remarks>This method shows the planetary information form.</remarks>
	private void PlanetaryInformation_Click(object sender, EventArgs e)
	{
		// Log the action of showing the planetary information form
		logger.Info(message: "Showing planetary information form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		using PlanetaryInformationForm formPlanetaryInformation = new();
		formPlanetaryInformation.TopMost = TopMost;
		_ = formPlanetaryInformation.ShowDialog(owner: this);
	}

	/// <summary>Handles the click event for the Average Asteroid menu item. Shows the average asteroid form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the Average Asteroid form that displays various types of averages for all orbital elements and astrophysical properties.</remarks>
	private void AverageAsteroid_Click(object sender, EventArgs e)
	{
		// Log the action of showing the Average Asteroid form
		logger.Info(message: "Showing Average Asteroid form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Check if the database is loaded and contains data before attempting to show the form
		try
		{
			// If the database is null or empty, show an error message and return
			if (planetoidsDatabase == null || planetoidsDatabase.Count == 0)
			{
				// Log the error and show an error message to the user
				logger.Error(message: "No planetoid database loaded. Please load a database first.");
				ShowErrorMessage(message: "No planetoid database loaded. Please load a database first.");
				return;
			}
			logger.Info(message: $"Showing Average Asteroid form with {planetoidsDatabase.Count} records");
			// Show the Average Asteroid form, passing the current planetoids database as a parameter
			using AverageAsteroidForm formAverageAsteroid = new(planetoids: planetoidsDatabase);
			formAverageAsteroid.TopMost = TopMost;
			_ = formAverageAsteroid.ShowDialog(owner: this);
		}
		// Catch any exceptions that occur while trying to show the form, log the error, and show an error message to the user
		catch (Exception ex)
		{
			// Log the error with the exception details and show an error message to the user
			// Ensure that an event source was supplied
			ArgumentNullException.ThrowIfNull(argument: sender);
			// Ensure that the event data was supplied
			ArgumentNullException.ThrowIfNull(argument: e);
			logger.Error(message: "Failed to open Average Asteroid form: {0}", args: ex);
			ShowErrorMessage(message: $"Failed to open Average Asteroid form: {ex.Message}");
		}
	}

	/// <summary>Handles the click event for the world map menu item. Shows the world map form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the world map form that displays the world map.</remarks>
	private void WorldMap_Click(object sender, EventArgs e)
	{
		// Log the action of showing the world map form
		logger.Info(message: "Showing world map form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		using WorldMapForm formWorldMap = new();
		formWorldMap.TopMost = TopMost;
		_ = formWorldMap.ShowDialog(owner: this);
	}

	/// <summary>Handles the Click event to display the orbit 2D top view.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
	/// <remarks>This method displays the 2D top view of the orbit when the corresponding control is clicked.</remarks>
	private void Orbit2DTopView_Click(object sender, EventArgs e)
	{
		//	Log the action of displaying the 2D top view of the orbit for the selected object
		logger.Info(message: $"Displaying 2D top view of the orbit for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowOrbit2DTopView();
	}

	/// <summary>Handles the Click event to display the orbit 2D side view.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
	/// <remarks>This method displays the 2D side view of the orbit when the corresponding control is clicked.</remarks>
	private void Orbit2DSideView_Click(object sender, EventArgs e)
	{
		//	Log the action of displaying the 2D side view of the orbit for the selected object
		logger.Info(message: $"Displaying 2D side view of the orbit for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowOrbit2DSideView();
	}

	/// <summary>Handles the Click event to display the orbit 3D view.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
	/// <remarks>This method displays the 3D view of the orbit when the corresponding control is clicked.</remarks>
	private void Orbit3DView_Click(object sender, EventArgs e)
	{
		//	Log the action of displaying the 3D view of the orbit for the selected object
		logger.Info(message: $"Displaying 3D view of the orbit for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowOrbit3DView();
	}

	#endregion

	#region External Websites and Online Data Sources

	/// <summary>Handles the click event for the MenuItemOpenWebsiteMPC. Opens the Minor Planet Center website.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to open the Minor Planet Center website.</remarks>
	private void OpenWebsiteMPC_Click(object sender, EventArgs e)
	{
		// Log the action of opening the MPC website
		logger.Info(message: $"Opening MPC website: {Settings.Default.systemWebsiteMpc}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		AudioPlayback.PlaySendDataSound();
		OpenWebsite(fileName: Settings.Default.systemWebsiteMpc);
	}

	/// <summary>Handles the click event for the MenuItemOpenMPCORBWebsite. Opens the MPCORB website.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to open the MPCORB website.</remarks>
	private void OpenMpcorbDatWebsite_Click(object sender, EventArgs e)
	{
		// Log the action of opening the MPCORB website
		logger.Info(message: $"Opening MPCORB website: {Settings.Default.systemWebsiteMpcorb}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		AudioPlayback.PlaySendDataSound();
		OpenWebsite(fileName: Settings.Default.systemWebsiteMpcorb);
	}

	/// <summary>Handles the click event for the ButtonOpenWebsitePDB. Opens the Planetoid Database website.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to open the Planetoid Database website.</remarks>
	private void OpenWebsitePDB_Click(object sender, EventArgs e)
	{
		// Log the action of opening the Planetoid Database website
		logger.Info(message: $"Opening Planetoid Database website; {Settings.Default.systemHomepage}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		OpenWebsite(fileName: Settings.Default.systemHomepage);
		AudioPlayback.PlaySendDataSound();
	}

	/// <summary>Handles the Click event for the MPC Database menu item and opens the Minor Planet Center database page for the selected object.</summary>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This method constructs a URL to the Minor Planet Center database using the current object's identifier and opens it in the default web browser.</remarks>
	private void OpenDataPageMpcDatabase_Click(object sender, EventArgs e)
	{
		// Log the action of opening the MPC Database page for the selected object
		logger.Info(message: $"Opening MPC Database page for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		AudioPlayback.PlaySendDataSound();
		OpenWebsite(fileName: $"https://www.minorplanetcenter.net/db_search/show_object?utf8=%E2%9C%93&object_id={labelMpcorbIndexData.Text}");
	}

	/// <summary>Handles the Click event for the JPL Small-Body Database menu item and opens the corresponding web page in the default browser.</summary>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This event handler constructs a URL to the JPL Small-Body Database using the current value of the index label and opens it in the user's default web browser.</remarks>
	private void OpenDataPageJplSmallBodyDatabase_Click(object sender, EventArgs e)
	{
		// Log the action of opening the JPL Small-Body Database page for the selected object
		logger.Info(message: $"Opening JPL Small-Body Database page for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		AudioPlayback.PlaySendDataSound();
		OpenWebsite(fileName: $"https://ssd.jpl.nasa.gov/tools/sbdb_lookup.html#/?sstr={labelMpcorbIndexData.Text}&view=OPDA");
	}

	/// <summary>Handles the click event for the Lowell Minor Planet Services menu item, opening the corresponding asteroid data page in a web browser.</summary>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This event handler constructs a URL for the Lowell Observatory's asteroid search page based on the current designation and opens it in the default web browser.</remarks>
	private void OpenDataPageLowellMinorPlanetServices_Click(object sender, EventArgs e)
	{
		// Log the action of opening the Lowell Minor Planet Services page for the selected object
		logger.Info(message: $"Opening Lowell Minor Planet Services page for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		AudioPlayback.PlaySendDataSound();
		OpenWebsite(fileName: $"https://asteroid.lowell.edu/gui/search/{ProcessDesignationForUrl(input: labelMpcorbReadableDesignationData.Text)}");
	}

	/// <summary>Handles the click event for the Asteroids Dynamic Site menu item, opening the corresponding asteroid data page in a web browser.</summary>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This event handler constructs a URL for the selected asteroid using its readable designation and opens the associated data page in the default web browser.</remarks>
	private void OpenDataPageAsteroidsDynamicSite_Click(object sender, EventArgs e)
	{
		// Log the action of opening the Asteroids Dynamic Site page for the selected object
		logger.Info(message: $"Opening Asteroids Dynamic Site page for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		AudioPlayback.PlaySendDataSound();
		OpenWebsite(fileName: $"https://newton.spacedys.com/astdys/index.php?pc=1.1.0&n={ProcessDesignationForUrl(input: labelMpcorbReadableDesignationData.Text)}");
	}

	/// <summary>Handles the Click event for the menu item that opens the Near-Earth Objects dynamic site in a web browser.</summary>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This method constructs a URL for the Near-Earth Objects dynamic site using the current designation and opens it in the default web browser.</remarks>
	private void OpenDataPageNearEarthObjectsDynamicSite_Click(object sender, EventArgs e)
	{
		// Log the action of opening the Near-Earth Objects Dynamic Site page for the selected object
		logger.Info(message: $"Opening Near-Earth Objects Dynamic Site page for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		AudioPlayback.PlaySendDataSound();
		OpenWebsite(fileName: $"https://newton.spacedys.com/neodys/index.php?pc=1.1.0&n={ProcessDesignationForUrl(input: labelMpcorbReadableDesignationData.Text)}");
	}

	/// <summary>Handles the Click event for the Near-Earth Object Coordination Centre menu item, opening the corresponding ESA NEO data page in a web browser.</summary>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This event handler constructs a URL to the ESA Near-Earth Object Coordination Centre based on the current designation and opens it in the default web browser. Use this handler to provide quick access to detailed asteroid information from the application.</remarks>
	private void OpenDataPageNearEarthObjectCoordinationCentre_Click(object sender, EventArgs e)
	{
		// Log the action of opening the Near-Earth Object Coordination Centre page for the selected object
		logger.Info(message: $"Opening Near-Earth Object Coordination Centre page for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		AudioPlayback.PlaySendDataSound();
		OpenWebsite(fileName: $"https://neo.ssa.esa.int/search-for-asteroids?tab=summary&des={ProcessDesignationForUrl(input: labelMpcorbReadableDesignationData.Text)}");
	}

	/// <summary>Handles the Click event for the SsoCard menu item, opening the corresponding SsoCard data page in a web browser.</summary>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This method constructs a URL to the SsoCard data page based on the current designation and opens it in the default web browser. Use this handler to provide quick access to detailed asteroid information from the application.</remarks>
	private void OpenDataPageSsoCard_Click(object sender, EventArgs e)
	{
		// Log the action of opening the SsoCard page for the selected object
		logger.Info(message: $"Opening SsoCard page for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		AudioPlayback.PlaySendDataSound();
		OpenWebsite(fileName: $"https://ssp.imcce.fr/forms/ssocard/{ProcessDesignationForUrl(input: labelMpcorbReadableDesignationData.Text)}");
	}

	/// <summary>Handles the Click event for the NeoTools OVT menu item, opening the corresponding NeoTools OVT data page in a web browser.</summary>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This method constructs a URL to the NeoTools OVT data page based on the current designation and opens it in the default web browser. Use this handler to provide quick access to detailed asteroid information from the application.</remarks>
	private void OpenDataPageNeoToolsOvt_Click(object sender, EventArgs e)
	{
		// Log the action of opening the NeoTools OVT page for the selected object
		logger.Info(message: $"Opening NeoTools OVT page for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		AudioPlayback.PlaySendDataSound();
		OpenWebsite(fileName: $"https://neotools.neo.s2p.esa.int/ovt?object={ProcessDesignationForUrl(input: labelMpcorbReadableDesignationData.Text)}");
	}

	/// <summary>Handles the Click event for the MP3C at University of Leicester menu item, opening the corresponding MP3C at University of Leicester data page in a web browser.</summary>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This method constructs a URL to the MP3C at University of Leicester data page based on the current designation and opens it in the default web browser. Use this handler to provide quick access to detailed asteroid information from the application.</remarks>
	private void OpenDataPageMp3CAtLe_Click(object sender, EventArgs e)
	{
		// Log the action of opening the MP3C at University of Leicester page for the selected object
		logger.Info(message: $"Opening MP3C at University of Leicester page for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		AudioPlayback.PlaySendDataSound();
		OpenWebsite(fileName: $"https://mp3c.le.ac.uk/bodies/{ProcessDesignationForUrl2(input: labelMpcorbReadableDesignationData.Text)}");
	}

	/// <summary>Handles the Click event for the MP3C at Observatoire de la Côte d'Azur menu item, opening the corresponding MP3C at Observatoire de la Côte d'Azur data page in a web browser.</summary>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This method constructs a URL to the MP3C at Observatoire de la Côte d'Azur data page based on the current designation and opens it in the default web browser. Use this handler to provide quick access to detailed asteroid information from the application.</remarks>
	private void OpenDataPageMp3CAtOca_Click(object sender, EventArgs e)
	{
		// Log the action of opening the MP3C at Observatoire de la Côte d'Azur page for the selected object
		logger.Info(message: $"Opening MP3C at Observatoire de la Côte d'Azur page for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		AudioPlayback.PlaySendDataSound();
		OpenWebsite(fileName: $"https://mp3c.oca.eu/bodies/{ProcessDesignationForUrl2(input: labelMpcorbReadableDesignationData.Text)}");
	}

	/// <summary>Handles the Click event for the menu item that opens all relevant data pages for the selected object in the default web browser.</summary>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">An EventArgs object that contains the event data.</param>
	/// <remarks>This method constructs URLs for multiple astronomical data sources using the current object's identifiers and opens each page in the default web browser. The method is intended to provide quick access to external resources for further information about the selected object.</remarks>
	private void OpenAllDataPages_Click(object sender, EventArgs e)
	{
		// Log the action of opening all relevant data pages for the selected object
		logger.Info(message: $"Opening all relevant data pages for object {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Call the individual methods to open each data page, passing the same sender and event arguments to maintain context
		OpenDataPageMpcDatabase_Click(sender: sender, e: e);
		OpenDataPageJplSmallBodyDatabase_Click(sender: sender, e: e);
		OpenDataPageLowellMinorPlanetServices_Click(sender: sender, e: e);
		OpenDataPageAsteroidsDynamicSite_Click(sender: sender, e: e);
		OpenDataPageNearEarthObjectsDynamicSite_Click(sender: sender, e: e);
		OpenDataPageNearEarthObjectCoordinationCentre_Click(sender: sender, e: e);
		OpenDataPageSsoCard_Click(sender: sender, e: e);
		OpenDataPageNeoToolsOvt_Click(sender: sender, e: e);
		OpenDataPageMp3CAtOca_Click(sender: sender, e: e);
		OpenDataPageMp3CAtLe_Click(sender: sender, e: e);
	}

	#endregion

	#region Reference Data and Scientific Utilities

	/// <summary>Handles the click event for the ButtonTerminology. Opens the terminology form with the specified index.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to open the terminology form with the specified index.</remarks>
	private void Terminology_Click(object sender, EventArgs e)
	{
		// Log the action of opening the terminology form with index 0
		logger.Info(message: $"Opening terminology form with index 0");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		OpenTerminology(index: 0);
	}

	/// <summary>Handles the Click event of the Observatory Codes button to open the <see cref="ObservatoryCodesForm"/>.</summary>
	/// <param name="sender">The source of the event, typically the Observatory Codes button.</param>
	/// <param name="e">An <see cref="EventArgs"/> object that contains the event data.</param>
	/// <remarks>Opens the <see cref="ObservatoryCodesForm"/> as a modal dialog to display the list of observatory codes.</remarks>
	private void ObservatoryCodes_Click(object sender, EventArgs e)
	{
		// Log the action of opening the Observatory Codes form
		logger.Info(message: "Opening Observatory Codes form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Open the ObservatoryCodesForm as a modal dialog to display the list of observatory codes. The form is set to be topmost based on the current state of the main form to ensure it appears above other windows.
		using ObservatoryCodesForm formObservatoryCodes = new();
		formObservatoryCodes.TopMost = TopMost;
		_ = formObservatoryCodes.ShowDialog(owner: this);
	}

	/// <summary>Opens the cities list in a modal dialog.</summary>
	/// <param name="sender">The object that raised the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>The cities form inherits the main form's topmost state.</remarks>
	private void Cities_Click(object sender, EventArgs e)
	{
		// Log the action of opening the Cities form
		logger.Info(message: "Opening CitiesForm");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Open the CitiesForm as a modal dialog to display the list of cities. The form is set to be topmost based on the current state of the main form to ensure it appears above other windows.
		using CitiesForm formCities = new();
		formCities.TopMost = TopMost;
		_ = formCities.ShowDialog(owner: this);
	}

	/// <summary>Opens the astronomical coordinate transformation form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method logs the action and opens the <see cref="CoordinateTransformationForm"/> as a modal dialog.</remarks>
	private void CoordinateTransformation_Click(object? sender, EventArgs e)
	{
		// Log the action of opening the CoordinateTransformationForm
		logger.Info(message: "Opening CoordinateTransformationForm for astronomical coordinate conversion...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Open the CoordinateTransformationForm as a modal dialog
		using CoordinateTransformationForm form = new();
		_ = form.ShowDialog(owner: this);
	}

	/// <summary>Opens the angle measure form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method logs the action and opens the <see cref="AngleMeasureConversionForm"/> as a modal dialog.</remarks>
	private void AngleMeasureConversion_Click(object sender, EventArgs e)
	{
		// Log the action of opening the AngleMeasureConversionForm
		logger.Info(message: "Opening AngleMeasureConversionForm...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Open the AngleMeasureConversionForm as a modal dialog
		using AngleMeasureConversionForm form = new();
		_ = form.ShowDialog(owner: this);
	}

	/// <summary>Opens the angle measure form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method logs the action and opens the <see cref="DistanceConversionForm"/> as a modal dialog.</remarks>
	private void DistanceConversion_Click(object sender, EventArgs e)
	{
		// Log the action of opening the DistanceConversionForm
		logger.Info(message: "Opening DistanceConversionForm...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Open the DistanceConversionForm as a modal dialog
		using DistanceConversionForm form = new();
		_ = form.ShowDialog(owner: this);
	}

	/// <summary>Opens the Windows calculator.</summary>
	/// <param name="sender">The object that raised the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>Logs errors and displays an error message if the calculator cannot be started.</remarks>
	private void Calculator_Click(object sender, EventArgs e)
	{
		// Log the action of opening the calculator
		logger.Info(message: "Opening calculator...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		string errorMessage;
		try
		{
			_ = Process.Start(startInfo: new ProcessStartInfo
			{
				FileName = "calc.exe",
				UseShellExecute = true
			});
		}
		catch (System.ComponentModel.Win32Exception ex)
		{
			errorMessage = $"The calculator could not be started.\n\n{ex.Message}";
			logger.Error(exception: ex, message: errorMessage);
			ShowErrorMessage(message: errorMessage);
		}
		catch (InvalidOperationException ex)
		{
			errorMessage = $"An error occurred while starting the calculator.\n\n{ex.Message}";
			logger.Error(exception: ex, message: errorMessage);
			ShowErrorMessage(message: errorMessage);
		}
	}

	#endregion

	#region Derived Data ListView

	/// <summary>Handles the Click event for the listViewDerivedData control. Shows a message box with the text of the first cell of the selected row.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method displays the content of the first column (sub-item 0) for the currently selected item in the list view.</remarks>
	private void ListViewDerivedData_Click(object sender, EventArgs e)
	{
		// Log the action of clicking on the listViewDerivedData control
		logger.Info(message: "ListViewDerivedData clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Check if any item in the ListView is selected
		if (listViewDerivedData.SelectedItems.Count > 0)
		{
			// Get the first cell of the selected row; element
			string firstCellText = listViewDerivedData.SelectedItems[index: 0].SubItems[index: 0].Text;
			// Get the second cell of the selected row; unit
			string secondCellText = listViewDerivedData.SelectedItems[index: 0].SubItems[index: 1].Text;
			// Get the third cell of the selected row; value
			string thirdCellText = listViewDerivedData.SelectedItems[index: 0].SubItems[index: 2].Text;
			// Log the click action
			logger.Info(message: $"ListViewDerivedData clicked. Cells content: {firstCellText}/{secondCellText}/{thirdCellText}/");
			// Set the status bar with the information of the selected position
			labelInformation.Text = $"{firstCellText}: {thirdCellText} {secondCellText}";
		}
	}

	/// <summary>Copies the un-truncated raw MPCORB.DAT line of the selected row to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	private void CopyListViewRawLine_Click(object sender, EventArgs e)
	{
		// Log the action of copying the raw MPCORB.DAT line for the selected row
		logger.Info(message: "Context menu: Copying raw MPCORB.DAT line for selected row...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (listViewReadableDesignations.SelectedIndices.Count > 0)
		{
			int selectedIndex = listViewReadableDesignations.SelectedIndices[index: 0];
			if (selectedIndex >= 0 && selectedIndex < planetoidsDatabase.Count)
			{
				string rawMpcorbLine = planetoidsDatabase[index: selectedIndex];
				logger.Info(message: $"Context menu: Copying raw MPCORB.DAT line for index {selectedIndex + 1}.");
				CopyToClipboard(text: rawMpcorbLine);
			}
		}
	}

	/// <summary>Copies only the readable designation of the selected row to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	private void CopyListViewDesignation_Click(object sender, EventArgs e)
	{
		// Log the action of copying the readable designation for the selected row
		logger.Info(message: "Context menu: Copying readable designation for selected row...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (listViewReadableDesignations.SelectedIndices.Count > 0)
		{
			int selectedIndex = listViewReadableDesignations.SelectedIndices[index: 0];
			if (selectedIndex >= 0 && selectedIndex < planetoidsDatabase.Count)
			{
				string entryStr = planetoidsDatabase[index: selectedIndex];
				string readableDesignation = entryStr.Length >= mpcorbDatReadableDesignationDelimiterEnd ? entryStr[mpcorbDatReadableDesignationDelimiterBegin..mpcorbDatReadableDesignationDelimiterEnd].Trim() : string.Empty;
				logger.Info(message: $"Context menu: Copying designation '{readableDesignation}' for index {selectedIndex + 1}.");
				CopyToClipboard(text: readableDesignation);
			}
		}
	}

	/// <summary>Copies a formatted overview (Index, MPC-ID, Designation) of the selected row to the clipboard.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	private void CopyListViewDesignationFormattedOverview_Click(object sender, EventArgs e)
	{
		// Log the action of copying a formatted overview for the selected row
		logger.Info(message: "Context menu: Copying formatted overview for selected row...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (listViewReadableDesignations.SelectedIndices.Count > 0)
		{
			int selectedIndex = listViewReadableDesignations.SelectedIndices[index: 0];
			if (selectedIndex >= 0 && selectedIndex < planetoidsDatabase.Count)
			{
				string entryStr = planetoidsDatabase[index: selectedIndex];
				string mpcIndex = entryStr.Length >= mpcorbDatIndexDelimiterEnd ? entryStr[..mpcorbDatIndexDelimiterEnd].Trim() : (selectedIndex + 1).ToString(provider: CultureInfo.InvariantCulture);
				string readableDesignation = entryStr.Length >= mpcorbDatReadableDesignationDelimiterEnd ? entryStr[mpcorbDatReadableDesignationDelimiterBegin..mpcorbDatReadableDesignationDelimiterEnd].Trim() : string.Empty;
				string formattedText = $"{selectedIndex + 1}\t{mpcIndex}\t{readableDesignation}";

				logger.Info(message: $"Context menu: Copying formatted row overview for index {selectedIndex + 1}.");
				CopyToClipboard(text: formattedText);
			}
		}
	}

	/// <summary>Copies the derived data value for the selected list view row to the clipboard.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>If no row is selected, the operation has no effect.</remarks>
	private void CopyListViewDerivedDataValue_Click(object sender, EventArgs e)
	{
		// Log the action of copying the derived data value for the selected row
		logger.Info(message: "Context menu: Copying derived data value for selected row...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (listViewDerivedData.SelectedIndices.Count > 0)
		{
			// Get the third cell of the selected row; value
			string text = listViewDerivedData.SelectedItems[index: 0].SubItems[index: 2].Text;
			logger.Info(message: $"Context menu: Copying formatted row overview for index {text}.");
			CopyToClipboard(text: text);
		}
	}

	/// <summary>Copies the formatted overview of the first selected derived-data row to the clipboard.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>Copies the element, unit, and value columns separated by tab characters when a row is selected.</remarks>
	private void CopyListViewDerivedDataFormattedOverview_Click(object sender, EventArgs e)
	{
		// Log the action of copying the formatted overview for the selected row
		logger.Info(message: "Context menu: Copying formatted overview for selected row...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (listViewDerivedData.SelectedIndices.Count > 0)
		{
			// Get the first cell of the selected row; element
			string firstCellText = listViewDerivedData.SelectedItems[index: 0].SubItems[index: 0].Text;
			// Get the second cell of the selected row; unit
			string secondCellText = listViewDerivedData.SelectedItems[index: 0].SubItems[index: 1].Text;
			// Get the third cell of the selected row; value
			string thirdCellText = listViewDerivedData.SelectedItems[index: 0].SubItems[index: 2].Text;
			string formattedText = $"{firstCellText}\t{secondCellText}\t{thirdCellText}";
			logger.Info(message: $"Context menu: Copying formatted row overview for index {formattedText}.");
			CopyToClipboard(text: formattedText);
		}
	}

	/// <summary>Builds the derived data context menu from the list view and displays a confirmation message.</summary>
	/// <param name="sender">The object that raised the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method constructs a derived data context menu based on the current state of the list view and provides feedback to the user upon completion.</remarks>
	private void MenuItemBuildDerivedDataContextMenuFromListView_Click(object sender, EventArgs e)
	{
		// Log the action of building the derived data context menu
		logger.Info(message: "Building derived data context menu...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Build the derived data context menu from the list view
		BuildDerivedDataContextMenuFromListView();
		// Log the completion of building the derived data context menu and notify the user
		logger.Info(message: "Built derived data context menu.");
		// Show an informational message to the user indicating that the derived data context menu has been built
		ShowInfoMessage(message: "Built derived data context menu.");
	}

	#endregion

	#region Window Management

	/// <summary>Handles the click event for the MenuItemStayOnTop. Checks if the form should stay on top of other windows.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to check if the form should stay on top of other windows.</remarks>
	private void StayOnTop_Click(object sender, EventArgs e)
	{
		// Log the action of checking if the form should stay on top of other windows
		logger.Info(message: "Checking if the form should stay on top of other windows");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CheckStayOnTop();
	}

	/// <summary>Maximizes the window.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemWindowStateMaximize_Click(object sender, EventArgs e)
	{
		// Log the action of Clicking on MenuItemWindowStateMaximize
		logger.Info(message: "Maximize the application window.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		WindowState = FormWindowState.Maximized;
	}

	/// <summary>Minimizes the window.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemWindowStateMinimize_Click(object sender, EventArgs e)
	{
		// Log the action of Clicking on MenuItemWindowStateMinimize
		logger.Info(message: "Minimize the application window.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		WindowState = FormWindowState.Minimized;
	}

	/// <summary>Sets the window state to normal.</summary>
	/// <param name="sender">The object that raised the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemWindowStateNormal_Click(object sender, EventArgs e)
	{
		// Log the action of Clicking on MenuItemWindowStateNormal
		logger.Info(message: "Normalize the application window.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		WindowState = FormWindowState.Normal;
	}

	/// <summary>Centers the window on the screen.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemWindowStateCenterToScreen_Click(object sender, EventArgs e)
	{
		// Log the action of Clicking on MenuItemWindowStateCenterToScreen
		logger.Info(message: "Center the application window to the screen.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		CenterToScreen();
	}

	/// <summary>Handles the menu item click and snaps the window to the left.</summary>
	/// <param name="sender">The object that raised the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemWindowStateSnapLeft_Click(object sender, EventArgs e)
	{
		// Log the action of Clicking on MenuItemWindowStateSnapLeft
		logger.Info(message: "Snap the application window on the left side.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		SnapLeft();
	}

	/// <summary>Snaps the window to the right.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemWindowStateSnapRight_Click(object sender, EventArgs e)
	{
		// Log the action of Clicking on MenuItemWindowStateSnapRight
		logger.Info(message: "Snap the application window on the right side.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		SnapRight();
	}

	/// <summary>Snaps the window to the top.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemWindowStateSnapTop_Click(object sender, EventArgs e)
	{
		// Log the action of Clicking on MenuItemWindowStateSnapTop
		logger.Info(message: "Snap the application window on the upper half.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		SnapTop();
	}

	/// <summary>Snaps the window to the bottom of the screen.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemWindowStateSnapBottom_Click(object sender, EventArgs e)
	{
		// Log the action of Clicking on MenuItemWindowStateSnapBottom
		logger.Info(message: "Snap the application window on the lower half.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		SnapBottom();
	}

	/// <summary>Snaps the window to the top-left corner.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemWindowStateSnapTopLeft_Click(object sender, EventArgs e)
	{
		// Log the action of Clicking on MenuItemWindowStateSnapTopLeft
		logger.Info(message: "Snap the application window to the upper left corner.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		SnapTopLeft();
	}

	/// <summary>Snaps the window to the top-right of the screen.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemWindowStateSnapTopRight_Click(object sender, EventArgs e)
	{
		// Log the action of Clicking on MenuItemWindowStateSnapTopRight
		logger.Info(message: "Snap the application window to the upper right corner.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		SnapTopRight();
	}

	/// <summary>Snaps the window to the bottom-left corner.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemWindowStateSnapBottomLeft_Click(object sender, EventArgs e)
	{
		// Log the action of Clicking on MenuItemWindowStateSnapBottomLeft
		logger.Info(message: "Snap the application window to the lower left corner.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		SnapBottomLeft();
	}

	/// <summary>Snaps the window to the bottom-right corner.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemWindowStateSnapBottomRight_Click(object sender, EventArgs e)
	{
		// Log the action of Clicking on MenuItemWindowStateSnapBottomCenter
		logger.Info(message: "Snap the application window to the lower right corner.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		SnapBottomRight();
	}

	#endregion

	#region Settings and User Preferences

	/// <summary>Handles the click event for the MenuItemSettings. Shows the settings form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the settings form.</remarks>
	private void Settings_Click(object sender, EventArgs e)
	{
		// Log the action of showing the settings form
		logger.Info(message: "Showing settings form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowSettings();
	}

	/// <summary>Handles the click event for the MenuItemExportSettings. Shows the settings export form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the settings export form.</remarks>
	private void ExportSettings_Click(object sender, EventArgs e)
	{
		// Log the action of showing the settings export form
		logger.Info(message: "Showing settings export form.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowSettingsExport();
	}

	/// <summary>Handles the click event for the MenuItemImportSettings. Shows the settings import form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show the settings import form.</remarks>
	private void ImportSettings_Click(object sender, EventArgs e)
	{
		// Log the action of showing the settings import form
		logger.Info(message: "Showing settings import form.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		ShowSettingsImport();
	}

	/// <summary>Handles the click event for the "Load Database on Startup" menu item for MPCORB.JSON.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
	/// <remarks>This method toggles the visibility of the MPCORB.JSON tab and updates the user settings accordingly.</remarks>
	private void MenuItemLoadDatabaseOnStartupMpcorbJson_Click(object sender, EventArgs e)
	{
		// Log the click event and the current checked state of the MPCORB.JSON menu item
		logger.Info(message: $"Load Database on Startup for MPCORB.JSON menu item clicked. Checked state: {menuItemLoadDatabaseOnStartupMpcorbJson.Checked}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Toggle the visibility of the MPCORB.JSON tab based on the menu item checked state
		kryptonPageMpcorbJson.Visible = menuItemLoadDatabaseOnStartupMpcorbJson.Checked;
		// Update the user setting to reflect the new state
		Settings.Default.userLoadAdditionalDatabaseOnStartupMpcorbJson = menuItemLoadDatabaseOnStartupMpcorbJson.Checked;
		Settings.Default.Save();
	}

	/// <summary>Handles the click event for the "Load Database on Startup" menu item for ASTORB.DAT.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
	/// <remarks>This method toggles the visibility of the ASTORB.DAT tab and updates the user settings accordingly.</remarks>
	private void MenuItemLoadDatabaseOnStartupAstorbDat_Click(object sender, EventArgs e)
	{
		// Log the click event and the current checked state of the ASTORB.DAT menu item
		logger.Info(message: $"Load Database on Startup for ASTORB.DAT menu item clicked. Checked state: {menuItemLoadDatabaseOnStartupAstorbDat.Checked}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Toggle the visibility of the ASTORB.DAT tab based on the menu item checked state
		kryptonPageAstorbDat.Visible = menuItemLoadDatabaseOnStartupAstorbDat.Checked;
		// Update the user setting to reflect the new state
		Settings.Default.userLoadAdditionalDatabaseOnStartupAstorbDat = menuItemLoadDatabaseOnStartupAstorbDat.Checked;
		Settings.Default.Save();
	}

	/// <summary>Handles the click event for the "Load Database on Startup" menu item for ALLNUM.CAT.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
	/// <remarks>This method toggles the visibility of the ALLNUM.CAT tab and updates the user settings accordingly.</remarks>
	private void MenuItemLoadDatabaseOnStartupAllnumCat_Click(object sender, EventArgs e)
	{
		// Log the click event and the current checked state of the ALLNUM.CAT menu item
		logger.Info(message: $"Load Database on Startup for ALLNUM.CAT menu item clicked. Checked state: {menuItemLoadDatabaseOnStartupAllnumCat.Checked}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Toggle the visibility of the ALLNUM.CAT tab based on the menu item checked state
		kryptonPageAllnumCat.Visible = menuItemLoadDatabaseOnStartupAllnumCat.Checked;
		// Update the user setting to reflect the new state
		Settings.Default.userLoadAdditionalDatabaseOnStartupAllnumCat = menuItemLoadDatabaseOnStartupAllnumCat.Checked;
		Settings.Default.Save();
	}

	/// <summary>Handles the click event for the "Load Database on Startup" menu item for SINGOPP.CAT.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
	/// <remarks>This method toggles the visibility of the SINGOPP.CAT tab and updates the user settings accordingly.</remarks>
	private void MenuItemLoadDatabaseOnStartupSingoppCat_Click(object sender, EventArgs e)
	{
		// Log the click event and the current checked state of the SINGOPP.CAT menu item
		logger.Info(message: $"Load Database on Startup for SINGOPP.CAT menu item clicked. Checked state: {menuItemLoadDatabaseOnStartupSingoppCat.Checked}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Toggle the visibility of the SINGOPP.CAT tab based on the menu item checked state
		kryptonPageSingoppCat.Visible = menuItemLoadDatabaseOnStartupSingoppCat.Checked;
		// Update the user setting to reflect the new state
		Settings.Default.userLoadAdditionalDatabaseOnStartupSingoppCat = menuItemLoadDatabaseOnStartupSingoppCat.Checked;
		Settings.Default.Save();
	}

	/// <summary>Handles the click event for the "Load Database on Startup" menu item for UFITOBS.CAT.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
	/// <remarks>This method toggles the visibility of the UFITOBS.CAT tab and updates the user settings accordingly.</remarks>
	private void MenuItemLoadDatabaseOnStartupUfitobsCat_Click(object sender, EventArgs e)
	{
		// Log the click event and the current checked state of the UFITOBS.CAT menu item
		logger.Info(message: $"Load Database on Startup for UFITOBS.CAT menu item clicked. Checked state: {menuItemLoadDatabaseOnStartupUfitobsCat.Checked}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Toggle the visibility of the UFITOBS.CAT tab based on the menu item checked state
		kryptonPageUfitobsCat.Visible = menuItemLoadDatabaseOnStartupUfitobsCat.Checked;
		// Update the user setting to reflect the new state
		Settings.Default.userLoadAdditionalDatabaseOnStartupUfitobsCat = menuItemLoadDatabaseOnStartupUfitobsCat.Checked;
		Settings.Default.Save();
	}

	/// <summary>Handles the click event for the "Checking Database Updates on Startup" menu item.</summary>
	/// <param name="sender">The source of the event, typically the menu item that was clicked.</param>
	/// <param name="e">The event data associated with the click event.</param>
	/// <remarks>This method updates the user setting for checking database updates on startup and saves the settings.</remarks>
	private void MenuItemCheckingDatabaseUpdatesOnStartup_Click(object sender, EventArgs e)
	{
		// Log the action of toggling the setting and the new checked state
		logger.Info(message: $"Toggling the 'Checking Database Updates on Startup' setting. Check state: {menuItemCheckingDatabaseUpdatesOnStartup.Checked}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Update the user setting based on the checked state of the menu item
		Settings.Default.userCheckingDatabaseUpdatesOnStartup = menuItemCheckingDatabaseUpdatesOnStartup.Checked;
		Settings.Default.Save();
	}

	/// <summary>Handles the click event for the Fatcow icon set menu item.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to set the icon set to Fatcow.</remarks>
	private void IconSetFatcow_Click(object sender, EventArgs e)
	{
		// TODO: Implement icon set change to Fatcow
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		_ = KryptonMessageBox.Show(owner: this, text: "Fatcow icon set not implemented yet", caption: I18nStrings.InformationCaption, buttons: KryptonMessageBoxButtons.OK, icon: KryptonMessageBoxIcon.Information);
	}

	/// <summary>Handles the click event for the Silk icon set menu item.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to set the icon set to Silk.</remarks>
	private void IconSetSilk_Click(object sender, EventArgs e)
	{
		// TODO: Implement icon set change to Silk
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		_ = KryptonMessageBox.Show(owner: this, text: "Silk icon set not implemented yet", caption: I18nStrings.InformationCaption, buttons: KryptonMessageBoxButtons.OK, icon: KryptonMessageBoxIcon.Information);
	}

	/// <summary>Handles the click event for the Fugue icon set menu item.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to set the icon set to Fugue.</remarks>
	private void IconSetFugue_Click(object sender, EventArgs e)
	{
		// TODO: Implement icon set change to Fugue
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		_ = KryptonMessageBox.Show(owner: this, text: "Fugue icon set not implemented yet", caption: I18nStrings.InformationCaption, buttons: KryptonMessageBoxButtons.OK, icon: KryptonMessageBoxIcon.Information);
	}

	/// <summary>Handles the click event for enabling copying by double-clicking option.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method toggles the option to enable copying data by double-clicking on controls.</remarks>
	private void EnableCopyingByDoubleClicking_Click(object sender, EventArgs e)
	{
		// TODO: Implement enable/disable copying by double-clicking
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		_ = KryptonMessageBox.Show(owner: this, text: "Enable copying by double-clicking not implemented yet", caption: I18nStrings.InformationCaption, buttons: KryptonMessageBoxButtons.OK, icon: KryptonMessageBoxIcon.Information);
	}

	/// <summary>Handles the click event for enabling linking to terminology option.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method toggles the option to enable linking to terminology.</remarks>
	private void EnableLinkingToTerminology_Click(object sender, EventArgs e)
	{
		// TODO: Implement enable/disable linking to terminology
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		_ = KryptonMessageBox.Show(owner: this, text: "Enable linking to terminology not implemented yet", caption: I18nStrings.InformationCaption, buttons: KryptonMessageBoxButtons.OK, icon: KryptonMessageBoxIcon.Information);
	}

	/// <summary>Handles the click event for the MenuItemExperimentalFeatures. Toggles the experimental features on or off based on the current state.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method checks the checked state of the experimental features menu item and calls the appropriate method to enable or disable experimental features.</remarks>
	private void MenuItemExperimentalFeatures_Click(object sender, EventArgs e)
	{
		// Log the click event and the current checked state of the experimental features menu item
		logger.Info(message: $"Experimental Features menu item clicked. Checked state: {menuItemExperimentalFeatures.Checked}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Toggle experimental features based on the current checked state of the menu item
		if (menuItemExperimentalFeatures.Checked)
		{
			// If the experimental features menu item is checked, enable experimental features
			EnableExperimentalFeatures();
		}
		else
		{
			// If the experimental features menu item is not checked, disable experimental features
			DisableExperimentalFeatures();
		}
	}

	/// <summary>Handles the click event for the UI Sound menu item and toggles UI sound on or off based on the current state.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method checks the checked state of the UI Sound menu item and calls the appropriate method to enable or disable UI sound.</remarks>
	private void MenuItemOptionEnableUiSound_Click(object sender, EventArgs e)
	{
		// Log the click event and the current checked state of the UI sound menu item
		logger.Info(message: $"UI Sound menu item clicked. Checked state: {menuItemOptionEnableUiSound.Checked}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Toggle UI sound based on the current checked state of the menu item
		if (menuItemOptionEnableUiSound.Checked)
		{
			// If the UI sound menu item is checked, enable UI sound
			EnableUiSound();
		}
		else
		{
			// If the UI sound menu item is not checked, disable UI sound
			DisableUiSound();
		}
	}

	#endregion

	#region Diagnostics and Developer Tools

	/// <summary>Handles the click event for the MenuItemLogging menu item. Toggles logging on or off based on the checked state of the menu item and updates user settings accordingly.</summary>
	/// <param name="sender">The source of the event, typically the MenuItemLogging menu item.</param>
	/// <param name="e">The event data associated with the click event.</param>
	/// <remarks>This method enables or disables logging based on the checked state of the MenuItemLogging menu item. It also updates the user settings to reflect the current logging preference and enables or disables the logging level menu items accordingly.</remarks>
	private void MenuItemLogging_Click(object sender, EventArgs e)
	{
		// Log the click event and the current checked state of the logging menu item
		logger.Info(message: $"Logging menu item clicked. Checked state: {menuItemLogging.Checked}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Enable or disable logging based on the checked state of the menu item
		if (menuItemLogging.Checked)
		{
			// Enable logging
			LogManager.ResumeLogging();
			logger.Info(message: "Logging enabled");
		}
		else
		{
			// Disable logging
			logger.Info(message: "Logging disabled");
			logger.Log(level: LogLevel.Off, message: "Logging has been disabled.");
			_ = LogManager.SuspendLogging();
		}
		// Save the logging preference to user settings
		Settings.Default.userEnableLogging = menuItemLogging.Checked;
		Settings.Default.Save();
	}

	/// <summary>Handles the Click event for the Log Viewer menu item and opens the <see cref="LogViewerForm"/>.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>Opens the <see cref="LogViewerForm"/> as a modal dialog to display all stored NLog log events.</remarks>
	private void LogViewer_Click(object sender, EventArgs e)
	{
		// Log the action of opening the Log Viewer form
		logger.Info(message: "Opening Log Viewer form");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Open the LogViewerForm as a modal dialog to display all stored NLog log events. The form is set to be topmost based on the current state of the main form to ensure it appears above other windows.
		using LogViewerForm formLogViewer = new();
		formLogViewer.TopMost = TopMost;
		_ = formLogViewer.ShowDialog(owner: this);
	}

	/// <summary>Applies the double-buffering optimization used to reduce flicker in the table layout and logs the operation. </summary>
	/// <remarks>The operation updates the table layout panel for reduced flicker and notifies the user that the optimization was applied.</remarks>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data associated with the click.</param>
	private void MenuItemExecuteDoubleBuffering_Click(object sender, EventArgs e)
	{
		// Log the action of executing double-buffering optimization
		logger.Info(message: "Execute double-buffering...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Apply the double-buffering optimization to the table layout panel to reduce flicker
		OptimizeTableLayoutPanelForFlickerReduction();
		// Log the completion of the double-buffering optimization and notify the user
		logger.Info(message: "Executed double-buffering.");
		// Show an informational message to the user indicating that the double-buffering optimization has been executed
		ShowInfoMessage(message: "Executed double-buffering.");
	}

	/// <summary>Registers Enter event handlers for the form and all descendant controls.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method registers Enter event handlers for the form and all descendant controls, allowing for consistent behavior when controls gain focus.</remarks>
	private void MenuItemRegisterEnterEventHandler_Click(object sender, EventArgs e)
	{
		// Log the action of registering the Enter event handler
		logger.Info(message: "Registered Enter event handler...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Register the enter handler for the specified control and all its descendants
		RegisterEnterRecursive(control: this);
		// Log the successful registration of the Enter event handler
		logger.Info(message: "Registered Enter event handler.");
		// Display an informational message to the user indicating that the Enter event handler has been registered
		ShowInfoMessage(message: "Registered Enter event handler.");
	}

	/// <summary>Registers Mouse-Enter event handlers for the form and all descendant controls.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method registers Mouse-Enter event handlers for the form and all descendant controls, allowing for consistent behavior when the mouse pointer enters controls.</remarks>
	private void MenuItemRegisterMouseEnterEventHandler_Click(object sender, EventArgs e)
	{
		// Log the action of registering the Mouse-Enter event handler
		logger.Info(message: "Registered Mouse-Enter event handler...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Register the mouse-enter handler for the specified control and all its descendants
		RegisterMouseEnterRecursive(control: this);
		// Log the successful registration of the Mouse-Enter event handler
		logger.Info(message: "Registered Mouse-Enter event handler.");
		// Display an informational message to the user indicating that the Mouse-Enter event handler has been registered
		ShowInfoMessage(message: "Registered Mouse-Enter event handler.");
	}

	/// <summary>Registers Leave event handlers for the form and all descendant controls.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method registers Leave event handlers for the form and all descendant controls, allowing for consistent behavior when controls lose focus.</remarks>
	private void MenuItemRegisterLeaveEventHandler_Click(object sender, EventArgs e)
	{
		// Log the action of registering the Leave event handler
		logger.Info(message: "Registered Leave event handler...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Register the leave handler for the specified control and all its descendants
		RegisterLeaveRecursive(control: this);
		// Log the successful registration of the Leave event handler
		logger.Info(message: "Registered Leave event handler.");
		// Display an informational message to the user indicating that the Leave event handler has been registered
		ShowInfoMessage(message: "Registered Leave event handler.");
	}

	/// <summary>Registers Mouse-Leave event handlers for the form and all descendant controls.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method registers Mouse-Leave event handlers for the form and all descendant controls, allowing for consistent behavior when the mouse pointer leaves controls.</remarks>
	private void MenuItemRegisterMouseLeaveEventHandler_Click(object sender, EventArgs e)
	{
		// Log the action of registering the Mouse-Leave event handler
		logger.Info(message: "Registered Mouse-Leave event handler...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Register the mouse-leave handler for the specified control and all its descendants
		RegisterMouseLeaveRecursive(control: this);
		// Log the successful registration of the Mouse-Leave event handler
		logger.Info(message: "Registered Mouse-Leave event handler.");
		// Display an informational message to the user indicating that the Mouse-Leave event handler has been registered
		ShowInfoMessage(message: "Registered Mouse-Leave event handler.");
	}

	/// <summary>Registers Mouse-Move event handlers for the form and all descendant controls.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method registers Mouse-Move event handlers for the form and all descendant controls, allowing for consistent behavior when the mouse pointer moves over controls.</remarks>
	private void MenuItemRegisterMouseMoveEventHandler_Click(object sender, EventArgs e)
	{
		// Log the action of registering the Mouse-Move event handler
		logger.Info(message: "Registered Mouse-Move event handler...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Register the mouse-move handler for the specified control and all its descendants
		RegisterMouseMoveRecursive(control: this);
		// Log the successful registration of the Mouse-Move event handler
		logger.Info(message: "Registered Mouse-Move event handler.");
		// Display an informational message to the user indicating that the Mouse-Move event handler has been registered
		ShowInfoMessage(message: "Registered Mouse-Move event handler.");
	}

	/// <summary>Registers tool strips for the form and all descendant controls.</summary>
	/// <param name="sender">The object that raised the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method registers tool strips for the form and all descendant controls, allowing for consistent behavior of tool strips throughout the application.</remarks>
	private void MenuItemRegisterToolStripsRecursive_Click(object sender, EventArgs e)
	{
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Register the tool strips for the specified control and all its descendants
		RegisterToolStripsRecursive(control: this);
		// Log the successful registration of the tool strips
		logger.Info(message: "Registered ToolStrips recursively.");
		// Display an informational message to the user indicating that the ToolStrips have been registered
		ShowInfoMessage(message: "Registered ToolStrips recursively.");
	}

	/// <summary>Opens the theme test form as a modal dialog, matching the current form's topmost setting.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method opens the ThemeTestForm as a modal dialog, ensuring that it inherits the topmost setting of the current form for consistent window layering.</remarks>
	private void TestThemes_Click(object sender, EventArgs e)
	{
		// Log the action of opening the ThemeTestForm
		logger.Info(message: "Opening ThemeTestForm...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Create a new instance of the ThemeTestForm
		using ThemeTestForm formThemeTest = new();
		// Set the TopMost property to match the current form's TopMost value to maintain consistent window layering
		formThemeTest.TopMost = TopMost;
		// Show the ThemeTestForm as a modal dialog
		_ = formThemeTest.ShowDialog(owner: this);
	}

	/// <summary>Opens the sound test form as a modal dialog, matching the current form's topmost setting.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>This method opens the SoundTestForm as a modal dialog, ensuring that it inherits the topmost setting of the current form for consistent window layering.</remarks>
	private void TestSounds_Click(object sender, EventArgs e)
	{
		// Log the action of opening the SoundTestForm
		logger.Info(message: "Opening SoundTestForm...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Create a new instance of the SoundTestForm
		using SoundTestForm formSoundTest = new();
		// Set the TopMost property to match the current form's TopMost value to maintain consistent window layering
		formSoundTest.TopMost = TopMost;
		// Show the SoundTestForm as a modal dialog
		_ = formSoundTest.ShowDialog(owner: this);
	}

	#endregion

	#region Status Bar and Information Labels

	/// <summary>Handles the click event for the LabelDiskSizeUsage. Shows an information message box.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>This method is used to show an information message box.</remarks>
	private void LabelDiskSizeUsage_Click(object sender, EventArgs e)
	{
		// Log the click action for the LabelDiskSizeUsage
		logger.Info(message: "LabelDiskSizeUsage clicked");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Show an information message box with the specified message
		ShowInfoMessage(message: "This label indicates the hard drive space occupied by the program.\n\nThe first value refers to the program directory, and the second value refers to the user directory.");
	}

	/// <summary>Shows or hides the information label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemShowInformationLabel_Click(object sender, EventArgs e)
	{
		// Log the action of clicking of MenuItemShowInformationLabel
		logger.Info(message: $"MenuItemShowInformationLabel clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		labelInformation.Visible = menuItemShowInformationLabel.Checked;
		// Log the new state of the visibility of the information label
		logger.Info(message: $"Set the visibility of the information label to {labelInformation.Visible}.");
	}

	/// <summary>Shows or hides the MPCORB.DAT update label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemShowMpcorbDatUpdateLabel_Click(object sender, EventArgs e)
	{
		// Log the action of clicking of MenuItemShowMpcorbDatUpdateLabel
		logger.Info(message: $"MenuItemShowMpcorbDatUpdateLabel clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		labelMpcorbDatUpdate.Visible = menuItemShowMpcorbDatUpdateLabel.Checked;
		// Log the new state of the visibility of the information label
		logger.Info(message: $"Set the visibility of the information label to {labelInformation.Visible}.");
	}

	/// <summary>Shows or hides the ASTORB.DAT update label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemShowAstorbDatUpdateLabel_Click(object sender, EventArgs e)
	{
		// Log the action of clicking of MenuItemShowAstorbDatUpdateLabel
		logger.Info(message: $"MenuItemShowAstorbDatUpdateLabel clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		labelAstorbDatUpdate.Visible = menuItemShowAstorbDatUpdateLabel.Checked;
		// Log the new state of the visibility of the information label
		logger.Info(message: $"Set the visibility of the information label to {labelInformation.Visible}.");
	}

	/// <summary>Shows or hides the mouse coordinates label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemShowMouseCoordinatesLabel_Click(object sender, EventArgs e)
	{
		// Log the action of clicking of MenuItemShowMouseCoordinatesLabel
		logger.Info(message: $"MenuItemShowMouseCoordinatesLabel clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		labelMouseCoordinates.Visible = menuItemShowMouseCoordinatesLabel.Checked;
		// Log the new state of the visibility of the information label
		logger.Info(message: $"Set the visibility of the information label to {labelInformation.Visible}.");
	}

	/// <summary>Shows or hides the window size label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemShowWindowSizeLabel_Click(object sender, EventArgs e)
	{
		// Log the action of clicking of MenuItemShowWindowSizeLabel
		logger.Info(message: $"MenuItemShowWindowSizeLabel clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		labelWindowSize.Visible = menuItemShowWindowSizeLabel.Checked;
		// Log the new state of the visibility of the information label
		logger.Info(message: $"Set the visibility of the information label to {labelInformation.Visible}.");
	}

	/// <summary>Shows or hides the time usage label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemShowTimeUsageLabel_Click(object sender, EventArgs e)
	{
		// Log the action of clicking of MenuItemShowTimeUsageLabel
		logger.Info(message: $"MenuItemShowTimeUsageLabel clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		labelTimeUsage.Visible = menuItemShowTimeUsageLabel.Checked;
		// Log the new state of the visibility of the information label
		logger.Info(message: $"Set the visibility of the information label to {labelInformation.Visible}.");
	}

	/// <summary>Shows or hides the CPU usage label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemShowProcessorUsageLabel_Click(object sender, EventArgs e)
	{
		// Log the action of clicking of MenuItemShowCpuUsageLabel
		logger.Info(message: $"MenuItemShowCpuUsageLabel clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		labelProcessorUsage.Visible = menuItemShowProcessorUsageLabel.Checked;
		// Log the new state of the visibility of the information label
		logger.Info(message: $"Set the visibility of the information label to {labelInformation.Visible}.");
	}

	/// <summary>Shows or hides the RAM usage label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemShowMemoryUsageLabel_Click(object sender, EventArgs e)
	{
		// Log the action of clicking of MenuItemShowRamUsageLabel
		logger.Info(message: $"MenuItemShowRamUsageLabel clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		labelMemoryUsage.Visible = menuItemShowMemoryUsageLabel.Checked;
		// Log the new state of the visibility of the information label
		logger.Info(message: $"Set the visibility of the information label to {labelInformation.Visible}.");
	}

	/// <summary>Shows or hides the disk size label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void MenuItemShowDiskSizeLabel_Click(object sender, EventArgs e)
	{
		// Log the action of clicking of MenuItemShowDiskSizeLabel_
		logger.Info(message: $"MenuItemShowDiskSizeLabel_ clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		labelDiskSizeUsage.Visible = menuItemShowDiskSizeLabel.Checked;
		// Log the new state of the visibility of the information label
		logger.Info(message: $"Set the visibility of the information label to {labelInformation.Visible}.");
	}

	#endregion

	#region Bookmarks

	/// <summary>Checks and corrects saved bookmarks in all supported planetoid databases.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">Event data.</param>
	/// <remarks>This method audits all saved bookmarks against the current state of the loaded databases. It attempts to relocate bookmarks that have moved, removes bookmarks that no longer exist, and reports any bookmarks that could not be verified due to missing databases. A summary report is displayed to the user after the audit.</remarks>
	private void BookmarkAudit_Click(object? sender, EventArgs e)
	{
		// Log the start of the bookmark audit process
		logger.Info(message: "Starting bookmark audit...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (bookmarksMpcorbJson.Count > 0 && mpcorbJsonDatabase.Count == 0)
		{
			// If there are bookmarks for MPCORB.JSON but the database is not loaded, log the situation and load the database
			logger.Info(message: "MPCORB.JSON bookmarks found but database not loaded. Loading MPCORB.JSON database...");
			// Load the MPCORB.JSON database into memory
			LoadMpcorbJsonDatabase();
		}
		if (bookmarksAstorbDat.Count > 0 && astorbDatabase.Count == 0)
		{
			// If there are bookmarks for ASTORB.DAT but the database is not loaded, log the situation and load the database
			logger.Info(message: "ASTORB.DAT bookmarks found but database not loaded. Loading ASTORB.DAT database...");
			// Load the ASTORB.DAT database into memory
			LoadAstorbDatabase();
		}
		if (bookmarksAllnumCat.Count > 0 && allnumCatDatabase.Count == 0)
		{
			// If there are bookmarks for ALLNUM.CAT but the database is not loaded, log the situation and load the database
			logger.Info(message: "ALLNUM.CAT bookmarks found but database not loaded. Loading ALLNUM.CAT database...");
			// Load the ALLNUM.CAT database into memory
			LoadAllnumCatDatabase();
		}
		if (bookmarksSingoppCat.Count > 0 && singoppCatDatabase.Count == 0)
		{
			// If there are bookmarks for SINGOPP.CAT but the database is not loaded, log the situation and load the database
			logger.Info(message: "SINGOPP.CAT bookmarks found but database not loaded. Loading SINGOPP.CAT database...");
			// Load the SINGOPP.CAT database into memory
			LoadSingoppCatDatabase();
		}
		if (bookmarksUfitobsCat.Count > 0 && ufitobsCatDatabase.Count == 0)
		{
			// If there are bookmarks for UFITOBS.CAT but the database is not loaded, log the situation and load the database
			logger.Info(message: "UFITOBS.CAT bookmarks found but database not loaded. Loading UFITOBS.CAT database...");
			// Load the UFITOBS.CAT database into memory
			LoadUfitobsCatDatabase();
		}
		// Calculate the total number of bookmarks across all databases
		int totalBookmarks = bookmarksMpcorbDat.Count + bookmarksMpcorbJson.Count + bookmarksAstorbDat.Count
			+ bookmarksAllnumCat.Count + bookmarksSingoppCat.Count + bookmarksUfitobsCat.Count;
		// If there are no bookmarks to audit, inform the user and exit early
		if (totalBookmarks == 0)
		{
			// Log that no bookmarks were found for auditing
			logger.Info(message: "No bookmarks found for audit.");
			// Show an informational message box to the user indicating that there are no bookmarks to audit
			_ = KryptonMessageBox.Show(owner: this, text: I18nStrings.BookmarkAuditNoBookmarks, caption: I18nStrings.BookmarkAuditMenuItem, buttons: KryptonMessageBoxButtons.OK, icon: KryptonMessageBoxIcon.Information);
			return;
		}
		// Log the total number of bookmarks that will be audited across all databases
		logger.Info(message: $"Auditing {totalBookmarks} bookmarks across all databases...");
		// Initialize the audit report and counters for relocated, removed, and unverifiable bookmarks
		List<string> report = [];
		int relocated = 0;
		int removed = 0;
		int unableToVerify = 0;
		// Audit bookmarks for each database and collect the results
		AuditBookmarkEntries(bookmarks: bookmarksMpcorbDat, databaseLabel: "MPCORB.DAT", databaseCount: planetoidsDatabase.Count, validate: ValidateMpcorbDatBookmark, report: report, relocated: ref relocated, removed: ref removed, unableToVerify: ref unableToVerify);
		AuditBookmarkEntries(bookmarks: bookmarksMpcorbJson, databaseLabel: "MPCORB.JSON", databaseCount: mpcorbJsonDatabase.Count, validate: ValidateMpcorbJsonBookmark, report: report, relocated: ref relocated, removed: ref removed, unableToVerify: ref unableToVerify);
		AuditBookmarkEntries(bookmarks: bookmarksAstorbDat, databaseLabel: "ASTORB.DAT", databaseCount: astorbDatabase.Count, validate: ValidateAstorbDatBookmark, report: report, relocated: ref relocated, removed: ref removed, unableToVerify: ref unableToVerify);
		AuditBookmarkEntries(bookmarks: bookmarksAllnumCat, databaseLabel: "ALLNUM.CAT", databaseCount: allnumCatDatabase.Count, validate: ValidateAllnumCatBookmark, report: report, relocated: ref relocated, removed: ref removed, unableToVerify: ref unableToVerify);
		AuditBookmarkEntries(bookmarks: bookmarksSingoppCat, databaseLabel: "SINGOPP.CAT", databaseCount: singoppCatDatabase.Count, validate: ValidateSingoppCatBookmark, report: report, relocated: ref relocated, removed: ref removed, unableToVerify: ref unableToVerify);
		AuditBookmarkEntries(bookmarks: bookmarksUfitobsCat, databaseLabel: "UFITOBS.CAT", databaseCount: ufitobsCatDatabase.Count, validate: ValidateUfitobsCatBookmark, report: report, relocated: ref relocated, removed: ref removed, unableToVerify: ref unableToVerify);
		// Log the results of the audit
		logger.Info(message: $"Bookmark audit completed. Relocated: {relocated}, Removed: {removed}, Unable to verify: {unableToVerify}.");
		// Persist any changes to bookmarks back to disk
		BookmarkStore.Save(databaseFilename: filenameMpcorbDat, entries: bookmarksMpcorbDat);
		BookmarkStore.Save(databaseFilename: filenameMpcorbJson, entries: bookmarksMpcorbJson);
		BookmarkStore.Save(databaseFilename: filenameAstorbDat, entries: bookmarksAstorbDat);
		BookmarkStore.Save(databaseFilename: filenameAllnumCat, entries: bookmarksAllnumCat);
		BookmarkStore.Save(databaseFilename: filenameSingoppCat, entries: bookmarksSingoppCat);
		BookmarkStore.Save(databaseFilename: filenameUfitobsCat, entries: bookmarksUfitobsCat);
		// Update the bookmark button state to reflect any changes made during the audit
		UpdateBookmarkButtonState();
		// Update the bookmark menu toggle state
		UpdateBookmarkMenuToggleState();
		// Prepare the summary message for the user, including counts of relocated, removed, and unverifiable bookmarks
		string summary = string.Format(provider: CultureInfo.CurrentCulture, format: bookmarkAuditSummary, arg0: relocated, arg1: removed, arg2: unableToVerify);
		string message = report.Count == 0 ? summary : $"{summary}{Environment.NewLine}{Environment.NewLine}{string.Join(separator: Environment.NewLine, values: report)}";
		// Show the summary message to the user, using a warning icon if any bookmarks were removed, otherwise an information icon
		_ = KryptonMessageBox.Show(owner: this, text: message, caption: I18nStrings.BookmarkAuditMenuItem, buttons: KryptonMessageBoxButtons.OK, icon: removed > 0 ? KryptonMessageBoxIcon.Warning : KryptonMessageBoxIcon.Information);
	}

	/// <summary>Navigates to the MPCORB.DAT record stored in the clicked bookmark item.</summary>
	/// <param name="sender">The clicked menu item whose <see cref="ToolStripItem.Tag"/> is a <see cref="BookmarkEntry"/>.</param>
	/// <param name="e">Event data.</param>
	/// <remarks>This method is called when the user clicks a bookmark item in the MPCORB.DAT drop-down menu. It navigates to the record stored in the clicked bookmark item.</remarks>
	private void BookmarkNavigateMpcorbDat_Click(object sender, EventArgs e)
	{
		// Log the action of navigating to a bookmark in the MPCORB.DAT menu
		logger.Info(message: "Navigating to MPCORB.DAT bookmark...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Ensure the sender is a ToolStripMenuItem with a BookmarkEntry in its Tag
		if (sender is ToolStripMenuItem { Tag: BookmarkEntry entry })
		{
			// Verify the bookmark still points to the right planetoid; correct or delete it otherwise
			if (!ValidateMpcorbDatBookmark(entry: entry))
			{
				// Log a warning that the bookmark navigation cannot proceed due to validation failure
				logger.Warn(message: "Bookmark navigation failed: bookmark validation failed.");
				// Exit the method early since the bookmark is invalid or has been deleted
				return;
			}
			// Save the current position to the navigation history before navigating to the bookmarked position
			PushNavigationHistory(previousPosition: currentMpcorbPosition);
			// Update the current position to the bookmarked position and navigate to it
			currentMpcorbPosition = entry.Position;
			// Call the method to navigate to the current position in the MPCORB.DAT database
			GotoCurrentMpcorbPosition(position: currentMpcorbPosition);
			// Update the current positions for all other databases to match the new position
			currentAstorbPosition = currentMpcorbPosition;
			currentMpcorbJsonPosition = currentMpcorbPosition;
			currentAllnumCatPosition = currentMpcorbPosition;
			currentSingoppCatPosition = currentMpcorbPosition;
			currentUfitobsCatPosition = currentMpcorbPosition;
			// Update the bookmark button and menu toggle states to reflect the new position
			UpdateBookmarkButtonState();
			UpdateBookmarkMenuToggleState();
			// Log the navigation action for auditing purposes
			logger.Info(message: $"Navigated to MPCORB.DAT bookmark at position {currentMpcorbPosition}.");
		}
		// If the sender is not a valid ToolStripMenuItem with a BookmarkEntry, log a warning
		else
		{
			// Log a warning if the sender is not a valid ToolStripMenuItem with a BookmarkEntry
			logger.Warn(message: "Bookmark navigation failed: sender is not a valid ToolStripMenuItem with a BookmarkEntry.");
		}
	}

	/// <summary>Navigates to the MPCORB.JSON record stored in the clicked bookmark item.</summary>
	/// <param name="sender">The clicked menu item whose <see cref="ToolStripItem.Tag"/> is a <see cref="BookmarkEntry"/>.</param>
	/// <param name="e">Event data.</param>
	/// <remarks>This method is called when the user clicks a bookmark item in the MPCORB.JSON drop-down menu. It navigates to the record stored in the clicked bookmark item.</remarks>
	private void BookmarkNavigateMpcorbJson_Click(object? sender, EventArgs e)
	{
		// Log the action of navigating to a bookmark in the MPCORB.JSON menu
		logger.Info(message: "Navigating to MPCORB.JSON bookmark...");
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Ensure the sender is a ToolStripMenuItem with a BookmarkEntry in its Tag
		if (sender is ToolStripMenuItem { Tag: BookmarkEntry entry })
		{
			// Verify the bookmark still points to the right planetoid; correct or delete it otherwise
			if (!ValidateMpcorbJsonBookmark(entry: entry))
			{
				// Log a warning that the bookmark navigation cannot proceed due to validation failure
				logger.Warn(message: "Bookmark navigation failed: bookmark validation failed.");
				// Exit the method early since the bookmark is invalid or has been deleted
				return;
			}
			// Save the current position to the navigation history before navigating to the bookmarked position
			PushNavigationHistory(previousPosition: currentMpcorbPosition);
			// Update the current MPCORB.JSON position to the bookmarked position and navigate to it
			currentMpcorbJsonPosition = entry.Position;
			// Call the method to navigate to the current position in the MPCORB.JSON database
			GotoCurrentMpcorbJsonPosition(position: currentMpcorbJsonPosition);
			// Update the current positions for all other databases to match the new position
			currentMpcorbPosition = currentMpcorbJsonPosition;
			currentAstorbPosition = currentMpcorbJsonPosition;
			currentAllnumCatPosition = currentMpcorbJsonPosition;
			currentSingoppCatPosition = currentMpcorbJsonPosition;
			currentUfitobsCatPosition = currentMpcorbJsonPosition;
			// Update the bookmark button and menu toggle states to reflect the new position
			UpdateBookmarkButtonState();
			UpdateBookmarkMenuToggleState();
			// Log the navigation action for auditing purposes
			logger.Info(message: $"Navigated to MPCORB.JSON bookmark at position {currentMpcorbJsonPosition}.");
		}
		// If the sender is not a valid ToolStripMenuItem with a BookmarkEntry, log a warning
		else
		{
			// Log a warning if the sender is not a valid ToolStripMenuItem with a BookmarkEntry
			logger.Warn(message: "Bookmark navigation failed: sender is not a valid ToolStripMenuItem with a BookmarkEntry.");
		}
	}

	/// <summary>Navigates to the ASTORB.DAT record stored in the clicked bookmark item.</summary>
	/// <param name="sender">The clicked menu item whose <see cref="ToolStripItem.Tag"/> is a <see cref="BookmarkEntry"/>.</param>
	/// <param name="e">Event data.</param>
	/// <remarks>This method is called when the user clicks a bookmark item in the ASTORB.DAT drop-down menu. It navigates to the record stored in the clicked bookmark item.</remarks>
	private void BookmarkNavigateAstorbDat_Click(object sender, EventArgs e)
	{
		// Log the action of navigating to a bookmark in the ASTORB.DAT menu
		logger.Info(message: "Navigating to ASTORB.DAT bookmark...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Ensure the sender is a ToolStripMenuItem with a BookmarkEntry in its Tag
		if (sender is ToolStripMenuItem { Tag: BookmarkEntry entry })
		{
			// Verify the bookmark still points to the right planetoid; correct or delete it otherwise
			if (!ValidateAstorbDatBookmark(entry: entry))
			{
				return;
			}
			// Save the current position to the navigation history before navigating to the bookmarked position
			PushNavigationHistory(previousPosition: currentMpcorbPosition);
			// Update the current ASTORB.DAT position to the bookmarked position and navigate to it
			currentAstorbPosition = entry.Position;
			// Call the method to navigate to the current position in the ASTORB.DAT database
			GotoCurrentAstorbPosition(position: currentAstorbPosition);
			// Update the current positions for all other databases to match the new position
			currentMpcorbPosition = currentAstorbPosition;
			currentMpcorbJsonPosition = currentAstorbPosition;
			currentAllnumCatPosition = currentAstorbPosition;
			currentSingoppCatPosition = currentAstorbPosition;
			currentUfitobsCatPosition = currentAstorbPosition;
			// Update the bookmark button and menu toggle states to reflect the new position
			UpdateBookmarkButtonState();
			UpdateBookmarkMenuToggleState();
			// Log the navigation action for auditing purposes
			logger.Info(message: $"Navigated to ASTORB.DAT bookmark at position {currentAstorbPosition}.");
		}
		else
		{
			// Log a warning if the sender is not a valid ToolStripMenuItem with a BookmarkEntry
			logger.Warn(message: "Bookmark navigation failed: sender is not a valid ToolStripMenuItem with a BookmarkEntry.");
		}
	}

	/// <summary>Navigates to the ALLNUM.CAT record stored in the clicked bookmark item.</summary>
	/// <param name="sender">The clicked menu item whose <see cref="ToolStripItem.Tag"/> is a <see cref="BookmarkEntry"/>.</param>
	/// <param name="e">Event data.</param>
	/// <remarks>This method is called when the user clicks a bookmark item in the ALLNUM.CAT drop-down menu. It navigates to the record stored in the clicked bookmark item.</remarks>
	private void BookmarkNavigateAllnumCat_Click(object sender, EventArgs e)
	{
		// Log the action of navigating to a bookmark in the ALLNUM.CAT menu
		logger.Info(message: "Navigating to ALLNUM.CAT bookmark...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Ensure the sender is a ToolStripMenuItem with a BookmarkEntry in its Tag
		if (sender is ToolStripMenuItem { Tag: BookmarkEntry entry })
		{
			// Verify the bookmark still points to the right planetoid; correct or delete it otherwise
			if (!ValidateAllnumCatBookmark(entry: entry))
			{
				return;
			}
			// Save the current position to the navigation history before navigating to the bookmarked position
			PushNavigationHistory(previousPosition: currentMpcorbPosition);
			// Update the current ALLNUM.CAT position to the bookmarked position and navigate to it
			currentAllnumCatPosition = entry.Position;
			// Call the method to navigate to the current position in the ALLNUM.CAT database
			GotoCurrentAllnumCatPosition(position: currentAllnumCatPosition);
			// Update the current positions for all other databases to match the new position
			currentMpcorbPosition = currentAllnumCatPosition;
			currentMpcorbJsonPosition = currentAllnumCatPosition;
			currentAstorbPosition = currentAllnumCatPosition;
			currentSingoppCatPosition = currentAllnumCatPosition;
			currentUfitobsCatPosition = currentAllnumCatPosition;
			// Update the bookmark button and menu toggle states to reflect the new position
			UpdateBookmarkButtonState();
			UpdateBookmarkMenuToggleState();
			// Log the navigation action for auditing purposes
			logger.Info(message: $"Navigated to ALLNUM.CAT bookmark at position {currentAllnumCatPosition}.");
		}
		else
		{
			// Log a warning if the sender is not a valid ToolStripMenuItem with a BookmarkEntry
			logger.Warn(message: "Bookmark navigation failed: sender is not a valid ToolStripMenuItem with a BookmarkEntry.");
		}
	}

	/// <summary>Navigates to the SINGOPP.CAT record stored in the clicked bookmark item.</summary>
	/// <param name="sender">The clicked menu item whose <see cref="ToolStripItem.Tag"/> is a <see cref="BookmarkEntry"/>.</param>
	/// <param name="e">Event data.</param>
	/// <remarks>This method is called when the user clicks a bookmark item in the SINGOPP.CAT drop-down menu. It navigates to the record stored in the clicked bookmark item.</remarks>
	private void BookmarkNavigateSingoppCat_Click(object sender, EventArgs e)
	{
		// Log the action of navigating to a bookmark in the SINGOPP.CAT menu
		logger.Info(message: "Navigating to SINGOPP.CAT bookmark...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Ensure the sender is a ToolStripMenuItem with a BookmarkEntry in its Tag
		if (sender is ToolStripMenuItem { Tag: BookmarkEntry entry })
		{
			// Verify the bookmark still points to the right planetoid; correct or delete it otherwise
			if (!ValidateSingoppCatBookmark(entry: entry))
			{
				return;
			}
			// Save the current position to the navigation history before navigating to the bookmarked position
			PushNavigationHistory(previousPosition: currentMpcorbPosition);
			// Update the current SINGOPP.CAT position to the bookmarked position and navigate to it
			currentSingoppCatPosition = entry.Position;
			// Call the method to navigate to the current position in the SINGOPP.CAT database
			GotoCurrentSingoppCatPosition(position: currentSingoppCatPosition);
			// Update the current positions for all other databases to match the new position
			currentMpcorbPosition = currentSingoppCatPosition;
			currentMpcorbJsonPosition = currentSingoppCatPosition;
			currentAstorbPosition = currentSingoppCatPosition;
			currentAllnumCatPosition = currentSingoppCatPosition;
			currentUfitobsCatPosition = currentSingoppCatPosition;
			// Update the bookmark button and menu toggle states to reflect the new position
			UpdateBookmarkButtonState();
			UpdateBookmarkMenuToggleState();
			// Log the navigation action for auditing purposes
			logger.Info(message: $"Navigated to SINGOPP.CAT bookmark at position {currentSingoppCatPosition}.");
		}
		else
		{
			// Log a warning if the sender is not a valid ToolStripMenuItem with a BookmarkEntry
			logger.Warn(message: "Bookmark navigation failed: sender is not a valid ToolStripMenuItem with a BookmarkEntry.");
		}
	}

	/// <summary>Navigates to the UFITOBS.CAT record stored in the clicked bookmark item.</summary>
	/// <param name="sender">The clicked menu item whose <see cref="ToolStripItem.Tag"/> is a <see cref="BookmarkEntry"/>.</param>
	/// <param name="e">Event data.</param>
	/// <remarks>This method is called when the user clicks a bookmark item in the UFITOBS.CAT drop-down menu. It navigates to the record stored in the clicked bookmark item.</remarks>
	private void BookmarkNavigateUfitobsCat_Click(object sender, EventArgs e)
	{
		// Log the action of navigating to a bookmark in the UFITOBS.CAT menu
		logger.Info(message: "Navigating to UFITOBS.CAT bookmark...");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Ensure the sender is a ToolStripMenuItem with a BookmarkEntry in its Tag
		if (sender is ToolStripMenuItem { Tag: BookmarkEntry entry })
		{
			// Verify the bookmark still points to the right planetoid; correct or delete it otherwise
			if (!ValidateUfitobsCatBookmark(entry: entry))
			{
				return;
			}
			// Save the current position to the navigation history before navigating to the bookmarked position
			PushNavigationHistory(previousPosition: currentMpcorbPosition);
			// Update the current UFITOBS.CAT position to the bookmarked position and navigate to it
			currentUfitobsCatPosition = entry.Position;
			// Call the method to navigate to the current position in the UFITOBS.CAT database
			GotoCurrentUfitobsCatPosition(position: currentUfitobsCatPosition);
			// Update the current positions for all other databases to match the new position
			currentMpcorbPosition = currentUfitobsCatPosition;
			currentSingoppCatPosition = currentUfitobsCatPosition;
			currentMpcorbJsonPosition = currentUfitobsCatPosition;
			currentAstorbPosition = currentUfitobsCatPosition;
			currentAllnumCatPosition = currentUfitobsCatPosition;
			// Update the bookmark button and menu toggle states to reflect the new position
			UpdateBookmarkButtonState();
			UpdateBookmarkMenuToggleState();
			// Log the navigation action for auditing purposes
			logger.Info(message: $"Navigated to UFITOBS.CAT bookmark at position {currentUfitobsCatPosition}.");
		}
		else
		{
			// Log a warning if the sender is not a valid ToolStripMenuItem with a BookmarkEntry
			logger.Warn(message: "Bookmark navigation failed: sender is not a valid ToolStripMenuItem with a BookmarkEntry.");
		}
	}

	/// <summary>Handles the Click event of the bookmark toolbar button and menu item to toggle the bookmark state of the current MPCORB.DAT entry.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	private void ToggleBookmark_Click(object sender, EventArgs e)
	{
		// Log the action of toggling the bookmark for the current MPCORB.DAT entry
		logger.Info(message: $"Toggling bookmark for MPCORB.DAT entry at index {labelMpcorbIndexData.Text}");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Call the method to toggle the bookmark state for the current MPCORB.DAT entry
		ToggleMpcorbDatBookmark();
	}

	/// <summary>Handles the Click event of the "Clear MPCORB.DAT bookmarks" menu item.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	private void BookmarkClearMpcorbDat_Click(object sender, EventArgs e)
	{
		// Log the action of clearing MPCORB.DAT bookmarks
		logger.Info(message: "Clearing MPCORB.DAT bookmarks");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Call the method to clear all bookmarks for MPCORB.DAT entries
		ClearMpcorbDatBookmarks();
	}

	/// <summary>Handles the Click event of the "Clear MPCORB.JSON bookmarks" menu item.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	private void BookmarkClearMpcorbJson_Click(object sender, EventArgs e)
	{
		// Log the action of clearing MPCORB.JSON bookmarks
		logger.Info(message: "Clearing MPCORB.JSON bookmarks");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Call the method to clear all bookmarks for MPCORB.JSON entries
		ClearMpcorbJsonBookmarks();
	}

	/// <summary>Handles the Click event of the "Clear ASTORB.DAT bookmarks" menu item.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	private void BookmarkClearAstorbDat_Click(object sender, EventArgs e)
	{
		// Log the action of clearing ASTORB.DAT bookmarks
		logger.Info(message: "Clearing ASTORB.DAT bookmarks");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Call the method to clear all bookmarks for ASTORB.DAT entries
		ClearAstorbDatBookmarks();
	}

	/// <summary>Handles the Click event of the "Clear ALLNUM.CAT bookmarks" menu item.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	private void BookmarkClearAllnumCat_Click(object sender, EventArgs e)
	{
		// Log the action of clearing ALLNUM.CAT bookmarks
		logger.Info(message: "Clearing ALLNUM.CAT bookmarks");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Call the method to clear all bookmarks for ALLNUM.CAT entries
		ClearAllnumCatBookmarks();
	}

	/// <summary>Handles the Click event of the "Clear SINGOPP.CAT bookmarks" menu item.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	private void BookmarkClearSingoppCat_Click(object sender, EventArgs e)
	{
		// Log the action of clearing SINGOPP.CAT bookmarks
		logger.Info(message: "Clearing SINGOPP.CAT bookmarks");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Call the method to clear all bookmarks for SINGOPP.CAT entries
		ClearSingoppCatBookmarks();
	}

	/// <summary>Handles the Click event of the "Clear UFITOBS.CAT bookmarks" menu item.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	private void BookmarkClearUfitobsCat_Click(object sender, EventArgs e)
	{
		// Log the action of clearing UFITOBS.CAT bookmarks
		logger.Info(message: "Clearing UFITOBS.CAT bookmarks");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Call the method to clear all bookmarks for UFITOBS.CAT entries
		ClearUfitobsCatBookmarks();
	}

	#endregion
}
