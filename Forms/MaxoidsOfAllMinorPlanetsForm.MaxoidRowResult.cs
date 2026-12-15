/*
 * File:        MaxoidsOfAllMinorPlanetsForm.MaxoidRowResult.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Form for displaying the Maximum Orbit Intersection Distance (MAXOID) of all minor planets relative to each of the eight solar system planets.
 *
 * Author:      Michael Johne
 * Company:     Mijo Software
 * 
 * Copyright (c) 2026 Michael Johne
 *
 * Licensed under the GNU General Public License v3.0.
 * See LICENSE file in the project root for license information.
 */

using System.Diagnostics;

namespace Planetoid_DB.Forms;

/// <summary>Displays MAXOID values for minor planets across the solar system.</summary>
internal partial class MaxoidsOfAllMinorPlanetsForm
{
	/// <summary>Represents one row in the MAXOID results list: the planetoid name and one MAXOID value per planet.</summary>
	/// <param name="PlanetoidName">The designation of the minor planet.</param>
	/// <param name="Maxoids">Array of eight MAXOID values in AU, one per planet in order Mercury–Neptune.</param>
	/// <remarks>The <paramref name="Maxoids"/> array always has exactly eight elements corresponding to the eight solar system planets: Mercury (0), Venus (1), Earth (2), Mars (3), Jupiter (4), Saturn (5), Uranus (6), Neptune (7).</remarks>
	// You can customize the debugger display for this class by providing a property that returns a string representation of the instance, which will be shown in the debugger when you inspect an object of this class. In this case, the DebuggerDisplay property is used to return a string representation of the instance, and the DebuggerDisplay attribute is applied to the class to specify that this property should be used for the debugger display.
	[DebuggerDisplay(value: $"{{{nameof(DebuggerDisplay)},nq}}")]
	private record MaxoidRowResult(string PlanetoidName, double[] Maxoids)
	{
		/// <summary>Returns a string representation of the orbital elements for debugging purposes.</summary>		
		/// <returns>A string representation of the orbital elements.</returns>
		/// <remarks>This property is used to provide a visual representation of the orbital elements in the debugger.</remarks>
		private string DebuggerDisplay => ToString() ?? string.Empty;
	}
}
