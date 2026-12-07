/*
 * File:        PlanetaryInformationForm.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Represents a form that displays orbital and physical properties of the eight planets of the Solar System.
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

using System.Diagnostics;
using System.Globalization;

namespace Planetoid_DB.Forms;

/// <summary>Represents a form that displays orbital and physical properties of the eight planets of the Solar System.</summary>
/// <remarks>The form provides a <see cref="KryptonListView"/> with one column per planet and one row per property. Column headers can be clicked to toggle ascending/descending sorting, and double-clicking a cell copies its value to the Windows clipboard.</remarks>
[DebuggerDisplay(value: $"{{{nameof(DebuggerDisplay)},nq}}")]
internal partial class PlanetaryInformationForm : BaseKryptonForm
{
	#region Export override properties

	/// <summary>Gets the ListView control used for export operations.</summary>
	/// <remarks>Overrides the base export source to use this form's planetary information list.</remarks>
	protected override KryptonListView? ExportKryptonListView => listView;

	/// <summary>Gets the title used for exported data.</summary>
	/// <remarks>Overrides the base export title for this form's content.</remarks>
	protected override string ExportTitle => "Planetary Information";

	/// <summary>Gets the file name prefix used for exported files.</summary>
	/// <remarks>Overrides the default export file prefix for this form.</remarks>
	protected override string ExportFilePrefix => "Planetary-Information";

	#endregion

	#region Const

	/// <summary>Astronomical unit expressed in kilometers.</summary>
	/// <remarks>Used to convert distances from AU to km when composing the display values.</remarks>
	private const double AuInKm = 149597870.700;

	/// <summary>Standard gravitational parameter of the Sun in km^3/s^2.</summary>
	/// <remarks>Used to compute perihelion and aphelion velocities via the vis-viva equation.</remarks>
	private const double SunGmKm3PerS2 = 1.32712440018e11;

	/// <summary>Number of seconds in a Julian year.</summary>
	/// <remarks>Used to convert sidereal orbital periods from years to seconds when required.</remarks>
	private const double SecondsPerJulianYear = 365.25 * 86400.0;

	/// <summary>Julian Date of the J2000.0 epoch (2000 January 1.5 TT).</summary>
	/// <remarks>Used as the reference epoch for propagating mean anomaly values to the current date.</remarks>
	private const double J2000Jd = 2451545.0;

	#endregion

	#region Fields

	/// <summary>NLog logger instance for the class.</summary>
	/// <remarks>This logger is used to log messages and errors for the form.</remarks>
	private static readonly Logger logger = LogManager.GetCurrentClassLogger();

	/// <summary>Stores the index of the currently sorted column in the ListView.</summary>
	/// <remarks>A value of <c>-1</c> means no column is currently sorted.</remarks>
	private int sortColumn = -1;

	/// <summary>Stores the sort order for the currently sorted column in the ListView.</summary>
	/// <remarks>This field is updated when the user clicks a column header to toggle the sort order.</remarks>
	private SortOrder sortOrder = SortOrder.None;

	#endregion

	#region Protected override properties

	/// <summary>Gets the status label used for displaying information in the status bar.</summary>
	/// <remarks>Overrides the base class property to return the form-specific status label.</remarks>
	protected override ToolStripStatusLabel? StatusLabel => labelInformation;

	#endregion

	#region Constructor

	/// <summary>Initializes a new instance of the <see cref="PlanetaryInformationForm"/> class.</summary>
	/// <remarks>Initializes the form components.</remarks>
	public PlanetaryInformationForm()
	{
		// Log the initialization of the form instance
		logger.Info(message: "Initializing PlanetaryInformationForm...");
		// Initialize the form components
		InitializeComponent();
		// Log successful initialization
		logger.Info(message: "PlanetaryInformationForm initialized.");
	}

	#endregion

	#region Helpers

	/// <summary>Returns a short debugger display string for this instance.</summary>
	/// <returns>A string representation of the current instance for use in the debugger.</returns>
	/// <remarks>This property is used to provide a visual representation of the object in the debugger.</remarks>
	private string DebuggerDisplay => ToString() ?? string.Empty;

	/// <summary>Returns the reference dataset used to populate the ListView.</summary>
	/// <returns>An array containing the base parameters of the eight planets in the canonical order Mercury..Neptune.</returns>
	/// <remarks>Values are taken from the NASA Planetary Fact Sheet and the IAU J2000 mean orbital elements. Angles are in degrees; distances in AU or km; masses in kg; velocities in km/s or m/s as documented on each property.</remarks>
	private static PlanetData[] Planets =>
	[
		new PlanetData(Name: "Mercury", SemiMajorAxisAu: 0.38709893, Eccentricity: 0.20563069, InclinationDeg: 7.00487, LongitudeAscendingNodeDeg: 48.33167, ArgumentPerihelionDeg: 29.12478, MeanAnomalyDeg: 174.7948, SiderealPeriodYears: 0.2408467, SynodicPeriodDays: 115.88, EquatorialDiameterKm: 4879.4, Flattening: 0.0000, MassKg: 3.3011e23, VolumeKm3: 6.083e10, DensityKgPerM3: 5427.0, SurfaceGravityMPerS2: 3.70, EscapeVelocityKmPerS: 4.25, RotationPeriodDays: 58.6462, EquatorialRotationVelocityMPerS: 3.026, AxialTiltDeg: 0.034, GeometricAlbedo: 0.142, MaxApparentMagnitude: -2.48, AbsoluteMagnitude: -0.613),
		new PlanetData(Name: "Venus", SemiMajorAxisAu: 0.72333199, Eccentricity: 0.00677323, InclinationDeg: 3.39471, LongitudeAscendingNodeDeg: 76.68069, ArgumentPerihelionDeg: 54.85229, MeanAnomalyDeg: 50.4161, SiderealPeriodYears: 0.6151973, SynodicPeriodDays: 583.92, EquatorialDiameterKm: 12103.6, Flattening: 0.0000, MassKg: 4.8675e24, VolumeKm3: 9.2843e11, DensityKgPerM3: 5243.0, SurfaceGravityMPerS2: 8.87, EscapeVelocityKmPerS: 10.36, RotationPeriodDays: -243.0187, EquatorialRotationVelocityMPerS: 1.81, AxialTiltDeg: 177.36, GeometricAlbedo: 0.689, MaxApparentMagnitude: -4.92, AbsoluteMagnitude: -4.384),
		new PlanetData(Name: "Earth", SemiMajorAxisAu: 1.00000011, Eccentricity: 0.01671022, InclinationDeg: 0.00005, LongitudeAscendingNodeDeg: -11.26064, ArgumentPerihelionDeg: 114.20783, MeanAnomalyDeg: 357.5291, SiderealPeriodYears: 1.0000174, SynodicPeriodDays: double.NaN, EquatorialDiameterKm: 12756.2, Flattening: 0.0033528, MassKg: 5.97237e24, VolumeKm3: 1.08321e12, DensityKgPerM3: 5514.0, SurfaceGravityMPerS2: 9.80665, EscapeVelocityKmPerS: 11.186, RotationPeriodDays: 0.99726968, EquatorialRotationVelocityMPerS: 465.1, AxialTiltDeg: 23.4392811, GeometricAlbedo: 0.434, MaxApparentMagnitude: double.NaN, AbsoluteMagnitude: -3.99),
		new PlanetData(Name: "Mars", SemiMajorAxisAu: 1.52366231, Eccentricity: 0.09341233, InclinationDeg: 1.85061, LongitudeAscendingNodeDeg: 49.57854, ArgumentPerihelionDeg: 286.4623, MeanAnomalyDeg: 19.3870, SiderealPeriodYears: 1.8808476, SynodicPeriodDays: 779.94, EquatorialDiameterKm: 6792.4, Flattening: 0.00589, MassKg: 6.4171e23, VolumeKm3: 1.6318e11, DensityKgPerM3: 3933.5, SurfaceGravityMPerS2: 3.71, EscapeVelocityKmPerS: 5.03, RotationPeriodDays: 1.02595676, EquatorialRotationVelocityMPerS: 241.17, AxialTiltDeg: 25.19, GeometricAlbedo: 0.170, MaxApparentMagnitude: -2.94, AbsoluteMagnitude: -1.601),
		new PlanetData(Name: "Jupiter", SemiMajorAxisAu: 5.20336301, Eccentricity: 0.04839266, InclinationDeg: 1.30530, LongitudeAscendingNodeDeg: 100.55615, ArgumentPerihelionDeg: 275.066, MeanAnomalyDeg: 20.020, SiderealPeriodYears: 11.862615, SynodicPeriodDays: 398.88, EquatorialDiameterKm: 142984.0, Flattening: 0.06487, MassKg: 1.8982e27, VolumeKm3: 1.4313e15, DensityKgPerM3: 1326.0, SurfaceGravityMPerS2: 24.79, EscapeVelocityKmPerS: 60.20, RotationPeriodDays: 0.41354, EquatorialRotationVelocityMPerS: 12572.0, AxialTiltDeg: 3.13, GeometricAlbedo: 0.538, MaxApparentMagnitude: -2.94, AbsoluteMagnitude: -9.395),
		new PlanetData(Name: "Saturn", SemiMajorAxisAu: 9.53707032, Eccentricity: 0.05415060, InclinationDeg: 2.48446, LongitudeAscendingNodeDeg: 113.71504, ArgumentPerihelionDeg: 336.013862, MeanAnomalyDeg: 317.020, SiderealPeriodYears: 29.447498, SynodicPeriodDays: 378.09, EquatorialDiameterKm: 120536.0, Flattening: 0.09796, MassKg: 5.6834e26, VolumeKm3: 8.2713e14, DensityKgPerM3: 687.0, SurfaceGravityMPerS2: 10.44, EscapeVelocityKmPerS: 36.09, RotationPeriodDays: 0.44401, EquatorialRotationVelocityMPerS: 9871.0, AxialTiltDeg: 26.73, GeometricAlbedo: 0.499, MaxApparentMagnitude: -0.55, AbsoluteMagnitude: -8.914),
		new PlanetData(Name: "Uranus", SemiMajorAxisAu: 19.19126393, Eccentricity: 0.04716771, InclinationDeg: 0.76986, LongitudeAscendingNodeDeg: 74.22988, ArgumentPerihelionDeg: 96.541318, MeanAnomalyDeg: 142.2386, SiderealPeriodYears: 84.016846, SynodicPeriodDays: 369.66, EquatorialDiameterKm: 51118.0, Flattening: 0.02293, MassKg: 8.6810e25, VolumeKm3: 6.833e13, DensityKgPerM3: 1270.0, SurfaceGravityMPerS2: 8.87, EscapeVelocityKmPerS: 21.38, RotationPeriodDays: -0.71833, EquatorialRotationVelocityMPerS: 2588.9, AxialTiltDeg: 97.77, GeometricAlbedo: 0.488, MaxApparentMagnitude: 5.38, AbsoluteMagnitude: -7.110),
		new PlanetData(Name: "Neptune", SemiMajorAxisAu: 30.06896348, Eccentricity: 0.00858587, InclinationDeg: 1.76917, LongitudeAscendingNodeDeg: 131.72169, ArgumentPerihelionDeg: 265.646853, MeanAnomalyDeg: 256.228, SiderealPeriodYears: 164.79132, SynodicPeriodDays: 367.49, EquatorialDiameterKm: 49528.0, Flattening: 0.01708, MassKg: 1.02413e26, VolumeKm3: 6.254e13, DensityKgPerM3: 1638.0, SurfaceGravityMPerS2: 11.15, EscapeVelocityKmPerS: 23.56, RotationPeriodDays: 0.67125, EquatorialRotationVelocityMPerS: 2680.4, AxialTiltDeg: 28.32, GeometricAlbedo: 0.442, MaxApparentMagnitude: 7.67, AbsoluteMagnitude: -7.00)];

	/// <summary>Solves Kepler's equation <c>M = E - e·sin(E)</c> for the eccentric anomaly E.</summary>
	/// <param name="meanAnomalyRad">The mean anomaly in radians.</param>
	/// <param name="eccentricity">The numerical eccentricity of the orbit.</param>
	/// <returns>The eccentric anomaly in radians.</returns>
	/// <remarks>Uses a Newton-Raphson iteration; converges within a handful of steps for the small eccentricities of the major planets.</remarks>
	private static double SolveKepler(double meanAnomalyRad, double eccentricity)
	{
		// Initial guess for the eccentric anomaly is the mean anomaly
		double e = meanAnomalyRad;
		// Iterate using Newton-Raphson method to solve Kepler's equation
		for (int i = 0; i < 30; i++)
		{
			// Compute the difference between the current estimate and the mean anomaly
			double delta = (e - (eccentricity * Math.Sin(a: e)) - meanAnomalyRad) / (1.0 - (eccentricity * Math.Cos(d: e)));
			// Update the estimate of the eccentric anomaly
			e -= delta;
			// If the change is very small, we have converged to a solution
			if (Math.Abs(value: delta) < 1e-12)
			{
				break;
			}
		}
		// Return the computed eccentric anomaly
		return e;
	}

	/// <summary>Computes the true anomaly from the eccentric anomaly and eccentricity.</summary>
	/// <param name="eccentricAnomalyRad">The eccentric anomaly in radians.</param>
	/// <param name="eccentricity">The numerical eccentricity of the orbit.</param>
	/// <returns>The true anomaly in radians in the range <c>[0, 2π)</c>.</returns>
	/// <remarks>Uses the standard half-angle formula; result is normalized to the range <c>[0, 2π)</c>.</remarks>
	private static double TrueAnomalyFromEccentric(double eccentricAnomalyRad, double eccentricity)
	{
		// Compute the square root of the ratio (1 + e) / (1 - e) for the half-angle formula
		double sqrt = Math.Sqrt(d: (1.0 + eccentricity) / (1.0 - eccentricity));
		// Compute the true anomaly using the half-angle formula
		double v = 2.0 * Math.Atan2(y: sqrt * Math.Sin(a: eccentricAnomalyRad / 2.0), x: Math.Cos(d: eccentricAnomalyRad / 2.0));
		// Normalize the result to the range [0, 2π)
		if (v < 0.0)
		{
			v += 2.0 * Math.PI;
		}
		// Return the computed true anomaly
		return v;
	}

	/// <summary>Normalizes an angle in degrees to the range <c>[0, 360)</c>.</summary>
	/// <param name="degrees">The input angle in degrees.</param>
	/// <returns>The equivalent angle in the range <c>[0, 360)</c>.</returns>
	/// <remarks>Used when computing derived angular quantities such as the longitude of the descending node.</remarks>
	private static double NormalizeDegrees(double degrees)
	{
		// Normalize the angle to the range [0, 360) by taking the modulus and adjusting for negative values
		double v = degrees % 360.0;
		// If the result is negative, add 360 to bring it into the desired range
		if (v < 0.0)
		{
			v += 360.0;
		}
		// Return the normalized angle
		return v;
	}

	/// <summary>Computes the mean anomaly at the current epoch from a reference epoch value.</summary>
	/// <param name="meanAnomalyAtEpochDeg">Mean anomaly at the reference epoch in degrees.</param>
	/// <param name="siderealPeriodYears">Sidereal orbital period in Julian years.</param>
	/// <param name="epochJd">Julian Date of the reference epoch.</param>
	/// <param name="nowJd">Julian Date at which to evaluate the current mean anomaly.</param>
	/// <returns>The propagated mean anomaly in degrees normalized to the range <c>[0, 360)</c>.</returns>
	/// <remarks>Uses a constant mean motion computed from the sidereal period.</remarks>
	private static double CurrentMeanAnomalyDeg(double meanAnomalyAtEpochDeg, double siderealPeriodYears, double epochJd, double nowJd)
	{
		// Compute the mean motion in degrees per day from the sidereal period
		double meanMotionDegPerDay = 360.0 / (siderealPeriodYears * 365.25);
		// Propagate the mean anomaly to the current epoch and normalize to [0, 360)
		return NormalizeDegrees(degrees: meanAnomalyAtEpochDeg + (meanMotionDegPerDay * (nowJd - epochJd)));
	}

	/// <summary>Converts a <see cref="DateTime"/> value to a Julian Date.</summary>
	/// <param name="dateTime">The date/time to convert (UTC recommended).</param>
	/// <returns>The Julian Date corresponding to <paramref name="dateTime"/>.</returns>
	private static double DateTimeToJulianDate(DateTime dateTime)
	{
		// Convert the DateTime to Julian Date using the standard algorithm
		int year = dateTime.Year;
		// Adjust month and year for January and February
		int month = dateTime.Month;
		// Compute the day with fractional part for hours, minutes, and seconds
		double day = dateTime.Day + ((dateTime.Hour + ((dateTime.Minute + (dateTime.Second / 60.0)) / 60.0)) / 24.0);
		// Adjust year and month for the Julian date calculation
		if (month <= 2)
		{
			year--;
			month += 12;
		}
		// Compute the Julian Date using the formula
		int a = year / 100;
		// Compute the correction term for the Gregorian calendar
		int b = 2 - a + (a / 4);
		// Return the computed Julian Date
		return (int)(365.25 * (year + 4716)) + (int)(30.6001 * (month + 1)) + day + b - 1524.5;
	}

	/// <summary>Formats a double value using the current culture with a fixed number of significant digits.</summary>
	/// <param name="value">The value to format.</param>
	/// <param name="format">The .NET numeric format string (for example <c>"G6"</c> or <c>"0.###"</c>).</param>
	/// <returns>The formatted string, or an empty string when <paramref name="value"/> is <see cref="double.NaN"/>.</returns>
	/// <remarks>Uses <see cref="CultureInfo.CurrentCulture"/> so displayed numbers respect the user's locale.</remarks>
	private static string Format(double value, string format = "G6")
	{
		// Return an empty string for NaN values, otherwise format the number using the specified format and current culture
		return double.IsNaN(d: value) ? string.Empty : value.ToString(format: format, provider: CultureInfo.CurrentCulture);
	}

	/// <summary>Computes the derived property values for a single planet.</summary>
	/// <param name="p">The planet base parameters.</param>
	/// <param name="nowJd">The current Julian date.</param>
	/// <returns>An array of formatted strings, one per property row, in the same order as <see cref="PropertyLabels"/>.</returns>
	/// <remarks>All derived quantities (semi-minor axis, orbital area, perihelion/aphelion distances and velocities, pole diameter, descending node longitude, argument of aphelion, eccentric and true anomaly) are computed from the base parameters using standard Keplerian and geometric formulas.</remarks>
	private static string[] ComputePlanetValues(PlanetData p, double nowJd)
	{
		// Ensure the planet data is not null
		ArgumentNullException.ThrowIfNull(argument: p);
		// Orbital geometry (in km, computed from AU)
		double aKm = p.SemiMajorAxisAu * AuInKm;
		double bKm = aKm * Math.Sqrt(d: 1.0 - (p.Eccentricity * p.Eccentricity));
		double perihelionKm = aKm * (1.0 - p.Eccentricity);
		double aphelionKm = aKm * (1.0 + p.Eccentricity);
		double semiLatusRectumKm = aKm * (1.0 - (p.Eccentricity * p.Eccentricity));
		double latusRectumKm = 2.0 * semiLatusRectumKm;
		double linearEccentricityKm = aKm * p.Eccentricity;
		double orbitDiameterKm = 2.0 * aKm;
		double orbitAreaKm2 = Math.PI * aKm * bKm;
		// Anomalies at the current epoch (propagated from J2000)
		double currentMeanAnomalyDeg = CurrentMeanAnomalyDeg(
			meanAnomalyAtEpochDeg: p.MeanAnomalyDeg,
			siderealPeriodYears: p.SiderealPeriodYears,
			epochJd: J2000Jd,
			nowJd: nowJd);
		double meanAnomalyRad = currentMeanAnomalyDeg * Math.PI / 180.0;
		double eccentricAnomalyRad = SolveKepler(meanAnomalyRad: meanAnomalyRad, eccentricity: p.Eccentricity);
		double trueAnomalyRad = TrueAnomalyFromEccentric(eccentricAnomalyRad: eccentricAnomalyRad, eccentricity: p.Eccentricity);
		double eccentricAnomalyDeg = eccentricAnomalyRad * 180.0 / Math.PI;
		double trueAnomalyDeg = trueAnomalyRad * 180.0 / Math.PI;
		// Angular derived quantities
		double longitudeDescendingNodeDeg = NormalizeDegrees(degrees: p.LongitudeAscendingNodeDeg + 180.0);
		double argumentAphelionDeg = NormalizeDegrees(degrees: p.ArgumentPerihelionDeg + 180.0);
		// Orbital velocities via vis-viva (km/s)
		double orbitalPerimeterKm = DerivedElements.CalculateOrbitalPerimeter(semiMajorAxis: p.SemiMajorAxisAu, numericalEccentricity: p.Eccentricity) * AuInKm;
		double meanOrbitalVelocityKmPerS = orbitalPerimeterKm / (p.SiderealPeriodYears * SecondsPerJulianYear);
		double perihelionVelocityKmPerS = Math.Sqrt(d: SunGmKm3PerS2 * ((2.0 / perihelionKm) - (1.0 / aKm)));
		double aphelionVelocityKmPerS = Math.Sqrt(d: SunGmKm3PerS2 * ((2.0 / aphelionKm) - (1.0 / aKm)));
		// Physical derived
		double polarDiameterKm = p.EquatorialDiameterKm * (1.0 - p.Flattening);
		// Build display rows in the exact order of GetPropertyLabels()
		return
		[
			// Semi-major axis (AU)
			Format(value: p.SemiMajorAxisAu, format: "G6"),
			// Semi-minor axis (AU)
			Format(value: bKm / AuInKm, format: "G6"),
			// Major axis (AU)
			Format(value: 2.0 * p.SemiMajorAxisAu, format: "G6"),
			// Minor axis (AU)
			Format(value: 2.0 * bKm / AuInKm, format: "G6"),
			// Perihelion distance (AU)
			Format(value: perihelionKm / AuInKm, format: "G6"),
			// Aphelion distance (AU)
			Format(value: aphelionKm / AuInKm, format: "G6"),
			// Semi-latus rectum (AU)
			Format(value: semiLatusRectumKm / AuInKm, format: "G6"),
			// Latus rectum (AU)
			Format(value: latusRectumKm / AuInKm, format: "G6"),
			// Numeric eccentricity
			Format(value: p.Eccentricity, format: "G6"),
			// Linear eccentricity (AU)
			Format(value: linearEccentricityKm / AuInKm, format: "G6"),
			// Orbital diameter (AU)
			Format(value: orbitDiameterKm / AuInKm, format: "G6"),
			// Orbital area (km²)
			Format(value: orbitAreaKm2, format: "G6"),
			// Orbital inclination (°)
			Format(value: p.InclinationDeg, format: "G6"),
			// Mean anomaly (°)
			Format(value: currentMeanAnomalyDeg, format: "G6"),
			// Eccentric anomaly (°)
			Format(value: NormalizeDegrees(degrees: eccentricAnomalyDeg), format: "G6"),
			// True anomaly (°)
			Format(value: NormalizeDegrees(degrees: trueAnomalyDeg), format: "G6"),
			// Longitude of the ascending node (°)
			Format(value: NormalizeDegrees(degrees: p.LongitudeAscendingNodeDeg), format: "G6"),
			// Longitude of the descending node (°)
			Format(value: longitudeDescendingNodeDeg, format: "G6"),
			// Argument of perihelion (°)
			Format(value: NormalizeDegrees(degrees: p.ArgumentPerihelionDeg), format: "G6"),
			// Argument of aphelion (°)
			Format(value: argumentAphelionDeg, format: "G6"),
			// Sidereal period (year)
			Format(value: p.SiderealPeriodYears, format: "G6"),
			// synodic period (days)
			Format(value: p.SynodicPeriodDays, format: "G6"),
			// Minimum orbital velocity (km/s)
			Format(value: aphelionVelocityKmPerS, format: "G6"),
			// Mean orbital velocity (km/s)
			Format(value: meanOrbitalVelocityKmPerS, format: "G6"),
			// Maximum orbital velocity (km/s)
			Format(value: perihelionVelocityKmPerS, format: "G6"),
			// Equatorial diameter (km)
			Format(value: p.EquatorialDiameterKm, format: "G6"),
			// Polar diameter (km)
			Format(value: polarDiameterKm, format: "G6"),
			// Flattening
			Format(value: p.Flattening, format: "G6"),
			// Mass (kg)
			Format(value: p.MassKg, format: "G6"),
			// Volume (km³)
			Format(value: p.VolumeKm3, format: "G6"),
			// Mean density (kg/m³)
			Format(value: p.DensityKgPerM3, format: "G6"),
			// Surface gravity (m/s²)
			Format(value: p.SurfaceGravityMPerS2, format: "G6"),
			// Escape velocity (km/s)
			Format(value: p.EscapeVelocityKmPerS, format: "G6"),
			// Rotation period (days)
			Format(value: p.RotationPeriodDays, format: "G6"),
			// Equatorial rotation velocity (m/s)
			Format(value: p.EquatorialRotationVelocityMPerS, format: "G6"),
			// Axial tilt (°)
			Format(value: p.AxialTiltDeg, format: "G6"),
			// geometric albedo
			Format(value: p.GeometricAlbedo, format: "G6"),
			// Maximal apparent magnitude (mag)
			Format(value: p.MaxApparentMagnitude, format: "G6"),
			// Absolute magnitude (mag)
			Format(value: p.AbsoluteMagnitude, format: "G6")
		];
	}

	/// <summary>Returns the display labels for each property row.</summary>
	/// <returns>An array of localized labels, one per property row, matching the order used by <see cref="ComputePlanetValues"/>.</returns>
	/// <remarks>Labels include the physical unit in parentheses where applicable. The order of entries in this array must match the order of the values returned by <see cref="ComputePlanetValues"/>.</remarks>
	private static string[] PropertyLabels =>
	[
		"Semi-major axis (AU)",
		"Semi-minor axis (AU)",
		"Major axis (AU)",
		"Minor axis (AU)",
		"Perihelion distance (AU)",
		"Aphelion distance (AU)",
		"Semi-latus rectum (AU)",
		"Latus rectum (AU)",
		"Numerical eccentricity",
		"Linear eccentricity (AU)",
		"Orbit diameter (AU)",
		"Orbit area (km²)",
		"Orbital inclination (°)",
		"Mean anomaly (°)",
		"Eccentric anomaly (°)",
		"True anomaly (°)",
		"Longitude of ascending node (°)",
		"Longitude of descending node (°)",
		"Argument of perihelion (°)",
		"Argument of aphelion (°)",
		"Sidereal period (a)",
		"Synodic period (d)",
		"Minimum orbital velocity (km/s)",
		"Mean orbital velocity (km/s)",
		"Maximum orbital velocity (km/s)",
		"Equatorial diameter (km)",
		"Polar diameter (km)",
		"Flattening",
		"Mass (kg)",
		"Volume (km³)",
		"Mean density (kg/m³)",
		"Surface gravity (m/s²)",
		"Escape velocity (km/s)",
		"Rotation period (d)",
		"Equatorial rotation velocity (m/s)",
		"Axial tilt (°)",
		"Geometric albedo",
		"Maximum apparent magnitude (mag)",
		"Absolute magnitude (mag)"
	];

	/// <summary>Populates the ListView with one row per property and one column per planet.</summary>
	/// <remarks>Uses <see cref="ListView.BeginUpdate"/> and <see cref="ListView.EndUpdate"/> to keep the UI responsive while filling in the ~39 rows.</remarks>
	private void LoadPlanetaryInformation()
	{
		// Clear the status bar
		ClearStatusBar(label: labelInformation);
		// Log the start of the loading process
		logger.Info(message: "Loading planetary information into ListView...");
		// Use a try-catch-finally block to handle any exceptions and ensure the ListView is updated properly
		try
		{
			// Set the cursor to wait while loading data
			Cursor.Current = Cursors.WaitCursor;
			// Begin updating the ListView to prevent flickering and improve performance
			listView.BeginUpdate();
			// Clear any existing items in the ListView
			listView.Items.Clear();
			// Compute all planet columns up-front so we can transpose to per-property rows
			PlanetData[] planets = Planets;
			string[] labels = PropertyLabels;
			string[][] columns = new string[planets.Length][];
			double nowJd = DateTimeToJulianDate(dateTime: DateTime.UtcNow);
			// Compute the property values for each planet and store them in the columns array
			for (int i = 0; i < planets.Length; i++)
			{
				columns[i] = ComputePlanetValues(p: planets[i], nowJd: nowJd);
			}
			// Build one ListViewItem per property row
			List<ListViewItem> items = [with(capacity: labels.Length)];
			for (int row = 0; row < labels.Length; row++)
			{
				ListViewItem item = new(text: labels[row]);
				for (int col = 0; col < planets.Length; col++)
				{
					_ = item.SubItems.Add(text: columns[col][row]);
				}
				items.Add(item: item);
			}
			// Add all the items to the ListView in one operation for efficiency
			listView.Items.AddRange(items: [.. items]);
			// Populate the copy context menus based on the calculated ListView data
			PopulateCopyContextMenu();
			PopulateCopyPlanetColumnContextMenu();
			// Update the status bar with the number of properties displayed
			SetStatusBar(label: labelInformation, text: $"{listView.Items.Count} planetary properties loaded");
		}
		catch (Exception ex)
		{
			// Log the error and show it to the user
			logger.Error(exception: ex, message: "An error occurred while loading planetary information.");
			ShowErrorMessage(message: $"An error has occurred while loading planetary information: {ex.Message}");
			SetStatusBar(label: labelInformation, text: "Error loading planetary information");
		}
		// Ensure that the ListView update is completed and the cursor is reset, even if an error occurs
		finally
		{
			listView.EndUpdate();
			Cursor.Current = Cursors.Default;
		}
	}

	/// <summary>Populates <see cref="contextMenuCopyToClipboardSpecificValue"/> with one parent menu item per planet and child menu items for each property.</summary>
	/// <remarks>Reads the values directly from <see cref="listView"/> so the menu structure always matches the displayed rows and columns. Empty cell values (such as <see cref="double.NaN"/> entries for Earth) are disabled.</remarks>
	private void PopulateCopyContextMenu()
	{
		// Log the start of the context menu population process
		logger.Debug(message: "Populating contextMenuCopyToClipboardPlanetaryInformation...");
		// Suspend layout to improve performance while adding menu items
		contextMenuCopyToClipboardSpecificValue.SuspendLayout();
		// Use a try-finally block to ensure that layout is resumed even if an error occurs
		try
		{
			// Dispose any existing menu items cleanly before rebuilding
			foreach (ToolStripItem existingItem in contextMenuCopyToClipboardSpecificValue.Items)
			{
				// Unsubscribe event handlers to prevent memory leaks
				if (existingItem is ToolStripMenuItem planetMenu)
				{
					// Unsubscribe event handlers for each sub-item in the planet menu
					foreach (ToolStripItem subItem in planetMenu.DropDownItems)
					{
						subItem.Click -= CopyPlanetaryValueMenuItem_Click;
						subItem.MouseEnter -= Control_Enter;
						subItem.MouseLeave -= Control_Leave;
					}
					// Unsubscribe event handlers for the planet menu itself
					planetMenu.MouseEnter -= Control_Enter;
					planetMenu.MouseLeave -= Control_Leave;
				}
				// Dispose the existing menu item to free resources
				existingItem.Dispose();
			}
			// Clear the items in the context menu to prepare for new items
			contextMenuCopyToClipboardSpecificValue.Items.Clear();
			// Column 0 is "Property", columns 1..8 represent Mercury..Neptune
			for (int col = 1; col < listView.Columns.Count; col++)
			{
				// Get the planet name from the column header text
				string planetName = listView.Columns[index: col].Text;
				// Strip potential sort indicator arrows if present
				if (planetName.StartsWith(value: "▲ ", comparisonType: StringComparison.CurrentCulture) || planetName.StartsWith(value: "▼ ", comparisonType: StringComparison.CurrentCulture))
				{
					planetName = planetName[2..];
				}
				// Create a new ToolStripMenuItem for the planet with appropriate properties and event handlers
				ToolStripMenuItem planetMenuItem = new(text: planetName)
				{
					Name = $"menuItemCopy{planetName}",
					AutoToolTip = true,
					AccessibleName = planetName,
					AccessibleRole = AccessibleRole.MenuItem,
					AccessibleDescription = $"Copies orbital and physical properties of {planetName}",
					Image = Resources.FatcowIcons16px.fatcow_page_white_copy_16px
				};
				// Subscribe event handlers for the planet menu item
				planetMenuItem.MouseEnter += Control_Enter;
				planetMenuItem.MouseLeave += Control_Leave;
				// Create an array of ToolStripItems for each property of the planet
				ToolStripItem[] propertyMenuItems = new ToolStripItem[listView.Items.Count];
				// Loop through each row in the ListView to create a menu item for each property
				for (int row = 0; row < listView.Items.Count; row++)
				{
					// Get the ListViewItem for the current row
					ListViewItem item = listView.Items[index: row];
					// Get the property label and the corresponding cell value for the current planet
					string propertyLabel = item.Text;
					// Get the cell value for the current planet and property, handling cases where the column index may exceed the number of subitems
					string cellValue = col < item.SubItems.Count ? item.SubItems[index: col].Text : string.Empty;
					// Determine if the cell value is non-empty and non-whitespace to enable or disable the menu item accordingly
					bool hasValue = !string.IsNullOrWhiteSpace(value: cellValue);
					// Create a new ToolStripMenuItem for the property with appropriate properties and event handlers
					ToolStripMenuItem propertyMenuItem = new(text: propertyLabel)
					{
						Tag = cellValue,
						Enabled = hasValue,
						AutoToolTip = true,
						AccessibleName = $"{planetName} - {propertyLabel}",
						AccessibleRole = AccessibleRole.MenuItem,
						AccessibleDescription = hasValue
							? $"Copies \"{propertyLabel}\" of {planetName} ({cellValue}) to the clipboard"
							: $"{propertyLabel} is not available for {planetName}",
						Image = Resources.FatcowIcons16px.fatcow_page_copy_16px
					};
					// Subscribe event handlers for the property menu item
					propertyMenuItem.Click += CopyPlanetaryValueMenuItem_Click;
					propertyMenuItem.MouseEnter += Control_Enter;
					propertyMenuItem.MouseLeave += Control_Leave;
					propertyMenuItems[row] = propertyMenuItem;
				}
				// Add the array of property menu items as drop-down items to the planet menu item
				planetMenuItem.DropDownItems.AddRange(toolStripItems: propertyMenuItems);
				// Add the planet menu item to the context menu
				_ = contextMenuCopyToClipboardSpecificValue.Items.Add(value: planetMenuItem);
			}
			// Log the number of planets added to the context menu
			logger.Info(message: $"Populated contextMenuCopyToClipboardPlanetaryInformation with {contextMenuCopyToClipboardSpecificValue.Items.Count} planets.");
		}
		// Ensure that layout is resumed even if an error occurs
		finally
		{
			// Resume layout to apply all changes to the context menu
			contextMenuCopyToClipboardSpecificValue.ResumeLayout();
		}
	}

	/// <summary>Populates <see cref="contextMenuCopyToClipboardPlanetColumns"/> with one menu item per planet to copy all properties of that planet line by line.</summary>
	/// <remarks>Stores the corresponding column index of <see cref="listView"/> in each menu item's <see cref="ToolStripItem.Tag"/> so a single click handler can compose the lines dynamically.</remarks>
	private void PopulateCopyPlanetColumnContextMenu()
	{
		// Log the start of the context menu population process
		logger.Debug(message: "Populating contextMenuCopyPlanetColumn...");
		// Suspend layout to improve performance while adding menu items
		contextMenuCopyToClipboardPlanetColumns.SuspendLayout();
		// Use a try-finally block to ensure that layout is resumed even if an error occurs
		try
		{
			// Dispose any existing menu items cleanly before rebuilding
			foreach (ToolStripItem existingItem in contextMenuCopyToClipboardPlanetColumns.Items)
			{
				existingItem.Click -= CopyPlanetColumnMenuItem_Click;
				existingItem.MouseEnter -= Control_Enter;
				existingItem.MouseLeave -= Control_Leave;
				existingItem.Dispose();
			}
			// Clear the items in the context menu to prepare for new items
			contextMenuCopyToClipboardPlanetColumns.Items.Clear();
			// Column 0 is "Property", columns 1..8 represent Mercury..Neptune
			for (int col = 1; col < listView.Columns.Count; col++)
			{
				// Get the planet name from the column header text
				string planetName = listView.Columns[index: col].Text;
				// Strip potential sort indicator arrows if present
				if (planetName.StartsWith(value: "▲ ", comparisonType: StringComparison.CurrentCulture) || planetName.StartsWith(value: "▼ ", comparisonType: StringComparison.CurrentCulture))
				{
					// Remove the first two characters (the sort indicator) from the planet name
					planetName = planetName[2..];
				}
				// Create a new ToolStripMenuItem for the planet with appropriate properties and event handlers
				ToolStripMenuItem planetMenuItem = new(text: planetName)
				{
					Name = $"menuItemCopyPlanetColumn{planetName}",
					Tag = col,
					AutoToolTip = true,
					AccessibleName = planetName,
					AccessibleRole = AccessibleRole.MenuItem,
					AccessibleDescription = $"Copies all orbital and physical properties of {planetName} line by line to the clipboard",
					Image = Resources.FatcowIcons16px.fatcow_page_white_copy_16px
				};
				// Subscribe event handlers for the planet menu item
				planetMenuItem.Click += CopyPlanetColumnMenuItem_Click;
				planetMenuItem.MouseEnter += Control_Enter;
				planetMenuItem.MouseLeave += Control_Leave;
				// Add the planet menu item to the context menu
				_ = contextMenuCopyToClipboardPlanetColumns.Items.Add(value: planetMenuItem);
			}
			// Log the number of planets added to the context menu
			logger.Info(message: $"Populated contextMenuCopyPlanetColumn with {contextMenuCopyToClipboardPlanetColumns.Items.Count} planets.");
		}
		// Ensure that layout is resumed even if an error occurs
		finally
		{
			// Resume layout to apply all changes to the context menu
			contextMenuCopyToClipboardPlanetColumns.ResumeLayout();
		}
	}

	#endregion

	#region Form event handlers

	/// <summary>Handles the Load event of the form.</summary>
	/// <param name="sender">The event source.</param>
	/// <param name="e">The <see cref="EventArgs"/> instance that contains the event data.</param>
	/// <remarks>Populates the ListView with planetary data on form load.</remarks>
	private void PlanetaryInformationForm_Load(object sender, EventArgs e)
	{
		// Log that the form has been loaded
		logger.Info(message: "PlanetaryInformationForm loaded.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Play the open sound in the background to indicate that the form has been opened
		AudioPlayback.PlayOpenSound();
		// Clear the status bar when the form loads
		ClearStatusBar(label: labelInformation);
		// Load the planetary information into the ListView
		LoadPlanetaryInformation();
	}

	/// <summary>Logs the form closing and plays the close sound.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data for the form closing event.</param>
	/// <remarks>Logs the closing event and plays a sound to indicate that the form is closing.</remarks>
	private void PlanetaryInformationForm_FormClosing(object sender, FormClosingEventArgs e)
	{
		// Log that the form is closing
		logger.Info(message: "PlanetaryInformationForm is closing.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Play the close sound in the background to indicate that the form is closing
		AudioPlayback.PlayCloseSound();
	}

	#endregion

	#region ListView event handlers

	/// <summary>Handles the ColumnClick event for the ListView to sort columns alphanumerically.</summary>
	/// <param name="sender">Event source (the ListView).</param>
	/// <param name="e">The <see cref="ColumnClickEventArgs"/> instance that contains the event data.</param>
	/// <remarks>Toggles the sort order between ascending and descending when the same column is clicked repeatedly, and updates the header text with an arrow indicator.</remarks>
	private void ListView_ColumnClick(object sender, ColumnClickEventArgs e)
	{
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// If there are no items in the ListView, do not attempt to sort
		if (listView.Items.Count == 0)
		{
			logger.Warn(message: "Column click event ignored because the ListView is empty.");
			return;
		}
		// Determine the new sort order based on the clicked column and current sort state
		sortOrder = (e.Column == sortColumn && sortOrder == SortOrder.Ascending)
			? SortOrder.Descending
			: SortOrder.Ascending;
		// Update the sort column to the one that was clicked
		sortColumn = e.Column;
		// Update the column headers to indicate the current sort column and order
		for (int i = 0; i < listView.Columns.Count; i++)
		{
			// Remove any existing sort indicators from the header text
			string headerText = listView.Columns[index: i].Text;
			// Remove any existing sort indicators from the header text
			{
				headerText = headerText[2..];
			}
			// Add the appropriate sort indicator to the header text of the sorted column
			if (i == sortColumn)
			{
				string indicator = sortOrder == SortOrder.Ascending ? "▲" : "▼";
				listView.Columns[index: i].Text = $"{indicator} {headerText}";
			}
			// Remove the sort indicator from the header text of unsorted columns
			else
			{
				listView.Columns[index: i].Text = headerText;
			}
		}
		// Apply the sort
		listView.ListViewItemSorter = new ListViewItemComparer(column: e.Column, order: sortOrder);
		listView.Sort();
	}

	#endregion

	#region Click event handlers

	/// <summary>Shows or hides the information label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>Updates the visibility of the information label based on the checked state of the menu item.</remarks>
	private void MenuItemShowInformationLabel_Click(object sender, EventArgs e)
	{
		// Log the action of clicking of ToolStripMenuItemShowInformationLabel
		logger.Info(message: $"MenuItemShowInformationLabel clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		labelInformation.Visible = menuItemShowInformationLabel.Checked;
		// Log the new state of the visibility of the information label
		logger.Info(message: $"Set the visibility of the information label to {labelInformation.Visible}.");
	}

	/// <summary>Copies the value stored in the clicked menu item's <see cref="ToolStripItem.Tag"/> to the Windows clipboard.</summary>
	/// <param name="sender">The clicked <see cref="ToolStripMenuItem"/>.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>Handles the <see cref="ToolStripItem.Click"/> event for all planetary property sub-menu items.</remarks>
	private void CopyPlanetaryValueMenuItem_Click(object? sender, EventArgs e)
	{
		// Log the action of clicking of ToolStripMenuItemShowInformationLabel
		logger.Info(message: $"CopyPlanetaryValueMenuItem clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Validate that the sender is a ToolStripMenuItem with a non-empty string Tag
		if (sender is not ToolStripMenuItem { Tag: string valueToCopy } menuItem || string.IsNullOrEmpty(value: valueToCopy))
		{
			// Log a warning if the Tag is not a valid string
			logger.Warn(message: "CopyPlanetaryValueMenuItem_Click triggered without a valid string value in Tag.");
			// Exit the method early since there is no valid value to copy
			return;
		}
		// Attempt to copy the value to the clipboard and handle any exceptions
		try
		{
			Clipboard.SetText(text: valueToCopy);
			string planetName = menuItem.OwnerItem?.Text ?? "Planet";
			string propertyName = menuItem.Text ?? "Property";
			logger.Info(message: $"Copied '{valueToCopy}' ({planetName} - {propertyName}) to clipboard.");
			SetStatusBar(label: labelInformation, text: $"Copied {planetName} – {propertyName}: {valueToCopy}");
		}
		// Catch any exceptions that occur during the clipboard operation
		catch (Exception ex)
		{
			logger.Error(exception: ex, message: "Failed to copy planetary value to clipboard.");
			ShowErrorMessage(message: $"Failed to copy value to clipboard: {ex.Message}");
		}
	}

	/// <summary>Copies all property names and corresponding values of the selected planet column line by line to the Windows clipboard.</summary>
	/// <param name="sender">The clicked <see cref="ToolStripMenuItem"/> representing a planet.</param>
	/// <param name="e">The event data.</param>
	/// <remarks>Reads the column index from <see cref="ToolStripItem.Tag"/> and formats each row of <see cref="listView"/> as <c>Property: Value</c>.</remarks>
	private void CopyPlanetColumnMenuItem_Click(object? sender, EventArgs e)
	{
		// Log the action of clicking of MenuItemShowInformationLabel
		logger.Info(message: "CopyPlanetColumnMenuItem clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Validate that the sender is a ToolStripMenuItem with a valid integer Tag representing the column index
		if (sender is not ToolStripMenuItem { Tag: int columnIndex } menuItem ||
			columnIndex < 1 ||
			columnIndex >= listView.Columns.Count)
		{
			// Log a warning if the Tag is not a valid integer or out of range
			logger.Warn(message: "CopyPlanetColumnMenuItem_Click triggered without a valid column index in Tag.");
			// Exit the method early since there is no valid column index to copy
			return;
		}
		// Attempt to copy the entire column of planetary properties to the clipboard and handle any exceptions
		try
		{
			// Determine the planet name from the menu item text or the corresponding ListView column header
			string planetName = menuItem.Text ?? listView.Columns[index: columnIndex].Text;
			// Strip potential sort indicator arrows if present
			List<string> lines = [with(capacity: listView.Items.Count)];
			// Build a list of strings in the format "Property: Value" for each row in the selected column
			foreach (ListViewItem item in listView.Items)
			{
				// Get the property label from the first column (item.Text) and the corresponding cell value from the selected column index
				string propertyLabel = item.Text;
				string cellValue = columnIndex < item.SubItems.Count ? item.SubItems[index: columnIndex].Text : string.Empty;
				// Add the formatted string to the list of lines
				lines.Add(item: $"{propertyLabel}: {cellValue}");
			}
			// Join the lines with newline separators and copy to the clipboard
			string textToCopy = string.Join(separator: Environment.NewLine, values: lines);
			Clipboard.SetText(text: textToCopy);
			// Log the successful copy operation and update the status bar with the number of lines copied
			logger.Info(message: $"Copied {lines.Count} planetary properties for {planetName} to clipboard.");
			SetStatusBar(label: labelInformation, text: $"Copied all properties of {planetName} ({lines.Count} lines)");
		}
		// Log any exceptions that occur during the copy operation
		catch (Exception ex)
		{
			logger.Error(exception: ex, message: "Failed to copy planetary column to clipboard.");
			ShowErrorMessage(message: $"Failed to copy planetary column to clipboard: {ex.Message}");
		}
	}

	#endregion
}
