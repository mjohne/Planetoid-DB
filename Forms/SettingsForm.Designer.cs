/*
 * File:        SettingsForm.Designer.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB
 * Description: Represents a settings dialog that enables users to configure application settings across four categories: General, Navigator, Database Update, and Appearance.
 * Remarks:     This file contains the Windows Forms designer-generated code for the SettingsForm. Do not modify this file manually.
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

namespace Planetoid_DB;

	/// <summary>Represents a settings dialog that enables users to configure application settings across four categories: General, Navigator, Database Update, and Appearance.</summary>
	/// <remarks>The form provides a tabbed interface to organize settings. Tabs include General (window behavior and interaction), Navigator (start position and step size), Database Update (startup/background update options and download parameters), and Appearance (theme and icon set). Save and cancel actions are provided via a toolbar. Logic for loading from and persisting to configuration storage is intentionally stubbed with TODO comments and will be implemented in a future iteration.</remarks>
	partial class SettingsForm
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
		ComponentResourceManager resources = new ComponentResourceManager(typeof(SettingsForm));
		tabControlSettings = new TabControl();
		tabPageGeneral = new TabPage();
		groupBoxApplicationBehavior = new KryptonGroupBox();
		checkBoxStayAlwaysOnTop = new KryptonCheckBox();
		checkBoxShowSplashScreen = new KryptonCheckBox();
		checkBoxConfirmBeforeExit = new KryptonCheckBox();
		groupBoxInteraction = new KryptonGroupBox();
		checkBoxCopyToClipboardOnDoubleClick = new KryptonCheckBox();
		checkBoxLinkToTerminology = new KryptonCheckBox();
		tabPageNavigator = new TabPage();
		groupBoxStartingPosition = new KryptonGroupBox();
		radioButtonStartFirst = new KryptonRadioButton();
		radioButtonStartLast = new KryptonRadioButton();
		radioButtonStartLastUsed = new KryptonRadioButton();
		radioButtonStartRandom = new KryptonRadioButton();
		radioButtonStartSpecific = new KryptonRadioButton();
		labelStartSpecificItem = new KryptonLabel();
		numericUpDownStartSpecificItem = new KryptonNumericUpDown();
		groupBoxNavigationStep = new KryptonGroupBox();
		labelStepSize = new KryptonLabel();
		numericUpDownStepSize = new KryptonNumericUpDown();
		tabPageDatabaseUpdate = new TabPage();
		groupBoxStartupUpdate = new KryptonGroupBox();
		checkBoxCheckUpdateOnStartup = new KryptonCheckBox();
		checkBoxAutoDownloadOnStartup = new KryptonCheckBox();
		checkBoxAskForRestartOnStartup = new KryptonCheckBox();
		groupBoxBackgroundUpdate = new KryptonGroupBox();
		checkBoxCheckUpdateInBackground = new KryptonCheckBox();
		checkBoxAutoDownloadInBackground = new KryptonCheckBox();
		checkBoxAskForRestartInBackground = new KryptonCheckBox();
		groupBoxDownloadOptions = new KryptonGroupBox();
		labelDownloadTimeout = new KryptonLabel();
		numericUpDownDownloadTimeout = new KryptonNumericUpDown();
		labelMaxRetries = new KryptonLabel();
		numericUpDownMaxRetries = new KryptonNumericUpDown();
		tabPageAppearance = new TabPage();
		groupBoxTheme = new KryptonGroupBox();
		labelTheme = new KryptonLabel();
		comboBoxTheme = new ComboBox();
		groupBoxIconSet = new KryptonGroupBox();
		radioButtonIconsFatcow = new KryptonRadioButton();
		radioButtonIconsSilk = new KryptonRadioButton();
		radioButtonIconsFugue = new KryptonRadioButton();
		kryptonToolStripIcons = new KryptonToolStrip();
		toolStripButtonSave = new ToolStripButton();
		toolStripButtonCancel = new ToolStripButton();
		toolStripSeparator1 = new ToolStripSeparator();
		toolStripButtonLoadDefaultSettings = new ToolStripButton();
		toolStripContainerSettings = new ToolStripContainer();
		kryptonPanelMain = new KryptonPanel();
		kryptonStatusStrip = new KryptonStatusStrip();
		contextMenuShowControlsInStatusBar = new ContextMenuStrip(components);
		toolStripMenuItemShowInformationLabel = new ToolStripMenuItem();
		labelInformation = new ToolStripStatusLabel();
		kryptonManager = new KryptonManager(components);
		tabControlSettings.SuspendLayout();
		tabPageGeneral.SuspendLayout();
		((ISupportInitialize)groupBoxApplicationBehavior).BeginInit();
		((ISupportInitialize)groupBoxApplicationBehavior.Panel).BeginInit();
		groupBoxApplicationBehavior.Panel.SuspendLayout();
		groupBoxApplicationBehavior.SuspendLayout();
		((ISupportInitialize)groupBoxInteraction).BeginInit();
		((ISupportInitialize)groupBoxInteraction.Panel).BeginInit();
		groupBoxInteraction.Panel.SuspendLayout();
		groupBoxInteraction.SuspendLayout();
		tabPageNavigator.SuspendLayout();
		((ISupportInitialize)groupBoxStartingPosition).BeginInit();
		((ISupportInitialize)groupBoxStartingPosition.Panel).BeginInit();
		groupBoxStartingPosition.Panel.SuspendLayout();
		groupBoxStartingPosition.SuspendLayout();
		((ISupportInitialize)groupBoxNavigationStep).BeginInit();
		((ISupportInitialize)groupBoxNavigationStep.Panel).BeginInit();
		groupBoxNavigationStep.Panel.SuspendLayout();
		groupBoxNavigationStep.SuspendLayout();
		tabPageDatabaseUpdate.SuspendLayout();
		((ISupportInitialize)groupBoxStartupUpdate).BeginInit();
		((ISupportInitialize)groupBoxStartupUpdate.Panel).BeginInit();
		groupBoxStartupUpdate.Panel.SuspendLayout();
		groupBoxStartupUpdate.SuspendLayout();
		((ISupportInitialize)groupBoxBackgroundUpdate).BeginInit();
		((ISupportInitialize)groupBoxBackgroundUpdate.Panel).BeginInit();
		groupBoxBackgroundUpdate.Panel.SuspendLayout();
		groupBoxBackgroundUpdate.SuspendLayout();
		((ISupportInitialize)groupBoxDownloadOptions).BeginInit();
		((ISupportInitialize)groupBoxDownloadOptions.Panel).BeginInit();
		groupBoxDownloadOptions.Panel.SuspendLayout();
		groupBoxDownloadOptions.SuspendLayout();
		tabPageAppearance.SuspendLayout();
		((ISupportInitialize)groupBoxTheme).BeginInit();
		((ISupportInitialize)groupBoxTheme.Panel).BeginInit();
		groupBoxTheme.Panel.SuspendLayout();
		groupBoxTheme.SuspendLayout();
		((ISupportInitialize)groupBoxIconSet).BeginInit();
		((ISupportInitialize)groupBoxIconSet.Panel).BeginInit();
		groupBoxIconSet.Panel.SuspendLayout();
		groupBoxIconSet.SuspendLayout();
		kryptonToolStripIcons.SuspendLayout();
		toolStripContainerSettings.ContentPanel.SuspendLayout();
		toolStripContainerSettings.TopToolStripPanel.SuspendLayout();
		toolStripContainerSettings.SuspendLayout();
		((ISupportInitialize)kryptonPanelMain).BeginInit();
		kryptonPanelMain.SuspendLayout();
		kryptonStatusStrip.SuspendLayout();
		contextMenuShowControlsInStatusBar.SuspendLayout();
		SuspendLayout();
		// 
		// tabControlSettings
		// 
		tabControlSettings.Controls.Add(tabPageGeneral);
		tabControlSettings.Controls.Add(tabPageNavigator);
		tabControlSettings.Controls.Add(tabPageDatabaseUpdate);
		tabControlSettings.Controls.Add(tabPageAppearance);
		tabControlSettings.Dock = DockStyle.Fill;
		tabControlSettings.Location = new Point(0, 0);
		tabControlSettings.Name = "tabControlSettings";
		tabControlSettings.SelectedIndex = 0;
		tabControlSettings.ShowToolTips = true;
		tabControlSettings.Size = new Size(620, 425);
		tabControlSettings.TabIndex = 0;
		// 
		// tabPageGeneral
		// 
		tabPageGeneral.Controls.Add(groupBoxApplicationBehavior);
		tabPageGeneral.Controls.Add(groupBoxInteraction);
		tabPageGeneral.Location = new Point(4, 24);
		tabPageGeneral.Name = "tabPageGeneral";
		tabPageGeneral.Padding = new Padding(3);
		tabPageGeneral.Size = new Size(612, 397);
		tabPageGeneral.TabIndex = 0;
		tabPageGeneral.Text = "General";
		tabPageGeneral.UseVisualStyleBackColor = true;
		// 
		// groupBoxApplicationBehavior
		// 
		groupBoxApplicationBehavior.AccessibleDescription = "Settings for application window behavior";
		groupBoxApplicationBehavior.AccessibleName = "Application behavior";
		groupBoxApplicationBehavior.AccessibleRole = AccessibleRole.Grouping;
		groupBoxApplicationBehavior.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		groupBoxApplicationBehavior.Location = new Point(5, 4);
		// 
		// groupBoxApplicationBehavior.Panel
		// 
		groupBoxApplicationBehavior.Panel.Controls.Add(checkBoxStayAlwaysOnTop);
		groupBoxApplicationBehavior.Panel.Controls.Add(checkBoxShowSplashScreen);
		groupBoxApplicationBehavior.Panel.Controls.Add(checkBoxConfirmBeforeExit);
		groupBoxApplicationBehavior.Size = new Size(600, 120);
		groupBoxApplicationBehavior.TabIndex = 0;
		groupBoxApplicationBehavior.Values.Heading = "Application behavior";
		// 
		// checkBoxStayAlwaysOnTop
		// 
		checkBoxStayAlwaysOnTop.AccessibleDescription = "Keep the application window always on top of other windows";
		checkBoxStayAlwaysOnTop.AccessibleName = "Stay always on top";
		checkBoxStayAlwaysOnTop.AccessibleRole = AccessibleRole.CheckButton;
		checkBoxStayAlwaysOnTop.Location = new Point(8, 5);
		checkBoxStayAlwaysOnTop.Name = "checkBoxStayAlwaysOnTop";
		checkBoxStayAlwaysOnTop.Size = new Size(125, 20);
		checkBoxStayAlwaysOnTop.TabIndex = 0;
		checkBoxStayAlwaysOnTop.ToolTipValues.Description = "When checked, the application window will always remain visible above all other windows.";
		checkBoxStayAlwaysOnTop.ToolTipValues.EnableToolTips = true;
		checkBoxStayAlwaysOnTop.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		checkBoxStayAlwaysOnTop.Values.Text = "Stay always on top";
		checkBoxStayAlwaysOnTop.Enter += Control_Enter;
		checkBoxStayAlwaysOnTop.Leave += Control_Leave;
		// 
		// checkBoxShowSplashScreen
		// 
		checkBoxShowSplashScreen.AccessibleDescription = "Show the splash screen when the application starts";
		checkBoxShowSplashScreen.AccessibleName = "Show splash screen on startup";
		checkBoxShowSplashScreen.AccessibleRole = AccessibleRole.CheckButton;
		checkBoxShowSplashScreen.Location = new Point(8, 32);
		checkBoxShowSplashScreen.Name = "checkBoxShowSplashScreen";
		checkBoxShowSplashScreen.Size = new Size(189, 20);
		checkBoxShowSplashScreen.TabIndex = 1;
		checkBoxShowSplashScreen.ToolTipValues.Description = "When checked, the splash screen is displayed each time the application starts.";
		checkBoxShowSplashScreen.ToolTipValues.EnableToolTips = true;
		checkBoxShowSplashScreen.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		checkBoxShowSplashScreen.Values.Text = "Show splash screen on startup";
		checkBoxShowSplashScreen.Enter += Control_Enter;
		checkBoxShowSplashScreen.Leave += Control_Leave;
		// 
		// checkBoxConfirmBeforeExit
		// 
		checkBoxConfirmBeforeExit.AccessibleDescription = "Ask for confirmation before closing the application";
		checkBoxConfirmBeforeExit.AccessibleName = "Ask for confirmation before exiting";
		checkBoxConfirmBeforeExit.AccessibleRole = AccessibleRole.CheckButton;
		checkBoxConfirmBeforeExit.Location = new Point(8, 59);
		checkBoxConfirmBeforeExit.Name = "checkBoxConfirmBeforeExit";
		checkBoxConfirmBeforeExit.Size = new Size(213, 20);
		checkBoxConfirmBeforeExit.TabIndex = 2;
		checkBoxConfirmBeforeExit.ToolTipValues.Description = "When checked, a confirmation dialog is shown before the application closes.";
		checkBoxConfirmBeforeExit.ToolTipValues.EnableToolTips = true;
		checkBoxConfirmBeforeExit.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		checkBoxConfirmBeforeExit.Values.Text = "Ask for confirmation before exiting";
		checkBoxConfirmBeforeExit.Enter += Control_Enter;
		checkBoxConfirmBeforeExit.Leave += Control_Leave;
		// 
		// groupBoxInteraction
		// 
		groupBoxInteraction.AccessibleDescription = "Settings for user interaction with data fields";
		groupBoxInteraction.AccessibleName = "Interaction";
		groupBoxInteraction.AccessibleRole = AccessibleRole.Grouping;
		groupBoxInteraction.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		groupBoxInteraction.Location = new Point(5, 130);
		// 
		// groupBoxInteraction.Panel
		// 
		groupBoxInteraction.Panel.Controls.Add(checkBoxCopyToClipboardOnDoubleClick);
		groupBoxInteraction.Panel.Controls.Add(checkBoxLinkToTerminology);
		groupBoxInteraction.Size = new Size(600, 90);
		groupBoxInteraction.TabIndex = 1;
		groupBoxInteraction.Values.Heading = "Interaction";
		// 
		// checkBoxCopyToClipboardOnDoubleClick
		// 
		checkBoxCopyToClipboardOnDoubleClick.AccessibleDescription = "Enable copying field values to the clipboard by double-clicking";
		checkBoxCopyToClipboardOnDoubleClick.AccessibleName = "Enable copying to clipboard by double-clicking";
		checkBoxCopyToClipboardOnDoubleClick.AccessibleRole = AccessibleRole.CheckButton;
		checkBoxCopyToClipboardOnDoubleClick.Location = new Point(8, 5);
		checkBoxCopyToClipboardOnDoubleClick.Name = "checkBoxCopyToClipboardOnDoubleClick";
		checkBoxCopyToClipboardOnDoubleClick.Size = new Size(280, 20);
		checkBoxCopyToClipboardOnDoubleClick.TabIndex = 0;
		checkBoxCopyToClipboardOnDoubleClick.ToolTipValues.Description = "When checked, double-clicking a data field copies its value to the clipboard.";
		checkBoxCopyToClipboardOnDoubleClick.ToolTipValues.EnableToolTips = true;
		checkBoxCopyToClipboardOnDoubleClick.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		checkBoxCopyToClipboardOnDoubleClick.Values.Text = "Enable copying to clipboard by double-clicking";
		checkBoxCopyToClipboardOnDoubleClick.Enter += Control_Enter;
		checkBoxCopyToClipboardOnDoubleClick.Leave += Control_Leave;
		// 
		// checkBoxLinkToTerminology
		// 
		checkBoxLinkToTerminology.AccessibleDescription = "Enable clickable links from data fields to terminology definitions";
		checkBoxLinkToTerminology.AccessibleName = "Enable linking to terminology";
		checkBoxLinkToTerminology.AccessibleRole = AccessibleRole.CheckButton;
		checkBoxLinkToTerminology.Location = new Point(8, 32);
		checkBoxLinkToTerminology.Name = "checkBoxLinkToTerminology";
		checkBoxLinkToTerminology.Size = new Size(184, 20);
		checkBoxLinkToTerminology.TabIndex = 1;
		checkBoxLinkToTerminology.ToolTipValues.Description = "When checked, data field labels act as links that open the corresponding terminology definition.";
		checkBoxLinkToTerminology.ToolTipValues.EnableToolTips = true;
		checkBoxLinkToTerminology.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		checkBoxLinkToTerminology.Values.Text = "Enable linking to terminology";
		checkBoxLinkToTerminology.Enter += Control_Enter;
		checkBoxLinkToTerminology.Leave += Control_Leave;
		// 
		// tabPageNavigator
		// 
		tabPageNavigator.Controls.Add(groupBoxStartingPosition);
		tabPageNavigator.Controls.Add(groupBoxNavigationStep);
		tabPageNavigator.Location = new Point(4, 24);
		tabPageNavigator.Name = "tabPageNavigator";
		tabPageNavigator.Padding = new Padding(3);
		tabPageNavigator.Size = new Size(612, 397);
		tabPageNavigator.TabIndex = 1;
		tabPageNavigator.Text = "Navigator";
		tabPageNavigator.UseVisualStyleBackColor = true;
		// 
		// groupBoxStartingPosition
		// 
		groupBoxStartingPosition.AccessibleDescription = "Choose where the navigator starts when the application opens";
		groupBoxStartingPosition.AccessibleName = "Starting position";
		groupBoxStartingPosition.AccessibleRole = AccessibleRole.Grouping;
		groupBoxStartingPosition.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		groupBoxStartingPosition.Location = new Point(5, 4);
		// 
		// groupBoxStartingPosition.Panel
		// 
		groupBoxStartingPosition.Panel.Controls.Add(radioButtonStartFirst);
		groupBoxStartingPosition.Panel.Controls.Add(radioButtonStartLast);
		groupBoxStartingPosition.Panel.Controls.Add(radioButtonStartLastUsed);
		groupBoxStartingPosition.Panel.Controls.Add(radioButtonStartRandom);
		groupBoxStartingPosition.Panel.Controls.Add(radioButtonStartSpecific);
		groupBoxStartingPosition.Panel.Controls.Add(labelStartSpecificItem);
		groupBoxStartingPosition.Panel.Controls.Add(numericUpDownStartSpecificItem);
		groupBoxStartingPosition.Size = new Size(600, 200);
		groupBoxStartingPosition.TabIndex = 0;
		groupBoxStartingPosition.Values.Heading = "Starting position";
		// 
		// radioButtonStartFirst
		// 
		radioButtonStartFirst.AccessibleDescription = "Start navigation at the first item in the database";
		radioButtonStartFirst.AccessibleName = "Start with the first item";
		radioButtonStartFirst.AccessibleRole = AccessibleRole.RadioButton;
		radioButtonStartFirst.Checked = true;
		radioButtonStartFirst.Location = new Point(8, 5);
		radioButtonStartFirst.Name = "radioButtonStartFirst";
		radioButtonStartFirst.Size = new Size(147, 20);
		radioButtonStartFirst.TabIndex = 0;
		radioButtonStartFirst.ToolTipValues.Description = "The navigator will open the first record in the database on startup.";
		radioButtonStartFirst.ToolTipValues.EnableToolTips = true;
		radioButtonStartFirst.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		radioButtonStartFirst.Values.Text = "Start with the first item";
		radioButtonStartFirst.Enter += Control_Enter;
		radioButtonStartFirst.Leave += Control_Leave;
		// 
		// radioButtonStartLast
		// 
		radioButtonStartLast.AccessibleDescription = "Start navigation at the last item in the database";
		radioButtonStartLast.AccessibleName = "Start with the last item";
		radioButtonStartLast.AccessibleRole = AccessibleRole.RadioButton;
		radioButtonStartLast.Location = new Point(8, 32);
		radioButtonStartLast.Name = "radioButtonStartLast";
		radioButtonStartLast.Size = new Size(145, 20);
		radioButtonStartLast.TabIndex = 1;
		radioButtonStartLast.ToolTipValues.Description = "The navigator will open the last record in the database on startup.";
		radioButtonStartLast.ToolTipValues.EnableToolTips = true;
		radioButtonStartLast.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		radioButtonStartLast.Values.Text = "Start with the last item";
		radioButtonStartLast.Enter += Control_Enter;
		radioButtonStartLast.Leave += Control_Leave;
		// 
		// radioButtonStartLastUsed
		// 
		radioButtonStartLastUsed.AccessibleDescription = "Resume at the last item that was open when the application was closed";
		radioButtonStartLastUsed.AccessibleName = "Start with the last used item";
		radioButtonStartLastUsed.AccessibleRole = AccessibleRole.RadioButton;
		radioButtonStartLastUsed.Location = new Point(8, 59);
		radioButtonStartLastUsed.Name = "radioButtonStartLastUsed";
		radioButtonStartLastUsed.Size = new Size(175, 20);
		radioButtonStartLastUsed.TabIndex = 2;
		radioButtonStartLastUsed.ToolTipValues.Description = "The navigator will resume at the record that was last viewed when the application was closed.";
		radioButtonStartLastUsed.ToolTipValues.EnableToolTips = true;
		radioButtonStartLastUsed.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		radioButtonStartLastUsed.Values.Text = "Start with the last used item";
		radioButtonStartLastUsed.Enter += Control_Enter;
		radioButtonStartLastUsed.Leave += Control_Leave;
		// 
		// radioButtonStartRandom
		// 
		radioButtonStartRandom.AccessibleDescription = "Start navigation at a randomly selected item";
		radioButtonStartRandom.AccessibleName = "Start with a random item";
		radioButtonStartRandom.AccessibleRole = AccessibleRole.RadioButton;
		radioButtonStartRandom.Location = new Point(8, 86);
		radioButtonStartRandom.Name = "radioButtonStartRandom";
		radioButtonStartRandom.Size = new Size(158, 20);
		radioButtonStartRandom.TabIndex = 3;
		radioButtonStartRandom.ToolTipValues.Description = "The navigator will open a randomly selected record on startup.";
		radioButtonStartRandom.ToolTipValues.EnableToolTips = true;
		radioButtonStartRandom.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		radioButtonStartRandom.Values.Text = "Start with a random item";
		radioButtonStartRandom.Enter += Control_Enter;
		radioButtonStartRandom.Leave += Control_Leave;
		// 
		// radioButtonStartSpecific
		// 
		radioButtonStartSpecific.AccessibleDescription = "Start navigation at a specific item index";
		radioButtonStartSpecific.AccessibleName = "Start with a specific item";
		radioButtonStartSpecific.AccessibleRole = AccessibleRole.RadioButton;
		radioButtonStartSpecific.Location = new Point(8, 113);
		radioButtonStartSpecific.Name = "radioButtonStartSpecific";
		radioButtonStartSpecific.Size = new Size(156, 20);
		radioButtonStartSpecific.TabIndex = 4;
		radioButtonStartSpecific.ToolTipValues.Description = "The navigator will open the record at the specified index on startup.";
		radioButtonStartSpecific.ToolTipValues.EnableToolTips = true;
		radioButtonStartSpecific.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		radioButtonStartSpecific.Values.Text = "Start with a specific item";
		radioButtonStartSpecific.CheckedChanged += RadioButtonStartSpecific_CheckedChanged;
		radioButtonStartSpecific.Enter += Control_Enter;
		radioButtonStartSpecific.Leave += Control_Leave;
		// 
		// labelStartSpecificItem
		// 
		labelStartSpecificItem.AccessibleDescription = "Item index for specific start position";
		labelStartSpecificItem.AccessibleName = "Item index";
		labelStartSpecificItem.AccessibleRole = AccessibleRole.StaticText;
		labelStartSpecificItem.Location = new Point(28, 141);
		labelStartSpecificItem.Name = "labelStartSpecificItem";
		labelStartSpecificItem.Size = new Size(71, 20);
		labelStartSpecificItem.TabIndex = 5;
		labelStartSpecificItem.Values.Text = "Item index:";
		// 
		// numericUpDownStartSpecificItem
		// 
		numericUpDownStartSpecificItem.AccessibleDescription = "Item index to start navigation at when 'Start with a specific item' is selected";
		numericUpDownStartSpecificItem.AccessibleName = "Start item index";
		numericUpDownStartSpecificItem.AccessibleRole = AccessibleRole.SpinButton;
		numericUpDownStartSpecificItem.Enabled = false;
		numericUpDownStartSpecificItem.Location = new Point(115, 138);
		numericUpDownStartSpecificItem.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
		numericUpDownStartSpecificItem.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
		numericUpDownStartSpecificItem.Name = "numericUpDownStartSpecificItem";
		numericUpDownStartSpecificItem.Size = new Size(120, 22);
		numericUpDownStartSpecificItem.TabIndex = 6;
		numericUpDownStartSpecificItem.Value = new decimal(new int[] { 1, 0, 0, 0 });
		numericUpDownStartSpecificItem.Enter += Control_Enter;
		numericUpDownStartSpecificItem.Leave += Control_Leave;
		// 
		// groupBoxNavigationStep
		// 
		groupBoxNavigationStep.AccessibleDescription = "Number of records to skip when using step navigation";
		groupBoxNavigationStep.AccessibleName = "Navigation step size";
		groupBoxNavigationStep.AccessibleRole = AccessibleRole.Grouping;
		groupBoxNavigationStep.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		groupBoxNavigationStep.Location = new Point(5, 210);
		// 
		// groupBoxNavigationStep.Panel
		// 
		groupBoxNavigationStep.Panel.Controls.Add(labelStepSize);
		groupBoxNavigationStep.Panel.Controls.Add(numericUpDownStepSize);
		groupBoxNavigationStep.Size = new Size(600, 65);
		groupBoxNavigationStep.TabIndex = 1;
		groupBoxNavigationStep.Values.Heading = "Navigation step size";
		// 
		// labelStepSize
		// 
		labelStepSize.AccessibleDescription = "Number of items to skip per navigation step";
		labelStepSize.AccessibleName = "Step size";
		labelStepSize.AccessibleRole = AccessibleRole.StaticText;
		labelStepSize.Location = new Point(8, 6);
		labelStepSize.Name = "labelStepSize";
		labelStepSize.Size = new Size(61, 20);
		labelStepSize.TabIndex = 0;
		labelStepSize.Values.Text = "Step size:";
		// 
		// numericUpDownStepSize
		// 
		numericUpDownStepSize.AccessibleDescription = "Number of records to skip per navigation step button press";
		numericUpDownStepSize.AccessibleName = "Navigation step size";
		numericUpDownStepSize.AccessibleRole = AccessibleRole.SpinButton;
		numericUpDownStepSize.Location = new Point(115, 3);
		numericUpDownStepSize.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
		numericUpDownStepSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
		numericUpDownStepSize.Name = "numericUpDownStepSize";
		numericUpDownStepSize.Size = new Size(120, 22);
		numericUpDownStepSize.TabIndex = 1;
		numericUpDownStepSize.Value = new decimal(new int[] { 10, 0, 0, 0 });
		numericUpDownStepSize.Enter += Control_Enter;
		numericUpDownStepSize.Leave += Control_Leave;
		// 
		// tabPageDatabaseUpdate
		// 
		tabPageDatabaseUpdate.Controls.Add(groupBoxStartupUpdate);
		tabPageDatabaseUpdate.Controls.Add(groupBoxBackgroundUpdate);
		tabPageDatabaseUpdate.Controls.Add(groupBoxDownloadOptions);
		tabPageDatabaseUpdate.Location = new Point(4, 24);
		tabPageDatabaseUpdate.Name = "tabPageDatabaseUpdate";
		tabPageDatabaseUpdate.Padding = new Padding(3);
		tabPageDatabaseUpdate.Size = new Size(612, 397);
		tabPageDatabaseUpdate.TabIndex = 2;
		tabPageDatabaseUpdate.Text = "Database Update";
		tabPageDatabaseUpdate.UseVisualStyleBackColor = true;
		// 
		// groupBoxStartupUpdate
		// 
		groupBoxStartupUpdate.AccessibleDescription = "MPCORB.DAT update options applied when the application starts";
		groupBoxStartupUpdate.AccessibleName = "Startup update";
		groupBoxStartupUpdate.AccessibleRole = AccessibleRole.Grouping;
		groupBoxStartupUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		groupBoxStartupUpdate.Location = new Point(5, 4);
		// 
		// groupBoxStartupUpdate.Panel
		// 
		groupBoxStartupUpdate.Panel.Controls.Add(checkBoxCheckUpdateOnStartup);
		groupBoxStartupUpdate.Panel.Controls.Add(checkBoxAutoDownloadOnStartup);
		groupBoxStartupUpdate.Panel.Controls.Add(checkBoxAskForRestartOnStartup);
		groupBoxStartupUpdate.Size = new Size(600, 115);
		groupBoxStartupUpdate.TabIndex = 0;
		groupBoxStartupUpdate.Values.Heading = "Startup update";
		// 
		// checkBoxCheckUpdateOnStartup
		// 
		checkBoxCheckUpdateOnStartup.AccessibleDescription = "Check whether an MPCORB.DAT update is available each time the application starts";
		checkBoxCheckUpdateOnStartup.AccessibleName = "Check MPCORB.DAT update on startup";
		checkBoxCheckUpdateOnStartup.AccessibleRole = AccessibleRole.CheckButton;
		checkBoxCheckUpdateOnStartup.Location = new Point(8, 5);
		checkBoxCheckUpdateOnStartup.Name = "checkBoxCheckUpdateOnStartup";
		checkBoxCheckUpdateOnStartup.Size = new Size(236, 20);
		checkBoxCheckUpdateOnStartup.TabIndex = 0;
		checkBoxCheckUpdateOnStartup.ToolTipValues.Description = "Checks for a newer MPCORB.DAT file on the MPC server every time the application starts.";
		checkBoxCheckUpdateOnStartup.ToolTipValues.EnableToolTips = true;
		checkBoxCheckUpdateOnStartup.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		checkBoxCheckUpdateOnStartup.Values.Text = "Check MPCORB.DAT update on startup";
		checkBoxCheckUpdateOnStartup.Enter += Control_Enter;
		checkBoxCheckUpdateOnStartup.Leave += Control_Leave;
		// 
		// checkBoxAutoDownloadOnStartup
		// 
		checkBoxAutoDownloadOnStartup.AccessibleDescription = "Automatically download an MPCORB.DAT update if one is available on startup";
		checkBoxAutoDownloadOnStartup.AccessibleName = "Download automatically the MPCORB.DAT update on startup";
		checkBoxAutoDownloadOnStartup.AccessibleRole = AccessibleRole.CheckButton;
		checkBoxAutoDownloadOnStartup.Location = new Point(8, 32);
		checkBoxAutoDownloadOnStartup.Name = "checkBoxAutoDownloadOnStartup";
		checkBoxAutoDownloadOnStartup.Size = new Size(356, 20);
		checkBoxAutoDownloadOnStartup.TabIndex = 1;
		checkBoxAutoDownloadOnStartup.ToolTipValues.Description = "When checked, a newer MPCORB.DAT is downloaded automatically on startup without user confirmation.";
		checkBoxAutoDownloadOnStartup.ToolTipValues.EnableToolTips = true;
		checkBoxAutoDownloadOnStartup.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		checkBoxAutoDownloadOnStartup.Values.Text = "Download automatically the MPCORB.DAT update on startup";
		checkBoxAutoDownloadOnStartup.Enter += Control_Enter;
		checkBoxAutoDownloadOnStartup.Leave += Control_Leave;
		// 
		// checkBoxAskForRestartOnStartup
		// 
		checkBoxAskForRestartOnStartup.AccessibleDescription = "Ask the user to restart the application after an MPCORB.DAT update on startup";
		checkBoxAskForRestartOnStartup.AccessibleName = "Ask for restart after the MPCORB.DAT update";
		checkBoxAskForRestartOnStartup.AccessibleRole = AccessibleRole.CheckButton;
		checkBoxAskForRestartOnStartup.Location = new Point(8, 59);
		checkBoxAskForRestartOnStartup.Name = "checkBoxAskForRestartOnStartup";
		checkBoxAskForRestartOnStartup.Size = new Size(270, 20);
		checkBoxAskForRestartOnStartup.TabIndex = 2;
		checkBoxAskForRestartOnStartup.ToolTipValues.Description = "When checked, the user is prompted to restart the application after a startup update to reload the new database.";
		checkBoxAskForRestartOnStartup.ToolTipValues.EnableToolTips = true;
		checkBoxAskForRestartOnStartup.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		checkBoxAskForRestartOnStartup.Values.Text = "Ask for restart after the MPCORB.DAT update";
		checkBoxAskForRestartOnStartup.Enter += Control_Enter;
		checkBoxAskForRestartOnStartup.Leave += Control_Leave;
		// 
		// groupBoxBackgroundUpdate
		// 
		groupBoxBackgroundUpdate.AccessibleDescription = "MPCORB.DAT update options for the background update check";
		groupBoxBackgroundUpdate.AccessibleName = "Background update";
		groupBoxBackgroundUpdate.AccessibleRole = AccessibleRole.Grouping;
		groupBoxBackgroundUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		groupBoxBackgroundUpdate.Location = new Point(5, 125);
		// 
		// groupBoxBackgroundUpdate.Panel
		// 
		groupBoxBackgroundUpdate.Panel.Controls.Add(checkBoxCheckUpdateInBackground);
		groupBoxBackgroundUpdate.Panel.Controls.Add(checkBoxAutoDownloadInBackground);
		groupBoxBackgroundUpdate.Panel.Controls.Add(checkBoxAskForRestartInBackground);
		groupBoxBackgroundUpdate.Size = new Size(600, 115);
		groupBoxBackgroundUpdate.TabIndex = 1;
		groupBoxBackgroundUpdate.Values.Heading = "Background update";
		// 
		// checkBoxCheckUpdateInBackground
		// 
		checkBoxCheckUpdateInBackground.AccessibleDescription = "Check for an MPCORB.DAT update every hour while the application is running";
		checkBoxCheckUpdateInBackground.AccessibleName = "Check the MPCORB.DAT update every hour in background";
		checkBoxCheckUpdateInBackground.AccessibleRole = AccessibleRole.CheckButton;
		checkBoxCheckUpdateInBackground.Location = new Point(8, 5);
		checkBoxCheckUpdateInBackground.Name = "checkBoxCheckUpdateInBackground";
		checkBoxCheckUpdateInBackground.Size = new Size(342, 20);
		checkBoxCheckUpdateInBackground.TabIndex = 0;
		checkBoxCheckUpdateInBackground.ToolTipValues.Description = "Silently checks for a newer MPCORB.DAT once per hour while the application is open.";
		checkBoxCheckUpdateInBackground.ToolTipValues.EnableToolTips = true;
		checkBoxCheckUpdateInBackground.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		checkBoxCheckUpdateInBackground.Values.Text = "Check the MPCORB.DAT update every hour in background";
		checkBoxCheckUpdateInBackground.Enter += Control_Enter;
		checkBoxCheckUpdateInBackground.Leave += Control_Leave;
		// 
		// checkBoxAutoDownloadInBackground
		// 
		checkBoxAutoDownloadInBackground.AccessibleDescription = "Automatically download an MPCORB.DAT update if one is found in the background";
		checkBoxAutoDownloadInBackground.AccessibleName = "Download automatically the MPCORB.DAT update in background";
		checkBoxAutoDownloadInBackground.AccessibleRole = AccessibleRole.CheckButton;
		checkBoxAutoDownloadInBackground.Location = new Point(8, 32);
		checkBoxAutoDownloadInBackground.Name = "checkBoxAutoDownloadInBackground";
		checkBoxAutoDownloadInBackground.Size = new Size(379, 20);
		checkBoxAutoDownloadInBackground.TabIndex = 1;
		checkBoxAutoDownloadInBackground.ToolTipValues.Description = "When checked, a newer MPCORB.DAT found in the background is downloaded silently without user confirmation.";
		checkBoxAutoDownloadInBackground.ToolTipValues.EnableToolTips = true;
		checkBoxAutoDownloadInBackground.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		checkBoxAutoDownloadInBackground.Values.Text = "Download automatically the MPCORB.DAT update in background";
		checkBoxAutoDownloadInBackground.Enter += Control_Enter;
		checkBoxAutoDownloadInBackground.Leave += Control_Leave;
		// 
		// checkBoxAskForRestartInBackground
		// 
		checkBoxAskForRestartInBackground.AccessibleDescription = "Ask the user to restart after an MPCORB.DAT background update";
		checkBoxAskForRestartInBackground.AccessibleName = "Ask for restart after the MPCORB.DAT background update";
		checkBoxAskForRestartInBackground.AccessibleRole = AccessibleRole.CheckButton;
		checkBoxAskForRestartInBackground.Location = new Point(8, 59);
		checkBoxAskForRestartInBackground.Name = "checkBoxAskForRestartInBackground";
		checkBoxAskForRestartInBackground.Size = new Size(339, 20);
		checkBoxAskForRestartInBackground.TabIndex = 2;
		checkBoxAskForRestartInBackground.ToolTipValues.Description = "When checked, the user is prompted to restart the application after a background update to reload the new database.";
		checkBoxAskForRestartInBackground.ToolTipValues.EnableToolTips = true;
		checkBoxAskForRestartInBackground.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		checkBoxAskForRestartInBackground.Values.Text = "Ask for restart after the MPCORB.DAT background update";
		checkBoxAskForRestartInBackground.Enter += Control_Enter;
		checkBoxAskForRestartInBackground.Leave += Control_Leave;
		// 
		// groupBoxDownloadOptions
		// 
		groupBoxDownloadOptions.AccessibleDescription = "Advanced options for database file downloads";
		groupBoxDownloadOptions.AccessibleName = "Download options";
		groupBoxDownloadOptions.AccessibleRole = AccessibleRole.Grouping;
		groupBoxDownloadOptions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		groupBoxDownloadOptions.Location = new Point(5, 246);
		// 
		// groupBoxDownloadOptions.Panel
		// 
		groupBoxDownloadOptions.Panel.Controls.Add(labelDownloadTimeout);
		groupBoxDownloadOptions.Panel.Controls.Add(numericUpDownDownloadTimeout);
		groupBoxDownloadOptions.Panel.Controls.Add(labelMaxRetries);
		groupBoxDownloadOptions.Panel.Controls.Add(numericUpDownMaxRetries);
		groupBoxDownloadOptions.Size = new Size(600, 90);
		groupBoxDownloadOptions.TabIndex = 2;
		groupBoxDownloadOptions.Values.Heading = "Download options";
		// 
		// labelDownloadTimeout
		// 
		labelDownloadTimeout.AccessibleDescription = "Maximum time to wait for the database file download to complete";
		labelDownloadTimeout.AccessibleName = "Download timeout in seconds";
		labelDownloadTimeout.AccessibleRole = AccessibleRole.StaticText;
		labelDownloadTimeout.Location = new Point(8, 6);
		labelDownloadTimeout.Name = "labelDownloadTimeout";
		labelDownloadTimeout.Size = new Size(170, 20);
		labelDownloadTimeout.TabIndex = 0;
		labelDownloadTimeout.Values.Text = "Download timeout (seconds):";
		// 
		// numericUpDownDownloadTimeout
		// 
		numericUpDownDownloadTimeout.AccessibleDescription = "Maximum time in seconds to wait for a database download to complete";
		numericUpDownDownloadTimeout.AccessibleName = "Download timeout";
		numericUpDownDownloadTimeout.AccessibleRole = AccessibleRole.SpinButton;
		numericUpDownDownloadTimeout.Location = new Point(210, 3);
		numericUpDownDownloadTimeout.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
		numericUpDownDownloadTimeout.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
		numericUpDownDownloadTimeout.Name = "numericUpDownDownloadTimeout";
		numericUpDownDownloadTimeout.Size = new Size(100, 22);
		numericUpDownDownloadTimeout.TabIndex = 1;
		numericUpDownDownloadTimeout.Value = new decimal(new int[] { 300, 0, 0, 0 });
		numericUpDownDownloadTimeout.Enter += Control_Enter;
		numericUpDownDownloadTimeout.Leave += Control_Leave;
		// 
		// labelMaxRetries
		// 
		labelMaxRetries.AccessibleDescription = "Maximum number of retry attempts if a database download fails";
		labelMaxRetries.AccessibleName = "Maximum retries";
		labelMaxRetries.AccessibleRole = AccessibleRole.StaticText;
		labelMaxRetries.Location = new Point(8, 33);
		labelMaxRetries.Name = "labelMaxRetries";
		labelMaxRetries.Size = new Size(105, 20);
		labelMaxRetries.TabIndex = 2;
		labelMaxRetries.Values.Text = "Maximum retries:";
		// 
		// numericUpDownMaxRetries
		// 
		numericUpDownMaxRetries.AccessibleDescription = "Maximum number of times a failed database download is retried";
		numericUpDownMaxRetries.AccessibleName = "Maximum download retries";
		numericUpDownMaxRetries.AccessibleRole = AccessibleRole.SpinButton;
		numericUpDownMaxRetries.Location = new Point(210, 30);
		numericUpDownMaxRetries.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
		numericUpDownMaxRetries.Name = "numericUpDownMaxRetries";
		numericUpDownMaxRetries.Size = new Size(100, 22);
		numericUpDownMaxRetries.TabIndex = 3;
		numericUpDownMaxRetries.Value = new decimal(new int[] { 3, 0, 0, 0 });
		numericUpDownMaxRetries.Enter += Control_Enter;
		numericUpDownMaxRetries.Leave += Control_Leave;
		// 
		// tabPageAppearance
		// 
		tabPageAppearance.Controls.Add(groupBoxTheme);
		tabPageAppearance.Controls.Add(groupBoxIconSet);
		tabPageAppearance.Location = new Point(4, 24);
		tabPageAppearance.Name = "tabPageAppearance";
		tabPageAppearance.Padding = new Padding(3);
		tabPageAppearance.Size = new Size(612, 397);
		tabPageAppearance.TabIndex = 3;
		tabPageAppearance.Text = "Appearance";
		tabPageAppearance.UseVisualStyleBackColor = true;
		// 
		// groupBoxTheme
		// 
		groupBoxTheme.AccessibleDescription = "Visual theme and color scheme for the application";
		groupBoxTheme.AccessibleName = "Theme";
		groupBoxTheme.AccessibleRole = AccessibleRole.Grouping;
		groupBoxTheme.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		groupBoxTheme.Location = new Point(5, 4);
		// 
		// groupBoxTheme.Panel
		// 
		groupBoxTheme.Panel.Controls.Add(labelTheme);
		groupBoxTheme.Panel.Controls.Add(comboBoxTheme);
		groupBoxTheme.Size = new Size(600, 65);
		groupBoxTheme.TabIndex = 0;
		groupBoxTheme.Values.Heading = "Theme";
		// 
		// labelTheme
		// 
		labelTheme.AccessibleDescription = "Select the visual theme (palette) for the application";
		labelTheme.AccessibleName = "Theme palette";
		labelTheme.AccessibleRole = AccessibleRole.StaticText;
		labelTheme.Location = new Point(8, 6);
		labelTheme.Name = "labelTheme";
		labelTheme.Size = new Size(51, 20);
		labelTheme.TabIndex = 0;
		labelTheme.Values.Text = "Palette:";
		// 
		// comboBoxTheme
		// 
		comboBoxTheme.AccessibleDescription = "Select the visual theme palette for the application";
		comboBoxTheme.AccessibleName = "Theme palette";
		comboBoxTheme.AccessibleRole = AccessibleRole.ComboBox;
		comboBoxTheme.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBoxTheme.FormattingEnabled = true;
		comboBoxTheme.Items.AddRange(new object[] { "Professional System", "Professional Office 2003", "Office 2007 Blue", "Office 2007 Black", "Office 2007 Silver", "Office 2007 White", "Office 2010 Blue", "Office 2010 Black", "Office 2010 Silver", "Office 2010 White", "Office 2013", "Office 2013 White", "Microsoft 365 Blue", "Microsoft 365 Black", "Microsoft 365 Silver", "Microsoft 365 White", "Sparkle Blue", "Sparkle Red", "Sparkle Orange" });
		comboBoxTheme.Location = new Point(75, 3);
		comboBoxTheme.Name = "comboBoxTheme";
		comboBoxTheme.Size = new Size(450, 23);
		comboBoxTheme.TabIndex = 1;
		comboBoxTheme.Enter += Control_Enter;
		comboBoxTheme.Leave += Control_Leave;
		// 
		// groupBoxIconSet
		// 
		groupBoxIconSet.AccessibleDescription = "Choose the icon set used for toolbar and menu buttons";
		groupBoxIconSet.AccessibleName = "Icon set";
		groupBoxIconSet.AccessibleRole = AccessibleRole.Grouping;
		groupBoxIconSet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		groupBoxIconSet.Location = new Point(5, 75);
		// 
		// groupBoxIconSet.Panel
		// 
		groupBoxIconSet.Panel.Controls.Add(radioButtonIconsFatcow);
		groupBoxIconSet.Panel.Controls.Add(radioButtonIconsSilk);
		groupBoxIconSet.Panel.Controls.Add(radioButtonIconsFugue);
		groupBoxIconSet.Size = new Size(600, 115);
		groupBoxIconSet.TabIndex = 1;
		groupBoxIconSet.Values.Heading = "Icon set";
		// 
		// radioButtonIconsFatcow
		// 
		radioButtonIconsFatcow.AccessibleDescription = "Use the FatCow icon set for all toolbar and menu icons";
		radioButtonIconsFatcow.AccessibleName = "FatCow icons";
		radioButtonIconsFatcow.AccessibleRole = AccessibleRole.RadioButton;
		radioButtonIconsFatcow.Checked = true;
		radioButtonIconsFatcow.Location = new Point(8, 5);
		radioButtonIconsFatcow.Name = "radioButtonIconsFatcow";
		radioButtonIconsFatcow.Size = new Size(95, 20);
		radioButtonIconsFatcow.TabIndex = 0;
		radioButtonIconsFatcow.ToolTipValues.Description = "Use the FatCow 16 px icon set for all application icons.";
		radioButtonIconsFatcow.ToolTipValues.EnableToolTips = true;
		radioButtonIconsFatcow.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		radioButtonIconsFatcow.Values.Text = "FatCow Icons";
		radioButtonIconsFatcow.Enter += Control_Enter;
		radioButtonIconsFatcow.Leave += Control_Leave;
		// 
		// radioButtonIconsSilk
		// 
		radioButtonIconsSilk.AccessibleDescription = "Use the Silk icon set for all toolbar and menu icons";
		radioButtonIconsSilk.AccessibleName = "Silk icons";
		radioButtonIconsSilk.AccessibleRole = AccessibleRole.RadioButton;
		radioButtonIconsSilk.Location = new Point(8, 32);
		radioButtonIconsSilk.Name = "radioButtonIconsSilk";
		radioButtonIconsSilk.Size = new Size(73, 20);
		radioButtonIconsSilk.TabIndex = 1;
		radioButtonIconsSilk.ToolTipValues.Description = "Use the Silk 16 px icon set for all application icons.";
		radioButtonIconsSilk.ToolTipValues.EnableToolTips = true;
		radioButtonIconsSilk.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		radioButtonIconsSilk.Values.Text = "Silk Icons";
		radioButtonIconsSilk.Enter += Control_Enter;
		radioButtonIconsSilk.Leave += Control_Leave;
		// 
		// radioButtonIconsFugue
		// 
		radioButtonIconsFugue.AccessibleDescription = "Use the Fugue icon set for all toolbar and menu icons";
		radioButtonIconsFugue.AccessibleName = "Fugue icons";
		radioButtonIconsFugue.AccessibleRole = AccessibleRole.RadioButton;
		radioButtonIconsFugue.Location = new Point(8, 59);
		radioButtonIconsFugue.Name = "radioButtonIconsFugue";
		radioButtonIconsFugue.Size = new Size(88, 20);
		radioButtonIconsFugue.TabIndex = 2;
		radioButtonIconsFugue.ToolTipValues.Description = "Use the Fugue 16 px icon set for all application icons.";
		radioButtonIconsFugue.ToolTipValues.EnableToolTips = true;
		radioButtonIconsFugue.ToolTipValues.Image = FatcowIcons16px.fatcow_information_16px;
		radioButtonIconsFugue.Values.Text = "Fugue Icons";
		radioButtonIconsFugue.Enter += Control_Enter;
		radioButtonIconsFugue.Leave += Control_Leave;
		// 
		// kryptonToolStripIcons
		// 
		kryptonToolStripIcons.AccessibleDescription = "Toolbar of main functions";
		kryptonToolStripIcons.AccessibleName = "Toolbar of main functions";
		kryptonToolStripIcons.AccessibleRole = AccessibleRole.ToolBar;
		kryptonToolStripIcons.AllowClickThrough = true;
		kryptonToolStripIcons.AllowItemReorder = true;
		kryptonToolStripIcons.Dock = DockStyle.None;
		kryptonToolStripIcons.Font = new Font("Segoe UI", 9F);
		kryptonToolStripIcons.Items.AddRange(new ToolStripItem[] { toolStripButtonSave, toolStripButtonCancel, toolStripSeparator1, toolStripButtonLoadDefaultSettings });
		kryptonToolStripIcons.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
		kryptonToolStripIcons.Location = new Point(0, 0);
		kryptonToolStripIcons.Name = "kryptonToolStripIcons";
		kryptonToolStripIcons.Size = new Size(620, 25);
		kryptonToolStripIcons.Stretch = true;
		kryptonToolStripIcons.TabIndex = 0;
		kryptonToolStripIcons.TabStop = true;
		kryptonToolStripIcons.Text = "Toolbar of main functions";
		// 
		// toolStripButtonSave
		// 
		toolStripButtonSave.AccessibleDescription = "Saves the settings and closes the dialog";
		toolStripButtonSave.AccessibleName = "Save";
		toolStripButtonSave.AccessibleRole = AccessibleRole.PushButton;
		toolStripButtonSave.DoubleClickEnabled = true;
		toolStripButtonSave.Image = FatcowIcons16px.fatcow_diskette_16px;
		toolStripButtonSave.ImageTransparentColor = Color.Magenta;
		toolStripButtonSave.Name = "toolStripButtonSave";
		toolStripButtonSave.Size = new Size(51, 22);
		toolStripButtonSave.Text = "Save";
		toolStripButtonSave.ToolTipText = "Save the settings";
		toolStripButtonSave.Click += ToolStripButtonSave_Click;
		toolStripButtonSave.MouseEnter += Control_Enter;
		toolStripButtonSave.MouseLeave += Control_Leave;
		// 
		// toolStripButtonCancel
		// 
		toolStripButtonCancel.AccessibleDescription = "Discards any changes and closes the dialog";
		toolStripButtonCancel.AccessibleName = "Cancel";
		toolStripButtonCancel.AccessibleRole = AccessibleRole.PushButton;
		toolStripButtonCancel.DoubleClickEnabled = true;
		toolStripButtonCancel.Image = FatcowIcons16px.fatcow_cancel_16px;
		toolStripButtonCancel.ImageTransparentColor = Color.Magenta;
		toolStripButtonCancel.Name = "toolStripButtonCancel";
		toolStripButtonCancel.Size = new Size(63, 22);
		toolStripButtonCancel.Text = "Cancel";
		toolStripButtonCancel.ToolTipText = "Cancel the settings";
		toolStripButtonCancel.Click += ToolStripButtonCancel_Click;
		toolStripButtonCancel.MouseEnter += Control_Enter;
		toolStripButtonCancel.MouseLeave += Control_Leave;
		// 
		// toolStripSeparator1
		// 
		toolStripSeparator1.Name = "toolStripSeparator1";
		toolStripSeparator1.Size = new Size(6, 25);
		// 
		// toolStripButtonLoadDefaultSettings
		// 
		toolStripButtonLoadDefaultSettings.AccessibleDescription = "Resets all settings to their default values";
		toolStripButtonLoadDefaultSettings.AccessibleName = "Default settings";
		toolStripButtonLoadDefaultSettings.AccessibleRole = AccessibleRole.PushButton;
		toolStripButtonLoadDefaultSettings.DoubleClickEnabled = true;
		toolStripButtonLoadDefaultSettings.Image = FatcowIcons16px.fatcow_cog_16px;
		toolStripButtonLoadDefaultSettings.ImageTransparentColor = Color.Magenta;
		toolStripButtonLoadDefaultSettings.Name = "toolStripButtonLoadDefaultSettings";
		toolStripButtonLoadDefaultSettings.Size = new Size(109, 22);
		toolStripButtonLoadDefaultSettings.Text = "Default settings";
		toolStripButtonLoadDefaultSettings.ToolTipText = "Load default settings";
		toolStripButtonLoadDefaultSettings.Click += ToolStripButtonLoadDefaultSettings_Click;
		toolStripButtonLoadDefaultSettings.MouseEnter += Control_Enter;
		toolStripButtonLoadDefaultSettings.MouseLeave += Control_Leave;
		// 
		// toolStripContainerSettings
		// 
		// 
		// toolStripContainerSettings.ContentPanel
		// 
		toolStripContainerSettings.ContentPanel.Controls.Add(kryptonPanelMain);
		toolStripContainerSettings.ContentPanel.Margin = new Padding(4, 3, 4, 3);
		toolStripContainerSettings.ContentPanel.Size = new Size(620, 425);
		toolStripContainerSettings.Dock = DockStyle.Fill;
		toolStripContainerSettings.Location = new Point(0, 0);
		toolStripContainerSettings.Name = "toolStripContainerSettings";
		toolStripContainerSettings.Size = new Size(620, 450);
		toolStripContainerSettings.TabIndex = 0;
		toolStripContainerSettings.Text = "Settings";
		// 
		// toolStripContainerSettings.TopToolStripPanel
		// 
		toolStripContainerSettings.TopToolStripPanel.Controls.Add(kryptonToolStripIcons);
		// 
		// kryptonPanelMain
		// 
		kryptonPanelMain.AccessibleDescription = "Groups the settings";
		kryptonPanelMain.AccessibleName = "Settings panel";
		kryptonPanelMain.AccessibleRole = AccessibleRole.Pane;
		kryptonPanelMain.AutoScroll = true;
		kryptonPanelMain.Controls.Add(tabControlSettings);
		kryptonPanelMain.Dock = DockStyle.Fill;
		kryptonPanelMain.Location = new Point(0, 0);
		kryptonPanelMain.Name = "kryptonPanelMain";
		kryptonPanelMain.PanelBackStyle = PaletteBackStyle.FormMain;
		kryptonPanelMain.Size = new Size(620, 425);
		kryptonPanelMain.TabIndex = 0;
		kryptonPanelMain.TabStop = true;
		// 
		// kryptonStatusStrip
		// 
		kryptonStatusStrip.AccessibleDescription = "Shows information about the focused control";
		kryptonStatusStrip.AccessibleName = "Status bar";
		kryptonStatusStrip.AccessibleRole = AccessibleRole.StatusBar;
		kryptonStatusStrip.AllowClickThrough = true;
		kryptonStatusStrip.AllowItemReorder = true;
		kryptonStatusStrip.ContextMenuStrip = contextMenuShowControlsInStatusBar;
		kryptonStatusStrip.Font = new Font("Segoe UI", 9F);
		kryptonStatusStrip.Items.AddRange(new ToolStripItem[] { labelInformation });
		kryptonStatusStrip.Location = new Point(0, 428);
		kryptonStatusStrip.Name = "kryptonStatusStrip";
		kryptonStatusStrip.Padding = new Padding(1, 0, 16, 0);
		kryptonStatusStrip.RenderMode = ToolStripRenderMode.ManagerRenderMode;
		kryptonStatusStrip.ShowItemToolTips = true;
		kryptonStatusStrip.Size = new Size(620, 22);
		kryptonStatusStrip.SizingGrip = false;
		kryptonStatusStrip.TabIndex = 1;
		kryptonStatusStrip.TabStop = true;
		kryptonStatusStrip.Text = "Status bar";
		// 
		// contextMenuShowControlsInStatusBar
		// 
		contextMenuShowControlsInStatusBar.AccessibleDescription = "Shows the context menu for the visibility of controls in the status bar";
		contextMenuShowControlsInStatusBar.AccessibleName = "Context menu for the visibility of controls in the status bar";
		contextMenuShowControlsInStatusBar.AccessibleRole = AccessibleRole.MenuPopup;
		contextMenuShowControlsInStatusBar.AllowClickThrough = true;
		contextMenuShowControlsInStatusBar.Font = new Font("Segoe UI", 9F);
		contextMenuShowControlsInStatusBar.Items.AddRange(new ToolStripItem[] { toolStripMenuItemShowInformationLabel });
		contextMenuShowControlsInStatusBar.Name = "contextMenuStrip";
		contextMenuShowControlsInStatusBar.Size = new Size(198, 26);
		contextMenuShowControlsInStatusBar.TabStop = true;
		contextMenuShowControlsInStatusBar.Text = "Show controls in status bar";
		contextMenuShowControlsInStatusBar.MouseEnter += Control_Enter;
		contextMenuShowControlsInStatusBar.MouseLeave += Control_Leave;
		// 
		// toolStripMenuItemShowInformationLabel
		// 
		toolStripMenuItemShowInformationLabel.AccessibleDescription = "Determines whether the information label is visible or hidden";
		toolStripMenuItemShowInformationLabel.AccessibleName = "Information label";
		toolStripMenuItemShowInformationLabel.AccessibleRole = AccessibleRole.MenuItem;
		toolStripMenuItemShowInformationLabel.AutoToolTip = true;
		toolStripMenuItemShowInformationLabel.Checked = true;
		toolStripMenuItemShowInformationLabel.CheckOnClick = true;
		toolStripMenuItemShowInformationLabel.CheckState = CheckState.Checked;
		toolStripMenuItemShowInformationLabel.Name = "toolStripMenuItemShowInformationLabel";
		toolStripMenuItemShowInformationLabel.ShortcutKeyDisplayString = "";
		toolStripMenuItemShowInformationLabel.Size = new Size(197, 22);
		toolStripMenuItemShowInformationLabel.Text = "Show &information label";
		toolStripMenuItemShowInformationLabel.Click += ToolStripMenuItemShowInformationLabel_Click;
		toolStripMenuItemShowInformationLabel.MouseEnter += Control_Enter;
		toolStripMenuItemShowInformationLabel.MouseLeave += Control_Leave;
		// 
		// labelInformation
		// 
		labelInformation.AccessibleDescription = "Shows information about the focused control";
		labelInformation.AccessibleName = "Information";
		labelInformation.AccessibleRole = AccessibleRole.StaticText;
		labelInformation.AutoToolTip = true;
		labelInformation.Image = FatcowIcons16px.fatcow_lightbulb_16px;
		labelInformation.Name = "labelInformation";
		labelInformation.Size = new Size(144, 17);
		labelInformation.Text = "some information here";
		// 
		// kryptonManager
		// 
		kryptonManager.GlobalPaletteMode = PaletteMode.Global;
		// 
		// SettingsForm
		// 
		AccessibleDescription = "Configure application settings including window behavior, navigation preferences, database update options, and visual appearance.";
		AccessibleName = "Settings";
		AccessibleRole = AccessibleRole.Dialog;
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(620, 450);
		Controls.Add(kryptonStatusStrip);
		Controls.Add(toolStripContainerSettings);
		Icon = (Icon)resources.GetObject("$this.Icon");
		Margin = new Padding(4, 3, 4, 3);
		Name = "SettingsForm";
		StartPosition = FormStartPosition.CenterScreen;
		Text = "Settings";
		FormClosing += SettingsForm_FormClosing;
		Load += SettingsForm_Load;
		tabControlSettings.ResumeLayout(false);
		tabPageGeneral.ResumeLayout(false);
		((ISupportInitialize)groupBoxApplicationBehavior.Panel).EndInit();
		groupBoxApplicationBehavior.Panel.ResumeLayout(false);
		groupBoxApplicationBehavior.Panel.PerformLayout();
		((ISupportInitialize)groupBoxApplicationBehavior).EndInit();
		groupBoxApplicationBehavior.ResumeLayout(false);
		((ISupportInitialize)groupBoxInteraction.Panel).EndInit();
		groupBoxInteraction.Panel.ResumeLayout(false);
		groupBoxInteraction.Panel.PerformLayout();
		((ISupportInitialize)groupBoxInteraction).EndInit();
		groupBoxInteraction.ResumeLayout(false);
		tabPageNavigator.ResumeLayout(false);
		((ISupportInitialize)groupBoxStartingPosition.Panel).EndInit();
		groupBoxStartingPosition.Panel.ResumeLayout(false);
		groupBoxStartingPosition.Panel.PerformLayout();
		((ISupportInitialize)groupBoxStartingPosition).EndInit();
		groupBoxStartingPosition.ResumeLayout(false);
		((ISupportInitialize)groupBoxNavigationStep.Panel).EndInit();
		groupBoxNavigationStep.Panel.ResumeLayout(false);
		groupBoxNavigationStep.Panel.PerformLayout();
		((ISupportInitialize)groupBoxNavigationStep).EndInit();
		groupBoxNavigationStep.ResumeLayout(false);
		tabPageDatabaseUpdate.ResumeLayout(false);
		((ISupportInitialize)groupBoxStartupUpdate.Panel).EndInit();
		groupBoxStartupUpdate.Panel.ResumeLayout(false);
		groupBoxStartupUpdate.Panel.PerformLayout();
		((ISupportInitialize)groupBoxStartupUpdate).EndInit();
		groupBoxStartupUpdate.ResumeLayout(false);
		((ISupportInitialize)groupBoxBackgroundUpdate.Panel).EndInit();
		groupBoxBackgroundUpdate.Panel.ResumeLayout(false);
		groupBoxBackgroundUpdate.Panel.PerformLayout();
		((ISupportInitialize)groupBoxBackgroundUpdate).EndInit();
		groupBoxBackgroundUpdate.ResumeLayout(false);
		((ISupportInitialize)groupBoxDownloadOptions.Panel).EndInit();
		groupBoxDownloadOptions.Panel.ResumeLayout(false);
		groupBoxDownloadOptions.Panel.PerformLayout();
		((ISupportInitialize)groupBoxDownloadOptions).EndInit();
		groupBoxDownloadOptions.ResumeLayout(false);
		tabPageAppearance.ResumeLayout(false);
		((ISupportInitialize)groupBoxTheme.Panel).EndInit();
		groupBoxTheme.Panel.ResumeLayout(false);
		groupBoxTheme.Panel.PerformLayout();
		((ISupportInitialize)groupBoxTheme).EndInit();
		groupBoxTheme.ResumeLayout(false);
		((ISupportInitialize)groupBoxIconSet.Panel).EndInit();
		groupBoxIconSet.Panel.ResumeLayout(false);
		groupBoxIconSet.Panel.PerformLayout();
		((ISupportInitialize)groupBoxIconSet).EndInit();
		groupBoxIconSet.ResumeLayout(false);
		kryptonToolStripIcons.ResumeLayout(false);
		kryptonToolStripIcons.PerformLayout();
		toolStripContainerSettings.ContentPanel.ResumeLayout(false);
		toolStripContainerSettings.TopToolStripPanel.ResumeLayout(false);
		toolStripContainerSettings.TopToolStripPanel.PerformLayout();
		toolStripContainerSettings.ResumeLayout(false);
		toolStripContainerSettings.PerformLayout();
		((ISupportInitialize)kryptonPanelMain).EndInit();
		kryptonPanelMain.ResumeLayout(false);
		kryptonStatusStrip.ResumeLayout(false);
		kryptonStatusStrip.PerformLayout();
		contextMenuShowControlsInStatusBar.ResumeLayout(false);
		ResumeLayout(false);
		PerformLayout();
	}

	#endregion

	// Tab control and pages
	private TabControl tabControlSettings;
	private TabPage tabPageGeneral;
	private TabPage tabPageNavigator;
	private TabPage tabPageDatabaseUpdate;
	private TabPage tabPageAppearance;

	// General tab controls
	private KryptonGroupBox groupBoxApplicationBehavior;
	private KryptonCheckBox checkBoxStayAlwaysOnTop;
	private KryptonCheckBox checkBoxShowSplashScreen;
	private KryptonCheckBox checkBoxConfirmBeforeExit;
	private KryptonGroupBox groupBoxInteraction;
	private KryptonCheckBox checkBoxCopyToClipboardOnDoubleClick;
	private KryptonCheckBox checkBoxLinkToTerminology;

	// Navigator tab controls
	private KryptonGroupBox groupBoxStartingPosition;
	private KryptonRadioButton radioButtonStartFirst;
	private KryptonRadioButton radioButtonStartLast;
	private KryptonRadioButton radioButtonStartLastUsed;
	private KryptonRadioButton radioButtonStartRandom;
	private KryptonRadioButton radioButtonStartSpecific;
	private KryptonLabel labelStartSpecificItem;
	private KryptonNumericUpDown numericUpDownStartSpecificItem;
	private KryptonGroupBox groupBoxNavigationStep;
	private KryptonLabel labelStepSize;
	private KryptonNumericUpDown numericUpDownStepSize;

	// Database Update tab controls
	private KryptonGroupBox groupBoxStartupUpdate;
	private KryptonCheckBox checkBoxCheckUpdateOnStartup;
	private KryptonCheckBox checkBoxAutoDownloadOnStartup;
	private KryptonCheckBox checkBoxAskForRestartOnStartup;
	private KryptonGroupBox groupBoxBackgroundUpdate;
	private KryptonCheckBox checkBoxCheckUpdateInBackground;
	private KryptonCheckBox checkBoxAutoDownloadInBackground;
	private KryptonCheckBox checkBoxAskForRestartInBackground;
	private KryptonGroupBox groupBoxDownloadOptions;
	private KryptonLabel labelDownloadTimeout;
	private KryptonNumericUpDown numericUpDownDownloadTimeout;
	private KryptonLabel labelMaxRetries;
	private KryptonNumericUpDown numericUpDownMaxRetries;

	// Appearance tab controls
	private KryptonGroupBox groupBoxTheme;
	private KryptonLabel labelTheme;
	private ComboBox comboBoxTheme;
	private KryptonGroupBox groupBoxIconSet;
	private KryptonRadioButton radioButtonIconsFatcow;
	private KryptonRadioButton radioButtonIconsSilk;
	private KryptonRadioButton radioButtonIconsFugue;

	// Shared layout controls
	private KryptonToolStrip kryptonToolStripIcons;
	private ToolStripButton toolStripButtonSave;
	private ToolStripButton toolStripButtonCancel;
	private ToolStripSeparator toolStripSeparator1;
	private ToolStripButton toolStripButtonLoadDefaultSettings;
	private ToolStripContainer toolStripContainerSettings;
	private KryptonPanel kryptonPanelMain;
	private KryptonStatusStrip kryptonStatusStrip;
	private ToolStripStatusLabel labelInformation;
	private KryptonManager kryptonManager;
	private ContextMenuStrip contextMenuShowControlsInStatusBar;
	private ToolStripMenuItem toolStripMenuItemShowInformationLabel;
}
