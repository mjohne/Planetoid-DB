/*
 * File:        PlanetoidDbForm.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Represents the main application form for browsing and managing the Planetoid-DB database.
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
using Planetoid_DB.Resources;

using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace Planetoid_DB.Forms;

/// <summary>Represents the main application form for browsing and managing the Planetoid-DB database.</summary>
/// <remarks>This form provides the primary UI for loading databases, navigating records, and accessing tools such as updates and downloads.</remarks>
// You can customize the debugger display for this class by providing a property that returns a string representation of the instance, which will be shown in the debugger when you inspect an object of this class. In this case, the DebuggerDisplay property is used to return a string representation of the instance, and the DebuggerDisplay attribute is applied to the class to specify that this property should be used for the debugger display.
[DebuggerDisplay(value: $"{{{nameof(DebuggerDisplay)},nq}}")]

public partial class PlanetoidDbForm : BaseKryptonForm
{
	/// <summary>Ending position of the delimiter preceding the index in an MPCORB.DAT record.</summary>
	private const int mpcorbDatIndexDelimiterEnd = 7;

	/// <summary>Starting position of the delimiter preceding the readable designation in an MPCORB.DAT record.</summary>
	private const int mpcorbDatReadableDesignationDelimiterBegin = 166;

	/// <summary>Ending position of the delimiter preceding the readable designation in an MPCORB.DAT record.</summary>
	private const int mpcorbDatReadableDesignationDelimiterEnd = 194;

	/// <summary>Represents Earth's average orbital velocity in kilometers per second.</summary>
	private const double orbitalEarthVelocityInKm = 29.78498;

	/// <summary>NLog logger instance.</summary>
	/// <remarks>This logger is used throughout the application to log important events and errors.</remarks>
	private static readonly Logger logger = LogManager.GetCurrentClassLogger();

	/// <summary>Gets the status label to be used for displaying information.</summary>
	/// <remarks>Derived classes should override this property to provide the specific label.</remarks>
	protected override ToolStripStatusLabel? StatusLabel => labelInformation;

	/// <summary>Stores the current tag text of the control.</summary>
	/// <remarks>This string is used to store the current tag text of the control for clipboard operations.</remarks>
	private string currentTagText = string.Empty;

	/// <summary>Stores the current position in the planetoids database and the step position for navigation.</summary>
	/// <remarks>This integer is used to store the current position in the planetoids database and the step position for navigation.</remarks>
	private int currentMpcorbPosition, stepPosition;

	/// <summary>Stores the current position in the ASTORB database.</summary>
	/// <remarks>This integer is used to mirror the current navigation position for the ASTORB.DAT tab display.</remarks>
	private int currentAstorbPosition;

	/// <summary>Stores the current position in the ALLNUM.CAT database.</summary>
	/// <remarks>This integer is used to mirror the current navigation position for the ALLNUM.CAT tab display.</remarks>
	private int currentAllnumCatPosition;

	/// <summary>Stores the current position in the SINGOPP.CAT database.</summary>
	/// <remarks>This integer is used to mirror the current navigation position for the SINGOPP.CAT tab display.</remarks>
	private int currentSingoppCatPosition;

	/// <summary>Stores the current position in the UFITOBS.CAT database.</summary>
	/// <remarks>This integer is used to mirror the current navigation position for the UFITOBS.CAT tab display.</remarks>
	private int currentUfitobsCatPosition;

	/// <summary>Stores the current position in the MPCORB.JSON database.</summary>
	/// <remarks>This integer is used to mirror the current navigation position for the MPCORB.JSON tab display.</remarks>
	private int currentMpcorbJsonPosition;

	/// <summary>Stores the planetoids database.</summary>
	/// <remarks>This list is used to store the planetoids database entries.</remarks>
	private readonly List<string> planetoidsDatabase = [];

	/// <summary>Stores the ASTORB.DAT database entries.</summary>
	/// <remarks>This list is used to store the loaded lines from the ASTORB.DAT file for display in the ASTORB.DAT tab.</remarks>
	private readonly List<string> astorbDatabase = [];

	/// <summary>Stores the ALLNUM.CAT database entries.</summary>
	/// <remarks>This list is used to store the loaded lines from the ALLNUM.CAT file for display in the ALLNUM.CAT tab.</remarks>
	private readonly List<string> allnumCatDatabase = [];

	/// <summary>Stores the SINGOPP.CAT database entries.</summary>
	/// <remarks>This list is used to store the loaded lines from the SINGOPP.CAT file for display in the SINGOPP.CAT tab.</remarks>
	private readonly List<string> singoppCatDatabase = [];

	/// <summary>Stores the UFITOBS.CAT database entries.</summary>
	/// <remarks>This list is used to store the loaded lines from the UFITOBS.CAT file for display in the UFITOBS.CAT tab.</remarks>
	private readonly List<string> ufitobsCatDatabase = [];

	/// <summary>Stores the MPCORB.JSON database entries.</summary>
	/// <remarks>This list is used to store the loaded JSON object strings from the MPCORB.JSON file for display in the MPCORB.JSON tab.</remarks>
	private readonly List<JsonElement> mpcorbJsonDatabase = [];

	/// <summary>Stores a backup of the planetoids database.</summary>
	/// <remarks>This list is used to store a backup of the planetoids database entries, which can be used for comparison or restoration purposes.</remarks>
	private List<string> planetoidsDatabaseBackup = [];

	/// <summary>Stores the back-navigation history stack of visited planetoid positions.</summary>
	/// <remarks>Each entry is a zero-based index into <see cref="planetoidsDatabase"/>. The top of the stack is the previous position relative to the current one.</remarks>
	private readonly Stack<int> navigationHistoryBack = new();

	/// <summary>Stores the forward-navigation history stack of visited planetoid positions.</summary>
	/// <remarks>Each entry is a zero-based index into <see cref="planetoidsDatabase"/>. The top of the stack is the next position when redoing navigation.</remarks>
	private readonly Stack<int> navigationHistoryForward = new();

	/// <summary>Indicates whether the current navigation is driven by a history traversal.</summary>
	/// <remarks>When <c>true</c>, the navigation code must not push the new position onto the history back-stack to avoid an infinite push loop.</remarks>
	private bool isNavigatingHistory;

	/// <summary>Retrieves the current process of your program.</summary>
	/// <remarks>This property is used to access information about the current process, such as memory usage and performance metrics.</remarks>
	private readonly Process currentProcess = Process.GetCurrentProcess();

	/// <summary>Determines the number of logical CPU cores.</summary>
	/// <remarks>This value is used to optimize parallel processing and resource allocation based on the number of available CPU cores.</remarks>
	private readonly int processorCount = Environment.ProcessorCount;

	/// <summary>Tracks elapsed time when a stopwatch is initialized.</summary>
	/// <remarks>This stopwatch is used to measure elapsed time for performance monitoring or timing operations.</remarks>
	private static Stopwatch? stopWatch;

	/// <summary>Splash screen form instance.</summary>
	/// <remarks>This form is displayed while the application is loading.</remarks>
	private readonly SplashScreenForm formSplashScreen = new();

	/// <summary>Filenames for the MPCORB.DAT database.</summary>
	/// <remarks>These strings are used to store the filenames for the MPCORB.DAT database.</remarks>
	private readonly string filenameMpcorbDat = Settings.Default.systemFilenameMpcorbDat;
	private readonly string filenameMpcorbTemp = Settings.Default.systemFilenameMpcorbDatTemp;

	/// <summary>Filenames for the MPCORB.JSON database.</summary>
	/// <remarks>These strings are used to store the filenames for the MPCORB.JSON database.</remarks>
	private readonly string filenameMpcorbJson = Settings.Default.systemFilenameMpcorbJson;
	private readonly string filenameMpcorbJsonTemp = Settings.Default.systemFilenameMpcorbJsonTemp;

	/// <summary>Filenames for the ASTORB.DAT database.</summary>
	/// <remarks>These strings are used to store the filenames for the ASTORB.DAT database.</remarks>
	private readonly string filenameAstorbDat = Settings.Default.systemFilenameAstorbDat;
	private readonly string filenameAstorbTemp = Settings.Default.systemFilenameAstorbDatTemp;

	/// <summary>Filenames for the ALLNUM.CAT database.</summary>
	/// <remarks>These strings are used to store the filenames for the ALLNUM.CAT database.</remarks>
	private readonly string filenameAllnumCat = Settings.Default.systemFilenameAllnumCat;
	private readonly string filenameAllnumCatTemp = Settings.Default.systemFilenameAllnumCatTemp;

	/// <summary>Filenames for the UFITOBS.CAT database.</summary>
	/// <remarks>These strings are used to store the filenames for the UFITOBS.CAT database.</remarks>
	private readonly string filenameUfitobsCat = Settings.Default.systemFilenameUfitobsCat;
	private readonly string filenameUfitobsCatTemp = Settings.Default.systemFilenameUfitobsCatTemp;

	/// <summary>Filenames for the SINGOPP.CAT database.</summary>
	/// <remarks>These strings are used to store the filenames for the SINGOPP.CAT database.</remarks>
	private readonly string filenameSingoppCat = Settings.Default.systemFilenameSingoppCat;
	private readonly string filenameSingoppCatTemp = Settings.Default.systemFilenameSingoppCatTemp;

	/// <summary>URI for the MPCORB.DAT database.</summary>
	/// <remarks>This URI is used to access the MPCORB.DAT database.</remarks>
	private readonly Uri uriMpcorbDat = new(uriString: Settings.Default.systemMpcorbDatGzUrl);

	/// <summary>URI for the MPCORB.JSON database.</summary>
	/// <remarks>This URI is used to access the MPCORB.JSON database.</remarks>
	private readonly Uri uriMpcorbJson = new(uriString: Settings.Default.systemMpcorbJsonGzUrl);

	/// <summary>URI for the ASTORB.DAT database.</summary>
	/// <remarks>This URI is used to access the ASTORB.DAT database.</remarks>
	private readonly Uri uriAstorbDat = new(uriString: Settings.Default.systemAstorbDatGzUrl);

	/// <summary>URI for the ALLNUM.CAT database.</summary>
	/// <remarks>This URI is used to access the ALLNUM.CAT database.</remarks>
	private readonly Uri uriAllnumCat = new(uriString: Settings.Default.systemAllnumCatUrl);

	/// <summary>URI for the UFITOBS.CAT database.</summary>
	/// <remarks>This URI is used to access the UFITOBS.CAT database.</remarks>
	private readonly Uri uriUfitobsCat = new(uriString: Settings.Default.systemUfitobsCatUrl);

	/// <summary>URI for the SINGOPP.CAT database.</summary>
	/// <remarks>This URI is used to access the SINGOPP.CAT database.</remarks>
	private readonly Uri uriSingoppCat = new(uriString: Settings.Default.systemSingoppCatUrl);

	/// <summary>A <see cref="CompositeFormat"/> instance for formatting the bookmark audit summary.</summary>
	/// <remarks>This field is used to format messages for the bookmark audit summary.</remarks>
	private static readonly CompositeFormat bookmarkAuditSummary = CompositeFormat.Parse(format: I18nStrings.BookmarkAuditSummary);

	/// <summary>Indicates whether shutdown sound playback has started.</summary>
	private bool isShutdownSoundPlaybackStarted;

	/// <summary>Indicates whether shutdown sound playback has completed.</summary>
	private bool isShutdownSoundPlaybackComplete;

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

	/*
	private readonly IProgress<int>? downloadProgress;
	private const int bufferSize = 81920; // 80 KB buffer size for downloading
	private const int defaultStepPosition = 10; // Default step position for navigation
	private const int maxRetries = 3; // Maximum number of retries for downloading
	private const int delayBetweenRetries = 2000; // Delay between retries in milliseconds
	private const int downloadTimeoutInSeconds = 300; // Timeout for download in seconds (5 minutes)
	private const int minFileSizeInBytes = 500_000; // Minimum file size in bytes (500 KB)
	private const int maxFileSizeInBytes = 50_000_000; // Maximum file size in bytes (50 MB)
	private const int mpcorbDatExpectedFileSizeInBytes = 12_000_000; // Expected file size for MPCORB.DAT (12 MB)
	private const int mpcorbDatGzExpectedFileSizeInBytes = 3_000_000; // Expected file size for MPCORB.DAT.GZ (3 MB)
	private const int minPlanetoidDatabaseEntries = 100_000; // Minimum number of entries in the planetoid database
	private const int maxPlanetoidDatabaseEntries = 1_000_000; // Maximum number of entries in the planetoid database
	private const int connectionTimeoutInSeconds = 10; // Timeout for connection in seconds
	private const int readWriteTimeoutInSeconds = 30; // Timeout for read/write operations in seconds
	private const int maxNetworkRetries = 3; // Maximum number of retries for network operations
	private const int delayBetweenNetworkRetries = 2000; // Delay between network retries in milliseconds
	private const string userAgentString = "PlanetoidDB/1.0"; // User-Agent string for HTTP requests
	private const string mpcorbDatGzFileExtension = ".gz"; // File extension for gzipped files
	private const string mpcorbDatFileExtension = ".dat"; // File extension for dat files
	private const string mpcorbDatBackupFileExtension = ".bak"; // File extension for backup files
	private const string mpcorbDatTempFileExtension = ".tmp"; // File extension for temporary files
	private const string mpcorbDatUrl = "https://minorplanetcenter.net/iau/MPCORB/MPCORB.DAT.gz"; // URL for the MPCORB.DAT.GZ file
	private const string mpcorbDatLocalFileName = "MPCORB.DAT"; // Local filename for the MPCORB.DAT file
	private const string mpcorbDatGzLocalFileName = "MPCORB.DAT.gz"; // Local filename for the MPCORB.DAT.GZ file
	private const string mpcorbDatBackupFileName = "MPCORB.DAT.bak"; // Local filename for the backup file
	private const string mpcorbDatTempFileName = "MPCORB.DAT.tmp"; // Local filename for the temporary file
	private const string dateFormat = "yyyy-MM-dd HH:mm:ss"; // Date format for displaying dates
	private const string isoDateFormat = "yyyy-MM-dd"; // ISO date format for parsing dates
	private const string timeFormat = "HH:mm:ss"; // Time format for displaying times
	private const string dateTimeFormat = "yyyy-MM-dd HH:mm:ss"; // DateTime format for displaying date and time
	private const string gZipMimeType = "application/gzip"; // MIME type for gzip files
	private const string octetStreamMimeType = "application/octet-stream"; // MIME type for binary files
	private const string textPlainMimeType = "text/plain"; // MIME type for plain text files
	private const string httpScheme = "http"; // HTTP scheme
	private const string httpsScheme = "https"; // HTTPS scheme
	private const string ftpScheme = "ftp"; // FTP scheme
	private const string fileScheme = "file"; // File scheme
	private const string localFilePrefix = "file://"; // Prefix for local file paths
	private const string tempFolderPath = "Temp"; // Temporary folder path
	private const string backupFolderPath = "Backup"; // Backup folder path
	private const string mpcorbDatFileHeader = "MPCORB"; // Expected header in the MPCORB.DAT file
	private const string mpcorbDatGzFileHeader = "\x1F\x8B"; // Expected header in the MPCORB.DAT.GZ file
	*/

	#region Export override properties

	/// <summary>Gets the ListView control used for export operations.</summary>
	/// <remarks>Overrides the base export source to use this form's results list.</remarks>
	/*
		if (listViewReadableDesignations.Focused)
		{
			return listViewReadableDesignations;
		}
		return listViewDerivedData;
	*/

	protected override ListView? ExportListView => listViewReadableDesignations.Focused ? listViewReadableDesignations : listViewDerivedData;

	/// <summary>Gets the title used for exported data.</summary>
	/// <remarks>Overrides the base export title for this form's content.</remarks>
	/*
		if (ExportListView == listViewReadableDesignations)
		{
			return "List of readable designations";
		}
		return "List of derived data";
	*/
	protected override string ExportTitle => ExportListView == listViewReadableDesignations ? "List of readable designations" : "List of derived data";

	/// <summary>Prepares the save dialog used for export operations.</summary>
	/// <param name="dialog">The dialog to configure before it is displayed.</param>
	/// <param name="ext">The file extension selected for the export.</param>
	/// <returns><see langword="true"/> if the user confirms the dialog; otherwise, <see langword="false"/>.</returns>
	/// <remarks>Overrides the default file naming to preserve the selected minimum and maximum range in the export file name.</remarks>
	/*
		dialog.InitialDirectory = Environment.GetFolderPath(folder: Environment.SpecialFolder.MyDocuments);
		if (ExportListView == listViewReadableDesignations)
		{
			dialog.FileName = $"Readable-Designation-List.{ext}";
		}
		else
		{
			dialog.FileName = $"Derived-Data-List.{ext}";
		}
		return dialog.ShowDialog(owner: this) == DialogResult.OK;
	
	 */
	protected override bool PrepareSaveDialog(FileDialog dialog, string ext)
	{
		dialog.InitialDirectory = Environment.GetFolderPath(folder: Environment.SpecialFolder.MyDocuments);
		dialog.FileName = ExportListView == listViewReadableDesignations ? $"Readable-Designation-List.{ext}" : $"Derived-Data-List.{ext}";
		return dialog.ShowDialog(owner: this) == DialogResult.OK;
	}

	#endregion

	#region constructor

	/// <summary>Initializes a new instance of the <see cref="PlanetoidDbForm"/> class.</summary>
	/// <remarks>This constructor initializes the form and sets the version text.</remarks>
	public PlanetoidDbForm()
	{
		// Log the initialization without an MPCORB.DAT file path
		logger.Info(message: "Initializing PlanetoidDbForm without MPCORB.DAT file path...");
		// Initialize the form components
		InitializeComponent();
		// Set the version text to the current assembly version
		TextExtra = AssemblyInfo.AssemblyVersion;
		//Register the mouse-move handler for the specified control and all its descendants
		RegisterMouseMoveRecursive(control: this);
		//Register the enter handler for the specified control and all its descendants
		RegisterEnterRecursive(control: this);
		//Register the mouse-enter handler for the specified control and all its descendants
		RegisterMouseEnterRecursive(control: this);
		//Register the leave handler for the specified control and all its descendants
		RegisterLeaveRecursive(control: this);
		//Register the mouse-Leave handler for the specified control and all its descendants
		RegisterMouseLeaveRecursive(control: this);
		// Apply comprehensive flicker reduction for the TableLayoutPanel
		OptimizeTableLayoutPanelForFlickerReduction();
		// Log the initialization without an MPCORB.DAT file path
		logger.Info(message: "PlanetoidDbForm initialized without MPCORB.DAT file path.");
	}

	/// <summary>Initializes a new instance of the <see cref="PlanetoidDbForm"/> class with a specified MPCORB.DAT file path.</summary>
	/// <param name="mpcorbDatFilePath">The file path to the MPCORB.DAT file.</param>
	/// <remarks>This constructor initializes the form and sets the version text.</remarks>
	public PlanetoidDbForm(string mpcorbDatFilePath) : this()
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(argument: mpcorbDatFilePath);
		// Log the initialization with the provided MPCORB.DAT file path
		logger.Info(message: $"Initializing PlanetoidDbForm with MPCORB.DAT file path: {mpcorbDatFilePath}");
		// Initialize the form components
		//InitializeComponent();
		//TextExtra = AssemblyInfo.AssemblyVersion;
		MpcOrbDatFilePath = mpcorbDatFilePath;
		// Apply comprehensive flicker reduction for the TableLayoutPanel
		OptimizeTableLayoutPanelForFlickerReduction();
		// Log the initialization with the provided MPCORB.DAT file path
		logger.Info(message: $"PlanetoidDbForm initialized with MPCORB.DAT file path: {mpcorbDatFilePath}");
	}

	/// <summary>Determines whether a control should receive focus-based <c>Enter</c>/<c>Leave</c> status bar handlers.</summary>
	/// <param name="control">The control to evaluate.</param>
	/// <returns><see langword="true"/> if the control is a selectable leaf control; otherwise, <see langword="false"/>.</returns>
	/// <remarks>This method checks if the control is a leaf control that can receive focus, excluding container controls and labels.</remarks>
	private static bool IsFocusableLeafControl(Control control)
	{
		// Check if the control is a leaf control that can receive focus, excluding container controls and labels
		return control is not (System.Windows.Forms.Form or ContainerControl or Panel or SplitterPanel or TableLayoutPanel or ToolStrip or Label or KryptonLabel);
	}

	/// <summary>Registers the enter handler for the specified control and all its descendants.</summary>
	/// <param name="control">The control whose enter events are registered.</param>
	/// <remarks>This method recursively registers the Enter event handler for the specified control and all its child controls.</remarks>
	private void RegisterEnterRecursive(Control control)
	{
		// Log the registration of the Enter event handler for the current control
		logger.Info(message: $"Registering Enter event handler for control: {control.Name} ({control.GetType().Name})");
		// Validate that the control is not null
		ArgumentNullException.ThrowIfNull(argument: control);
		// Unregister any existing Enter event handler to avoid duplicate registrations
		control.Enter -= Control_Enter;
		// Register the Enter event handler for the current control if it is a focusable leaf control
		if (IsFocusableLeafControl(control: control))
		{
			// Log the registration of the Enter event handler for the focusable leaf control
			logger.Info(message: $"Registering Enter event handler for focusable leaf control: {control.Name} ({control.GetType().Name})");
			// Register the Enter event handler for the focusable leaf control
			control.Enter += Control_Enter;
		}
		// Recursively register the Enter event handler for all child controls
		foreach (Control child in control.Controls)
		{
			// Log the inspection of the child control
			logger.Info(message: $"Inspecting child control: {child.Name} ({child.GetType().Name})");
			// Recursively register the Enter event handler for the child control
			RegisterEnterRecursive(control: child);
		}
	}

	/// <summary>Registers the mouse-enter handler for the specified control and all its descendants.</summary>
	/// <param name="control">The control whose mouse-enter events are registered.</param>
	/// <remarks>This method recursively registers the MouseEnter event handler for the specified control and all its child controls.</remarks>
	private void RegisterMouseEnterRecursive(Control control)
	{
		// Log the registration of the MouseEnter event handler for the current control
		logger.Info(message: $"Registering MouseEnter event handler for control: {control.Name} ({control.GetType().Name})");
		// Validate that the control is not null
		ArgumentNullException.ThrowIfNull(argument: control);
		// Log the unregistration of any existing MouseEnter event handler to avoid duplicate registrations
		logger.Info(message: $"Unregistering any existing MouseEnter event handler for control: {control.Name} ({control.GetType().Name})");
		// Unregister any existing MouseEnter event handler to avoid duplicate registrations
		control.MouseEnter -= Control_Enter;
		// Register the MouseEnter event handler for the current control if it is not a Form
		if (control is not System.Windows.Forms.Form)
		{
			// Log the registration of the MouseEnter event handler for the control
			logger.Info(message: $"Registering MouseEnter event handler for control: {control.Name} ({control.GetType().Name})");
			// Register the MouseEnter event handler for the control
			control.MouseEnter += Control_Enter;
		}
		// Recursively register the MouseEnter event handler for all child controls
		foreach (Control child in control.Controls)
		{
			// Log the inspection of the child control
			logger.Info(message: $"Inspecting child control: {child.Name} ({child.GetType().Name})");
			// Recursively register the MouseEnter event handler for the child control
			RegisterMouseEnterRecursive(control: child);
		}
	}

	/// <summary>Registers the leave handler for the specified control and all its descendants.</summary>
	/// <param name="control">The control whose leave events are registered.</param>
	/// <remarks>This method recursively registers the leave event handler for the specified control and all its child controls.</remarks>
	private void RegisterLeaveRecursive(Control control)
	{
		// Log the registration of the Leave event handler for the current control
		logger.Info(message: $"Registering Leave event handler for control: {control.Name} ({control.GetType().Name})");
		// Validate that the control is not null
		ArgumentNullException.ThrowIfNull(argument: control);
		// Log the unregistration of any existing Leave event handler to avoid duplicate registrations
		logger.Info(message: $"Unregistering any existing Leave event handler for control: {control.Name} ({control.GetType().Name})");
		// Unregister any existing Leave event handler to avoid duplicate registrations
		control.Leave -= Control_Leave;
		// Register the Leave event handler for the current control if it is a focusable leaf control
		if (IsFocusableLeafControl(control: control))
		{
			// Log the registration of the Leave event handler for the focusable leaf control
			logger.Info(message: $"Registering Leave event handler for focusable leaf control: {control.Name} ({control.GetType().Name})");
			// Register the Leave event handler for the focusable leaf control
			control.Leave += Control_Leave;
		}
		// Recursively register the Leave event handler for all child controls
		foreach (Control child in control.Controls)
		{
			// Log the inspection of the child control
			logger.Info(message: $"Inspecting child control: {child.Name} ({child.GetType().Name})");
			// Recursively register the Leave event handler for the child control
			RegisterLeaveRecursive(control: child);
		}
	}

	/// <summary>Registers the mouse-leave handler for the specified control and all its descendants.</summary>
	/// <param name="control">The control whose mouse-leave events are registered.</param>
	/// <remarks>This method recursively registers the MouseLeave event handler for the specified control and all its child controls.</remarks>
	private void RegisterMouseLeaveRecursive(Control control)
	{
		// Log the registration of the MouseLeave event handler for the current control
		logger.Info(message: $"Registering MouseLeave event handler for control: {control.Name} ({control.GetType().Name})");
		// Validate that the control is not null
		ArgumentNullException.ThrowIfNull(argument: control);
		// Log the unregistration of any existing MouseLeave event handler to avoid duplicate registrations
		logger.Info(message: $"Unregistering any existing MouseLeave event handler for control: {control.Name} ({control.GetType().Name})");
		// Unregister any existing MouseLeave event handler to avoid duplicate registrations
		control.MouseLeave -= Control_Leave;
		// Register the MouseLeave event handler for the current control if it is not a Form
		if (control is not System.Windows.Forms.Form)
		{
			// Log the registration of the MouseLeave event handler for the control
			logger.Info(message: $"Registering MouseLeave event handler for control: {control.Name} ({control.GetType().Name})");
			// Register the MouseLeave event handler for the control
			control.MouseLeave += Control_Leave;
		}
		// Recursively register the MouseLeave event handler for all child controls
		foreach (Control child in control.Controls)
		{
			// Log the inspection of the child control
			logger.Info(message: $"Inspecting child control: {child.Name} ({child.GetType().Name})");
			// Recursively register the MouseLeave event handler for the child control
			RegisterMouseLeaveRecursive(control: child);
		}
	}

	/// <summary>Registers the mouse-move handler for the specified control and all its descendants.</summary>
	/// <param name="control">The control whose mouse-move events are registered.</param>
	/// <remarks>This method recursively registers the MouseMove event handler for the specified control and all its child controls.</remarks>
	private void RegisterMouseMoveRecursive(Control control)
	{
		// Log the registration of the MouseMove event handler for the current control
		logger.Info(message: $"Registering MouseMove event handler for control: {control.Name} ({control.GetType().Name})");
		// Validate that the control is not null
		ArgumentNullException.ThrowIfNull(argument: control);
		// Log the unregistration of any existing MouseMove event handler to avoid duplicate registrations
		logger.Info(message: $"Unregistering any existing MouseMove event handler for control: {control.Name} ({control.GetType().Name})");
		// Unregister any existing MouseMove event handler to avoid duplicate registrations
		control.MouseMove -= MouseCoordinates_MouseMove;
		// Register the MouseMove event handler for the current control
		control.MouseMove += MouseCoordinates_MouseMove;
		// Recursively register the MouseMove event handler for all child controls
		foreach (Control child in control.Controls)
		{
			// Log the inspection of the child control
			logger.Info(message: $"Inspecting child control: {child.Name} ({child.GetType().Name})");
			// Recursively register the MouseMove event handler for the child control
			RegisterMouseMoveRecursive(control: child);
		}
	}

	/// <summary>Registers status bar event handlers for all <see cref="ToolStrip"/> instances (including <see cref="MenuStrip"/> and attached <see cref="ContextMenuStrip"/> menus) within the control hierarchy.</summary>
	/// <param name="control">The root control to inspect.</param>
	/// <remarks>This method recursively inspects the control hierarchy, registering mouse-enter and mouse-leave event handlers for all <see cref="ToolStrip"/> instances and their items.</remarks>
	private void RegisterToolStripsRecursive(Control control)
	{
		// Log the registration of ToolStrip event handlers for the current control
		logger.Info(message: $"Registering ToolStrip event handlers for control: {control.Name} ({control.GetType().Name})");
		// Validate that the control is not null
		ArgumentNullException.ThrowIfNull(argument: control);
		// If the control is a ToolStrip, register its items recursively
		if (control is ToolStrip toolStrip)
		{
			// Log the registration of ToolStrip items for the current ToolStrip
			logger.Info(message: $"Registering ToolStrip items for ToolStrip: {toolStrip.Name} ({toolStrip.GetType().Name})");
			// Recursively register mouse and focus status bar handlers for all items and submenus in the ToolStrip
			RegisterToolStripItemsRecursive(items: toolStrip.Items);
		}
		// If the control has an associated ContextMenuStrip, register its items recursively
		if (control.ContextMenuStrip is { } contextMenu)
		{
			// Log the registration of ContextMenuStrip items for the current ContextMenuStrip
			logger.Info(message: $"Registering ContextMenuStrip items for ContextMenuStrip: {contextMenu.Name} ({contextMenu.GetType().Name})");
			// Recursively register mouse and focus status bar handlers for all items and submenus in the ContextMenuStrip
			RegisterToolStripItemsRecursive(items: contextMenu.Items);
		}
		// Recursively register ToolStrip event handlers for all child controls
		foreach (Control child in control.Controls)
		{
			// Log the inspection of the child control
			logger.Info(message: $"Inspecting child control: {child.Name} ({child.GetType().Name})");
			// Recursively register ToolStrip event handlers for the child control
			RegisterToolStripsRecursive(control: child);
		}
	}

	/// <summary>Recursively registers mouse and focus status bar handlers for all items and submenus in a <see cref="ToolStripItemCollection"/>.</summary>
	/// <param name="items">The collection of tool strip items to register.</param>
	/// <remarks>This method iterates through each item in the collection, registering mouse-enter and mouse-leave event handlers, and recursively processing any sub-items or hosted controls.</remarks>
	private void RegisterToolStripItemsRecursive(ToolStripItemCollection items)
	{
		// Log the registration of ToolStripItem event handlers for the current collection
		logger.Info(message: $"Registering ToolStripItem event handlers for ToolStripItemCollection with {items.Count} items.");
		// Validate that the items collection is not null
		ArgumentNullException.ThrowIfNull(argument: items);
		// Recursively register mouse and focus status bar handlers for each item in the collection
		foreach (ToolStripItem item in items)
		{
			// Log the registration of event handlers for the current ToolStripItem
			logger.Info(message: $"Registering event handlers for ToolStripItem: {item.Name} ({item.GetType().Name})");
			// Unregister any existing MouseEnter event handler to avoid duplicate registrations
			item.MouseEnter -= Control_Enter;
			item.MouseEnter += Control_Enter;
			// Unregister any existing MouseLeave event handler to avoid duplicate registrations
			item.MouseLeave -= Control_Leave;
			item.MouseLeave += Control_Leave;
			// Log the registration of event handlers for the current ToolStripItem
			logger.Info(message: $"Registering event handlers for ToolStripItem: {item.Name} ({item.GetType().Name})");
			// If the item is a ToolStripControlHost, register its hosted control recursively
			if (item is ToolStripControlHost { Control: { } hostedControl })
			{
				// Log the registration of event handlers for the hosted control
				logger.Info(message: $"Registering event handlers for hosted control: {hostedControl.Name} ({hostedControl.GetType().Name})");
				// Recursively register mouse and focus status bar handlers for the hosted control
				RegisterEnterRecursive(control: hostedControl);
				RegisterLeaveRecursive(control: hostedControl);
				RegisterMouseEnterRecursive(control: hostedControl);
				RegisterMouseLeaveRecursive(control: hostedControl);
			}
			// If the item is a ToolStripDropDownItem with sub-items, register its sub-items recursively
			if (item is ToolStripDropDownItem dropDownItem && dropDownItem.DropDownItems.Count > 0)
			{
				// Log the registration of event handlers for the drop-down items
				logger.Info(message: $"Registering event handlers for drop-down items of ToolStripDropDownItem: {dropDownItem.Name} ({dropDownItem.GetType().Name})");
				// Recursively register mouse and focus status bar handlers for the drop-down items
				RegisterToolStripItemsRecursive(items: dropDownItem.DropDownItems);
			}
		}
	}

	/// <summary>Optimizes the TableLayoutPanels to eliminate flickering during label updates.</summary>
	/// <remarks>This method enables double buffering and optimized painting styles on the MPCORB, ASTORB, ALLNUM.CAT, SINGOPP.CAT, and UFITOBS.CAT panels and all child labels.</remarks>
	private void OptimizeTableLayoutPanelForFlickerReduction()
	{
		// Log the optimization of TableLayoutPanels for flicker reduction
		logger.Info(message: "Optimizing TableLayoutPanels for flicker reduction...");
		// Enable double buffering for the TableLayoutPanels and their child labels to reduce flickering during updates
		DoubleBufferingHelper.EnableDoubleBuffering(control: tableLayoutPanelMpcorbData, includeChildLabels: true);
		DoubleBufferingHelper.EnableDoubleBuffering(control: tableLayoutPanelMpcorbJsonData, includeChildLabels: true);
		DoubleBufferingHelper.EnableDoubleBuffering(control: tableLayoutPanelAstorbData, includeChildLabels: true);
		DoubleBufferingHelper.EnableDoubleBuffering(control: tableLayoutPanelAllnumCatData, includeChildLabels: true);
		DoubleBufferingHelper.EnableDoubleBuffering(control: tableLayoutPanelSingoppCatData, includeChildLabels: true);
		DoubleBufferingHelper.EnableDoubleBuffering(control: tableLayoutPanelUfitobsCatData, includeChildLabels: true);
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
		for (int i = 0; i < listViewDerivedData.Items.Count; i++)
		{
			// Get the text of the current list view item to use as the menu item text
			string elementName = listViewDerivedData.Items[index: i].Text;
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
				if (s is ToolStripMenuItem { Tag: int rowIndex } && rowIndex < listViewDerivedData.Items.Count)
				{
					// Log the row index and the corresponding value being copied to the clipboard
					logger.Info(message: $"Copying value from row index {rowIndex} to clipboard.");
					// Retrieve the value from the list view's subitem at index 2 (the third column) for the specified row index
					string value = listViewDerivedData.Items[index: rowIndex].SubItems[index: 2].Text;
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
			item.MouseMove += MouseCoordinates_MouseMove;
			// Add the configured menu item to the context menu
			_ = contextMenuCopyToClipboardDerivedData.Items.Add(value: item);
		}
		// Assign the constructed context menu to the derived-data copy menu item
		menuItemCopyToClipboardDerivedData.DropDown = contextMenuCopyToClipboardDerivedData;
		// Log the completion of building the derived-data context menu
		logger.Info(message: "Built the derived-data context menu.");
	}

	#endregion
}
