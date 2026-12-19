/*
 * File:        AngleMeasureConversionForm.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Converts between angle and time measure.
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

namespace Planetoid_DB.Forms;

/// <summary>Converts between angle and time measure.</summary>
[DebuggerDisplay(value: $"{{{nameof(DebuggerDisplay)},nq}}")]
internal partial class AngleMeasureConversionForm : BaseKryptonForm
{
	#region Fields

	/// <summary>NLog logger instance for the class.</summary>
	/// <remarks>This logger is used to log messages for the form.</remarks>
	private static readonly Logger logger = LogManager.GetCurrentClassLogger();

	// Prevents the infinite loop from being triggered
	private bool isUpdating;

	#endregion

	#region Protected override properties

	/// <summary>Gets the status label to be used for displaying information.</summary>
	/// <remarks>Derived classes should override this property to provide the specific label.</remarks>
	protected override ToolStripStatusLabel? StatusLabel => labelInformation;

	#endregion

	#region Constructor

	/// <summary>Initializes a new instance of the <see cref="AngleMeasureConversionForm"/> class.</summary>
	/// <remarks>This constructor initializes the form components.</remarks>
	public AngleMeasureConversionForm()
	{
		// Log the initialization of the form for debugging purposes
		logger.Info(message: "Initializing AngleMeasureConversionForm...");
		// Initialize the form components
		InitializeComponent();
		// Log that the form has been initialized successfully
		logger.Info(message: "AngleMeasureConversionForm initialized successfully.");
	}

	#endregion

	#region Helper methodes

	/// <summary>Gets a short debugger display string for this instance.</summary>
	/// <returns>A string representation of the current instance for use in the debugger.</returns>
	/// <remarks>This property is used to provide a visual representation of the object in the debugger.</remarks>
	private string DebuggerDisplay => ToString() ?? string.Empty;

	#endregion

	#region Form event handlers

	/// <summary>Handles the Load event of the form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	private void AngleMeasureConversionForm_Load(object sender, EventArgs e)
	{
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Log the form load event for debugging purposes
		logger.Info(message: "AngleMeasureConversionForm loaded.");
		// Play the open sound in the background to indicate that the form has been opened
		AudioPlayback.PlayOpenSound();
		// Clear the status bar
		ClearStatusBar(label: labelInformation);
	}

	/// <summary>Handles the FormClosing event: cancels a running calculation and releases the information.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="FormClosingEventArgs"/> instance that contains the event data.</param>
	/// <remarks>If a calculation is running, it is canceled and the form will close after the checking stops. If no checking is running, the it is disposed.</remarks>
	private void AngleMeasureConversionForm_FormClosing(object sender, FormClosingEventArgs e)
	{
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Log the form closing event for debugging purposes
		logger.Info(message: "AngleMeasureConversionForm is closing.");
		// Play the open sound in the background to indicate that the form is closing
		AudioPlayback.PlayCloseSound();
	}

	#endregion

	#region Click event handlers

	/// <summary>Shows or hides the information label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void ShowInformationLabel_Click(object sender, EventArgs e)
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

	#region Leave-as-Calculate event handlers

	/// <summary>Updates the rectascension values in decimal and sexagesimal time and angle formats.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void RectascensionFromTimeMeasureSexagesimal_Calculate(object sender, EventArgs e)
	{
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (isUpdating)
		{
			return;
		}
		try
		{
			isUpdating = true;

			if (numericUpDownRectascensionTimeMeasureSexagesimalHour.Value >= 24)
			{
				numericUpDownRectascensionTimeMeasureSexagesimalMinute.Value = 0;
				numericUpDownRectascensionTimeMeasureSexagesimalSecond.Value = 0;
			}

			numericUpDownRectascensionTimeMeasureDecimalHour.Value = MeasureConverter.SexagesimalTimeToDecimalTime(time: new SexagesimalTime<decimal>(
						Hours: (int)numericUpDownRectascensionTimeMeasureSexagesimalHour.Value,
						Minutes: (int)numericUpDownRectascensionTimeMeasureSexagesimalMinute.Value,
						Seconds: numericUpDownRectascensionTimeMeasureSexagesimalSecond.Value));

			SexagesimalTime<double> sexagesimalTime = new(
				Hours: (int)numericUpDownRectascensionTimeMeasureSexagesimalHour.Value,
				Minutes: (int)numericUpDownRectascensionTimeMeasureSexagesimalMinute.Value,
				Seconds: (double)numericUpDownRectascensionTimeMeasureSexagesimalSecond.Value);

			numericUpDownRectascensionAngleMeasureSexagesimalDegree.Value = MeasureConverter.SexagesimalTimeToSexagesimalAngle(time: sexagesimalTime).Degrees;
			numericUpDownRectascensionAngleMeasureSexagesimalMinute.Value = MeasureConverter.SexagesimalTimeToSexagesimalAngle(time: sexagesimalTime).Minutes;
			numericUpDownRectascensionAngleMeasureSexagesimalSecond.Value = (decimal)MeasureConverter.SexagesimalTimeToSexagesimalAngle(time: sexagesimalTime).Seconds;

			numericUpDownRectascensionAngleMeasureDecimalDegree.Value = MeasureConverter.SexagesimalTimeToDecimalAngle(time: new SexagesimalTime<decimal>(
				Hours: (int)numericUpDownRectascensionTimeMeasureSexagesimalHour.Value,
				Minutes: (int)numericUpDownRectascensionTimeMeasureSexagesimalMinute.Value,
				Seconds: numericUpDownRectascensionTimeMeasureSexagesimalSecond.Value));
		}
		finally
		{
			isUpdating = false;
		}
	}

	/// <summary>Converts the entered sexagesimal right ascension angle to decimal degrees and sexagesimal and decimal time.</summary>
	/// <remarks>When the angle is 360 degrees or greater, the minutes and seconds are reset to zero.</remarks>
	/// <param name="sender">The object that raised the event.</param>
	/// <param name="e">The event data.</param>
	private void RectascensionFromAngleMeasureSexagesimal_Calculate(object sender, EventArgs e)
	{
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (isUpdating)
		{
			return;
		}
		try
		{
			isUpdating = true;

			if (numericUpDownRectascensionAngleMeasureSexagesimalDegree.Value >= 360)
			{
				numericUpDownRectascensionAngleMeasureSexagesimalMinute.Value = 0;
				numericUpDownRectascensionAngleMeasureSexagesimalSecond.Value = 0;
			}

			SexagesimalAngle<double> sexagesimalAngle = new(
				Degrees: (int)numericUpDownRectascensionAngleMeasureSexagesimalDegree.Value,
				Minutes: (int)numericUpDownRectascensionAngleMeasureSexagesimalMinute.Value,
				Seconds: (double)numericUpDownRectascensionAngleMeasureSexagesimalSecond.Value);

			SexagesimalAngle<decimal> sexagesimalAngleDecimal = new(
				Degrees: (int)numericUpDownRectascensionAngleMeasureSexagesimalDegree.Value,
				Minutes: (int)numericUpDownRectascensionAngleMeasureSexagesimalMinute.Value,
				Seconds: numericUpDownRectascensionAngleMeasureSexagesimalSecond.Value);

			numericUpDownRectascensionAngleMeasureDecimalDegree.Value = MeasureConverter.SexagesimalAngleToDecimalAngle(angle: sexagesimalAngleDecimal);

			SexagesimalTime<double> sexagesimalTime = MeasureConverter.SexagesimalAngleToSexagesimalTime(angle: sexagesimalAngle);

			numericUpDownRectascensionTimeMeasureSexagesimalHour.Value = sexagesimalTime.Hours;
			numericUpDownRectascensionTimeMeasureSexagesimalMinute.Value = sexagesimalTime.Minutes;
			numericUpDownRectascensionTimeMeasureSexagesimalSecond.Value = (decimal)sexagesimalTime.Seconds;

			numericUpDownRectascensionTimeMeasureDecimalHour.Value = MeasureConverter.SexagesimalAngleToDecimalTime(angle: sexagesimalAngleDecimal);
		}
		finally
		{
			isUpdating = false;
		}
	}

	/// <summary>Converts decimal-hour right ascension to sexagesimal time, sexagesimal angle, and decimal degrees.</summary>
	/// <remarks>Updates are skipped while another conversion is in progress.</remarks>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The event data.</param>
	private void RectascensionFromTimeMeasureDecimal_Calculate(object sender, EventArgs e)
	{
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (isUpdating)
		{
			return;
		}
		try
		{
			isUpdating = true;
			decimal decimalHours = numericUpDownRectascensionTimeMeasureDecimalHour.Value;

			SexagesimalTime<decimal> sexagesimalTime = MeasureConverter.DecimalTimeToSexagesimalTime(decimalHours: decimalHours);

			numericUpDownRectascensionTimeMeasureSexagesimalHour.Value = sexagesimalTime.Hours;
			numericUpDownRectascensionTimeMeasureSexagesimalMinute.Value = sexagesimalTime.Minutes;
			numericUpDownRectascensionTimeMeasureSexagesimalSecond.Value = sexagesimalTime.Seconds;

			SexagesimalAngle<double> sexagesimalAngle = MeasureConverter.DecimalTimeToSexagesimalAngle(decimalHours: (double)decimalHours);

			numericUpDownRectascensionAngleMeasureSexagesimalDegree.Value = sexagesimalAngle.Degrees;
			numericUpDownRectascensionAngleMeasureSexagesimalMinute.Value = sexagesimalAngle.Minutes;
			numericUpDownRectascensionAngleMeasureSexagesimalSecond.Value = (decimal)sexagesimalAngle.Seconds;

			numericUpDownRectascensionAngleMeasureDecimalDegree.Value = MeasureConverter.DecimalTimeToDecimalAngle(decimalHours: decimalHours);
		}
		finally
		{
			isUpdating = false;
		}
	}

	/// <summary>Converts the decimal angle measure of the right ascension to sexagesimal angle and time measures.</summary>
	/// <remarks>Does not update the corresponding controls while another update is in progress.</remarks>
	/// <param name="sender">The object that raised the event.</param>
	/// <param name="e">The event data.</param>
	private void RectascensionFromAngleMeasureDecimal_Calculate(object sender, EventArgs e)
	{
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (isUpdating)
		{
			return;
		}
		try
		{
			isUpdating = true;
			decimal decimalDegrees = numericUpDownRectascensionAngleMeasureDecimalDegree.Value;

			SexagesimalAngle<decimal> sexagesimalAngle = MeasureConverter.DecimalAngleToSexagesimalAngle(decimalDegrees: decimalDegrees);

			numericUpDownRectascensionAngleMeasureSexagesimalDegree.Value = sexagesimalAngle.Degrees;
			numericUpDownRectascensionAngleMeasureSexagesimalMinute.Value = sexagesimalAngle.Minutes;
			numericUpDownRectascensionAngleMeasureSexagesimalSecond.Value = sexagesimalAngle.Seconds;

			numericUpDownRectascensionTimeMeasureDecimalHour.Value = MeasureConverter.DecimalAngleToDecimalTime(decimalDegrees: decimalDegrees);

			SexagesimalTime<double> sexagesimalTime = MeasureConverter.DecimalAngleToSexagesimalTime(decimalDegrees: (double)decimalDegrees);

			numericUpDownRectascensionTimeMeasureSexagesimalHour.Value = sexagesimalTime.Hours;
			numericUpDownRectascensionTimeMeasureSexagesimalMinute.Value = sexagesimalTime.Minutes;
			numericUpDownRectascensionTimeMeasureSexagesimalSecond.Value = (decimal)sexagesimalTime.Seconds;
		}
		finally
		{
			isUpdating = false;
		}
	}

	/// <summary>Converts the sexagesimal declination angle to decimal degrees and updates the decimal-degree value.</summary>
	/// <remarks>Calculation is skipped while an update is already in progress.</remarks>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void DeclinationFromAngleMeasureSexagesimal_Calculate(object sender, EventArgs e)
	{
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (isUpdating)
		{
			return;
		}
		try
		{
			isUpdating = true;
			SexagesimalAngle<decimal> sexagesimalAngle = new(
				Degrees: (int)numericUpDownDeclinationAngleMeasureSexagesimalDegree.Value,
				Minutes: (int)numericUpDownDeclinationAngleMeasureSexagesimalArcMinute.Value,
				Seconds: numericUpDownDeclinationAngleMeasureSexagesimalArcSecond.Value);

			numericUpDownDeclinationAngleMeasureDecimalDegree.Value = MeasureConverter.SexagesimalAngleToDecimalAngle(angle: sexagesimalAngle);
		}
		finally
		{
			isUpdating = false;
		}
	}

	/// <summary>Converts the decimal declination angle to sexagesimal degrees, arcminutes, and arcseconds.</summary>
	/// <remarks>Updates are skipped while another update is in progress.</remarks>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void DeclinationFromAngleMeasureDecimal_Calculate(object sender, EventArgs e)
	{
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		if (isUpdating)
		{
			return;
		}
		try
		{
			isUpdating = true;
			decimal decimalDegrees = numericUpDownDeclinationAngleMeasureDecimalDegree.Value;

			SexagesimalAngle<decimal> sexagesimalAngle = MeasureConverter.DecimalAngleToSexagesimalAngle(decimalDegrees: decimalDegrees);

			numericUpDownDeclinationAngleMeasureSexagesimalDegree.Value = sexagesimalAngle.Degrees;
			numericUpDownDeclinationAngleMeasureSexagesimalArcMinute.Value = sexagesimalAngle.Minutes;
			numericUpDownDeclinationAngleMeasureSexagesimalArcSecond.Value = sexagesimalAngle.Seconds;
		}
		finally
		{
			isUpdating = false;
		}
	}

	#endregion
}
